using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.ObjectPool;

static class Program
{
    static int checks;

    static void Check(bool value, string message)
    {
        checks++;
        if (!value)
            throw new Exception(message);
    }

    static TException Throws<TException>(Action action)
        where TException : Exception
    {
        checks++;
        try
        {
            action();
        }
        catch (TException error)
        {
            return error;
        }
        throw new Exception("Expected " + typeof(TException).Name);
    }

    static T[] ArrayOf<T>(LoopedQueue<T> queue) =>
        (T[])typeof(LoopedQueue<T>).GetField("_array", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(queue);

    static object PoolOf<T>(LoopedQueue<T> queue) =>
        typeof(LoopedQueue<T>).GetField("_pool", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(queue);

    static void Sequence<T>(LoopedQueue<T> queue, IEnumerable<T> expected)
    {
        T[] values = expected.ToArray();
        Check(queue.Size == values.Length, "size");
        for (int i = 0; i < values.Length; i++)
            Check(EqualityComparer<T>.Default.Equals(queue[i], values[i]), "ordered index");
        if (values.Length > 0)
        {
            Check(EqualityComparer<T>.Default.Equals(queue.Peek(), values[0]), "front");
            Check(EqualityComparer<T>.Default.Equals(queue.PeekBack(), values[^1]), "back");
            Check(queue.TryPeekBack(out T value) && EqualityComparer<T>.Default.Equals(value, values[^1]), "try back");
        }
        else
            Check(!queue.TryPeekBack(out T value) && EqualityComparer<T>.Default.Equals(value, default), "empty try resets output");
    }

    static void Wrapped()
    {
        var q = new LoopedQueue<string>(4);
        q.Enqueue("a");
        q.Enqueue("b");
        q.Enqueue("c");
        Check(q.Dequeue() == "a", "dequeue first");
        Check(ArrayOf(q)[0] == null, "dequeue releases reference");
        q.Enqueue("d");
        q.Enqueue("e");
        Sequence(q, new[] { "b", "c", "d", "e" });
        int before = UnityEngine.Debug.Errors.Count;
        var error = Throws<OutOfMemoryException>(() => q.Enqueue("overflow"));
        Check(error.Message == "Can't enqueue data", "overflow message");
        Check(UnityEngine.Debug.Errors.Count == before + 1 && (string)UnityEngine.Debug.Errors[^1] == error.Message, "log before overflow");
        Check(q.ReservedSize == 4, "fixed capacity never grows");
        Sequence(q, new[] { "b", "c", "d", "e" });
        q.RemoveValues(3);
        Sequence(q, new[] { "e" });
        Check(ArrayOf(q)[1] == null && ArrayOf(q)[2] == null && ArrayOf(q)[3] == null, "wrapped removals clear both segments");
        q.Clear();
        Sequence(q, Array.Empty<string>());
        Check(ArrayOf(q).All(x => x == null), "clear resets reserved storage");
        q.Enqueue("after clear");
        Check(q.Dequeue() == "after clear", "clear resets indices");
    }

    static void Boundaries()
    {
        Throws<OverflowException>(() => new LoopedQueue<int>(-1));
        var q = new LoopedQueue<int>(0);
        Check(q.ReservedSize == 0 && q.Size == 0, "zero reservation");
        Throws<OutOfMemoryException>(() => q.Enqueue(1));
        Throws<InvalidOperationException>(() => q.Dequeue());
        Throws<InvalidOperationException>(() => q.Peek());
        Throws<InvalidOperationException>(() => q.PeekBack());
        Check(!q.TryPeekBack(out int zero) && zero == 0, "zero capacity try");
        Throws<IndexOutOfRangeException>(() =>
        {
            _ = q[0];
        });
        Throws<DivideByZeroException>(() =>
        {
            _ = q[-1];
        });
        Throws<DivideByZeroException>(() => q.RemoveValues(0));
        q.Clear();
        Check(q.Size == 0, "zero capacity clear");
        var one = new LoopedQueue<int>(1);
        one.Enqueue(5);
        Check(one.PeekBack() == 5, "one slot wraps tail");
        Check(one.Dequeue() == 5, "one slot dequeue");
        one.Enqueue(8);
        one.RemoveValues(1);
        Sequence(one, Array.Empty<int>());
        var normal = new LoopedQueue<int>(3);
        normal.Enqueue(1);
        normal.Enqueue(2);
        Throws<IndexOutOfRangeException>(() => normal.RemoveValues(-1));
        Throws<IndexOutOfRangeException>(() => normal.RemoveValues(int.MinValue));
        Throws<IndexOutOfRangeException>(() => normal.RemoveValues(3));
        Sequence(normal, new[] { 1, 2 });
        normal.RemoveValues(0);
        Sequence(normal, new[] { 1, 2 });
        Throws<IndexOutOfRangeException>(() =>
        {
            _ = normal[2];
        });
        Throws<IndexOutOfRangeException>(() => normal[3] = 0);
        Throws<IndexOutOfRangeException>(() =>
        {
            _ = normal[-1];
        });
        normal.Dequeue();
        Check(normal[-1] == 0, "negative index may reach cleared physical slot");
        normal[-1] = 97;
        Check(ArrayOf(normal)[0] == 97 && normal[0] == 2, "negative write outside logical sequence");
        Check(normal[-4] == 97, "negative capacity multiple uses signed remainder");
        Throws<IndexOutOfRangeException>(() =>
        {
            _ = normal[int.MaxValue];
        });
        Throws<IndexOutOfRangeException>(() =>
        {
            _ = normal[int.MinValue];
        });
        normal.Clear();
        Check(ArrayOf(normal)[0] == 97, "contiguous clear leaves nonlogical injected value");
        normal.Clear();
        Check(ArrayOf(normal).All(x => x == 0), "empty equal indices clear entire reserved array");
        UnityEngine.Debug.Failure = new ApplicationException("log failed");
        var full = new LoopedQueue<int>(1);
        full.Enqueue(1);
        Throws<ApplicationException>(() => full.Enqueue(2));
        Sequence(full, new[] { 1 });
        UnityEngine.Debug.Failure = null;
    }

    static void Lists()
    {
        Throws<NullReferenceException>(() => new LoopedQueue<int>((IList<int>)null));
        var list = new TracingList<int>(new[] { 3, 4, 5 });
        var q = new LoopedQueue<int>(list);
        Sequence(q, new[] { 3, 4, 5 });
        Check(
            list.Trace.SequenceEqual(new[] { "count", "count", "get0", "count", "get1", "count", "get2", "count", "count", "count" }),
            "constructor preserves repeated Count/index ordering"
        );
        Check(q.ReservedSize == 3, "list exact capacity");
        Throws<OutOfMemoryException>(() => q.Enqueue(6));
        Check(q.Dequeue() == 3, "list front");
        Throws<IndexOutOfRangeException>(() => q.Enqueue(6));
        Sequence(q, new[] { 4, 5 });
        q.Clear();
        q.Enqueue(6);
        Sequence(q, new[] { 6 });
        var empty = new LoopedQueue<int>((IList<int>)Array.Empty<int>());
        Check(empty.ReservedSize == 0, "empty list capacity");
        var changing = new TracingList<int>(new[] { 8, 9, 10 }) { InitialCount = 2 };
        Throws<IndexOutOfRangeException>(() => new LoopedQueue<int>(changing));
        Check(changing.Trace[^1] == "get2", "list getter occurs before failed destination store");
    }

    static void Pools()
    {
        Throws<NullReferenceException>(() => new LoopedQueue<string>((ObjectPool<string[]>)null));
        var storage = new[] { "dirty", "old", "untouched" };
        var pool = new Pool<string>(storage);
        var q = new LoopedQueue<string>(pool);
        Check(pool.Gets == 1 && q.Size == 0 && ReferenceEquals(ArrayOf(q), storage), "pool get exactly once, no copy");
        Check(storage[0] == "dirty", "pool contents not cleared by construction");
        q.Clear();
        Check(storage.All(x => x == null), "clear empty pooled queue clears reserve");
        q.Enqueue("owned");
        q.Dispose();
        Check(
            pool.Returns.Count == 1 && ReferenceEquals(pool.Returns[0], storage) && storage[0] == "owned",
            "dispose returns original uncleared array"
        );
        Check(q.Size == 1 && ArrayOf(q) == null && PoolOf(q) == null, "dispose preserves size and drops references");
        Throws<NullReferenceException>(() =>
        {
            _ = q.ReservedSize;
        });
        Throws<NullReferenceException>(() => q.Peek());
        q.Dispose();
        Check(pool.Returns.Count == 1, "repeat dispose does not return twice");
        var empty = new LoopedQueue<int>(2);
        empty.Dispose();
        Throws<InvalidOperationException>(() => empty.Dequeue());
        Check(!empty.TryPeekBack(out _), "disposed empty try avoids array");
        Throws<NullReferenceException>(() => empty.Enqueue(1));
        Throws<NullReferenceException>(() => empty.Clear());
        var nullable = new Pool<string>(null);
        var nullq = new LoopedQueue<string>(nullable);
        Check(nullq.Size == 0 && !nullq.TryPeekBack(out _), "pool may return null");
        nullq.Dispose();
        Check(nullable.Returns.Count == 1 && nullable.Returns[0] == null, "null array forwarded to pool return");
        var failurePool = new Pool<int>(new[] { 0, 0 }) { Failure = new ApplicationException("return failed") };
        var failed = new LoopedQueue<int>(failurePool);
        failed.Enqueue(42);
        var saved = ArrayOf(failed);
        failurePool.OnReturn = () =>
            Check(
                PoolOf(failed) == null && ReferenceEquals(ArrayOf(failed), saved),
                "pool consumed before callback; array retained during callback"
            );
        Throws<ApplicationException>(() => failed.Dispose());
        Check(
            PoolOf(failed) == null && ReferenceEquals(ArrayOf(failed), saved) && failed.Peek() == 42,
            "failed return retains usable storage"
        );
        failed.Dispose();
        Check(failurePool.Returns.Count == 1 && ArrayOf(failed) == null, "retry drops retained array without returning again");
        var covariant = new LoopedQueue<object>(new Pool<object>(new string[2]));
        Throws<ArrayTypeMismatchException>(() => covariant.Enqueue(new object()));
        Check(covariant.Size == 0, "covariant array store failure does not advance queue");
        covariant.Enqueue("valid");
        Sequence(covariant, new object[] { "valid" });
        Throws<ArrayTypeMismatchException>(() => covariant[0] = new object());
        Sequence(covariant, new object[] { "valid" });
        var reentrantPool = new Pool<int>(new int[1]);
        var reentrant = new LoopedQueue<int>(reentrantPool);
        reentrant.Enqueue(9);
        reentrantPool.OnReturn = () => reentrant.Dispose();
        reentrant.Dispose();
        Check(reentrantPool.Returns.Count == 1 && ArrayOf(reentrant) == null, "reentrant dispose consumes pool once");
    }

    static void Randomized<T>(Func<int, T> item)
    {
        var random = new Random(74021);
        var q = new LoopedQueue<T>(7);
        var expected = new List<T>();
        for (int step = 0; step < 500; step++)
        {
            switch (random.Next(5))
            {
                case 0:
                    if (expected.Count < 7)
                    {
                        T value = item(step);
                        q.Enqueue(value);
                        expected.Add(value);
                    }
                    break;
                case 1:
                    if (expected.Count > 0)
                    {
                        Check(EqualityComparer<T>.Default.Equals(q.Dequeue(), expected[0]), "random dequeue");
                        expected.RemoveAt(0);
                    }
                    break;
                case 2:
                    int count = random.Next(expected.Count + 1);
                    q.RemoveValues(count);
                    expected.RemoveRange(0, count);
                    break;
                case 3:
                    if (expected.Count > 0)
                    {
                        int index = random.Next(expected.Count);
                        T value = item(-step);
                        q[index] = value;
                        expected[index] = value;
                    }
                    break;
                case 4:
                    if (step % 17 == 0)
                    {
                        q.Clear();
                        expected.Clear();
                    }
                    break;
            }
            Sequence(q, expected);
            Check(q.ReservedSize == 7, "random capacity unchanged");
        }
        q.Clear();
        Check(ArrayOf(q).All(x => EqualityComparer<T>.Default.Equals(x, default)), "random clear storage");
    }

    static void Main()
    {
        Wrapped();
        Boundaries();
        Lists();
        Pools();
        Randomized(x => x);
        Randomized(x => "ref" + x);
        Randomized(x => new Value { Number = x, Reference = "nested" + x });
        Console.WriteLine($"LOOPED_QUEUE_MANAGED_OK checks={checks}");
    }

    struct Value : IEquatable<Value>
    {
        public int Number;
        public string Reference;

        public bool Equals(Value other) => Number == other.Number && Reference == other.Reference;
    }

    sealed class Pool<T> : ObjectPool<T[]>
    {
        readonly T[] value;
        public int Gets;
        public readonly List<T[]> Returns = new();
        public Exception Failure;
        public Action OnReturn;

        public Pool(T[] value)
        {
            this.value = value;
        }

        public override T[] Get()
        {
            Gets++;
            return value;
        }

        public override void Return(T[] value)
        {
            Returns.Add(value);
            OnReturn?.Invoke();
            if (Failure != null)
                throw Failure;
        }
    }

    sealed class TracingList<T> : IList<T>
    {
        readonly T[] values;
        public readonly List<string> Trace = new();
        public int? InitialCount;
        int reads;

        public TracingList(T[] values)
        {
            this.values = values;
        }

        public int Count
        {
            get
            {
                Trace.Add("count");
                return reads++ == 0 && InitialCount.HasValue ? InitialCount.Value : values.Length;
            }
        }
        public T this[int index]
        {
            get
            {
                Trace.Add("get" + index);
                return values[index];
            }
            set => throw new NotSupportedException();
        }
        public bool IsReadOnly => true;

        public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)values).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public int IndexOf(T value) => Array.IndexOf(values, value);

        public bool Contains(T value) => IndexOf(value) >= 0;

        public void CopyTo(T[] target, int index) => values.CopyTo(target, index);

        public void Add(T value) => throw new NotSupportedException();

        public void Clear() => throw new NotSupportedException();

        public bool Remove(T value) => throw new NotSupportedException();

        public void RemoveAt(int index) => throw new NotSupportedException();

        public void Insert(int index, T value) => throw new NotSupportedException();
    }
}
