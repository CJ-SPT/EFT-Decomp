// Explicit external Unity allocation, array and memory boundaries. No native code executes.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal static unsafe class FixtureLog
{
    internal sealed class Allocation
    {
        public nint Base;
        public nint Pointer;
        public long Size;
        public int Alignment;
        public int Allocator;
        public bool Freed;
    }

    public static readonly List<string> Events = new List<string>();
    public static readonly List<Allocation> Allocations = new List<Allocation>();
    public static bool ReverseChunks;
    public static bool ReturnNull;
    public static bool RecordMemoryOnly;
    public static int FailAllocation;
    public static int FailMemory;
    public static int FailFree;
    public static int AllocationCalls;
    public static int MemoryCalls;
    public static int FreeCalls;

    public static void Record(string message) => Events.Add(message);

    public static void* Allocate(long size, int alignment, Unity.Collections.Allocator allocator)
    {
        AllocationCalls++;
        Record($"allocate:{size}:{alignment}:{allocator}");
        if (AllocationCalls == FailAllocation)
        {
            throw new FixtureException("allocation");
        }
        if (ReturnNull)
        {
            return null;
        }
        if (size < 0 || size > 16 * 1024 * 1024)
        {
            throw new FixtureException("allocation-size");
        }
        nint raw = Marshal.AllocHGlobal(checked((int)size + alignment + 64));
        nint pointer = (raw + alignment - 1) & ~(nint)(alignment - 1);
        Allocations.Add(
            new Allocation
            {
                Base = raw,
                Pointer = pointer,
                Size = size,
                Alignment = alignment,
                Allocator = (int)allocator,
            }
        );
        new Span<byte>((void*)pointer, checked((int)size)).Fill(0xCD);
        return (void*)pointer;
    }

    public static void Free(void* pointer, Unity.Collections.Allocator allocator)
    {
        FreeCalls++;
        Record("free:" + (nint)pointer + ":" + allocator);
        if (FreeCalls == FailFree)
        {
            throw new FixtureException("free");
        }
        if (pointer == null)
        {
            return;
        }
        Allocation allocation = Allocations.Find(a => a.Pointer == (nint)pointer && !a.Freed);
        if (allocation == null)
        {
            throw new FixtureException("invalid-free");
        }
        if (allocation.Allocator != (int)allocator)
        {
            throw new FixtureException("allocator");
        }
        allocation.Freed = true;
    }

    public static void Memory(string name, void* destination, void* source, long size)
    {
        MemoryCalls++;
        Record($"{name}:{(nint)destination}:{(nint)source}:{size}");
        if (MemoryCalls == FailMemory)
        {
            throw new FixtureException("memory");
        }
    }

    public static void Reset()
    {
        Events.Clear();
        ReturnNull = ReverseChunks = RecordMemoryOnly = false;
        FailAllocation = FailMemory = FailFree = 0;
        AllocationCalls = MemoryCalls = FreeCalls = 0;
    }

    public static void Release()
    {
        foreach (Allocation allocation in Allocations)
        {
            Marshal.FreeHGlobal(allocation.Base);
        }
        Allocations.Clear();
        Reset();
    }
}

internal sealed class FixtureException : Exception
{
    public FixtureException(string message)
        : base(message) { }
}

namespace Unity.Collections
{
    public enum Allocator
    {
        Invalid,
        None,
        Temp,
        TempJob,
        Persistent,
    }

    public enum NativeArrayOptions
    {
        UninitializedMemory,
        ClearMemory,
    }

    public sealed class ReadOnlyAttribute : Attribute { }

    // Deliberate 16-byte fixture layout: pointer, length, allocator. The recovered
    // storage structs' native field offsets are checked against this boundary.
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct NativeArray<T>
        where T : struct
    {
        private void* _pointer;
        private int _length;
        private Allocator _allocator;

        public NativeArray(int length, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory)
        {
            FixtureLog.Record($"array-new:{typeof(T).Name}:{length}:{allocator}:{options}");
            _length = length;
            _allocator = allocator;
            _pointer = FixtureLog.Allocate((long)length * Unsafe.SizeOf<T>(), typeof(T) == typeof(ulong) ? 8 : 4, allocator);
            if (options == NativeArrayOptions.ClearMemory)
            {
                Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemClear(_pointer, (long)length * Unsafe.SizeOf<T>());
            }
        }

        public NativeArray(T[] values)
            : this(values.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory)
        {
            for (int i = 0; i < values.Length; i++)
            {
                this[i] = values[i];
            }
        }

        public int Length => _length;
        public bool IsCreated => _pointer != null;
        public T this[int index]
        {
            get => Unsafe.Read<T>((byte*)_pointer + (long)index * Unsafe.SizeOf<T>());
            set => Unsafe.Write((byte*)_pointer + (long)index * Unsafe.SizeOf<T>(), value);
        }

        public void* GetUnsafePtr() => _pointer;

        public void* GetUnsafeReadOnlyPtr() => _pointer;

        public void Dispose()
        {
            FixtureLog.Record("array-dispose:" + typeof(T).Name + ":" + (nint)_pointer);
            FixtureLog.Free(_pointer, _allocator);
            _pointer = null;
            _allocator = Allocator.Invalid;
        }
    }

    public readonly struct NativeSlice<T>
        where T : struct
    {
        private readonly NativeArray<T> _array;
        private readonly int _start;
        public int Length { get; }

        public NativeSlice(NativeArray<T> array, int start, int length)
        {
            _array = array;
            _start = start;
            Length = length;
        }

        public T this[int index] => _array[_start + index];
    }
}

namespace Unity.Collections.LowLevel.Unsafe
{
    public sealed class NativeDisableUnsafePtrRestrictionAttribute : Attribute { }

    public static unsafe class UnsafeUtility
    {
        public static void* Malloc(long size, int alignment, Unity.Collections.Allocator allocator) =>
            FixtureLog.Allocate(size, alignment, allocator);

        public static void Free(void* pointer, Unity.Collections.Allocator allocator) => FixtureLog.Free(pointer, allocator);

        public static ref T AsRef<T>(void* pointer)
            where T : struct => ref System.Runtime.CompilerServices.Unsafe.AsRef<T>(pointer);

        public static void MemCpy(void* destination, void* source, long size)
        {
            FixtureLog.Memory("copy", destination, source, size);
            if (size < 0 || size > 16 * 1024 * 1024)
            {
                throw new FixtureException("copy-size");
            }
            if (size > 0)
            {
                Buffer.MemoryCopy(source, destination, size, size);
            }
        }

        public static void MemMove(void* destination, void* source, long size)
        {
            FixtureLog.Memory("move", destination, source, size);
            // Explicit argument-only mode for overflow cases outside host buffers.
            if (FixtureLog.RecordMemoryOnly)
            {
                return;
            }
            if (size < 0 || size > 16 * 1024 * 1024)
            {
                throw new FixtureException("move-size");
            }
            new ReadOnlySpan<byte>(source, (int)size).CopyTo(new Span<byte>(destination, (int)size));
        }

        public static void MemClear(void* destination, long size)
        {
            FixtureLog.Memory("clear", destination, null, size);
            new Span<byte>(destination, checked((int)size)).Clear();
        }

        public static void MemCpyReplicate(void* destination, void* source, int size, int count)
        {
            FixtureLog.Memory("replicate", destination, source, count);
            if (count < 0 || count > 1024 * 1024)
            {
                throw new FixtureException("replicate-count");
            }
            for (int i = 0; i < count; i++)
            {
                Buffer.MemoryCopy(source, (byte*)destination + (long)i * size, size, size);
            }
        }
    }
}
