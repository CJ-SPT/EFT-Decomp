using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using RenderStackStructure.Core;
using RenderStackStructure.Volumes;

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException(label);
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T error)
        {
            Check(true, label);
            return error;
        }
        throw new InvalidOperationException(label);
    }

    private static FieldInfo Field(string name) => typeof(RenderStackVolume).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);

    private static T Read<T>(RenderStackVolume volume, string name) => (T)Field(name).GetValue(volume);

    private static void Set(RenderStackVolume volume, string name, object value) => Field(name).SetValue(volume, value);

    private static void Call(RenderStackVolume volume, string name, params object[] args)
    {
        try
        {
            typeof(RenderStackVolume).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(volume, args);
        }
        catch (TargetInvocationException error)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw();
        }
    }

    private static RenderStackVolume Make(params RenderStackVolumeProperty[] properties)
    {
        RenderStackVolume result = new RenderStackVolume();
        ((List<RenderStackVolumeProperty>)result.Properties).AddRange(properties);
        return result;
    }

    private class Probe : RenderStackVolumeProperty
    {
        public readonly Parameter Value = new Parameter();
        public Action Preparing;

        protected override VolumeParameter[] GetParameters()
        {
            Preparing?.Invoke();
            return new VolumeParameter[] { Value };
        }

        internal override VolumePropertyState Bind(RenderStack stack) => throw new NotSupportedException();
    }

    private sealed class Other : Probe { }

    private sealed class Parameter : VolumeParameter<float>
    {
        public float LastT;
        public Action Interpolating;

        public Parameter()
            : base(0f, true, RenderStackVolumeOperation.Set) { }

        public override bool IsChoice => false;

        internal override VolumeParameter.State CreateState() => throw new NotSupportedException();

        internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t)
        {
            LastT = t;
            Value = ((Parameter)start).Value + (((Parameter)end).Value - ((Parameter)start).Value) * t;
            Interpolating?.Invoke();
        }
    }

    private sealed class Category : RenderStackVolume
    {
        public readonly List<string> Calls = new List<string>();
        public bool Local = true,
            Global;
        public override bool IsLocal
        {
            get
            {
                Calls.Add("local");
                return Local;
            }
        }
        public override bool IsGlobal
        {
            get
            {
                Calls.Add("global");
                return Global;
            }
        }
    }

    private static void EventsAndProperties()
    {
        UnityEngine.MonoBehaviour.Constructing = instance =>
        {
            RenderStackVolume constructing = (RenderStackVolume)instance;
            Check(constructing.Properties != null && constructing.Zones != null, "owned allocations precede base construction");
        };
        RenderStackVolume a = new RenderStackVolume(),
            b = new RenderStackVolume();
        UnityEngine.MonoBehaviour.Constructing = null;
        Check(
            a.Properties.Count == 0 && a.Zones.Count == 0 && a.Priority == 0 && !a.IsGlobal && a.IsLocal && a.IsSceneInstance,
            "initial fields"
        );
        Check(!ReferenceEquals(a.Properties, b.Properties) && !ReferenceEquals(a.Zones, b.Zones), "distinct owned lists");
        int config = 0,
            values = 0,
            enabled = 0;
        Action c = () => config++,
            v = () => values++,
            e = () => enabled++;
        a.ConfigurationChanged += c;
        a.ConfigurationChanged += c;
        a.ValuesChanged += v;
        a.ValuesChanged += null;
        a.Priority = 0;
        Check(config == 0, "same priority skips");
        a.Priority = int.MinValue;
        Check(config == 2 && a.Priority == int.MinValue, "priority accepts full integer and duplicates");
        a.ConfigurationChanged -= c;
        a.NotifyPropertiesChanged();
        Check(config == 3, "remove last duplicate");
        a.ConfigurationChanged -= null;
        a.NotifyValuesChanged();
        Call(a, "OnDidApplyAnimationProperties");
        Check(values == 2, "value notifications");
        a.ValuesChanged -= v;
        a.NotifyValuesChanged();
        Check(values == 2, "value unsubscribe");
        Action fail = () => throw new ApplicationException();
        a.ConfigurationChanged += fail;
        Throws<ApplicationException>(() => a.Priority = 3, "priority callback failure");
        Check(a.Priority == 3, "priority retained after failure");
        a.ConfigurationChanged -= fail;
        a.ConfigurationChanged -= c;
        RenderStackVolume.EnabledChanged += e;
        RenderStackVolume.EnabledChanged += e;
        RenderStackVolume.EnabledChanged -= e;
        Call(a, "OnEnable");
        Call(a, "OnDisable");
        Check(enabled == 2, "static event duplicate removal");
        RenderStackVolume.EnabledChanged -= e;
        const int n = 256;
        Action[] handlers = Enumerable.Range(0, n).Select(_ => (Action)(() => Interlocked.Increment(ref values))).ToArray();
        Parallel.For(0, n, i => a.ValuesChanged += handlers[i]);
        a.NotifyValuesChanged();
        Check(values == 2 + n, "atomic concurrent additions");
        Parallel.For(0, n, i => a.ValuesChanged -= handlers[i]);
        a.NotifyValuesChanged();
        Check(values == 2 + n, "atomic concurrent removals");
        Parallel.For(0, n, i => a.ConfigurationChanged += handlers[i]);
        a.NotifyPropertiesChanged();
        Check(values == 2 + n * 2, "configuration CAS");
        Parallel.For(0, n, i => a.ConfigurationChanged -= handlers[i]);
        a.NotifyPropertiesChanged();
        Check(values == 2 + n * 2, "configuration CAS removals");
        Parallel.For(0, n, i => RenderStackVolume.EnabledChanged += handlers[i]);
        Call(a, "OnEnable");
        Check(values == 2 + n * 3, "static CAS");
        Parallel.For(0, n, i => RenderStackVolume.EnabledChanged -= handlers[i]);
        Call(a, "OnDisable");
        Check(values == 2 + n * 3, "static CAS removals");
        RenderStackVolumeZone zone = new RenderStackVolumeZone();
        a.ConfigurationChanged += c;
        a.Add(zone);
        a.Add(zone);
        a.Remove(new RenderStackVolumeZone());
        Check(a.Zones.Count == 2 && config == 7, "zones allow duplicates and notify absent removal");
        a.Remove(zone);
        Check(a.Zones.Count == 1 && ReferenceEquals(a.Zones[0], zone), "zone removal first match");
        a.Add(null);
        Check(a.Zones.Count == 2 && a.Zones[1] == null, "null zone preserved");
    }

    private static void LookupAndInterpolation()
    {
        Probe first = new Probe(),
            duplicate = new Probe();
        Other other = new Other();
        RenderStackVolume volume = Make(null, first, duplicate, other);
        Check(volume.TryGet<Probe>(out Probe found) && ReferenceEquals(found, first), "lookup exact type first duplicate");
        Check(volume.TryGet<Other>(out Other foundOther) && ReferenceEquals(foundOther, other), "derived exact key");
        Check(!volume.TryGet<RenderStackVolumeProperty>(out _), "lookup no assignable fallback");
        ((List<RenderStackVolumeProperty>)volume.Properties).Clear();
        volume.NotifyPropertiesChanged();
        Check(volume.TryGet<Probe>(out found) && ReferenceEquals(found, first), "notifications preserve lookup cache");
        Read<Dictionary<Type, RenderStackVolumeProperty>>(volume, "_lookup")[typeof(Other)] = first;
        Check(!volume.TryGet<Other>(out foundOther) && foundOther == null, "generic isinst returns null");
        Set(volume, "_lookup", null);
        Check(!volume.TryGet<Probe>(out found) && found == null, "fresh empty lookup");
        RenderStackVolume nullList = new RenderStackVolume();
        Set(nullList, "_properties", null);
        Throws<NullReferenceException>(() => nullList.TryGet<Probe>(out _), "missing list does not invent empty lookup");
        Check(Read<object>(nullList, "_lookup") == null, "failed lookup not committed");
        foreach (float t in new[] { -2f, -0f, 0.25f, 0.5f, 1f, 3f, float.NaN, float.NegativeInfinity, float.PositiveInfinity })
        {
            Probe dst = new Probe(),
                start = new Probe(),
                end = new Probe();
            start.Value.Value = 10;
            end.Value.Value = 30;
            RenderStackVolume target = Make(null, dst),
                left = Make(start),
                right = Make(end);
            List<string> order = new List<string>();
            dst.Preparing = () => order.Add("destination");
            start.Preparing = () => order.Add("start");
            end.Preparing = () => order.Add("end");
            target.ConfigurationChanged += () => order.Add("config");
            target.ValuesChanged += () => order.Add("values");
            target.Lerp(left, right, t);
            float expected =
                t < 0 ? 0
                : t > 1 ? 1
                : t;
            Check(
                float.IsNaN(expected)
                    ? float.IsNaN(dst.Value.LastT)
                    : BitConverter.SingleToInt32Bits(expected) == BitConverter.SingleToInt32Bits(dst.Value.LastT),
                "clamp and NaN/signed zero"
            );
            Check(order.SequenceEqual(new[] { "destination", "start", "end", "values" }), "preparation then unchanged-config notification");
            dst.Value.Override = false;
            order.Clear();
            target.Lerp(left, right, t);
            Check(order.SequenceEqual(new[] { "config", "values" }), "configuration precedes value notification");
        }
        RenderStackVolume dest = Make(new Probe());
        RenderStackVolume empty = Make();
        Check(
            Throws<ArgumentNullException>(() => dest.Lerp(null, null, 0), "start checked first").ParamName == "start",
            "start argument identity"
        );
        RenderStackVolume destroyed = Make();
        destroyed.Destroyed = true;
        Check(
            Throws<ArgumentNullException>(() => dest.Lerp(destroyed, empty, 0), "destroyed start false").ParamName == "start",
            "destroyed start argument"
        );
        Check(
            Throws<ArgumentNullException>(() => dest.Lerp(empty, destroyed, 0), "destroyed end false").ParamName == "end",
            "destroyed end argument"
        );
        RenderStackVolume source = Make(new Other());
        dest.name = "destination";
        source.name = "source";
        string message = Throws<InvalidOperationException>(
            () => dest.Lerp(source, empty, 0),
            "requirements fail before interpolation"
        ).Message;
        Check(message == "[rs] Volume 'destination' has no Other required by 'source'", "required-type diagnostic");
        Probe d = new Probe(),
            s = new Probe(),
            r = new Probe();
        dest = Make(d);
        source = Make(s);
        RenderStackVolume endVolume = Make(r);
        int callbacks = 0;
        d.Value.Override = false;
        dest.ConfigurationChanged += () => throw new ApplicationException();
        dest.ValuesChanged += () => callbacks++;
        Throws<ApplicationException>(() => dest.Lerp(source, endVolume, .5f), "configuration failure stops values");
        Check(d.Value.Override && callbacks == 0, "interpolation effects retained");
        d = new Probe();
        dest = Make(d);
        RenderStackVolume captured = dest;
        d.Value.Interpolating = () => ((List<RenderStackVolumeProperty>)captured.Properties).Add(null);
        dest.ValuesChanged += () => callbacks++;
        Throws<InvalidOperationException>(() => dest.Lerp(source, endVolume, .5f), "destination enumeration version check");
        Check(callbacks == 0, "enumeration failure skips events");
        RenderStackVolume onlyNulls = Make(null, null);
        onlyNulls.ValuesChanged += () => callbacks++;
        onlyNulls.Lerp(empty, empty, .5f);
        Check(callbacks == 1, "null properties skipped and values still notified");
    }

    private static void RegistrationAndLifecycle()
    {
        ParameterInfo excluded = typeof(RenderStackVolume)
            .GetMethod("BindZones", BindingFlags.Instance | BindingFlags.NonPublic)
            .GetParameters()[0];
        Check(excluded.IsOptional && excluded.HasDefaultValue && excluded.DefaultValue is null, "metadata explicit null default restored");
        RenderStackVolume volume = new RenderStackVolume();
        List<string> trace = new List<string>();
        RenderStackVolumeSystem old = new RenderStackVolumeSystem(),
            next = new RenderStackVolumeSystem();
        old.Adding = v =>
        {
            Check(Read<object>(v, "_registeredSystem") == null, "old Add before assignment");
            trace.Add("old-add");
        };
        old.Removing = v =>
        {
            Check(ReferenceEquals(Read<object>(v, "_registeredSystem"), old), "Remove before clear");
            trace.Add("old-remove");
        };
        next.Adding = v =>
        {
            Check(Read<object>(v, "_registeredSystem") == null, "new Add after detach");
            trace.Add("new-add");
        };
        volume.Register(old);
        volume.Register(old);
        volume.Register(next);
        Check(trace.SequenceEqual(new[] { "old-add", "old-remove", "new-add" }), "switch order and same-system skip");
        Check(ReferenceEquals(Read<object>(volume, "_registeredSystem"), next), "new registration commit");
        next.Removing = _ => throw new ApplicationException();
        Throws<ApplicationException>(() => volume.Unregister(), "remove failure");
        Check(ReferenceEquals(Read<object>(volume, "_registeredSystem"), next), "failed remove retains field");
        next.Removing = null;
        volume.Unregister();
        volume.Unregister();
        Check(Read<object>(volume, "_registeredSystem") == null, "idempotent detach");
        next.Adding = _ => throw new ApplicationException();
        volume.Register(old);
        Throws<ApplicationException>(() => volume.Register(next), "add failure");
        Check(Read<object>(volume, "_registeredSystem") == null, "failed Add leaves detached");
        next.Adding = null;
        volume.Register(next);
        volume.Active = false;
        volume.Register(next);
        Check(Read<object>(volume, "_registeredSystem") == null, "inactive unregister even same target");
        Category category = new Category { Local = false, Global = false };
        category.ReadActive = () => throw new ApplicationException();
        category.Register(next);
        Check(category.Calls.SequenceEqual(new[] { "local", "global" }), "excluded category returns before active query");
        category.ReadActive = null;
        category.Local = true;
        category.Calls.Clear();
        category.Register(next);
        Check(category.Calls.SequenceEqual(new[] { "local" }), "category short-circuit");
        category.Unregister();
        category.Local = false;
        category.Global = true;
        category.Calls.Clear();
        category.Register(next);
        Check(category.Calls.SequenceEqual(new[] { "local", "global" }), "global registration");
        category.Unregister();
        RenderStackInstance.VolumeSystem = old;
        volume.Active = true;
        volume.Register();
        Check(ReferenceEquals(Read<object>(volume, "_registeredSystem"), old), "registry boundary used");
        volume.Unregister();
        RenderStackInstance.VolumeSystem = null;
        RenderStackVolumeZone a = new RenderStackVolumeZone(),
            b = new RenderStackVolumeZone();
        RenderStackVolume parent = new RenderStackVolume();
        trace.Clear();
        a.Finding = excluded =>
        {
            trace.Add(excluded == null ? "find-a" : "exclude-a");
            return parent;
        };
        a.Binding = found =>
        {
            Check(ReferenceEquals(found, parent), "zone found then bound");
            trace.Add("bind-a");
        };
        b.Finding = excluded =>
        {
            trace.Add(excluded == null ? "find-b" : "exclude-b");
            return null;
        };
        b.Binding = _ => trace.Add("bind-b");
        volume.Children = new[] { a, b };
        Call(volume, "BindZones", Type.Missing);
        Check(trace.SequenceEqual(new[] { "find-a", "bind-a", "find-b", "bind-b" }), "optional binder uses original null default");
        trace.Clear();
        volume.Add(a);
        volume.Add(b);
        Action enabled = () => trace.Add("enabled");
        RenderStackVolume.EnabledChanged += enabled;
        Call(volume, "OnEnable");
        Check(trace.SequenceEqual(new[] { "find-a", "bind-a", "find-b", "bind-b", "enabled" }), "enable binds then registry then notify");
        trace.Clear();
        Call(volume, "OnDisable");
        Check(trace.SequenceEqual(new[] { "enabled" }), "disable no zone rebinding");
        trace.Clear();
        Call(volume, "OnDestroy");
        Check(
            trace.SequenceEqual(new[] { "exclude-a", "bind-a", "exclude-b", "bind-b" }) && volume.Zones.Count == 0,
            "destroy excludes self then clears zones"
        );
        RenderStackVolume.EnabledChanged -= enabled;
        volume.Add(a);
        a.Binding = _ => throw new ApplicationException();
        Throws<ApplicationException>(() => Call(volume, "OnDestroy"), "zone callback failure");
        Check(volume.Zones.Count == 1, "failed destroy skips clear");
        volume.Children = new RenderStackVolumeZone[] { null };
        Throws<NullReferenceException>(() => Call(volume, "OnEnable"), "null zone not silently skipped");
        category.Local = false;
        category.Global = false;
        category.Calls.Clear();
        Call(category, "OnEnable");
        Call(category, "OnDisable");
        Check(category.Calls.SequenceEqual(new[] { "local", "global", "local", "global" }), "category guards lifecycle");
        UnityEngine.Object.Found = new[] { volume, parent };
        Check(ReferenceEquals(RenderStackVolume.FindActive(), UnityEngine.Object.Found), "find preserves returned array");
        Check(
            UnityEngine.Object.LastInactive == UnityEngine.FindObjectsInactive.Exclude
                && UnityEngine.Object.LastSort == UnityEngine.FindObjectsSortMode.InstanceID,
            "find exact enum arguments"
        );
    }

    private static void Main()
    {
        EventsAndProperties();
        LookupAndInterpolation();
        RegistrationAndLifecycle();
        Console.WriteLine("RENDERSTACK_VOLUME_BASE_OK checks=" + checks);
    }
}
