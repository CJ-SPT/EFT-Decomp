using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using RenderStackStructure.Core;
using UnityEngine;

internal static class Program
{
    private static int checks;

    private sealed class Failure : Exception { }

    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition)
            throw new InvalidOperationException(label + " | " + string.Join(",", Boundary.Calls));
    }

    private static TException Throws<TException>(Action action, string label)
        where TException : Exception
    {
        checks++;
        try
        {
            action();
        }
        catch (TException exception)
        {
            return exception;
        }
        throw new InvalidOperationException(label);
    }

    private static T Get<T>(object owner, string name) =>
        (T)owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(owner);

    private static void Normalize<T>(ref T value) { }

    private static VolumeValue<T> Value<T>(T value)
        where T : struct, IEquatable<T> => new(value, Normalize);

    private static int Subscribers<T>(VolumeValue<T> value)
        where T : struct, IEquatable<T> => Get<Action>(value, "m_CurrentChanged")?.GetInvocationList().Length ?? 0;

    private sealed class Item : RenderStackObject<Item, Host>
    {
        public void Enable() => OnEnable();

        public void Disable() => OnDisable();
    }

    private sealed class WrongSelf : RenderStackObject<Item, Host>
    {
        public void Enable() => OnEnable();
    }

    private sealed class Host : IRenderStackObjectHost<Item>
    {
        public readonly List<(string Operation, Item Item)> Operations = new();
        public Action<string, Item> Callback;

        public void Register(Item item)
        {
            Operations.Add(("register", item));
            Callback?.Invoke("register", item);
        }

        public void Unregister(Item item)
        {
            Operations.Add(("unregister", item));
            Callback?.Invoke("unregister", item);
        }

        public void Changed(Item item)
        {
            Operations.Add(("changed", item));
            Callback?.Invoke("changed", item);
        }

        public void Flush() { }

        public IFeatureRenderer CreateRenderer(FeatureContext context) => null;

        public void EarlyUpdate() { }

        public void LateUpdate() { }

        public void Dispose() { }
    }

    private static void ObjectsAndCollection()
    {
        RenderStackInstance.Reset();
        var item = new Item();
        foreach (bool enabled in new[] { false, true })
        foreach (bool active in new[] { false, true })
        {
            item.Enabled = enabled;
            item.GameObject.Active = active;
            Boundary.Reset();
            Check(item.IsEnabled == (enabled && active), "enabled conjunction");
            Check(
                Boundary.Calls.SequenceEqual(enabled ? new[] { "enabled", "gameObject", "activeInHierarchy" } : new[] { "enabled" }),
                "enabled short circuit/order"
            );
        }
        item.Enabled = false;
        item.GameObject = null;
        Check(!item.IsEnabled, "disabled null gameobject not read");
        item.Enabled = true;
        Throws<NullReferenceException>(() => _ = item.IsEnabled, "enabled null gameobject fails");
        Boundary.Reset();
        Check(RenderStackObject.IsSceneInstance(null) && RenderStackObject.IsSceneInstance(item), "scene helper is unconditionally true");
        Check(Boundary.Calls.Count == 0, "scene helper does not inspect engine state");
        var host = new Host();
        RenderStackInstance.Feature = _ => host;
        item.GameObject = new GameObject();
        item.Enabled = false;
        Boundary.Reset();
        item.Enable();
        item.Refresh();
        item.Disable();
        Check(
            host.Operations.Select(x => x.Operation).SequenceEqual(new[] { "register", "changed", "unregister" }),
            "host lifecycle calls"
        );
        Check(
            host.Operations.All(x => ReferenceEquals(x.Item, item)) && Boundary.Calls.Count == 3,
            "host receiver resolved every operation without enabled gate"
        );
        var second = new Host();
        int gets = 0;
        RenderStackInstance.Feature = _ => ++gets == 1 ? host : second;
        item.Refresh();
        item.Refresh();
        Check(host.Operations.Count == 4 && second.Operations.Count == 1, "host getter has no cache");
        var wrong = new WrongSelf();
        RenderStackInstance.Feature = _ => null;
        Boundary.Reset();
        wrong.Enable();
        wrong.Refresh();
        Check(Boundary.Calls.Count == 2, "null host skips invalid self cast");
        RenderStackInstance.Feature = _ => host;
        Throws<InvalidCastException>(wrong.Enable, "non-null host casts self before registration");
        Throws<InvalidCastException>(wrong.Refresh, "non-null host casts self before Changed");
        RenderStackInstance.Feature = _ => throw new Failure();
        Throws<Failure>(item.Refresh, "host getter failure propagates");
        var a = new Item();
        var b = new Item();
        var c = new Item();
        var array = new[] { a, b, c };
        UnityEngine.Object.Find = _ => array;
        host = new Host();
        Boundary.Reset();
        ((IRenderStackObjectHost)host).Collect();
        Check(host.Operations.Select(x => x.Item).SequenceEqual(array), "default explicit Collect dispatch and array order");
        Check(Boundary.Calls.SequenceEqual(new[] { "find:Item" }), "FindObjectsByType invoked once");
        host.Operations.Clear();
        host.Callback = (_, value) =>
        {
            if (ReferenceEquals(value, a))
                array[1] = c;
        };
        ((IRenderStackObjectHost)host).Collect();
        Check(host.Operations[1].Item == c, "collect rereads later array elements");
        host.Operations.Clear();
        host.Callback = (_, value) =>
        {
            if (ReferenceEquals(value, c))
                throw new Failure();
        };
        Throws<Failure>(() => ((IRenderStackObjectHost)host).Collect(), "register failure stops collection");
        Check(host.Operations.Count == 2, "earlier registrations retained");
        host.Callback = null;
        host.Operations.Clear();
        UnityEngine.Object.Find = _ => new Item[] { null, a };
        ((IRenderStackObjectHost)host).Collect();
        Check(host.Operations.Count == 2 && host.Operations[0].Item is null, "collect does not filter null or enabled state");
        UnityEngine.Object.Find = _ => null;
        Throws<NullReferenceException>(() => ((IRenderStackObjectHost)host).Collect(), "null find result preserves array failure");
    }

    private static void Resolution()
    {
        Check(Unsafe.SizeOf<RefreshRate>() == 8 && Unsafe.SizeOf<ResolutionSettings>() == 20, "resolution primitive layout size");
        string[] fields = { "Width__BackingField", "Heights__BackingField", "Mode__BackingField", "RefreshRate__BackingField" };
        foreach (int i in Enumerable.Range(0, 4))
            Check((int)Marshal.OffsetOf<ResolutionSettings>(fields[i]) == i * 4, "resolution field offset");
        foreach (int width in new[] { int.MinValue, -1, 0, 1, int.MaxValue })
        foreach (uint numerator in new[] { 0u, 1u, uint.MaxValue })
        {
            var rate = new RefreshRate { numerator = numerator, denominator = 0 };
            var resolution = new ResolutionSettings(width, unchecked(~width), (FullScreenMode)int.MinValue, rate);
            Check(
                resolution.Width == width && resolution.Heights == ~width && (int)resolution.Mode == int.MinValue,
                "raw resolution arguments retained"
            );
            Check(
                resolution.RefreshRate.numerator == numerator && resolution.RefreshRate.denominator == 0,
                "refresh bits retained without validation"
            );
            var copy = resolution.RefreshRate;
            copy.numerator++;
            Check(resolution.RefreshRate.numerator == numerator, "refresh getter returns a value copy");
        }
    }

    private static void BindingAndStaleCallbacks()
    {
        RenderStackInstance.Reset();
        var a = new RenderStack("a");
        var b = new RenderStack("b");
        var x = Value(10);
        var y = Value(20);
        var z = Value(30);
        RenderStackInstance.Publish(a);
        VolumeValue<int> selected = x;
        int reads = 0;
        var observer = new VolumeValueObserver<int>(stack =>
        {
            reads++;
            Boundary.Hit("get:" + stack.Name);
            return stack == a ? selected : z;
        });
        Check(
            reads == 1 && a.CameraSubscribers == 1 && RenderStackInstance.Subscribers == 1 && Subscribers(x) == 1,
            "constructor refresh then subscribe"
        );
        Check(Boundary.Calls.Last() == "instance.add", "global subscription follows refresh");
        var values = new List<int>();
        observer.CurrentChanged += values.Add;
        x.Baseline = 11;
        Check(values.SequenceEqual(new[] { 11 }), "actual value event forwarded");
        a.RaiseCamerasChanged();
        Check(reads == 2 && values.Count == 1 && Subscribers(x) == 1, "same value refresh does not replace handler or notify");
        Action stale = Get<Action>(observer, "_valueChanged");
        selected = y;
        a.RaiseCamerasChanged();
        Check(
            observer.Value == y && Subscribers(x) == 0 && Subscribers(y) == 1 && values.Last() == 20,
            "new value detaches old then immediately notifies"
        );
        Boundary.Reset();
        stale();
        Check(Boundary.Calls.Count == 0 && values.Count == 2, "stale closure ignored before instance read");
        x.Baseline = 12;
        Check(values.Count == 2, "old value event detached");
        RenderStackInstance.Publish(b);
        y.Baseline = 21;
        Check(
            observer.Value == z && values.Last() == 30 && !values.Contains(21),
            "old frame event refreshes instead of forwarding old value"
        );
        Check(
            a.CameraSubscribers == 0 && b.CameraSubscribers == 1 && Subscribers(y) == 0 && Subscribers(z) == 1,
            "frame and value subscriptions transferred"
        );
        RenderStackInstance.Publish(null);
        RenderStackInstance.RaiseChanged();
        Check(observer.Value is null && b.CameraSubscribers == 0 && Subscribers(z) == 0, "null frame detaches without getter invocation");
        int before = values.Count;
        RenderStackInstance.Publish(a);
        selected = null;
        RenderStackInstance.RaiseChanged();
        Check(
            observer.Value is null && values.Count == before && a.CameraSubscribers == 1,
            "null selection remains frame subscribed without notification"
        );
        selected = x;
        a.RaiseCamerasChanged();
        Check(values.Last() == 12 && observer.Value == x, "value restoration emits current value");
        observer.Dispose();
        Check(
            observer.Value is null && a.CameraSubscribers == 0 && RenderStackInstance.Subscribers == 0 && Subscribers(x) == 0,
            "dispose clears every subscription/value"
        );
        Check(
            Get<Action<int>>(observer, "m_CurrentChanged") is null && Get<Action>(observer, "_valueChanged") is null,
            "dispose clears delegates"
        );
        Boundary.Reset();
        observer.Dispose();
        Check(Boundary.Calls.SequenceEqual(new[] { "instance.remove" }), "repeated dispose still removes global handler");
        x.Baseline = 13;
        Check(values.Last() == 12, "disposed observer no longer forwards");
    }

    private static void FailuresAndReentrancy()
    {
        RenderStackInstance.Reset();
        Check(
            Throws<ArgumentNullException>(() => new VolumeValueObserver<int>(null), "null getter").ParamName == "getValue",
            "null getter argument name"
        );
        Check(Boundary.Calls.Count == 0, "null getter rejected before instance read/subscription");
        var a = new RenderStack("a");
        var b = new RenderStack("b");
        var x = Value(1);
        var y = Value(2);
        RenderStackInstance.Publish(a);
        Throws<Failure>(() => new VolumeValueObserver<int>(_ => throw new Failure()), "initial getter failure");
        Check(a.CameraSubscribers == 0 && RenderStackInstance.Subscribers == 0, "failed initial getter leaves no subscriptions");
        var observer = new VolumeValueObserver<int>(_ => x);
        var seen = new List<int>();
        observer.CurrentChanged += seen.Add;
        RenderStackInstance.Publish(b);
        Boundary.Callback = call =>
        {
            if (call == "stack.remove:a")
                throw new Failure();
        };
        Throws<Failure>(RenderStackInstance.RaiseChanged, "old frame removal failure");
        Check(
            Get<RenderStack>(observer, "_stack") == a && observer.Value == x && a.CameraSubscribers == 1 && b.CameraSubscribers == 0,
            "old frame removal failure keeps previous bindings"
        );
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call == "stack.add:b")
                throw new Failure();
        };
        Throws<Failure>(RenderStackInstance.RaiseChanged, "new frame add failure");
        Check(
            Get<RenderStack>(observer, "_stack") == b && a.CameraSubscribers == 0 && b.CameraSubscribers == 0 && observer.Value == x,
            "new frame published before add failure"
        );
        Boundary.Reset();
        RenderStackInstance.RaiseChanged();
        Check(b.CameraSubscribers == 0 && observer.Value == x, "same frame retry does not retry failed add");
        Boundary.Callback = call =>
        {
            if (call == "stack.remove:b")
                throw new Failure();
        };
        Throws<Failure>(observer.Dispose, "dispose stack removal failure");
        Check(
            RenderStackInstance.Subscribers == 0 && observer.Value == x && Subscribers(x) == 1,
            "dispose removes global handler before later failure"
        );
        Boundary.Reset();
        observer.Dispose();
        RenderStackInstance.Reset();
        RenderStackInstance.Publish(a);
        bool getterFails = false;
        VolumeValue<int> selected = x;
        using (var guarded = new VolumeValueObserver<int>(_ => getterFails ? throw new Failure() : selected))
        {
            getterFails = true;
            Throws<Failure>(a.RaiseCamerasChanged, "getter failure before subscription mutations");
            Check(
                guarded.Value == x && a.CameraSubscribers == 1 && Subscribers(x) == 1,
                "getter failure retains existing stack/value handlers"
            );
            getterFails = false;
            guarded.CurrentChanged += _ => throw new Failure();
            selected = y;
            Throws<Failure>(a.RaiseCamerasChanged, "immediate new-value notification failure");
            Check(
                guarded.Value == y && Subscribers(x) == 0 && Subscribers(y) == 1,
                "new value publication/subscription survive notification failure"
            );
            a.RaiseCamerasChanged();
            Check(guarded.Value == y, "same-value refresh does not retry failed immediate callback");
        }
        RenderStackInstance.Reset();
        RenderStackInstance.Publish(a);
        int reads = 0;
        var swapped = new VolumeValueObserver<int>(stack =>
        {
            reads++;
            if (stack == a)
            {
                RenderStackInstance.Publish(b);
                return x;
            }
            return y;
        });
        Check(
            reads == 2 && swapped.Value == y && a.CameraSubscribers == 0 && b.CameraSubscribers == 1 && Subscribers(x) == 0,
            "getter frame replacement triggers refresh through immediate value notification"
        );
        var trace = new List<int>();
        Action<int> first = value =>
        {
            trace.Add(value);
            if (value == 3)
                y.Baseline = 4;
        };
        Action<int> second = trace.Add;
        swapped.CurrentChanged += first;
        swapped.CurrentChanged += second;
        y.Baseline = 3;
        Check(trace.SequenceEqual(new[] { 3, 4, 4, 3 }), "nested changes preserve per-invocation value snapshot");
        swapped.CurrentChanged -= first;
        swapped.CurrentChanged -= second;
        Action<int> throwing = _ => throw new Failure();
        swapped.CurrentChanged += throwing;
        swapped.CurrentChanged += trace.Add;
        int oldCount = trace.Count;
        Throws<Failure>(() => y.Baseline = 5, "observer callback failure propagates through actual value");
        Check(
            y.Current == 5 && trace.Count == oldCount && swapped.Value == y,
            "throw retains current value and skips later multicast handler"
        );
        swapped.CurrentChanged -= throwing;
        swapped.Dispose();
    }

    private struct Large : IEquatable<Large>
    {
        public long A,
            B,
            C;

        public bool Equals(Large other) => A == other.A && B == other.B && C == other.C;
    }

    private static void GenericAndAtomicEvents()
    {
        RenderStackInstance.Reset();
        var stack = new RenderStack("large");
        RenderStackInstance.Publish(stack);
        var value = Value(
            new Large
            {
                A = long.MinValue,
                B = 2,
                C = long.MaxValue,
            }
        );
        using (var observer = new VolumeValueObserver<Large>(_ => value))
        {
            Large received = default;
            observer.CurrentChanged += item =>
            {
                item.A = 0;
            };
            observer.CurrentChanged += item => received = item;
            value.Baseline = new Large
            {
                A = -7,
                B = 3,
                C = 19,
            };
            Check(
                received.A == -7 && received.B == 3 && received.C == 19 && value.Current.A == -7,
                "large generic values copied independently to callbacks"
            );
        }
        RenderStackInstance.Reset();
        RenderStackInstance.Publish(stack);
        var scalar = Value(0);
        using var atomic = new VolumeValueObserver<int>(_ => scalar);
        const int count = 128;
        var handlers = new Action<int>[count];
        var hits = new int[count];
        for (int i = 0; i < count; i++)
        {
            int slot = i;
            handlers[i] = _ => hits[slot]++;
        }
        Parallel.For(0, count, i => atomic.CurrentChanged += handlers[i]);
        scalar.Baseline = 1;
        Check(hits.All(x => x == 1), "concurrent subscriptions retain all handlers");
        Parallel.For(0, count, i => atomic.CurrentChanged -= handlers[i]);
        scalar.Baseline = 2;
        Check(hits.All(x => x == 1) && Get<Action<int>>(atomic, "m_CurrentChanged") is null, "concurrent removals clear all handlers");
        Action<int> duplicate = _ => hits[0]++;
        atomic.CurrentChanged += duplicate;
        atomic.CurrentChanged += duplicate;
        atomic.CurrentChanged -= duplicate;
        scalar.Baseline = 3;
        Check(hits[0] == 2, "remove one equal delegate occurrence");
    }

    private static void Main()
    {
        ObjectsAndCollection();
        Resolution();
        BindingAndStaleCallbacks();
        FailuresAndReentrancy();
        GenericAndAtomicEvents();
        Console.WriteLine("RENDERSTACK_OBJECT_OBSERVER_OK checks=" + checks);
    }
}
