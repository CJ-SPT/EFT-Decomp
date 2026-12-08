// Explicit dependency fixtures, not recovered Unity or volume-data implementations.
// NativeArray buffers use pinned managed arrays. Native sorting is replaced by
// .NET sorting only for finite total-order inputs; invalid comparer orders and
// invalid native buffer operations are outside this fixture's behavioral claims.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

internal static class FixtureLog
{
    public static readonly List<string> Events = new List<string>();
    public static Action<string> Before;
    public static int SortCalls;
    public static int JobCalls;
    public static readonly List<GCHandle> Pins = new List<GCHandle>();

    public static void Record(string name)
    {
        Events.Add(name);
        Before?.Invoke(name);
    }

    public static void FreePins()
    {
        foreach (GCHandle pin in Pins)
        {
            if (pin.IsAllocated)
            {
                pin.Free();
            }
        }
        Pins.Clear();
    }
}

namespace Unity.Mathematics
{
    public struct float3
    {
        public float x,
            y,
            z;

        public float3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static float3 operator +(float3 a, float b) => new float3(a.x + b, a.y + b, a.z + b);

        public static float3 operator -(float3 a, float b) => new float3(a.x - b, a.y - b, a.z - b);

        public static float3 operator *(float3 a, float3 b) => new float3(a.x * b.x, a.y * b.y, a.z * b.z);
    }

    public struct float4
    {
        public float x,
            y,
            z,
            w;

        public float4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }
    }

    public struct float4x4
    {
        public float4 c0,
            c1,
            c2,
            c3;

        public static float4x4 identity =>
            new float4x4
            {
                c0 = new float4(1, 0, 0, 0),
                c1 = new float4(0, 1, 0, 0),
                c2 = new float4(0, 0, 1, 0),
                c3 = new float4(0, 0, 0, 1),
            };
    }

    public static class math
    {
        private static float Max(float a, float b) => a > b ? a : b;

        private static float Min(float a, float b) => a < b ? a : b;

        public static float3 abs(float3 value) => new float3(MathF.Abs(value.x), MathF.Abs(value.y), MathF.Abs(value.z));

        public static float3 max(float3 value, float minimum) =>
            new float3(Max(value.x, minimum), Max(value.y, minimum), Max(value.z, minimum));

        public static float3 saturate(float3 value) =>
            new float3(Max(Min(value.x, 1), 0), Max(Min(value.y, 1), 0), Max(Min(value.z, 1), 0));

        public static int countbits(uint value) => BitOperations.PopCount(value);

        public static float3 transform(float4x4 matrix, float3 position) =>
            new float3(
                ((matrix.c1.x * position.y + matrix.c0.x * position.x) + matrix.c2.x * position.z) + matrix.c3.x,
                ((matrix.c1.y * position.y + matrix.c0.y * position.x) + matrix.c2.y * position.z) + matrix.c3.y,
                ((matrix.c1.z * position.y + matrix.c0.z * position.x) + matrix.c2.z * position.z) + matrix.c3.z
            );
    }
}

namespace Unity.Burst
{
    public enum FloatMode
    {
        Default,
        Strict,
        Deterministic,
        Fast,
    }

    public enum FloatPrecision
    {
        Standard,
        High,
        Medium,
        Low,
    }

    public enum OptimizeFor
    {
        Default,
        Performance,
        Size,
        FastCompilation,
        Balanced,
    }

    public sealed class BurstCompileAttribute : Attribute
    {
        public FloatMode FloatMode { get; set; }
        public FloatPrecision FloatPrecision { get; set; }
        public OptimizeFor OptimizeFor { get; set; }
    }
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

    internal sealed class ArrayStorage<T>
        where T : struct
    {
        public readonly T[] Items;
        public readonly GCHandle Pin;

        public ArrayStorage(T[] items)
        {
            Items = items;
            Pin = GCHandle.Alloc(items, GCHandleType.Pinned);
            FixtureLog.Pins.Add(Pin);
        }
    }

    public struct NativeArray<T>
        where T : struct
    {
        private ArrayStorage<T> _storage;

        public NativeArray(T[] items)
        {
            _storage = new ArrayStorage<T>(items);
        }

        public NativeArray(int length, Allocator allocator, NativeArrayOptions options)
        {
            FixtureLog.Record("array-new:" + typeof(T).Name + ":" + length + ":" + allocator + ":" + options);
            _storage = new ArrayStorage<T>(new T[length]);
        }

        public bool IsCreated => _storage != null;
        public int Length => _storage?.Items.Length ?? 0;
        internal IntPtr Pointer => _storage.Pin.AddrOfPinnedObject();
        public T this[int index]
        {
            get => _storage.Items[index];
            set => _storage.Items[index] = value;
        }
    }

    internal sealed class ListStorage<T>
        where T : struct
    {
        public readonly List<T> Items;

        public ListStorage(int capacity)
        {
            Items = new List<T>(capacity);
        }
    }

