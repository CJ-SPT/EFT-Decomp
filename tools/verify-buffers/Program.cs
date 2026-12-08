using System;
using System.Buffers;
using System.Collections.Generic;

internal static class Program
{
    private static int _checks;

    private static void Main()
    {
        VerifyDeclarations();
        VerifySuccessfulBatch<byte>();
        VerifySuccessfulBatch<int>();
        VerifySuccessfulBatch<string>();
        VerifyBoundaryAndFailureBehavior();
        Console.WriteLine("BUFFERS_MANAGED_OK checks=" + _checks);
    }

    private static void VerifyDeclarations()
    {
        Type helper = typeof(ArrayPoolExtensions);
        Require(helper.Namespace == "System.Buffers", "Original namespace");
        Require(helper.Assembly.GetName().Name == "bsg.system.buffers", "Original assembly name");
        Require(helper.Assembly.GetName().Version == new Version(0, 0, 0, 0), "Original assembly version");
        var methods = helper.GetMethods(
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly
        );
        Require(methods.Length == 2, "Exactly two helper overloads");
        foreach (var method in methods)
        {
            Require(method.Name == "Preallocate" && method.ReturnType == typeof(void), "Original method name and void return");
            Require(method.IsGenericMethodDefinition && method.GetGenericArguments().Length == 1, "One generic method parameter");
            Require(method.GetGenericArguments()[0].GetGenericParameterConstraints().Length == 0, "Unconstrained generic parameter");
            Require(Attribute.IsDefined(method, typeof(System.Runtime.CompilerServices.ExtensionAttribute)), "Extension method marker");
        }
    }

    private static void VerifySuccessfulBatch<T>()
    {
        var pool = new RecordingPool<T>();
        pool.Preallocate(3, 3);
        EqualTrace(pool, "rent:3", "rent:3", "rent:3", "return:0:False", "return:1:False", "return:2:False");
        Require(pool.Outstanding.Count == 0, "All arrays returned");
        Require(pool.MaximumOutstanding == 3, "Rent all arrays before returning any");

        pool = new RecordingPool<T>();
        pool.Preallocate(new[] { Pair(2, 2), Pair(0, 1), Pair(-1, 0) });
        EqualTrace(pool, "rent:2", "rent:2", "return:0:False", "return:1:False", "rent:0", "return:2:False");
        Require(pool.Outstanding.Count == 0, "Each pair finishes its returns before the next batch");
    }

    private static void VerifyBoundaryAndFailureBehavior()
    {
        ArrayPool<byte> absent = null;
        absent.Preallocate(-1, 0);
        _checks++;
        absent.Preallocate(Array.Empty<KeyValuePair<int, int>>());
        _checks++;
        Throws<NullReferenceException>(() => absent.Preallocate(1, 1));
        Throws<NullReferenceException>(() => new RecordingPool<byte>().Preallocate(null));
        Throws<NullReferenceException>(() => absent.Preallocate((KeyValuePair<int, int>[])null));
        Throws<ArgumentOutOfRangeException>(() => absent.Preallocate(-1, -1), "capacity");

        var pool = new RecordingPool<byte>();
        Throws<ArgumentOutOfRangeException>(() => pool.Preallocate(1, -1), "capacity");
        EqualTrace(pool);
        Throws<ArgumentOutOfRangeException>(() => pool.Preallocate(-1, 1), "minimumLength");
        EqualTrace(pool, "rent:-1");

        pool = new RecordingPool<byte> { FailRentAt = 2 };
        Throws<ProbeException>(() => pool.Preallocate(1, 4));
        EqualTrace(pool, "rent:1", "rent:1", "rent:1");
        Require(pool.Outstanding.Count == 2, "Rent failure leaves earlier rents outstanding");

        pool = new RecordingPool<byte> { FailReturnAt = 1 };
        Throws<ProbeException>(() => pool.Preallocate(2, 3));
        EqualTrace(pool, "rent:2", "rent:2", "rent:2", "return:0:False", "return:1:False");
        Require(pool.Outstanding.Count == 2, "Return failure stops before remaining returns");

        pool = new RecordingPool<byte>();
        Throws<ArgumentOutOfRangeException>(() => pool.Preallocate(new[] { Pair(1, 1), Pair(2, -1), Pair(3, 1) }), "capacity");
        EqualTrace(pool, "rent:1", "return:0:False");
        Require(pool.Outstanding.Count == 0, "Earlier pair completed before later pair failure");

        var nullRent = new NullReturningPool();
        nullRent.Preallocate(9, 1);
        Require(nullRent.ReturnedNull, "Rent result forwarded without extra validation");
        Require(!nullRent.ClearArray, "Return does not request clearing");
    }

    private static KeyValuePair<int, int> Pair(int size, int count) => new KeyValuePair<int, int>(size, count);

    private static void EqualTrace<T>(RecordingPool<T> pool, params string[] expected)
    {
        Require(pool.Trace.Count == expected.Length, "Trace event count");
        for (int i = 0; i < expected.Length; i++)
            Require(pool.Trace[i] == expected[i], "Trace event " + i + ": " + pool.Trace[i]);
    }

    private static void Throws<T>(Action action, string parameter = null)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T error)
        {
            _checks++;
            if (parameter != null)
                Require(error is ArgumentException argument && argument.ParamName == parameter, "Exception parameter " + parameter);
            return;
        }
        throw new InvalidOperationException("Expected exception " + typeof(T).Name);
    }

    private static void Require(bool condition, string message)
    {
        _checks++;
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private sealed class ProbeException : Exception { }

    private sealed class RecordingPool<T> : ArrayPool<T>
    {
        internal readonly List<string> Trace = new List<string>();
        internal readonly List<T[]> Outstanding = new List<T[]>();
        private readonly List<T[]> _all = new List<T[]>();
        internal int FailRentAt = -1;
        internal int FailReturnAt = -1;
        internal int MaximumOutstanding;
        private int _rentCalls;
        private int _returnCalls;

        public override T[] Rent(int minimumLength)
        {
            Trace.Add("rent:" + minimumLength);
            if (minimumLength < 0)
                throw new ArgumentOutOfRangeException(nameof(minimumLength));
            if (_rentCalls++ == FailRentAt)
                throw new ProbeException();
            var array = new T[minimumLength];
            _all.Add(array);
            Outstanding.Add(array);
            MaximumOutstanding = Math.Max(MaximumOutstanding, Outstanding.Count);
            return array;
        }

        public override void Return(T[] array, bool clearArray = false)
        {
            int index = _all.IndexOf(array);
            Trace.Add("return:" + index + ":" + clearArray);
            if (_returnCalls++ == FailReturnAt)
                throw new ProbeException();
            if (!Outstanding.Remove(array))
                throw new InvalidOperationException("Unknown or duplicate return");
        }
    }

    private sealed class NullReturningPool : ArrayPool<byte>
    {
        internal bool ReturnedNull;
        internal bool ClearArray;

        public override byte[] Rent(int minimumLength) => null;

        public override void Return(byte[] array, bool clearArray = false)
        {
            ReturnedNull = array == null;
            ClearArray = clearArray;
        }
    }
}
