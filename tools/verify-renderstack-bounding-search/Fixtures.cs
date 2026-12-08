// Explicit storage, Unity/Burst and scheduler fixtures for actual-source checks.
// These fixtures do not recover AabbStreams, SearchHits, native jobs or Burst.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

internal static class FixtureLog
{
    public static readonly List<string> Events = new List<string>();
    public static readonly List<IntPtr> Allocations = new List<IntPtr>();
    public static readonly List<GCHandle> Pins = new List<GCHandle>();
    public static bool ReverseChunks;

    public static void Record(string message) => Events.Add(message);

    public static unsafe IntPtr Allocate(int bytes)
    {
        IntPtr value = Marshal.AllocHGlobal(bytes);
        Allocations.Add(value);
        new Span<byte>((void*)value, bytes).Clear();
        return value;
    }

    public static void Release()
    {
        foreach (IntPtr value in Allocations)
        {
            Marshal.FreeHGlobal(value);
        }
        foreach (GCHandle pin in Pins)
        {
            if (pin.IsAllocated)
            {
                pin.Free();
            }
        }
        Allocations.Clear();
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
    }

    public static class math
    {
        public static int max(int a, int b) => a > b ? a : b;

        public static int min(int a, int b) => a < b ? a : b;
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

    public sealed class BurstDiscardAttribute : Attribute { }

    public readonly struct FunctionPointer<T>
    {
        public IntPtr Value { get; }

        public FunctionPointer(IntPtr value)
        {
            Value = value;
        }
    }

    public static class BurstCompiler
    {
        public static bool IsEnabled { get; set; }
        public static Func<Delegate, IntPtr> Compile;

        public static FunctionPointer<T> CompileFunctionPointer<T>(T method)
            where T : class
        {
            FixtureLog.Record("burst.compile:" + ((Delegate)(object)method).Method.Name);
            return new FunctionPointer<T>(Compile?.Invoke((Delegate)(object)method) ?? IntPtr.Zero);
        }
    }
}

namespace Unity.Burst.Intrinsics
{
    [StructLayout(LayoutKind.Sequential)]
    public struct v256
    {
        public float Float0,
            Float1,
            Float2,
            Float3,
            Float4,
            Float5,
            Float6,
            Float7;

        public v256(float value)
        {
            Float0 = Float1 = Float2 = Float3 = Float4 = Float5 = Float6 = Float7 = value;
        }
    }
}

namespace AOT
{
    public sealed class MonoPInvokeCallbackAttribute : Attribute
    {
        public MonoPInvokeCallbackAttribute(Type type) { }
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

    public struct NativeArray<T>
        where T : struct
    {
        private T[] _items;

        public NativeArray(T[] items)
        {
            _items = items;
        }

        public int Length => _items?.Length ?? 0;
        public T this[int index]
        {
            get => _items[index];
            set => _items[index] = value;
        }

        public unsafe void* GetUnsafePtr()
        {
            GCHandle pin = GCHandle.Alloc(_items, GCHandleType.Pinned);
            FixtureLog.Pins.Add(pin);
            return (void*)pin.AddrOfPinnedObject();
        }
    }

    public struct NativeSlice<T>
        where T : struct
    {
        private readonly NativeArray<T> _items;
        private readonly int _start;
        public int Length { get; }

        public NativeSlice(NativeArray<T> items, int start, int length)
        {
            _items = items;
            _start = start;
            Length = length;
        }

        public T this[int index] => _items[_start + index];
    }
}

namespace Unity.Collections.LowLevel.Unsafe
{
    public static class NativeArrayUnsafeUtility
    {
        public static unsafe void* GetUnsafeReadOnlyPtr<T>(this Unity.Collections.NativeArray<T> array)
            where T : struct => array.GetUnsafePtr();
    }
}

namespace Unity.Jobs
{
    public interface IJob
    {
        void Execute();
    }

    public interface IJobParallelFor
    {
        void Execute(int index);
    }

    internal sealed class PendingJob
    {
        public Action Work;
        public bool Finished;

        public void Complete()
        {
            if (!Finished)
            {
                Work();
                Finished = true;
            }
        }
    }

    public struct JobHandle
    {
        internal PendingJob Pending;

        public static JobHandle FromAction(Action work) => new JobHandle { Pending = new PendingJob { Work = work } };

        public void Complete() => Pending?.Complete();
    }

    public static class IJobExtensions
    {
        public static JobHandle Schedule<T>(this T job, JobHandle dependency)
            where T : struct, IJob
        {
            FixtureLog.Record("schedule-single:" + typeof(T).Name);
            return JobHandle.FromAction(() =>
            {
                dependency.Complete();
                job.Execute();
            });
        }
    }

    public static class IJobParallelForExtensions
    {
        public static JobHandle Schedule<T>(this T job, int length, int batchSize, JobHandle dependency)
            where T : struct, IJobParallelFor
        {
            FixtureLog.Record("schedule-parallel:" + typeof(T).Name + ":" + length + ":" + batchSize);
            return JobHandle.FromAction(() =>
            {
                dependency.Complete();
                for (int i = 0; i < length; i++)
                {
                    job.Execute(FixtureLog.ReverseChunks ? length - 1 - i : i);
                }
            });
        }
    }
}

namespace RenderStackStructure.Core.Collections
{
    using Unity.Collections;
    using Unity.Mathematics;

