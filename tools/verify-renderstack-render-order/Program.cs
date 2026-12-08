using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private static int _checks;

    private sealed class Failure : Exception { }

    private sealed class Handle : ICameraHandle
    {
        public readonly List<string> Calls = new();
        public Action<string> Calling;

        public void RemoveCommandBuffer(CameraEvent evt, CommandBuffer buffer) => Record("-", evt, buffer);

        public void AddCommandBuffer(CameraEvent evt, CommandBuffer buffer) => Record("+", evt, buffer);

        private void Record(string op, CameraEvent evt, CommandBuffer buffer)
        {
            string text = $"{op}{(int)evt}:{buffer?.Name ?? "null"}";
            Calls.Add(text);
            Calling?.Invoke(text);
        }
    }

    private sealed class Sequence<T> : IEnumerable<T>
    {
        public readonly List<string> Calls = new();
        public T[] Values = Array.Empty<T>();
        public bool FailMove;
        public bool FailDispose;

        public IEnumerator<T> GetEnumerator()
        {
            Calls.Add("get");
            return new Cursor(this);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private sealed class Cursor : IEnumerator<T>
        {
            private readonly Sequence<T> owner;

            public Cursor(Sequence<T> owner)
            {
                this.owner = owner;
            }

            private int _index = -1;
            public T Current
            {
                get
                {
                    owner.Calls.Add("current");
                    return owner.Values[_index];
                }
            }
            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                owner.Calls.Add("move");
                if (owner.FailMove)
                    throw new Failure();
                return ++_index < owner.Values.Length;
            }

            public void Reset() => throw new NotSupportedException();

            public void Dispose()
            {
                owner.Calls.Add("dispose");
                if (owner.FailDispose)
                    throw new Failure();
            }
        }
    }

    private static void Check(bool value, string label)
    {
        _checks++;
        if (!value)
            throw new Exception(label);
    }

    private static void Equal<T>(T actual, T expected, string label) => Check(EqualityComparer<T>.Default.Equals(actual, expected), label);

    private static void Trace(IEnumerable<string> actual, params string[] expected) =>
        Check(actual.SequenceEqual(expected), "trace: " + string.Join(",", actual));

    private static T Throws<T>(Action action)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T ex)
        {
            _checks++;
            return ex;
        }
        throw new Exception("Missing " + typeof(T).Name);
    }

    private static object Get(object value, string field) =>
        value.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value);

    private static void Set(object value, string field, object item) =>
        value.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(value, item);

    private static IList Containers(OrderedBufferCollection value) => (IList)Get(value, "_containers");

    private static CommandBuffer Buffer(string name) => new() { Name = name };

    private static InjectionPoint Point() => new();

    private static InjectionEventData Data(CameraEvent evt, params InjectionPoint[] points) => new(evt, points);

    private static void DataAndProfile()
    {
        var a = Point();
        var b = Point();
        var points = new[] { a, b };
        var data = new InjectionEventData((CameraEvent)(-17), points);
        Equal((int)data.CameraEvent, -17, "unvalidated event");
        Check(!ReferenceEquals(data.Points, points), "ToArray copies array");
        points[0] = b;
        Check(ReferenceEquals(data.Points.First(), a), "source no longer aliases");
        ((InjectionPoint[])data.Points)[0] = b;
        Check(ReferenceEquals(data.Points.First(), b), "getter exposes live array");
        var empty = new InjectionEventData();
        Equal((int)empty.CameraEvent, 0, "default event");
        Check(empty.Points == null, "default points remain null");
        Equal(Throws<ArgumentNullException>(() => new InjectionEventData(0, null)).ParamName, "source", "ToArray null diagnostic");
        var sequence = new Sequence<InjectionPoint> { Values = new[] { a, b } };
        var copied = new InjectionEventData(0, sequence);
        Equal(copied.Points.Count(), 2, "enumerable materialized");
        Trace(sequence.Calls, "get", "move", "current", "move", "current", "move", "dispose");
        sequence = new Sequence<InjectionPoint> { FailMove = true };
        Throws<Failure>(() => new InjectionEventData(0, sequence));
        Trace(sequence.Calls, "get", "move", "dispose");
        sequence = new Sequence<InjectionPoint> { Values = new[] { a }, FailDispose = true };
        Throws<Failure>(() => new InjectionEventData(0, sequence));
        Equal(sequence.Calls.Last(), "dispose", "failure preserves cleanup");

        var source = new[] { data };
        var profile = RenderOrderProfile.Create<RenderOrderProfile>(source);
        Check(!ReferenceEquals(profile.Collections, source), "profile copies collection");
        Check(ReferenceEquals(profile.Collections.First(), data), "profile keeps elements");
        Check(new RenderOrderProfile().Collections == null, "profile constructor does not initialize array");
        int before = ScriptableObject.Created.Count;
        Equal(
            Throws<ArgumentNullException>(() => RenderOrderProfile.Create<RenderOrderProfile>(null)).ParamName,
            "source",
            "profile null diagnostic"
        );
        Equal(ScriptableObject.Created.Count, before + 1, "CreateInstance occurs before ToArray failure");
        Check(((RenderOrderProfile)ScriptableObject.Created.Last()).Collections == null, "failed materialization leaves created profile");
        var values = new Sequence<InjectionEventData> { Values = new[] { data } };
        ScriptableObject.Creating = _ => throw new Failure();
        Throws<Failure>(() => RenderOrderProfile.Create<RenderOrderProfile>(values));
        Equal(values.Calls.Count, 0, "allocation failure precedes enumeration");
        ScriptableObject.Creating = null;
    }

    private static void OrderingAndDuplicates()
    {
        var a = Point();
        var b = Point();
        var c = Point();
        var handle = new Handle();
        var collection = new OrderedBufferCollection(handle, Data(CameraEvent.BeforeGBuffer, a, b, a), 700);
        Equal(collection.Order, 700, "collection order");
        Equal(collection.GetWeight(a), 2, "last duplicate point overwrites weight");
        Equal(collection.GetWeight(b), 1, "point sequence weights");
        var x = Buffer("x");
        var y = Buffer("y");
        collection.AddCommandBuffer(a, x);
        collection.AddCommandBuffer(b, y);
        Trace(handle.Calls, "+4:x", "-4:x", "+4:y", "+4:x");
        handle.Calls.Clear();
        collection.AddCommandBuffer(a, x);
        Equal(Containers(collection).Count, 3, "matched add still appends duplicate");
        Trace(handle.Calls, "-4:y", "-4:x", "+4:y", "+4:x", "+4:x");
        handle.Calls.Clear();
        collection.RemoveCommandBuffer(a, x);
        Equal(Containers(collection).Count, 2, "remove only first match");
        Trace(handle.Calls, "-4:x");
        handle.Calls.Clear();
        collection.RemoveCommandBuffer(a, Buffer("x"));
        Equal(Containers(collection).Count, 2, "buffer match uses reference equality");
        Equal(handle.Calls.Count, 0, "equal-looking buffer does not detach");
        Throws<KeyNotFoundException>(() => collection.AddCommandBuffer(c, x));
        Trace(handle.Calls, "-4:y", "-4:x");
        Equal(Containers(collection).Count, 2, "unknown point failure follows detach and precedes append");
        handle.Calls.Clear();
        collection.Clear();
        Trace(handle.Calls, "-4:y", "-4:x");
        Equal(Containers(collection).Count, 0, "clear list");
        Throws<KeyNotFoundException>(() => collection.GetWeight(a));
        Throws<KeyNotFoundException>(() => collection.AddCommandBuffer(a, x));
        Throws<ArgumentNullException>(() => new OrderedBufferCollection(null, Data(0, (InjectionPoint)null), 0));
        Throws<NullReferenceException>(() => new OrderedBufferCollection(null, null, 0));
        Throws<NullReferenceException>(() => new OrderedBufferCollection(null, new InjectionEventData(), 0));

        var detached = new OrderedBufferCollection(null, Data(0, a), 0);
        detached.AddCommandBuffer(a, x);
        Equal(Containers(detached).Count, 1, "null camera skips bulk calls");
        Throws<NullReferenceException>(() => detached.RemoveCommandBuffer(a, x));
        Equal(Containers(detached).Count, 0, "single remove mutates before null-camera failure");
        detached.Clear();
        var nullBuffer = new OrderedBufferCollection(handle, Data(0, a), 0);
        nullBuffer.AddCommandBuffer(a, null);
        nullBuffer.RemoveCommandBuffer(a, null);
        Equal(Containers(nullBuffer).Count, 0, "null buffers preserved");
    }

    private static void FailureOrder()
    {
        var a = Point();
        var b = Point();
        var x = Buffer("x");
        var y = Buffer("y");
        var h = new Handle();
        var c = new OrderedBufferCollection(h, Data(0, a, b), 0);
        c.AddCommandBuffer(a, x);
        h.Calls.Clear();
        h.Calling = text =>
        {
            if (text[0] == '-')
                throw new Failure();
        };
        Throws<Failure>(() => c.AddCommandBuffer(b, y));
        Equal(Containers(c).Count, 1, "detach failure prevents append");
        Trace(h.Calls, "-0:x");
        h.Calling = text =>
        {
            if (text == "+0:y")
                throw new Failure();
        };
        h.Calls.Clear();
        Throws<Failure>(() => c.AddCommandBuffer(b, y));
        Equal(Containers(c).Count, 2, "attach failure retains appended item");
        Trace(h.Calls, "-0:x", "+0:x", "+0:y");
        h.Calls.Clear();
        h.Calling = _ => throw new Failure();
        Throws<Failure>(() => c.RemoveCommandBuffer(a, x));
        Equal(Containers(c).Count, 1, "single detach failure follows removal");
        Throws<Failure>(() => c.Clear());
        Equal(c.GetWeight(a), 0, "failed clear retains weights");
        Equal(Containers(c).Count, 1, "failed clear retains list");
        h.Calling = null;
        c.Clear();
        Equal(Containers(c).Count, 0, "clear failure can be retried");

        c = new OrderedBufferCollection(h, Data(0, a, b), 0);
        c.AddCommandBuffer(a, x);
        c.AddCommandBuffer(b, y);
        h.Calls.Clear();
        bool entered = false;
        h.Calling = text =>
        {
            if (!entered && text == "-0:x")
            {
                entered = true;
                c.RemoveCommandBuffer(b, y);
            }
        };
        Throws<InvalidOperationException>(() => c.Clear());
        Trace(h.Calls, "-0:x", "-0:y");
        Equal(Containers(c).Count, 1, "callback mutation survives enumerator failure");
        Equal(c.GetWeight(b), 1, "enumerator failure precedes weight clear");
        h.Calling = null;

        Type nested = typeof(OrderedBufferCollection).GetNestedType("Container", BindingFlags.NonPublic);
        object low = Activator.CreateInstance(nested, a, x, int.MinValue);
        object high = Activator.CreateInstance(nested, b, y, int.MaxValue);
        MethodInfo compare = nested.GetMethod("CompareTo");
        Equal((int)compare.Invoke(low, new[] { high }), -1, "compare does not subtract and wrap");
        Equal((int)compare.Invoke(high, new[] { low }), 1, "comparison signed boundary");
        Equal((int)compare.Invoke(low, new object[] { null }), 1, "null compares below container");
        Equal((int)compare.Invoke(low, new[] { low }), 0, "same weight comparison");

        // Preserve the otherwise unused FirstOrDefault call before any camera detach.
        c = new OrderedBufferCollection(h, Data(0, a), 0);
        Containers(c).Add(null);
        h.Calls.Clear();
        Throws<NullReferenceException>(() => c.AddCommandBuffer(a, x));
        Equal(h.Calls.Count, 0, "predicate failure precedes detach");
    }

    private static void ManagerAndCamera()
    {
        var a = Point();
        var b = Point();
        var c = Point();
        var unknown = Point();
        var h = new Handle();
        var profile = RenderOrderProfile.Create<RenderOrderProfile>(new[] { Data(0, a, b), Data(CameraEvent.BeforeGBuffer, b, c) });
        var manager = new RenderOrderManager(h, profile);
        Equal(manager.GetOrder(a), 0, "first collection order");
        Equal(manager.GetOrder(b), 100, "last collection wins duplicate map key");
        Equal(manager.GetOrder(c), 101, "collection stride plus weight");
        Equal(manager.GetOrder(null), int.MaxValue, "null point sentinel");
        unknown.Destroyed = true;
        Equal(manager.GetOrder(unknown), int.MaxValue, "destroyed point sentinel");
        Throws<KeyNotFoundException>(() => manager.GetOrder(Point()));
        Throws<ArgumentNullException>(() => manager.RemoveCommandBuffer(null, null));
        manager.RemoveCommandBuffer(Point(), null);
        manager.AddCommandBuffer(a, Buffer("a"));
        manager.AddCommandBuffer(c, Buffer("c"));
        Trace(h.Calls, "+0:a", "+4:c");
        h.Calls.Clear();
        manager.Clear();
        Trace(h.Calls, "-0:a", "-4:c");
        Throws<KeyNotFoundException>(() => manager.GetOrder(a));
        manager.RemoveCommandBuffer(a, null);
        Throws<KeyNotFoundException>(() => manager.AddCommandBuffer(a, null));
        Throws<NullReferenceException>(() => new RenderOrderManager(h, null));
        Throws<NullReferenceException>(() => new RenderOrderManager(h, new RenderOrderProfile()));
        Throws<NullReferenceException>(() =>
            new RenderOrderManager(h, RenderOrderProfile.Create<RenderOrderProfile>(new InjectionEventData[] { null }))
        );

        manager = new RenderOrderManager(h, profile);
        var x = Buffer("x");
        manager.AddCommandBuffer(a, x);
        h.Calls.Clear();
        h.Calling = _ => throw new Failure();
        Throws<Failure>(() => manager.Clear());
        Equal(manager.GetOrder(a), 0, "manager clear failure retains map and point weights");
        h.Calling = null;
        manager.Clear();
        Throws<KeyNotFoundException>(() => manager.GetOrder(a));

        var camera = new Camera();
        var handle = new UnityCameraHandle(camera);
        handle.AddCommandBuffer((CameraEvent)23, null);
        handle.RemoveCommandBuffer((CameraEvent)(-2), x);
        Trace(camera.Calls, "+23:null", "--2:x");
        camera.Destroyed = true;
        handle.AddCommandBuffer(0, x);
        handle.RemoveCommandBuffer(0, x);
        Equal(camera.Calls.Count, 2, "dead camera skipped");
        var missing = new UnityCameraHandle(null);
        missing.AddCommandBuffer(0, null);
        missing.RemoveCommandBuffer(0, null);
        camera.Destroyed = false;
        camera.Calling = _ => throw new Failure();
        Throws<Failure>(() => handle.AddCommandBuffer(0, x));
        Throws<Failure>(() => handle.RemoveCommandBuffer(0, x));
    }

    private static int Main()
    {
        DataAndProfile();
        OrderingAndDuplicates();
        FailureOrder();
        ManagerAndCamera();
        Console.WriteLine($"RENDERSTACK_RENDER_ORDER_OK checks={_checks}");
        return 0;
    }
}