    public struct NativeList<T>
        where T : struct
    {
        private ListStorage<T> _storage;

        public NativeList(Allocator allocator)
            : this(1, allocator) { }

        public NativeList(int capacity, Allocator allocator)
        {
            FixtureLog.Record("list-new:" + typeof(T).Name + ":" + capacity + ":" + allocator);
            _storage = new ListStorage<T>(capacity);
        }

        public bool IsCreated => _storage != null;
        public int Length => _storage.Items.Count;
        public int Capacity
        {
            get => _storage.Items.Capacity;
            set
            {
                FixtureLog.Record("list-capacity:" + typeof(T).Name + ":" + value);
                _storage.Items.Capacity = value;
            }
        }
        public T this[int index]
        {
            get => _storage.Items[index];
            set => _storage.Items[index] = value;
        }

        public void Clear()
        {
            FixtureLog.Record("list-clear:" + typeof(T).Name);
            _storage.Items.Clear();
        }

        public void Resize(int length, NativeArrayOptions options)
        {
            FixtureLog.Record("list-resize:" + typeof(T).Name + ":" + length + ":" + options);
            if (length < _storage.Items.Count)
            {
                _storage.Items.RemoveRange(length, _storage.Items.Count - length);
            }
            while (_storage.Items.Count < length)
            {
                _storage.Items.Add(default);
            }
        }

        public void AddNoResize(T value)
        {
            FixtureLog.Record("list-add:" + typeof(T).Name);
            if (_storage.Items.Count >= _storage.Items.Capacity)
            {
                throw new InvalidOperationException("fixture capacity exhausted");
            }
            _storage.Items.Add(value);
        }

        public NativeArray<T> AsArray()
        {
            FixtureLog.Record("list-array:" + typeof(T).Name);
            return new NativeArray<T>(_storage.Items.ToArray());
        }

        public void Dispose()
        {
            FixtureLog.Record("list-dispose:" + typeof(T).Name);
            _storage = null;
        }
    }

    public static unsafe class NativeSortExtension
    {
        public static void Sort<T, U>(T* data, int length, U comparer)
            where T : unmanaged
            where U : IComparer<T>
        {
            FixtureLog.SortCalls++;
            new Span<T>(data, length).Sort(comparer);
        }
    }
}

namespace Unity.Collections.LowLevel.Unsafe
{
    public static class NativeArrayUnsafeUtility
    {
        public static unsafe void* GetUnsafePtr<T>(this Unity.Collections.NativeArray<T> array)
            where T : struct => (void*)array.Pointer;
    }
}

namespace Unity.Jobs
{
    public interface IJob
    {
        void Execute();
    }

    public static class IJobExtensions
    {
        public static void Run<T>(this T job)
            where T : struct, IJob
        {
            FixtureLog.JobCalls++;
            job.Execute();
        }
    }
}

namespace RenderStackStructure.Core.Collections
{
    using Unity.Collections;
    using Unity.Mathematics;

    internal sealed class FastBoundingSearch
    {
        public struct Aabb
        {
            public float3 Min,
                Max;
        }
    }

    internal static class NativeArrayUtils
    {
        public static void Resize<T>(ref NativeArray<T> array, int capacity, int copyCount, Allocator allocator, NativeArrayOptions options)
            where T : struct
        {
            FixtureLog.Record("array-resize:" + typeof(T).Name + ":" + capacity + ":" + copyCount + ":" + allocator + ":" + options);
            NativeArray<T> result = new NativeArray<T>(capacity, allocator, options);
            for (int i = 0; i < copyCount; i++)
            {
                result[i] = array[i];
            }
            array = result;
        }

        public static void Dispose<T>(ref NativeArray<T> array)
            where T : struct
        {
            FixtureLog.Record("array-dispose:" + typeof(T).Name);
            array = default;
        }
    }
}

namespace RenderStackStructure.Volumes
{
    using RenderStackStructure.Core.Collections;
    using Unity.Collections;
    using Unity.Mathematics;

    internal sealed class RenderStackPlayerVolume
    {
        public float Weight;
    }

    internal sealed class VolumePropertySet
    {
        public readonly struct Range
        {
            public readonly int Start,
                Count;

            public Range(int start, int count)
            {
                Start = start;
                Count = count;
            }
        }

        public readonly struct PlayerRange
        {
            public readonly RenderStackPlayerVolume Volume;
            public readonly Range Range;

            public PlayerRange(RenderStackPlayerVolume volume, Range range)
            {
                Volume = volume;
                Range = range;
            }
        }

        public struct PropertyData
        {
            public int StateIndex;
            public uint SetMask,
                AddMask,
                DiscreteMask;
        }

        public Range GlobalRange;
        public int FieldCount;
        public NativeArray<PropertyData> Data;
    }

    internal sealed class VolumeSpatialData
    {
        public struct VolumeData
        {
            public int PropertyStart,
                PropertyCount,
                ZoneStart,
                ZoneCount,
                Priority;
        }

        public struct ZoneData
        {
            public float4x4 WorldToLocal;
            public float4 BottomOpacity,
                TopOpacity;
            public float3 Scale;
            public float WorldVolume,
                InvBlendDistanceSq;
            public int VolumeIndex,
                ZoneIndex;
            public byte AllOpaque;
        }

        public NativeArray<int> Hits;
        public NativeArray<VolumeData> Volumes;
        public NativeArray<ZoneData> Zones;
        public NativeArray<FastBoundingSearch.Aabb> ZoneBounds;
    }
}