    internal unsafe struct AabbStreams : IDisposable
    {
        public const int MinX = 0,
            MinY = 1,
            MinZ = 2,
            MaxX = 3,
            MaxY = 4,
            MaxZ = 5;
        private float* _data;
        public int Stride { get; }

        public AabbStreams(int capacity, Allocator allocator, int extraStreams = 0)
        {
            Stride = unchecked(capacity + 15) & -16;
            FixtureLog.Record("streams-new:" + capacity + ":" + allocator + ":" + extraStreams);
            _data = (float*)FixtureLog.Allocate(checked(Stride * (6 + extraStreams) * sizeof(float)));
        }

        public float* Stream(int index) => _data + index * Stride;

        public void Write(int index, float3 min, float3 max)
        {
            Stream(0)[index] = min.x;
            Stream(1)[index] = min.y;
            Stream(2)[index] = min.z;
            Stream(3)[index] = max.x;
            Stream(4)[index] = max.y;
            Stream(5)[index] = max.z;
        }

        public void Move(int dst, int src)
        {
            for (int i = 0; i < 6; i++)
            {
                Stream(i)[dst] = Stream(i)[src];
            }
        }

        public void Fill(int start, int end, float min, float max)
        {
            FixtureLog.Record("streams-fill:" + start + ":" + end);
            for (int i = start; i < end; i++)
            {
                Write(i, new float3(min, min, min), new float3(max, max, max));
            }
        }

        public void CopyTo(AabbStreams dst, int count)
        {
            FixtureLog.Record("streams-copy:" + count);
            for (int stream = 0; stream < 6; stream++)
            {
                for (int i = 0; i < count; i++)
                {
                    dst.Stream(stream)[i] = Stream(stream)[i];
                }
            }
        }

        public void Dispose()
        {
            FixtureLog.Record("streams-dispose");
            _data = null;
        }
    }

    internal unsafe struct SearchHits : IDisposable
    {
        public struct Writer
        {
            public int* Indices,
                Count,
                FinishedChunks,
                ChunkCounts;
            public ulong* Lanes;
            public int ChunkSize;

            public void FinishChunk(int chunk, int chunkCount, int hits)
            {
                ChunkCounts[chunk] = hits;
                (*FinishedChunks)++;
                if (*FinishedChunks != chunkCount)
                {
                    return;
                }
                int total = 0;
                for (int i = 0; i < chunkCount; i++)
                {
                    for (int j = 0; j < ChunkCounts[i]; j++)
                    {
                        Indices[total + j] = Indices[i * ChunkSize + j];
                    }
                    total += ChunkCounts[i];
                }
                *Count = total;
            }
        }

        private readonly int _chunkSize;
        private NativeArray<int> _indices;
        private int* _indexPointer,
            _counters,
            _chunkCounts;

        public SearchHits(int capacity, int chunkSize, Allocator allocator)
        {
            FixtureLog.Record("hits-new:" + capacity + ":" + chunkSize + ":" + allocator);
            _chunkSize = chunkSize;
            _indices = new NativeArray<int>(new int[capacity + 4]);
            _indexPointer = (int*)_indices.GetUnsafePtr();
            _counters = (int*)FixtureLog.Allocate(2 * sizeof(int));
            _chunkCounts = (int*)FixtureLog.Allocate(((capacity + chunkSize - 1) / chunkSize) * sizeof(int));
        }

        public NativeArray<int> Indices => _indices;
        public int Count
        {
            get => _counters[0];
            set => _counters[0] = value;
        }
        public NativeSlice<int> Results => new NativeSlice<int>(_indices, 0, Count);

        public Writer GetWriter()
        {
            _counters[1] = 0;
            return new Writer
            {
                Indices = _indexPointer,
                Count = _counters,
                FinishedChunks = _counters + 1,
                ChunkCounts = _chunkCounts,
                Lanes = null,
                ChunkSize = _chunkSize,
            };
        }

        public void CopyTo(SearchHits dst)
        {
            FixtureLog.Record("hits-copy:" + Count);
            for (int i = 0; i < Count; i++)
            {
                dst._indices[i] = _indices[i];
            }
            dst.Count = Count;
        }

        public void Dispose()
        {
            FixtureLog.Record("hits-dispose");
            _indexPointer = _counters = _chunkCounts = null;
        }

        public static int Store4(int* indices, int count, int mask, int offset)
        {
            // Preserve the observed speculative writes, not just visible hits.
            indices[count] = offset;
            count += mask & 1;
            indices[count] = offset + 1;
            count += (mask >> 1) & 1;
            indices[count] = offset + 2;
            count += (mask >> 2) & 1;
            indices[count] = offset + 3;
            count += (mask >> 3) & 1;
            return count;
        }
    }

    internal unsafe delegate void RenderStackStructure_002ECore_002ECollections_002EWriteAll_00001A0C_0024PostfixBurstDelegate(
        in AabbStreams streams,
        FastBoundingSearch.Aabb* bounds,
        int count
    );
    internal unsafe delegate int RenderStackStructure_002ECore_002ECollections_002EQuery_00001A0D_0024PostfixBurstDelegate(
        in AabbStreams streams,
        in float3 point,
        int inverse,
        int start,
        int end,
        ulong* lanes,
        int* hits
    );
}
