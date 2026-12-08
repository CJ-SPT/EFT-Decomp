using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using RenderStackStructure.Core;

internal static class Program
{
    private static int _checks;

    private static void Check(bool condition, string label)
    {
        _checks++;
        if (!condition)
        {
            throw new InvalidOperationException(label);
        }
    }

    private static TException Throws<TException>(Action action, string label)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException error)
        {
            Check(true, label);
            return error;
        }
        throw new InvalidOperationException(label);
    }

    private static object Field<T>(VolumeValue<T> value, string name)
        where T : struct, IEquatable<T> =>
        typeof(VolumeValue<T>).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value);

    private static void SetField<T>(VolumeValue<T> value, string name, object data)
        where T : struct, IEquatable<T> =>
        typeof(VolumeValue<T>).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(value, data);

    private static void Identity(ref float value) { }

    private static void Lifetime()
    {
        var error = Throws<ArgumentNullException>(() => new VolumeValue<float>(1, null), "null normalizer");
        Check(error.ParamName == "normalize", "normalizer parameter name");
        int normalizations = 0;
        var value = new VolumeValue<float>(9, (ref float x) =>
        {
            normalizations++;
            x = Math.Clamp(x, 0, 5);
        });
        Check(
            normalizations == 1 && value.Baseline == 5 && value.Current == 5 && value.Staged == 0,
            "constructor normalizes once; staging remains zero"
        );
        ref readonly float current = ref value.Current;
        var calls = new List<string>();
        value.CurrentChanged += () => calls.Add("current:" + value.Current);
        value.BaselineChanged += () => calls.Add("baseline:" + value.Baseline);
        Check(
            Throws<InvalidOperationException>(value.Unbind, "unbalanced unbind").Message == "Volume value is not bound",
            "unbind literal"
        );
        value.Baseline = 100;
        Check(normalizations == 2 && calls.Count == 0, "equal normalized baseline has no effects");
        value.Baseline = 2;
        Check(
            calls.SequenceEqual(new[] { "current:2", "baseline:2" }) && current == 2,
            "current event precedes baseline; ref aliases actual storage"
        );
        calls.Clear();
        value.Bind();
        value.Bind();
        value.Baseline = 3;
        Check(value.Current == 3, "bound but unapplied baseline follows current");
        value.Stage();
        Check(value.Staged == 3, "stage copies baseline");
        value.Staged = 4;
        value.ApplyStaged();
        calls.Clear();
        value.Baseline = 1;
        Check(value.Current == 4 && calls.SequenceEqual(new[] { "baseline:1" }), "bound applied baseline does not overwrite current");
        value.Stage();
        Check(value.Staged == 1 && value.Current == 4 && (bool)Field(value, "_applied"), "stage does not clear applied or current");
        value.Unbind();
        Check(value.Current == 4 && (int)Field(value, "_bindings") == 1, "one binding retains override");
        value.Unbind();
        Check(value.Current == 1 && !(bool)Field(value, "_applied") && calls.Last() == "current:1", "last unbind restores baseline");
        Check((int)Field(value, "_bindings") == 0, "last unbind count");
        value.Staged = 2;
        value.ApplyStaged();
        Check(value.Current == 2 && (bool)Field(value, "_applied"), "apply does not require binding");
        value.Baseline = 3;
        Check(value.Current == 3, "zero bindings follows baseline even after apply");
        SetField(value, "_bindings", int.MaxValue);
        value.Bind();
        Check((int)Field(value, "_bindings") == int.MinValue, "binding increment wraps");
        value.Unbind();
        Check((int)Field(value, "_bindings") == int.MaxValue, "negative binding decrement wraps");
        calls.Clear();
        value.Dispose();
        Check((int)Field(value, "_bindings") == int.MaxValue && (bool)Field(value, "_applied"), "dispose keeps binding/applied state");
        value.Baseline = 0;
        Check(calls.Count == 0 && value.Current == 3, "dispose clears both event lists only");
        value.CurrentChanged += () => calls.Add("resubscribed");
        value.ApplyStaged();
        Check(calls.SequenceEqual(new[] { "resubscribed" }), "dispose does not prevent reuse");
    }

    private static void Failures()
    {
        bool fail = false;
        var value = new VolumeValue<float>(1, (ref float x) =>
        {
            x += 1;
            if (fail)
                throw new ApplicationException();
        });
        fail = true;
        Throws<ApplicationException>(() => value.Baseline = 4, "baseline normalization failure");
        Check(value.Baseline == 2 && value.Current == 2, "normalization failure does not commit baseline");
        value.Staged = 9;
        Throws<ApplicationException>(value.ApplyStaged, "staged normalization failure");
        Check(
            value.Staged == 10 && value.Current == 2 && !(bool)Field(value, "_applied"),
            "staged normalizer mutation survives failure before applied flag"
        );
        fail = false;
        Action failed = () => throw new ApplicationException();
        int baselineCalls = 0;
        value.BaselineChanged += () => baselineCalls++;
        value.CurrentChanged += failed;
        Throws<ApplicationException>(() => value.Baseline = 3, "current callback failure");
        Check(
            value.Baseline == 4 && value.Current == 4 && baselineCalls == 0,
            "current callback failure leaves committed values and skips baseline event"
        );
        value.CurrentChanged -= failed;
        value.BaselineChanged += failed;
        Throws<ApplicationException>(() => value.Baseline = 4, "baseline callback failure");
        Check(value.Current == 5 && value.Baseline == 5 && baselineCalls == 1, "baseline callback observes committed state");
        value.BaselineChanged -= failed;
        value.Bind();
        value.Staged = 20;
        value.ApplyStaged();
        value.CurrentChanged += failed;
        Throws<ApplicationException>(value.Unbind, "last unbind callback failure");
        Check(
            (int)Field(value, "_bindings") == 0 && !(bool)Field(value, "_applied") && value.Current == 5,
            "last unbind commits count/flag/current before callback failure"
        );
        value.CurrentChanged -= failed;
        value.Staged = 30;
        value.CurrentChanged += failed;
        Throws<ApplicationException>(value.ApplyStaged, "apply callback failure");
        Check((bool)Field(value, "_applied") && value.Current == 31, "apply commits flag and value before callback");
    }

    private struct MutableEquality : IEquatable<MutableEquality>
    {
        public int Value;
        public int Visits;
        public static bool Fail;
        public static readonly List<(int Receiver, int Argument)> Calls = new();

        public bool Equals(MutableEquality other)
        {
            Visits++;
            Calls.Add((Value, other.Value));
            if (Fail)
                throw new ApplicationException();
            return Value == other.Value;
        }
    }

    private static void EqualityReceiver()
    {
        MutableEquality.Fail = false;
        MutableEquality.Calls.Clear();
        var value = new VolumeValue<MutableEquality>(new MutableEquality { Value = 1 }, (ref MutableEquality _) => { });
        value.Baseline = new MutableEquality { Value = 1 };
        Check(value.Baseline.Visits == 1 && value.Current.Visits == 0, "equal comparison mutates actual baseline receiver");
        Check(MutableEquality.Calls.Single() == (1, 1), "baseline equality receiver/argument");
        MutableEquality.Fail = true;
        Throws<ApplicationException>(() => value.Baseline = new MutableEquality { Value = 2 }, "baseline equality failure");
        Check(value.Baseline.Value == 1 && value.Baseline.Visits == 2, "throwing equality mutation persists on baseline");
        value.Staged = new MutableEquality { Value = 3 };
        Throws<ApplicationException>(value.ApplyStaged, "current equality failure");
        Check(
            (bool)Field(value, "_applied") && value.Current.Value == 1 && value.Current.Visits == 1,
            "throwing equality mutates current after apply flag"
        );
        Check(MutableEquality.Calls.Last() == (1, 3), "current receiver is existing storage");
        MutableEquality.Fail = false;
        value.ApplyStaged();
        Check(value.Current.Value == 3 && value.Current.Visits == 0, "unequal comparison commits incoming full value");
    }

    private static void FloatingBits()
    {
        int[] bits =
        {
            0,
            int.MinValue,
            0x3F800000,
            0x7F800000,
            unchecked((int)0xFF800000),
            0x7FC00001,
            0x7FC00002,
            unchecked((int)0xFFC12345),
            1,
            int.MinValue + 1,
        };
        foreach (int initial in bits)
        {
            var value = new VolumeValue<float>(BitConverter.Int32BitsToSingle(initial), Identity);
            Check(
                BitConverter.SingleToInt32Bits(value.Baseline) == initial && BitConverter.SingleToInt32Bits(value.Current) == initial,
                "initial bit copy"
            );
            foreach (int incoming in bits)
            {
                float next = BitConverter.Int32BitsToSingle(incoming);
                int previous = BitConverter.SingleToInt32Bits(value.Baseline);
                bool equal = value.Baseline.Equals(next);
                int events = 0;
                Action callback = () => events++;
                value.CurrentChanged += callback;
                value.Baseline = next;
                value.CurrentChanged -= callback;
                Check(
                    BitConverter.SingleToInt32Bits(value.Baseline) == (equal ? previous : incoming),
                    "Equals retains NaN/signed-zero storage"
                );
                Check(events == (equal ? 0 : 1), "Equals gates floating notifications");
            }
        }
    }

    private static void Events()
    {
        var value = new VolumeValue<float>(0, Identity);
        var calls = new List<int>();
        Action second = () => calls.Add(2);
        Action first = () =>
        {
            calls.Add(1);
            value.CurrentChanged -= second;
        };
        value.CurrentChanged += first;
        value.CurrentChanged += second;
        value.Baseline = 1;
        value.Baseline = 2;
        Check(calls.SequenceEqual(new[] { 1, 2, 1 }), "callback removal retains current invocation snapshot");
        value.Dispose();
        int notifications = 0;
        Action duplicate = () => notifications++;
        value.CurrentChanged += duplicate;
        value.CurrentChanged += duplicate;
        value.CurrentChanged -= duplicate;
        value.Baseline = 3;
        Check(notifications == 1, "remove last matching delegate only");
        value.Dispose();
        const int count = 512;
        Action[] handlers = Enumerable.Range(0, count).Select(_ => (Action)(() => Interlocked.Increment(ref notifications))).ToArray();
        Parallel.ForEach(handlers, handler => value.CurrentChanged += handler);
        notifications = 0;
        value.Baseline = 4;
        Check(notifications == count, "concurrent additions are not lost");
        Parallel.ForEach(handlers.Take(count / 2), handler => value.CurrentChanged -= handler);
        notifications = 0;
        value.Baseline = 5;
        Check(notifications == count / 2, "concurrent removals are not lost");
    }

    private static void Main()
    {
        Lifetime();
        Failures();
        EqualityReceiver();
        FloatingBits();
        Events();
        Console.WriteLine("RENDERSTACK_VOLUME_VALUE_OK checks=" + _checks);
    }
}
