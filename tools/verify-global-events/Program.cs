using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BitPacking;
using EFT.DataProviding;
using EFT.GlobalEvents;

static class Program
{
    static int checks;

    static void Check(bool value, string description)
    {
        checks++;
        if (!value)
            throw new Exception(description);
    }

    static T Throws<T>(Action action)
        where T : Exception
    {
        checks++;
        try
        {
            action();
        }
        catch (T error)
        {
            return error;
        }
        throw new Exception("Expected " + typeof(T).Name);
    }

    static FieldInfo Field(Type type, string name) =>
        type.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);

    static T Read<T>(object value, string name) => (T)Field(value.GetType(), name).GetValue(value);

    static void Reset()
    {
        Field(typeof(BaseEvent), "InvokeAction").SetValue(null, null);
        Field(typeof(GlobalEventsController), "OnEventInvoked").SetValue(null, null);
        Field(typeof(GlobalEventsController), "_instance").SetValue(null, null);
        DataProvider.Reset();
        UnityEngine.Debug.Errors.Clear();
        UnityEngine.Debug.Failure = null;
        ThrowingEvent.Fail = false;
        ClientEvent.OnSerialize = null;
        ClientEvent.OnDeserialize = null;
        BothEvent.OriginDuringDeserialize = 0;
        BothEvent.Last = null;
    }

    static CommonEventData Data(bool initialize = false)
    {
        Reset();
        var result = new CommonEventData();
        DataProvider.Values[typeof(CommonEventData)] = result;
        if (initialize)
            GlobalEventsController.Instance.Initialize();
        return result;
    }

    static void Sequence<T>(IEnumerable<T> actual, params T[] expected) =>
        Check(actual.SequenceEqual(expected), "sequence: " + string.Join(",", actual));

    static void StateAndPools()
    {
        PlainEvent.Constructors = 0;
        var data = Data();
        Check(PlainEvent.Constructors == 40, "constructor preallocates twenty PlainEvent and twenty DerivedPlainEvent objects");
        Check(!data.IsUpdated, "initial update flag");
        var first = data.Create<PlainEvent>();
        var second = data.Create<PlainEvent>();
        Check(first.ID == 0 && second.ID == 1 && !ReferenceEquals(first, second), "monotonic IDs and distinct pool objects");
        first.Value = 777;
        first.Invoke();
        Check(!data.TryGet<PlainEvent>(out var absent) && absent == null, "pending unavailable before Apply");
        data.Apply();
        Check(data.TryGet<PlainEvent>(out var visible), "applied events visible");
        Check(visible.Count == 1 && ReferenceEquals(visible[0], first), "TryGet copies list while preserving event identity");
        visible.Clear();
        Check(data.TryGet<PlainEvent>(out var again) && again.Count == 1, "returned list mutation does not change internal list");
        Check(!data.IsUpdated, "nonsync event does not mark data updated");
        data.Clear();
        Check(first.ResetCalls == 0, "Clear does not call event Reset");
        Check(!data.TryGet<PlainEvent>(out _), "Clear empties active list");
        var withdrawn = new List<PlainEvent>();
        for (int i = 0; i < 19; i++)
            withdrawn.Add(data.Create<PlainEvent>());
        Check(ReferenceEquals(withdrawn[^1], first) && first.Value == 777, "FIFO reuse retains unreset payload");
        Field(typeof(CommonEventData), "_nextEventID").SetValue(data, int.MaxValue);
        Check(data.Create<PlainEvent>().ID == int.MaxValue && data.Create<PlainEvent>().ID == int.MinValue, "ID counter wraps int32");
        data.Dispatch<IEvent>(null);
        data.Apply();
        Check(data.TryGet<IEvent>(out var nulls) && nulls.Count == 1 && nulls[0] == null, "null events remain null during copy");
        data.Clear();
        Throws<ArgumentNullException>(() => data.Dispatch(null, new PlainEvent()));
        Throws<KeyNotFoundException>(() => data.TryGet("missing", out _));
        Throws<ArgumentNullException>(() => data.TryGet((string)null, out _));
        var pending = Read<Dictionary<Type, List<IEvent>>>(data, "_eventsToApply");
        pending[typeof(PlainEvent)] = null;
        data.Dispatch(typeof(PlainEvent), first);
        Check(pending[typeof(PlainEvent)].Count == 1, "Dispatch replaces existing null pending list");
        data.Apply();
        Check(data.TryGet<PlainEvent>(out _), "replacement list applies");
        data.Dispatch(typeof(PlainEvent), new ClientEvent());
        data.Apply();
        List<PlainEvent> partial = null;
        Throws<InvalidCastException>(() => data.TryGet(out partial));
        Check(
            partial != null && partial.Count == 1 && ReferenceEquals(partial[0], first),
            "copy failure exposes already assigned partial output"
        );
        var typed = new StructEvent { Value = 51 };
        data.Dispatch(typed);
        typed.Value = 99;
        data.Apply();
        Check(data.TryGet<StructEvent>(out var structs) && structs[0].Value == 51, "struct dispatch boxes value copy and TryGet unboxes");
        data = Data();
        data.Dispatch<PlainEvent>(null);
        data.Apply();
        data.Clear();
        for (int i = 0; i < 20; i++)
            data.Create<PlainEvent>();
        Throws<NullReferenceException>(() => data.Create<PlainEvent>());
        Check(Read<int>(data, "_nextEventID") == 20, "null pool withdrawal does not increment ID after failed object field store");
        Check(data.Create<PlainEvent>().ID == 20, "next successful creation reuses unconsumed ID after null failure");
    }

    static void JsonAndFailure()
    {
        var data = Data();
        int before = UnityEngine.Debug.Errors.Count;
        data.Dispatch(new Dictionary<string, object>());
        Check(
            UnityEngine.Debug.Errors.Count == before + 1 && (string)UnityEngine.Debug.Errors[^1] == "Not found event from Json, key: ",
            "missing key converts null to empty name and logs"
        );
        data.Dispatch(new Dictionary<string, object> { { "Event", "not registered" } });
        Check((string)UnityEngine.Debug.Errors[^1] == "Not found event from Json, key: not registered", "unknown name logs exact prefix");
        Throws<NullReferenceException>(() => data.Dispatch((Dictionary<string, object>)null));
        data.Dispatch(new Dictionary<string, object> { { "Event", nameof(PlainEvent) }, { "Value", 42 } });
        data.Apply();
        Check(
            data.TryGet<PlainEvent>(out var parsed) && parsed[0].Value == 42 && parsed[0].ID == 0,
            "JSON parse then pending dispatch without Create<T> ID assignment"
        );
        PlainEvent.FailParse = true;
        Throws<ApplicationException>(() => data.Dispatch(new Dictionary<string, object> { { "Event", nameof(PlainEvent) } }));
        PlainEvent.FailParse = false;
        data.Apply();
        Check(data.TryGet<PlainEvent>(out parsed) && parsed.Count == 1, "failed parsing is not dispatched or returned automatically");
        UnityEngine.Debug.Failure = new ApplicationException("log failure");
        Throws<ApplicationException>(() => data.Dispatch(new Dictionary<string, object> { { "Event", "missing" } }));
        UnityEngine.Debug.Failure = null;
        ThrowingEvent.Fail = true;
        ThrowingEvent.Calls = 0;
        Throws<TargetInvocationException>(() => new CommonEventData());
        Check(ThrowingEvent.Calls == 1, "reflection construction failure stops pool prefill and constructor");
        ThrowingEvent.Fail = false;
        Throws<MemberAccessException>(() => data.Create<BaseEvent>());
    }

    static void Callbacks()
    {
        var data = Data(true);
        var controller = GlobalEventsController.Instance;
        var calls = new List<string>();
        GlobalEventsController.OnEventInvoked += e => calls.Add("global");
        Action a = controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("A"));
        Action b = controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("B"));
        Action c = controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("C"));
        controller.CreateCommonEvent<PlainEvent>().Invoke();
        Sequence(calls, "global", "C", "B", "A");
        calls.Clear();
        c();
        c();
        GlobalEventsController.CreateEvent<PlainEvent>().Invoke();
        Sequence(calls, "global", "B", "A");
        calls.Clear();
        controller.SubscribeOnEvent<BaseEvent>(e => calls.Add("base"));
        controller.CreateEvent<CommonEventData, DerivedPlainEvent>().Invoke();
        Sequence(calls, "global");
        controller.ApplyEvents();
        Check(GlobalEventsController.TryGetEvents<PlainEvent>(out var active) && active.Count == 2, "wrapper Apply and generic TryGet");
        Check(GlobalEventsController.TryGetEvents(nameof(DerivedPlainEvent), out var byName) && byName.Count == 1, "named static wrapper");
        controller.ClearEvents();
        Check(!GlobalEventsController.TryGetEvents<PlainEvent>(out _), "wrapper Clear");
        Check(DataProvider.LastLifetime == EDataLifeTime.ApplicationLifecycle, "Initialize lifetime0");
        int creates = DataProvider.Creates;
        controller.Initialize();
        Check(DataProvider.Creates == creates, "Initialize idempotent per instance");

        data = Data(true);
        controller = GlobalEventsController.Instance;
        calls.Clear();
        controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("lower"));
        controller.SubscribeOnEvent<PlainEvent>(null);
        GlobalEventsController.OnEventInvoked += e => calls.Add("global");
        Throws<NullReferenceException>(() => data.Create<PlainEvent>().Invoke());
        Sequence(calls, "global");
        data.Apply();
        Check(data.TryGet<PlainEvent>(out active) && active.Count == 1, "notification failure preserves already queued event");

        data = Data(true);
        controller = GlobalEventsController.Instance;
        calls.Clear();
        controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("typed"));
        GlobalEventsController.OnEventInvoked += e => throw new ApplicationException("global failed");
        BaseEvent.InvokeAction += (t, e) => calls.Add("later base handler");
        Throws<ApplicationException>(() => data.Create<PlainEvent>().Invoke());
        Check(calls.Count == 0, "global exception stops typed and later base notifications");

        data = Data(true);
        controller = GlobalEventsController.Instance;
        calls.Clear();
        Action earlier = controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("A"));
        controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("B"));
        bool removed = false;
        controller.SubscribeOnEvent<PlainEvent>(e =>
        {
            calls.Add("C");
            if (!removed)
            {
                removed = true;
                earlier();
            }
        });
        data.Create<PlainEvent>().Invoke();
        Sequence(calls, "C", "C", "B");

        data = Data(true);
        controller = GlobalEventsController.Instance;
        calls.Clear();
        bool added = false;
        controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("A"));
        controller.SubscribeOnEvent<PlainEvent>(e =>
        {
            calls.Add("C");
            if (!added)
            {
                added = true;
                controller.SubscribeOnEvent<PlainEvent>(x => calls.Add("D"));
            }
        });
        data.Create<PlainEvent>().Invoke();
        Sequence(calls, "C", "A");
        calls.Clear();
        data.Create<PlainEvent>().Invoke();
        Sequence(calls, "D", "C", "A");

        data = Data(true);
        controller = GlobalEventsController.Instance;
        calls.Clear();
        bool nested = false;
        GlobalEventsController.OnEventInvoked += e => calls.Add(nested ? "global inner" : "global outer");
        controller.SubscribeOnEvent<PlainEvent>(e => calls.Add(nested ? "A inner" : "A outer"));
        controller.SubscribeOnEvent<PlainEvent>(e =>
        {
            calls.Add(nested ? "C inner" : "C outer");
            if (!nested)
            {
                nested = true;
                e.Invoke();
                nested = false;
            }
        });
        data.Create<PlainEvent>().Invoke();
        Sequence(calls, "global outer", "C outer", "global inner", "C inner", "A inner", "A outer");
        data.Apply();
        Check(
            data.TryGet<PlainEvent>(out active) && active.Count == 2 && ReferenceEquals(active[0], active[1]),
            "reentrant Invoke queues same reference twice"
        );

        data = Data(true);
        controller = GlobalEventsController.Instance;
        calls.Clear();
        controller.SubscribeOnEvent<PlainEvent>(e => calls.Add("singleton"));
        var other = new GlobalEventsController();
        other.SubscribeOnEvent<PlainEvent>(e => calls.Add("other"));
        other.Initialize();
        data.Create<PlainEvent>().Invoke();
        Sequence(calls, "singleton", "singleton");
        Check(Read<bool>(other, "_isInited"), "separate Initialize binds static singleton target and marks receiver");

        Reset();
        var unbound = new GlobalEventsController();
        Throws<ArgumentException>(() => unbound.Initialize());
        Check(
            DataProvider.GetData<CommonEventData>() != null && !Read<bool>(unbound, "_isInited"),
            "unbound initialization creates data before null method target fails"
        );
        Reset();
        DataProvider.Values[typeof(CommonEventData)] = new CommonEventData();
        GlobalEventsController.CreateEvent<PlainEvent>();
        Check(
            Field(typeof(GlobalEventsController), "_instance").GetValue(null) == null,
            "static creation does not create controller singleton"
        );
    }

    static void Sync()
    {
        var data = Data();
        var client = data.Create<ClientEvent>();
        client.Value = 17;
        client.Invoke();
        var plain = data.Create<PlainEvent>();
        plain.Invoke();
        data.Apply();
        Check(data.IsUpdated, "outgoing Apply sets updated flag");
        var writer = new Writer();
        IBitWriterStream stream = writer;
        data.Serialize(ref stream);
        Sequence(writer.Values, (object)true, nameof(ClientEvent).GetHashCode(), 17, false);
        var full = new Writer();
        stream = full;
        data.Serialize(ref stream, true);
        Sequence(full.Values, writer.Values.ToArray());
        Check(data.IsUpdated, "Serialize ignores full-update flag and does not reset update state");
        data.Clear();
        Check(data.IsUpdated, "Clear does not reset update flag");
        var empty = new Writer();
        stream = empty;
        data.Serialize(ref stream);
        Sequence(empty.Values, (object)false);
        data.Dispatch(typeof(ClientEvent), new PlainEvent());
        data.Apply();
        var bad = new Writer();
        stream = bad;
        Throws<NullReferenceException>(() => data.Serialize(ref stream));
        Sequence(bad.Values, (object)true);

        data = Data();
        client = data.Create<ClientEvent>();
        client.Value = 5;
        client.Invoke();
        data.Apply();
        var snapshot = new Writer();
        stream = snapshot;
        bool appended = false;
        snapshot.OnWrite = value =>
        {
            if (value is bool b && b && !appended)
            {
                appended = true;
                data.Create<ClientEvent>().Invoke();
                data.Apply();
            }
        };
        data.Serialize(ref stream);
        Check(snapshot.Values.Count == 4, "Serialize snapshots event references before callbacks write");
        var failing = new Writer { Failure = new ApplicationException("write") };
        stream = failing;
        Throws<ApplicationException>(() => data.Serialize(ref stream));
        Sequence(failing.Values, (object)true);

        data = Data(true);
        var notifications = new List<int>();
        GlobalEventsController.OnEventInvoked += e => notifications.Add(((ServerEvent)e).Value);
        IBitReaderStream reader = new Reader(true, nameof(ServerEvent).GetHashCode(), 99, false);
        data.Deserialize(ref reader, 42);
        Check(notifications.SequenceEqual(new[] { 99 }), "incoming BaseEvent invokes notifications after payload");
        Check(!data.TryGet<ServerEvent>(out _), "incoming event remains pending before Apply");
        data.Apply();
        Check(data.TryGet<ServerEvent>(out var incoming) && incoming[0].Value == 99, "incoming payload applies");

        data = Data(true);
        BothEvent.Last = null;
        BothEvent.OriginDuringDeserialize = -1;
        reader = new Reader(true, nameof(BothEvent).GetHashCode(), 123, false);
        data.Deserialize(ref reader, 77);
        Check(
            BothEvent.Last.OriginPlayerRaidId == 77 && BothEvent.OriginDuringDeserialize == 0,
            "origin assigned after payload deserialization"
        );

        data = Data();
        var current = data;
        reader = new Reader(true, int.MinValue, false);
        data.Deserialize(ref reader, 0);
        Check(Read<Dictionary<Type, List<IEvent>>>(data, "_eventsToApply").Count == 0, "unknown event ID consumes tag only");
        data = Data();
        reader = new Reader(true, nameof(DirectServer).GetHashCode(), 28, false);
        data.Deserialize(ref reader, 0);
        data.Apply();
        Check(data.TryGet<DirectServer>(out var direct) && direct[0].Value == 28, "non-Base sync event dispatches directly to receiver");

        data = Data(true);
        OverrideServer.Invoked = 0;
        reader = new Reader(true, nameof(OverrideServer).GetHashCode(), 8, false);
        data.Deserialize(ref reader, 0);
        data.Apply();
        Check(
            OverrideServer.Invoked == 1 && !data.TryGet<OverrideServer>(out _),
            "incoming BaseEvent calls virtual Invoke without fallback dispatch"
        );

        data = Data();
        var replacement = new Reader(false);
        ClientEvent.OnDeserialize = (ref IBitReaderStream input) => input = replacement;
        // BothEvent uses the same callback, then the outer loop must use the replacement reference.
        reader = new Reader(true, nameof(BothEvent).GetHashCode(), 31);
        DataProvider.Values[typeof(CommonEventData)] = data;
        data.Deserialize(ref reader, 5);
        Check(ReferenceEquals(reader, replacement) && replacement.Reads == 1, "Deserialize honors ref-reader replacement");
        ClientEvent.OnDeserialize = null;
        data = Data();
        client = data.Create<ClientEvent>();
        client.Invoke();
        data.Apply();
        var finalWriter = new Writer();
        ClientEvent.OnSerialize = (ref IBitWriterStream input) => input = finalWriter;
        var firstWriter = new Writer();
        stream = firstWriter;
        data.Serialize(ref stream);
        Check(
            ReferenceEquals(stream, finalWriter) && finalWriter.Values.SequenceEqual(new object[] { false }),
            "Serialize honors ref-writer replacement at terminator"
        );
        ClientEvent.OnSerialize = null;
    }

    static void Disposal()
    {
        var data = Data();
        var item = data.Create<PlainEvent>();
        item.Value = 27;
        item.Invoke();
        data.Apply();
        var pools = Read<Dictionary<Type, ObjectPool<IEvent>>>(data, "_pools");
        int dtor = 0;
        pools[typeof(PlainEvent)] = new ObjectPool<IEvent>(2, () => new PlainEvent(), destructor: e => dtor++);
        data.Dispose();
        Check(dtor == 2 && pools.Count == 0, "Dispose visits active pool then all pools; queue destructors execute once");
        Check(Read<Dictionary<Type, List<IEvent>>>(data, "_events").Count == 0, "Dispose clears active dictionary");
        Check(Read<Dictionary<string, Type>>(data, "_nameEventMap").ContainsKey(nameof(PlainEvent)), "Dispose retains name map");
        var next = data.Create<PlainEvent>();
        Check(next.ID == 1, "Dispose retains ID counter and permits fresh pool creation");
        next.Invoke();
        data.Dispose();
        data.Apply();
        Check(data.TryGet<PlainEvent>(out var pending) && ReferenceEquals(pending[0], next), "Dispose leaves pending events intact");

        data = Data();
        item = data.Create<PlainEvent>();
        item.Invoke();
        data.Apply();
        pools = Read<Dictionary<Type, ObjectPool<IEvent>>>(data, "_pools");
        pools[typeof(PlainEvent)] = new ObjectPool<IEvent>(
            1,
            () => new PlainEvent(),
            onReturnInPool: e => throw new ApplicationException("return")
        );
        Throws<ApplicationException>(() => data.Clear());
        Check(data.TryGet<PlainEvent>(out var active) && active.Count == 1, "failed return prevents active-list clearing");
        pools[typeof(PlainEvent)] = new ObjectPool<IEvent>(
            1,
            () => new PlainEvent(),
            destructor: e => throw new ApplicationException("destroy")
        );
        Throws<ApplicationException>(() => data.Dispose());
        Check(data.TryGet<PlainEvent>(out active) && active.Count == 1, "failed pool disposal preserves current list/dictionaries");
    }

    static void Main()
    {
        StateAndPools();
        JsonAndFailure();
        Callbacks();
        Sync();
        Disposal();
        Console.WriteLine($"GLOBAL_EVENTS_MANAGED_OK checks={checks}");
    }

    public delegate void WriterCallback(ref IBitWriterStream stream);
    public delegate void ReaderCallback(ref IBitReaderStream stream);

    public class PlainEvent : BaseEvent
    {
        public static int Constructors;
        public static bool FailParse;
        public int Value = 101;
        public int ResetCalls;

        public PlainEvent()
        {
            Constructors++;
        }

        public override void Reset()
        {
            ResetCalls++;
            Value = 0;
        }

        public override void ParseParams(Dictionary<string, object> data)
        {
            if (FailParse)
                throw new ApplicationException("parse");
            Value = Convert.ToInt32(data["Value"]);
        }
    }

    public sealed class DerivedPlainEvent : PlainEvent
    {
        public DerivedPlainEvent() { }
    }

    public sealed class ThrowingEvent : BaseEvent
    {
        public static bool Fail;
        public static int Calls;

        public ThrowingEvent()
        {
            Calls++;
            if (Fail)
                throw new ApplicationException("construct");
        }

        public override void Reset() { }
    }

    public class ClientEvent : SyncEventFromClient
    {
        public int Value;
        public static WriterCallback OnSerialize;
        public static ReaderCallback OnDeserialize;

        public ClientEvent() { }

        public override void Reset()
        {
            Value = 0;
        }

        public override void Serialize(ref IBitWriterStream output)
        {
            output.Write(Value);
            OnSerialize?.Invoke(ref output);
        }

        public override void Deserialize(ref IBitReaderStream input)
        {
            Value = input.ReadInt32();
            OnDeserialize?.Invoke(ref input);
        }
    }

    public sealed class BothEvent : ClientEvent, ISyncFromServerEvent
    {
        public static BothEvent Last;
        public static int OriginDuringDeserialize;

        public BothEvent() { }

        public override void Deserialize(ref IBitReaderStream input)
        {
            Last = this;
            OriginDuringDeserialize = OriginPlayerRaidId;
            base.Deserialize(ref input);
        }
    }

    public class ServerEvent : SyncEventFromServer
    {
        public int Value;

        public ServerEvent() { }

        public override void Reset() { }

        public override void Serialize(ref IBitWriterStream output) => output.Write(Value);

        public override void Deserialize(ref IBitReaderStream input) => Value = input.ReadInt32();
    }

    public sealed class OverrideServer : ServerEvent
    {
        public static int Invoked;

        public OverrideServer() { }

        public override void Invoke()
        {
            Invoked++;
        }
    }

    public sealed class DirectServer : ISyncFromServerEvent
    {
        public int Value;

        public DirectServer() { }

        public void Reset() { }

        public void ParseParams(Dictionary<string, object> data) { }

        public void Serialize(ref IBitWriterStream output) => output.Write(Value);

        public void Deserialize(ref IBitReaderStream input) => Value = input.ReadInt32();
    }

    public struct StructEvent : IEvent
    {
        public int Value;

        public void Reset()
        {
            Value = 0;
        }

        public void ParseParams(Dictionary<string, object> data) { }
    }

    sealed class Writer : IBitWriterStream
    {
        public readonly List<object> Values = new();
        public Action<object> OnWrite;
        public Exception Failure;

        void Record(object value)
        {
            Values.Add(value);
            OnWrite?.Invoke(value);
            if (Failure != null)
                throw Failure;
        }

        public void Write(bool value) => Record(value);

        public void Write(int value) => Record(value);
    }

    sealed class Reader : IBitReaderStream
    {
        readonly Queue<object> values;
        public int Reads;

        public Reader(params object[] values)
        {
            this.values = new(values);
        }

        public bool ReadBool()
        {
            Reads++;
            return (bool)values.Dequeue();
        }

        public int ReadInt32()
        {
            Reads++;
            return (int)values.Dequeue();
        }
    }
}
