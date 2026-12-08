using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

internal static class Program
{
    private static int checks;

    private sealed class Failure : Exception { }

    private static void Check(bool value, string name)
    {
        checks++;
        if (!value)
            throw new Exception(name + " calls=" + string.Join(",", Boundary.Calls.Select(c => c.Op)));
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
            checks++;
            return error;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static void Ops(params string[] operations) =>
        Check(Boundary.Calls.Select(c => c.Op).SequenceEqual(operations), "exact callback order");

    private static T Field<T>(object value, string name) =>
        (T)value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(value);

    private static void Set(object value, string name, object data) =>
        value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).SetValue(value, data);

    private static List<IFeature> Features(FeatureSet value) => Field<List<IFeature>>(value, "_features");

    private static Dictionary<Type, IFeature> Cache(FeatureSet value) => Field<Dictionary<Type, IFeature>>(value, "_cache");

    private static Dictionary<IFeature, FeatureProfileBase> Profiles(FeatureSet value) =>
        Field<Dictionary<IFeature, FeatureProfileBase>>(value, "_profileMap");

    private static int State(object value) => Field<int>(value, "_003C_003E1__state");

    private static List<IFeature>.Enumerator Saved(object value) => Field<List<IFeature>.Enumerator>(value, "_003C_003E7__wrap1");

    private static object SavedList(object value)
    {
        object saved = Saved(value);
        return saved.GetType().GetField("_list", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(saved);
    }

    private interface IMarker : IFeature { }

    private class Feature : IFeature, IMarker
    {
        public readonly string Name;
        public IFeatureRenderer Renderer = new Renderer();

        public Feature(string name)
        {
            Name = name;
        }

        public IFeatureRenderer CreateRenderer(FeatureContext context)
        {
            Boundary.Record(Name + ".CreateRenderer", this, context);
            return Renderer;
        }

        public void Initialize(IFeatureSet set, ICameraRegistry registry) => Boundary.Record(Name + ".Initialize", this, set, registry);

        public void EarlyUpdate() => Boundary.Record(Name + ".Early", this);

        public void LateUpdate() => Boundary.Record(Name + ".Late", this);

        public void Dispose() => Boundary.Record(Name + ".Dispose", this);
    }

    private sealed class Host : Feature, IRenderStackObjectHost
    {
        public Host(string name)
            : base(name) { }

        public void Collect() => Boundary.Record(Name + ".Collect", this);

        public void Flush() => Boundary.Record(Name + ".Flush", this);
    }

    private sealed class OtherFeature : IFeature
    {
        public IFeatureRenderer CreateRenderer(FeatureContext context) => null;

        public void EarlyUpdate() { }

        public void LateUpdate() { }

        public void Dispose() { }
    }

    private sealed class Renderer : IFeatureRenderer
    {
        public DepthTextureMode DepthTextureMode => DepthTextureMode.None;

        public void Render() => Boundary.Record("Renderer.Render", this);

        public void Dispose() => Boundary.Record("Renderer.Dispose", this);

        public void NotifySizeChanged() => Boundary.Record("Renderer.Size", this);
    }

    private sealed class Profile : FeatureProfileBase
    {
        public IFeature Feature;

        public Profile() { }

        public override IFeature Create()
        {
            Boundary.Record("Profile.Create", this);
            return Feature;
        }
    }

    private sealed class PrivateProfile : FeatureProfileBase
    {
        private PrivateProfile()
        {
            Boundary.Record("PrivateProfile.ctor", this);
        }

        public override IFeature Create() => null;
    }

    private sealed class Registry : ICameraRegistry
    {
        public void RegisterCamera(CameraInfo info) => Boundary.Record("Registry.Register", info);
    }

    private static Profile Make(IFeature feature, CameraPurpose purpose = null)
    {
        Profile profile = FeatureProfileBase.Create<Profile>(purpose ?? new CameraPurpose());
        profile.Feature = feature;
        return profile;
    }

    private sealed class ProfileSequence : IEnumerable<FeatureProfileBase>
    {
        public FeatureProfileBase[] Values;

