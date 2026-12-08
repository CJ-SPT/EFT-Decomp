using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RenderStackStructure.Core.Collections;
using Unity.Collections;
using UnityEngine;

internal static class Program
{
    [StructLayout(LayoutKind.Sequential, Size = 16)]
    private struct Value16
    {
        public int Value;
    }

    [StructLayout(LayoutKind.Sequential, Size = 48)]
    private struct Value48
    {
        public int Value;
    }

    [StructLayout(LayoutKind.Sequential, Size = 64)]
    private struct Value64
    {
        public int Value;
    }

    [StructLayout(LayoutKind.Sequential, Size = 76)]
    private struct Value76
    {
        public int Value;
    }

    [StructLayout(LayoutKind.Sequential, Size = 128)]
    private struct Value128
    {
        public int Value;
    }

    private struct WithReference
    {
        public object Reference;
        public int Value;
    }

    private static int _checks;

    private static void Check(bool value, string label)
    {
        _checks++;
        if (!value)
            throw new Exception(label + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static E Throws<E>(Action action, string label)
        where E : Exception
    {
        try
        {
            action();
        }
        catch (E error)
        {
            _checks++;
            return error;
        }
        throw new Exception("missing " + typeof(E).Name + ": " + label);
    }

    private static V Field<V>(object target, string field) =>
        (V)target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);

    private static object Call(object target, string name, params object[] args)
    {
        try
        {
            return target
                .GetType()
                .GetMethod(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Invoke(target, args);
        }
        catch (TargetInvocationException error) when (error.InnerException != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw();
            throw;
        }
    }

    private static T Value<T>(byte seed)
        where T : struct
    {
        T[] value = new T[1];
        Span<byte> bytes = MemoryMarshal.AsBytes(value.AsSpan());
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = unchecked((byte)(seed + i));
        return value[0];
    }

    private static bool Equal<T>(T a, T b)
        where T : struct => MemoryMarshal.AsBytes(new[] { a }.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(new[] { b }.AsSpan()));

    private static void Dirty<T>(GraphicsList<T> list, bool expected, int start, int count)
        where T : struct
    {
        Check(list.IsChanged(out int actualStart, out int actualCount) == expected, "dirty status");
        Check(actualStart == start && actualCount == count, "dirty outputs");
    }

    private static void Generic<T>()
        where T : struct
    {
        RuntimeHelpers.RunClassConstructor(typeof(GraphicsList<T>).TypeHandle);
        int stride = (int)typeof(GraphicsList<T>).GetField("_stride", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        Check(stride == Unsafe.SizeOf<T>(), "generic stride");
        int sizeCalls = Boundary.Calls.Count(c => c == "sizeof:" + typeof(T).FullName);
        RuntimeHelpers.RunClassConstructor(typeof(GraphicsList<T>).TypeHandle);
        Check(Boundary.Calls.Count(c => c == "sizeof:" + typeof(T).FullName) == sizeCalls, "static stride initialized once per T");
        foreach (int initial in new[] { 0, 1, 2, 3, 7, 8, 9, 63, 64, 65, 129 })
        {
            using GraphicsList<T> list = new GraphicsList<T>(initial, GraphicsBuffer.Target.Structured);
            int expected = 0;
            if (initial != 0)
            {
                expected = 1;
                while (expected < initial)
                    expected *= 2;
            }
            Check(
                list.Capacity == expected && list.GpuCapacity == 0 && list.Count == 0 && list.Buffer == null,
                "power-of-two construction"
            );
            Check(list.Target == GraphicsBuffer.Target.Structured, "retained target");
        }
        foreach (int step in new[] { 1, 3, 7, 16 })
        {
            foreach (int initial in new[] { 0, 1, 2, 3, 7, 17, 32 })
            {
                using GraphicsList<T> list = new GraphicsList<T>(initial, GraphicsBuffer.Target.Raw, step);
                int expected = Math.Max(step, ((initial + step - 1) / step) * step);
                Check(list.Capacity == expected && list.Target == GraphicsBuffer.Target.Raw, "capacity-step construction");
            }
        }
        Check(
            Throws<ArgumentOutOfRangeException>(() => new GraphicsList<T>(-1, GraphicsBuffer.Target.Raw, -1), "constructor order").ParamName
                == "initialCapacity",
            "initial validation first"
        );
        Check(
            Throws<ArgumentOutOfRangeException>(() => new GraphicsList<T>(1, GraphicsBuffer.Target.Raw, -1), "negative step").ParamName
                == "capacityStep",
            "step parameter"
        );
        Throws<OverflowException>(() => new GraphicsList<T>(int.MaxValue, GraphicsBuffer.Target.Raw), "power-of-two wraps negative");
        using (GraphicsList<T> list = new GraphicsList<T>(2, GraphicsBuffer.Target.Structured))
        {
            Check(list.AsReadOnlySpan().Length == 2, "read-only span returns capacity");
            Dirty(list, false, -1, 0);
            Check(!list.UpdateIfNeeded(out bool changed) && !changed && list.Buffer == null, "empty update skips buffer creation");
            T first = Value<T>(5),
                second = Value<T>(31),
                third = Value<T>(67);
            Check(list.Add(in first) && list.Add(in second), "append success");
            Dirty(list, true, 0, 2);
            Check(list.UpdateIfNeeded(out changed) && changed, "first upload creates buffer");
            GraphicsBuffer buffer = list.Buffer;
            Check(
                buffer.Capacity == 2
                    && buffer.Stride == stride
                    && buffer.ManagedStart == 0
                    && buffer.BufferStart == 0
                    && buffer.UploadCount == 2,
                "upload arguments"
            );
            Check(Equal(((T[])buffer.Uploaded)[0], first) && Equal(((T[])buffer.Uploaded)[1], second), "upload exact generic bits");
            Dirty(list, false, -1, 0);
            Check(!list.UpdateIfNeeded(out changed) && !changed && buffer.Uploads == 1, "unchanged no upload");
            ref T alias = ref list.GetRef(0);
            alias = third;
            Check(Equal(list[0], third), "ref aliases backing array");
            Dirty(list, true, 0, 1);
            Check(list.UpdateIfNeeded(out changed) && !changed && list.Buffer == buffer, "partial upload retains buffer");
            Span<T> old = list.AsSpan();
            Check(old.Length == list.Capacity, "writable full span returns capacity");
            list.Add(in old[0]);
            Check(list.Capacity == 4 && list.Count == 3 && Equal(list[2], third), "aliased append survives backing resize");
            old[0] = first;
            Check(Equal(list[0], third), "old span remains attached to old allocation");
            Check(list.UpdateIfNeeded(out changed) && changed && buffer.Disposed, "growth disposes and replaces GPU buffer");
            Check(list.GpuCapacity == 4 && list.Buffer.UploadCount == 3, "growth uploads only logical records");
            list[3] = first;
            Dirty(list, false, 3, 0);
            Check(!list.UpdateIfNeeded(), "outside-count mutation ignored at upload");
            Check(Equal(list.AsReadOnlySpan(3, 1)[0], first), "capacity permits spare-slot access");
            Dirty(list, false, -1, 0);
            Span<T> empty = list.AsSpan(2, 0);
            Check(empty.Length == 0, "empty writable span");
            Dirty(list, true, 1, 2);
            list.UpdateIfNeeded();
            int count = list.Count;
            Check(list.RemoveAt(count - 1) && list.Count == count - 1, "remove last");
            Dirty(list, false, -1, 0);
            Check(Equal(list.AsReadOnlySpan()[count - 1], third), "remove last retains stale data");
            Check(list.RemoveAt(0), "remove middle swaps final record");
            Check(Equal(list[0], second), "swap-removal value");
            Dirty(list, true, 0, 1);
            list.Clear();
            Dirty(list, false, -1, 0);
            Check(list.Count == 0 && list.Capacity == 4 && list.Buffer != null, "clear keeps storage");
            Check(
                list.AsSpan().Length == 4 && Field<int>(list, "_changedStart") == -1 && Field<int>(list, "_changedEnd") == 0,
                "empty full span dirty quirk"
            );
            Call(list, "ResetChangeTracking");
            Throws<IndexOutOfRangeException>(() => list[-3] = first, "setter array bounds");
            Check(Field<int>(list, "_changedStart") == -3, "setter dirties before bounds failure");
            Call(list, "ResetChangeTracking");
            Throws<IndexOutOfRangeException>(() => list.GetRef(8), "ref array bounds");
            Check(Field<int>(list, "_changedStart") == 8, "ref dirties before failure");
            Call(list, "ResetChangeTracking");
            Throws<ArgumentOutOfRangeException>(() => list.AsSpan(9, -1), "span bounds");
            Check(
                Field<int>(list, "_changedStart") == 7 && Field<int>(list, "_changedEnd") == 9,
                "span marks both endpoints before failure"
            );
            Call(list, "ResetChangeTracking");
            Throws<ArgumentOutOfRangeException>(() => list.AsReadOnlySpan(9, -1), "readonly span bounds");
            Dirty(list, false, -1, 0);
            Check(!list.RemoveAt(0), "remove count rejected");
            Check(list.RemoveAt(-1) && list.Count == -1, "empty negative final index decrements count");
            Check(!list.UpdateIfNeeded(out changed) && !changed, "negative count with existing GPU buffer yields no upload");
            list.Clear();
        }
        Boundary.Reset();
    }

    private static void ListFailures()
    {
        GraphicsList<int> list = new GraphicsList<int>(1, GraphicsBuffer.Target.Structured);
        list.Add(1);
        bool changed = true;
        Boundary.Callback = c =>
        {
            if (c.StartsWith("buffer.new:"))
                throw new BoundaryFailure();
        };
        Throws<BoundaryFailure>(() => list.UpdateIfNeeded(out changed), "GPU creation failure");
        Check(!changed && list.GpuCapacity == 1 && list.Buffer == null, "capacity committed before creation, output remains false");
        Dirty(list, true, 0, 1);
        Boundary.Reset();
        list.UpdateIfNeeded();
        GraphicsBuffer old = list.Buffer;
        list.Add(2);
        Boundary.Callback = c =>
        {
            if (c == "buffer.dispose:" + old.Id)
                throw new BoundaryFailure();
        };
        Throws<BoundaryFailure>(() => list.UpdateIfNeeded(out changed), "GPU old disposal failure");
        Check(list.Buffer == old && list.GpuCapacity == 1 && !changed, "failed disposal prevents capacity publication");
        Boundary.Reset();
        Boundary.Callback = c =>
        {
            if (c.StartsWith("buffer.new:"))
                throw new BoundaryFailure();
        };
        Throws<BoundaryFailure>(() => list.UpdateIfNeeded(out changed), "replacement creation failure");
        Check(
            old.Disposed && list.Buffer == old && list.GpuCapacity == 2 && !changed,
            "failed creation leaves disposed old buffer reference"
        );
        Boundary.Reset();
        // The native capacity test now regards the disposed old buffer as large
        // enough and attempts upload; the fixture records this caller behavior.
        Boundary.Callback = c =>
        {
            if (c.StartsWith("buffer.upload:"))
                throw new BoundaryFailure();
        };
        Throws<BoundaryFailure>(() => list.UpdateIfNeeded(out changed), "upload failure");
        Check(!changed && list.Buffer == old, "no replacement retry after capacity publication");
        Dirty(list, true, 1, 1);
        Boundary.Reset();
        list.Dispose();
        Check(
            list.Count == 0 && list.Capacity == 0 && list.GpuCapacity == 0 && list.Buffer == null,
            "dispose clears list after successful buffer disposal"
        );
        int calls = Boundary.Calls.Count;
        list.Dispose();
        Check(Boundary.Calls.Count == calls, "dispose idempotency");
        Check(
            Throws<ObjectDisposedException>(() => Call(list, "ThrowIfDisposed"), "debug helper body").ObjectName == "GraphicsList",
            "disposed helper name"
        );
        Call(list, "DebugCheckIndex", -1, 0, "index");
        Check(true, "debug index permits negative values");
        Check(
            Throws<ArgumentOutOfRangeException>(() => Call(list, "DebugCheckIndex", 2, 2, "custom"), "debug upper bound").ParamName
                == "custom",
            "debug parameter name"
        );
        list = new GraphicsList<int>(4, GraphicsBuffer.Target.Raw, 3);
        Throws<ArgumentOutOfRangeException>(() => list.AsSpan(int.MaxValue, 2), "span endpoint integer wrap");
        Check(
            Field<int>(list, "_changedStart") == int.MinValue && Field<int>(list, "_changedEnd") == int.MaxValue,
            "wrapped endpoint retained before bounds failure"
        );
        Call(list, "ResetChangeTracking");
        foreach (int required in new[] { int.MinValue, -17, -1, 0, 1, 2, 3, 4, 16, int.MaxValue })
        {
            int before = unchecked(required - 1);
            int rounded = unchecked(before - before % 3 + 3);
            Check((int)Call(list, "RoundCapacity", required) == Math.Max(3, rounded), "native signed remainder rounding");
        }
        list.Add(9);
        list.UpdateIfNeeded();
        GraphicsBuffer failed = list.Buffer;
        Boundary.Reset();
        Boundary.Callback = c =>
        {
            if (c.StartsWith("buffer.dispose:"))
                throw new BoundaryFailure();
        };
        Throws<BoundaryFailure>(list.Dispose, "dispose failure");
        Check(
            Field<bool>(list, "_disposed") && list.Count == 1 && list.Buffer == failed && list.Capacity == 6,
            "disposed flag precedes failed cleanup"
        );
        Boundary.Reset();
        list.Dispose();
        Check(Boundary.Calls.Count == 0, "failed disposal never retries");
        GraphicsList<WithReference> references = new GraphicsList<WithReference>(1, GraphicsBuffer.Target.Structured);
        object identity = new object();
        references.Add(new WithReference { Reference = identity, Value = 12 });
        references.Add(in references.GetRef(0));
        Check(
            ReferenceEquals(references[1].Reference, identity) && references[1].Value == 12,
            "struct reference identity survives resize and aliased append"
        );
        references.Dispose();
        Boundary.Reset();
    }

    private static void NativeArrays<T>()
        where T : struct
    {
        NativeArray<T> array = default;
        NativeArrayUtils.EnsureCapacity(ref array, 0, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        Check(array.IsCreated && array.Length == 0, "uncreated zero requirement still allocates");
        NativeArrayUtils.Dispose(ref array);
        Check(!array.IsCreated && array.Length == 0, "utility dispose resets complete struct");
        Boundary.Reset();
        NativeArrayUtils.EnsureCapacity(ref array, 3, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        Check(array.Length == 3, "ensure allocates exact required, not NextCapacity");
        for (int i = 0; i < 3; i++)
            array[i] = Value<T>((byte)(i + 10));
        int previous = array.Id;
        Boundary.Reset();
        NativeArrayUtils.EnsureCapacity(ref array, -1, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        Check(array.Id == previous && !Boundary.Calls.Any(c => c.StartsWith("array.new:")), "created enough capacity skips resize");
        NativeArrayUtils.EnsureCapacity(ref array, 5, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
        Check(array.Length == 5 && array.Id != previous, "grow publishes new array");
        for (int i = 0; i < 3; i++)
            Check(Equal(array[i], Value<T>((byte)(i + 10))), "grow retains old values");
        Check(
            Boundary.Calls.FindIndex(c => c.StartsWith("array.copy:")) < Boundary.Calls.FindIndex(c => c == "array.dispose:" + previous),
            "copy before dispose"
        );
        previous = array.Id;
        Boundary.Reset();
        NativeArrayUtils.Resize(ref array, 5, 100, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        Check(array.Id != previous && array.Length == 5, "resize same capacity still replaces");
        Check(Boundary.Calls.Single(c => c.StartsWith("array.copy:")).EndsWith(":5"), "copy count clamped to both lengths");
        Boundary.Reset();
        NativeArrayUtils.Resize(ref array, 2, 100, Allocator.Temp, NativeArrayOptions.ClearMemory);
        Check(array.Length == 2 && Equal(array[0], Value<T>(10)) && Equal(array[1], Value<T>(11)), "shrink clamps copies");
        Boundary.Reset();
        NativeArrayUtils.Resize(ref array, 4, -1, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        Check(!Boundary.Calls.Any(c => c.StartsWith("array.copy:")), "negative copy count skips copy but disposes");
        Boundary.Reset();
        NativeArrayUtils.Resize(ref array, 0, 8, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        Check(
            Boundary.Calls.Single(c => c.StartsWith("array.copy:")).EndsWith(":0"),
            "positive requested copy still dispatches zero after clamp"
        );
        NativeArrayUtils.Dispose(ref array);
        Boundary.Reset();
    }

    private static void ArrayFailures()
    {
        using (GraphicsList<int> defaults = new GraphicsList<int>())
        {
            Check(
                defaults.Capacity == 128 && defaults.Target == GraphicsBuffer.Target.Structured,
                "original metadata constructor defaults"
            );
        }
        NativeArray<int> defaultOptions = default;
        Boundary.Reset();
        NativeArrayUtils.EnsureCapacity(ref defaultOptions, 1, Allocator.Temp);
        Check(Boundary.Calls.Any(c => c == "array.new:Int32:1:Temp:UninitializedMemory"), "original EnsureCapacity options default");
        Boundary.Reset();
        NativeArrayUtils.Resize(ref defaultOptions, 2, 1, Allocator.Persistent);
        Check(Boundary.Calls.Any(c => c == "array.new:Int32:2:Persistent:UninitializedMemory"), "original Resize options default");
        NativeArrayUtils.Dispose(ref defaultOptions);
        Boundary.Reset();
        foreach (string fail in new[] { "array.new:", "array.copy:", "array.dispose:" })
        {
            NativeArray<int> array = new NativeArray<int>(3, Allocator.Persistent);
            array[0] = 123;
            int original = array.Id;
            Boundary.Reset();
            Boundary.Callback = c =>
            {
                if (c.StartsWith(fail))
                    throw new BoundaryFailure();
            };
            Throws<BoundaryFailure>(() => NativeArrayUtils.Resize(ref array, 7, 3, Allocator.Temp), "array replacement failure " + fail);
            Check(array.Id == original && array[0] == 123, "failed replacement remains unpublished " + fail);
            Check(
                !Boundary.Calls.Any(c => c.StartsWith("array.dispose:")) || fail == "array.dispose:",
                "no cleanup of replacement after copy/creation failure"
            );
            Boundary.Reset();
            NativeArrayUtils.Dispose(ref array);
        }
        NativeArray<int> failedDispose = new NativeArray<int>(1, Allocator.Temp);
        int id = failedDispose.Id;
        Boundary.Callback = c =>
        {
            if (c.StartsWith("array.dispose:"))
                throw new BoundaryFailure();
        };
        Throws<BoundaryFailure>(() => NativeArrayUtils.Dispose(ref failedDispose), "utility dispose failure");
        Check(failedDispose.Id == id, "failed dispose does not reset struct");
        Boundary.Reset();
        NativeArrayUtils.Dispose(ref failedDispose);
        NativeArray<int> empty = default;
        Throws<BoundaryFailure>(
            () => NativeArrayUtils.EnsureCapacity(ref empty, -5, Allocator.Temp),
            "uncreated negative requirement forwarded"
        );
        Check(!empty.IsCreated, "allocation failure leaves default array");
        foreach (int current in new[] { 0, 1, 2, 3, 7, 16, 1024 })
        {
            foreach (int minimum in new[] { 1, 2, 16, 31 })
            {
                foreach (int required in new[] { -1, 0, 1, 3, 17, 1001, 4097 })
                {
                    long expected = Math.Max(current, minimum);
                    while (expected < required)
                        expected *= 2;
                    Check(NativeArrayUtils.NextCapacity(current, required, minimum) == expected, "NextCapacity repeated doubling");
                }
            }
        }
        Check(NativeArrayUtils.NextCapacity(-20, -10, -3) == -3, "negative capacity direct return");
        Boundary.Reset();
    }

    private static int Main()
    {
        Generic<int>();
        Generic<Value16>();
        Generic<Value48>();
        Generic<Value64>();
        Generic<Value76>();
        Generic<Value128>();
        ListFailures();
        NativeArrays<byte>();
        NativeArrays<int>();
        NativeArrays<Value16>();
        NativeArrays<Value76>();
        ArrayFailures();
        Console.WriteLine("RENDERSTACK_GRAPHICS_LIST_OK checks=" + _checks);
        return 0;
    }
}