        public IEnumerator<FeatureProfileBase> GetEnumerator()
        {
            Boundary.Record("Profiles.GetEnumerator", this);
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private sealed class Enumerator : IEnumerator<FeatureProfileBase>
        {
            private readonly ProfileSequence owner;
            private int index = -1;

            public Enumerator(ProfileSequence owner)
            {
                this.owner = owner;
            }

            public FeatureProfileBase Current
            {
                get
                {
                    Boundary.Record("Profiles.Current", index);
                    return owner.Values[index];
                }
            }
            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                Boundary.Record("Profiles.MoveNext", index);
                return ++index < owner.Values.Length;
            }

            public void Dispose() => Boundary.Record("Profiles.Dispose", this);

            public void Reset() => throw new NotSupportedException();
        }
    }

    private static void FactoryAndConstructor()
    {
        CameraPurpose purpose = new();
        Boundary.Reset();
        Profile profile = FeatureProfileBase.Create<Profile>(purpose);
        Ops("ScriptableObject.CreateInstance", "ScriptableObject.ctor");
        Check(ReferenceEquals(profile.CameraPurpose, purpose), "factory assigns exact purpose after base creation");
        Boundary.Reset();
        PrivateProfile hidden = FeatureProfileBase.Create<PrivateProfile>(null);
        Ops("ScriptableObject.CreateInstance", "ScriptableObject.ctor", "PrivateProfile.ctor");
        Check(hidden.CameraPurpose == null, "factory accepts null purpose and nonpublic ctor without new constraint");
        ScriptableObject.Factory = _ => null;
        Boundary.Reset();
        Throws<NullReferenceException>(() => FeatureProfileBase.Create<Profile>(purpose), "null external instance fails at field store");
        Ops("ScriptableObject.CreateInstance");
        ScriptableObject.Factory = type => (ScriptableObject)Activator.CreateInstance(type, nonPublic: true);
        Boundary.Reset();
        Check(FeatureSet.FeaturesName == "_features", "original features-name literal");
        OtherFeature defaults = new();
        ((IFeature)defaults).Initialize(null, null);
        Ops();
        Feature a = new("A"),
            b = new("B");
        Profile p = Make(a),
            q = Make(b);
        ProfileSequence sequence = new() { Values = new FeatureProfileBase[] { p, q } };
        Boundary.Reset();
        FeatureSet set = new(sequence);
        Ops(
            "Profiles.GetEnumerator",
            "Profiles.MoveNext",
            "Profiles.Current",
            "Profile.Create",
            "Profiles.MoveNext",
            "Profiles.Current",
            "Profile.Create",
            "Profiles.MoveNext",
            "Profiles.Dispose"
        );
        Check(Features(set).SequenceEqual(new[] { a, b }) && Cache(set).Count == 0, "constructor list order and empty cache");
        Check(ReferenceEquals(Profiles(set)[a], p) && ReferenceEquals(Profiles(set)[b], q), "feature-to-profile association");
        Boundary.Reset();
        Throws<NullReferenceException>(() => _ = new FeatureSet(null), "null profiles raw foreach failure");
        Ops();
        sequence.Values = new FeatureProfileBase[] { null };
        Boundary.Reset();
        Throws<NullReferenceException>(() => _ = new FeatureSet(sequence), "null profile");
        Ops("Profiles.GetEnumerator", "Profiles.MoveNext", "Profiles.Current", "Profiles.Dispose");
        sequence.Values = new FeatureProfileBase[] { Make(null) };
        Boundary.Reset();
        var error = Throws<ArgumentNullException>(() => _ = new FeatureSet(sequence), "null feature fails map before list insertion");
        Check(error.ParamName == "key", "dictionary null key boundary");
        Check(Boundary.Calls.Last().Op == "Profiles.Dispose", "constructor finally on map failure");
        sequence.Values = new FeatureProfileBase[] { p };
        foreach (string operation in new[] { "Profiles.MoveNext", "Profiles.Current", "Profile.Create" })
        {
            Boundary.Reset();
            Boundary.Hook = call =>
            {
                if (call.Op == operation)
                    throw new Failure();
            };
            Throws<Failure>(() => _ = new FeatureSet(sequence), "constructor enumeration/factory failure " + operation);
            Check(
                Boundary.Calls.Last().Op == "Profiles.Dispose" && Boundary.Calls.Count(c => c.Op == "Profiles.Dispose") == 1,
                "enumerator disposed exactly once after failure"
            );
        }
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op == "Profiles.GetEnumerator")
                throw new Failure();
        };
        Throws<Failure>(() => _ = new FeatureSet(sequence), "acquisition failure has no enumerator cleanup");
        Ops("Profiles.GetEnumerator");
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op is "Profile.Create" or "Profiles.Dispose")
                throw new Failure();
        };
        Throws<Failure>(() => _ = new FeatureSet(sequence), "cleanup failure propagates");
        Check(Boundary.Calls.Count(c => c.Op == "Profiles.Dispose") == 1, "throwing cleanup not repeated");
        Boundary.Reset();
    }

    private static void CacheAndCallbacks()
    {
        Feature a = new("A");
        Host h = new("H");
        OtherFeature other = new();
        FeatureSet set = new(new[] { Make(a), Make(h), Make(other) });
        Check(ReferenceEquals(set.Get<Feature>(), a) && ReferenceEquals(set.Get<Host>(), h), "get finds first assignable type");
        Check(ReferenceEquals(set.Get<IMarker>(), a) && ReferenceEquals(set.Get<IFeature>(), a), "generic interface keys supported");
        Check(Cache(set).Count == 4, "one positive cache entry per requested type");
        Check(ReferenceEquals(((IFeatureSet)set).Get<Feature>(), a), "actual interface dispatch to generic getter");
        Cache(set)[typeof(Host)] = a;
        Check(set.Get<Host>() == null, "cached incompatible feature uses as, no cast exception");
        FeatureSet miss = new(Array.Empty<FeatureProfileBase>());
        Check(miss.Get<Host>() == null && Cache(miss).Count == 0, "miss not cached");
        Features(miss).Add(h);
        Check(ReferenceEquals(miss.Get<Host>(), h), "later positive lookup after uncached miss");
        Registry registry = new();
        Boundary.Reset();
        set.Initialize(registry);
        Ops("A.Initialize", "H.Initialize", "H.Collect");
        foreach (var call in Boundary.Calls.Where(c => c.Op.EndsWith("Initialize")))
            Check(ReferenceEquals(call.Args[1], set) && ReferenceEquals(call.Args[2], registry), "initialize argument identity");
        Boundary.Reset();
        set.FlushObjects();
        Ops("H.Flush");
        Boundary.Reset();
        set.EarlyUpdate();
        Ops("A.Early", "H.Early");
        Boundary.Reset();
        set.LateUpdate();
        Ops("A.Late", "H.Late");
        Boundary.Reset();
        set.Dispose();
        Ops("A.Dispose", "H.Dispose");
        Check(Features(set).Count == 0 && Cache(set).Count == 0 && Profiles(set).Count == 0, "dispose clears list then both maps");
        Check(!Boundary.Calls.Any(c => c.Op.StartsWith("Renderer.")), "features disposed, not enumerated renderers");
        Boundary.Reset();
        set.Dispose();
        set.EarlyUpdate();
        set.LateUpdate();
        set.FlushObjects();
        set.Initialize(null);
        Ops();
        Check(set.Get<IFeature>() == null, "get after disposal");
        foreach (
            string stage in new[]
            {
                "A.Initialize",
                "H.Initialize",
                "H.Collect",
                "A.Early",
                "H.Early",
                "A.Late",
                "H.Late",
                "H.Flush",
                "A.Dispose",
                "H.Dispose",
            }
        )
        {
            set = new(new[] { Make(a), Make(h) });
            set.Get<IFeature>();
            Boundary.Reset();
            Boundary.Hook = call =>
            {
                if (call.Op == stage)
                    throw new Failure();
            };
            Action action =
                stage.EndsWith("Initialize") || stage.EndsWith("Collect") ? () => set.Initialize(registry)
                : stage.EndsWith("Early") ? set.EarlyUpdate
                : stage.EndsWith("Late") ? set.LateUpdate
                : stage.EndsWith("Flush") ? set.FlushObjects
                : set.Dispose;
            Throws<Failure>(action, "callback failure " + stage);
            Check(Boundary.Calls.Last().Op == stage, "later callbacks skipped after failure");
            if (stage.EndsWith("Dispose"))
                Check(
                    Features(set).Count == 2 && Cache(set).Count == 1 && Profiles(set).Count == 2,
                    "failed disposal preserves all collections"
                );
            Boundary.Reset();
        }
        set = new(new[] { Make(a), Make(h) });
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op == "A.Initialize")
                Features(set).Clear();
        };
        Throws<InvalidOperationException>(() => set.Initialize(registry), "live list invalidation during initialize");
        Ops("A.Initialize");
        set = new(new[] { Make(a), Make(h) });
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op == "H.Collect")
                Features(set).Clear();
        };
        Throws<InvalidOperationException>(() => set.Initialize(registry), "second initialize enumeration independently versioned");
        Check(
            Boundary.Calls.Any(c => c.Op == "A.Initialize") && Boundary.Calls.Last().Op == "H.Collect",
            "collect phase after all initialization"
        );
        Boundary.Reset();
    }

    private static void Iterator()
    {
        Feature skip = new("Skip"),
            noRenderer = new("Null") { Renderer = null },
            first = new("First"),
            second = new("Second");
        CameraPurpose reject = new() { Name = "reject", Valid = false },
            accept = new() { Name = "accept" };
        FeatureSet set = new(new[] { Make(skip, reject), Make(noRenderer, accept), Make(first, accept), Make(second, accept) });
        FeatureContext context = new() { Type = new CameraType() };
        Boundary.Reset();
        IEnumerable<IFeatureRenderer> sequence = set.CreateRenderers(context);
        Ops();
        Check(
            State(sequence) == -2 && ReferenceEquals(Field<FeatureContext>(sequence, "_003C_003E3__featureContext"), context),
            "lazy captured context"
        );
        Check(
            Field<FeatureContext>(sequence, "featureContext") == null && SavedList(sequence) == null,
            "enumeration fields untouched before acquisition"
        );
        IEnumerator<IFeatureRenderer> iterator = sequence.GetEnumerator();
        Check(ReferenceEquals(sequence, iterator) && State(iterator) == 0, "first same-thread GetEnumerator reuses state machine");
        Check(iterator.Current == null && ((IEnumerator)iterator).Current == null, "current unguarded before first move");
        Check(ReferenceEquals(Field<FeatureContext>(iterator, "featureContext"), context), "context copied at GetEnumerator");
        IEnumerator<IFeatureRenderer> duplicate = sequence.GetEnumerator();
        Check(!ReferenceEquals(iterator, duplicate) && State(duplicate) == 0, "second acquisition clones iterator");
        Boundary.Reset();
        Check(iterator.MoveNext(), "first successful yield");
        Ops(
            "Context.CameraType",
            "Purpose.IsValid",
            "Context.CameraType",
            "Purpose.IsValid",
            "Null.CreateRenderer",
            "Context.CameraType",
            "Purpose.IsValid",
            "First.CreateRenderer"
        );
        Check(
            ReferenceEquals(iterator.Current, first.Renderer) && ReferenceEquals(((IEnumerator)iterator).Current, first.Renderer),
            "current aliases exact renderer"
        );
        Check(State(iterator) == 1 && ReferenceEquals(SavedList(iterator), Features(set)), "suspended state holds live list enumerator");
        Check(ReferenceEquals(Boundary.Calls.Last().Args[1], context), "renderer receives exact captured context");
        Boundary.Reset();
        Check(iterator.MoveNext() && ReferenceEquals(iterator.Current, second.Renderer), "resume yields next feature");
        Ops("Context.CameraType", "Purpose.IsValid", "Second.CreateRenderer");
        Boundary.Reset();
        Check(!iterator.MoveNext(), "natural exhaustion");
        Ops();
        Check(State(iterator) == -1 && SavedList(iterator) == null, "natural completion clears saved struct enumerator");
        Check(ReferenceEquals(iterator.Current, second.Renderer), "last current retained on completion");
        Check(!iterator.MoveNext(), "completed iterator remains completed");
        Throws<NotSupportedException>(() => ((IEnumerator)iterator).Reset(), "reset unsupported");
        Check(State(iterator) == -1 && ReferenceEquals(iterator.Current, second.Renderer), "reset exception does not reset state/current");
        iterator.Dispose();
        Check(SavedList(iterator) == null, "disposed completed iterator no-op");
        Boundary.Reset();
        Check(
            duplicate.MoveNext() && ReferenceEquals(duplicate.Current, first.Renderer),
            "independent cloned enumeration restarts filtering"
        );
        duplicate.Dispose();
        Check(
            State(duplicate) == -1 && ReferenceEquals(SavedList(duplicate), Features(set)),
            "early disposal retains saved enumerator references"
        );
        Check(ReferenceEquals(duplicate.Current, first.Renderer), "early disposal retains current");
        Boundary.Reset();
        Check(!duplicate.MoveNext(), "disposed iterator cannot resume");
        Ops();
        duplicate.Dispose();
        Check(ReferenceEquals(SavedList(duplicate), Features(set)), "repeated dispose does not clear saved field");
        var never = set.CreateRenderers(context);
        ((IDisposable)never).Dispose();
        Check(
            State(never) == -2 && ReferenceEquals(never.GetEnumerator(), never),
            "dispose before first enumeration leaves reusable -2 state"
        );
        var nonGeneric = (IEnumerable)set.CreateRenderers(context);
        var ordinary = nonGeneric.GetEnumerator();
        Check(ReferenceEquals(nonGeneric, ordinary) && State(ordinary) == 0, "nongeneric acquisition delegates same reuse path");
        ((IDisposable)ordinary).Dispose();
        var threaded = set.CreateRenderers(context);
        IEnumerator<IFeatureRenderer> workerIterator = null;
        Thread worker = new(() => workerIterator = threaded.GetEnumerator());
        worker.Start();
        worker.Join();
        Check(!ReferenceEquals(threaded, workerIterator) && State(threaded) == -2, "different-thread acquisition clones original");
        Check(ReferenceEquals(threaded.GetEnumerator(), threaded), "original can still reuse on its initial thread");
        workerIterator.Dispose();
        Boundary.Reset();
    }

    private static void IteratorFailuresAndDuplicates()
    {
        Feature a = new("A"),
            b = new("B");
        CameraPurpose valid = new();
        FeatureContext context = new() { Type = new CameraType() };
        foreach (string stage in new[] { "Context.CameraType", "Purpose.IsValid", "A.CreateRenderer" })
        {
            FeatureSet set = new(new[] { Make(a, valid), Make(b, valid) });
            var it = set.CreateRenderers(context).GetEnumerator();
            Boundary.Reset();
            Boundary.Hook = call =>
            {
                if (call.Op == stage)
                    throw new Failure();
            };
            Throws<Failure>(() => it.MoveNext(), "iterator callback failure " + stage);
            Check(State(it) == -1 && ReferenceEquals(SavedList(it), Features(set)), "fault disposes without clearing saved field");
            Boundary.Reset();
            Check(!it.MoveNext(), "faulted iterator remains stopped");
            Ops();
        }
        FeatureSet owner = new(new[] { Make(a, valid), Make(b, valid) });
        var iterator = owner.CreateRenderers(context).GetEnumerator();
        Check(iterator.MoveNext(), "iterator before external disposal");
        owner.Dispose();
        Boundary.Reset();
        Throws<InvalidOperationException>(() => iterator.MoveNext(), "list clear invalidates suspended iterator");
        Check(
            State(iterator) == -1 && iterator.Current == a.Renderer && ReferenceEquals(SavedList(iterator), Features(owner)),
            "version failure retains previous yield and saved list"
        );
        owner = new(new[] { Make(a, valid) });
        var missing = owner.CreateRenderers(context).GetEnumerator();
        Profiles(owner).Clear();
        Boundary.Reset();
        Throws<KeyNotFoundException>(() => missing.MoveNext(), "profile lookup required per feature");
        Ops();
        Check(State(missing) == -1, "map failure caught by iterator fault cleanup");
        owner = new(new[] { Make(a, valid) });
        var nullContext = owner.CreateRenderers(null).GetEnumerator();
        Boundary.Reset();
        Throws<NullReferenceException>(() => nullContext.MoveNext(), "null context deferred");
        Ops();
        owner = new(Array.Empty<FeatureProfileBase>());
        Boundary.Reset();
        Check(!owner.CreateRenderers(null).GetEnumerator().MoveNext(), "null context never touched for empty list");
        Ops();
        Profile nullPurpose = FeatureProfileBase.Create<Profile>(null);
        nullPurpose.Feature = a;
        owner = new(new[] { nullPurpose });
        var absent = owner.CreateRenderers(context).GetEnumerator();
        Boundary.Reset();
        Throws<NullReferenceException>(() => absent.MoveNext(), "null purpose after context getter");
        Ops("Context.CameraType");
        Profile p = Make(a, new CameraPurpose { Valid = false });
        Profile q = Make(a, valid);
        owner = new(new[] { p, q });
        Boundary.Reset();
        var renderers = owner.CreateRenderers(context).ToArray();
        Check(
            renderers.Length == 2 && renderers.All(r => ReferenceEquals(r, a.Renderer)),
            "duplicate feature list entries retained and latest profile overwrites map"
        );
        Check(
            Boundary.Calls.Count(c => c.Op == "A.CreateRenderer") == 2
                && Boundary.Calls.Where(c => c.Op == "Purpose.IsValid").All(c => ReferenceEquals(c.Args[0], valid)),
            "last profile controls both duplicate yields"
        );
        Boundary.Reset();
        owner.Dispose();
        Ops("A.Dispose", "A.Dispose");
        owner = new(new[] { Make(a, valid) });
        var late = owner.CreateRenderers(context);
        owner.Dispose();
        Boundary.Reset();
        Check(!late.GetEnumerator().MoveNext(), "list snapshot acquired at first MoveNext, after collection disposal");
        Ops();
        // Captured and working contexts remain distinct fields, as in the original iterator.
        owner = new(new[] { Make(a, valid) });
        FeatureContext newer = new() { Type = new CameraType() };
        var captures = owner.CreateRenderers(context);
        Set(captures, "_003C_003E3__featureContext", newer);
        var active = captures.GetEnumerator();
        Set(captures, "_003C_003E3__featureContext", context);
        Boundary.Reset();
        Check(active.MoveNext(), "captured context test yield");
        Check(ReferenceEquals(Boundary.Calls.Last().Args[1], newer), "working context copied once during GetEnumerator");
        Boundary.Reset();
    }

    private static void Main()
    {
        Check((typeof(FeatureSet).Attributes & TypeAttributes.BeforeFieldInit) != 0, "original BeforeFieldInit");
        Type iterator = typeof(FeatureSet).GetNestedTypes(BindingFlags.NonPublic).Single();
        MethodInfo move = iterator
            .GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
            .Single(m => m.Name == "System.Collections.IEnumerator.MoveNext");
        Check((int)move.Attributes == 0x1E1, "private final virtual MoveNext flags preserved exactly");
        Check(
            typeof(FeatureSet).GetMethod("Get").GetGenericArguments()[0].GenericParameterAttributes
                == GenericParameterAttributes.ReferenceTypeConstraint,
            "reference constraint no new constraint"
        );
        FactoryAndConstructor();
        CacheAndCallbacks();
        Iterator();
        IteratorFailuresAndDuplicates();
        Console.WriteLine("RENDERSTACK_FEATURE_SET_OK checks=" + checks);
    }
}
