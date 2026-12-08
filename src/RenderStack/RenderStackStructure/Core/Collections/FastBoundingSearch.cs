// MIXED GAME SOURCE. Reviewed native-backed bounding search and explicit unresolved intrinsic helpers.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AOT;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003D9")]
[BurstCompile]
public sealed class FastBoundingSearch : IDisposable
{
    [Token(Token = "0x20003DA")]
    public struct Aabb
    {
        [Token(Token = "0x400193E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float3 Min;

        [Token(Token = "0x400193F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float3 Max;
    }

    [Token(Token = "0x20003DB")]
    private readonly struct WideAxis
    {
        [Token(Token = "0x4001940")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly unsafe float* _min;

        [Token(Token = "0x4001941")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private readonly unsafe float* _max;

        [Token(Token = "0x4001942")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly v256 _point;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001A22")]
        [Address(RVA = "0x4A8AF70", Offset = "0x4A89970", VA = "0x184A8AF70")]
        public unsafe WideAxis(float* min, float* max, float point)
        {
            // Reimplemented token=0x06001A22 nativeRVA=0x4A8AF70.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            _min = min;
            _max = max;
            _point = new v256(point);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001A23")]
        [Address(RVA = "0x376F790", Offset = "0x376E190", VA = "0x18376F790")]
        public v256 Inside(int offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A23 token=0x6001A23 RVA=0x376F790");
        }
    }

    [Token(Token = "0x20003DC")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct QueryJob : IJob
    {
        [Token(Token = "0x4001943")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AabbStreams Bounds;

        [Token(Token = "0x4001944")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float3 Point;

        [Token(Token = "0x4001945")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public int InverseMask;

        [Token(Token = "0x4001946")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int GroupCount;

        [Token(Token = "0x4001947")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SearchHits.Writer Hits;

        [Token(Token = "0x6001A24")]
        [Address(RVA = "0x4A8AFA0", Offset = "0x4A899A0", VA = "0x184A8AFA0", Slot = "4")]
        public unsafe void Execute()
        {
            // Reimplemented token=0x06001A24 nativeRVA=0x4A8AFA0.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            *Hits.Count = Query(in Bounds, in Point, InverseMask, 0, GroupCount, Hits.Lanes, Hits.Indices);
        }
    }

    [Token(Token = "0x20003DD")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct ChunkJob : IJobParallelFor
    {
        [Token(Token = "0x4001948")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AabbStreams Bounds;

        [Token(Token = "0x4001949")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float3 Point;

        [Token(Token = "0x400194A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public int InverseMask;

        [Token(Token = "0x400194B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int GroupCount;

        [Token(Token = "0x400194C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public int ChunkCount;

        [Token(Token = "0x400194D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SearchHits.Writer Hits;

        [Token(Token = "0x6001A25")]
        [Address(RVA = "0x4A8AFF0", Offset = "0x4A899F0", VA = "0x184A8AFF0", Slot = "4")]
        public unsafe void Execute(int chunk)
        {
            // Reimplemented token=0x06001A25 nativeRVA=0x4A8AFF0.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            int start = unchecked(chunk * (PARALLEL_CHUNK_SIZE / 8));
            int end = math.min(unchecked(start + PARALLEL_CHUNK_SIZE / 8), GroupCount);
            int count = Query(in Bounds, in Point, InverseMask, start, end, Hits.Lanes, Hits.Indices + unchecked(start * 8));
            Hits.FinishChunk(chunk, ChunkCount, count);
        }
    }

    // Runtime declarations: C# readonly inputs gain modreqs and repeat in APM EndInvoke.
    // Original/runtime signatures remain separately retained in evidence/renderstack-bounding-burst-recovery.json; no APM recovery claim.
    [Token(Token = "0x20003DE")]
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void WriteAll_00001A0C_0024PostfixBurstDelegate(in AabbStreams streams, Aabb* bounds, int count);

    [Token(Token = "0x20003DF")]
    internal static class WriteAll_00001A0C_0024BurstDirectCall
    {
        [Token(Token = "0x400194E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static IntPtr Pointer;

        [Token(Token = "0x6001A2A")]
        [Address(RVA = "0x4A8B220", Offset = "0x4A89C20", VA = "0x184A8B220")]
        [BurstDiscard]
        private static unsafe void GetFunctionPointerDiscard(ref IntPtr P_0)
        {
            // Reimplemented token=0x06001A2A; native variants in evidence/renderstack-bounding-burst-native.json.
            // Evidence: evidence/renderstack-bounding-burst-recovery.json.
            if (Pointer == IntPtr.Zero)
            {
                Pointer = BurstCompiler.CompileFunctionPointer(new WriteAll_00001A0C_0024PostfixBurstDelegate(WriteAll)).Value;
            }
            P_0 = Pointer;
        }

        [Token(Token = "0x6001A2B")]
        [Address(RVA = "0x4A8B3F0", Offset = "0x4A89DF0", VA = "0x184A8B3F0")]
        private static IntPtr GetFunctionPointer()
        {
            // Reimplemented token=0x06001A2B; native variants in evidence/renderstack-bounding-burst-native.json.
            // Evidence: evidence/renderstack-bounding-burst-recovery.json.
            IntPtr pointer = IntPtr.Zero;
            GetFunctionPointerDiscard(ref pointer);
            return pointer;
        }

        [Token(Token = "0x6001A2C")]
        [Address(RVA = "0x4A8B420", Offset = "0x4A89E20", VA = "0x184A8B420")]
        public static unsafe void Invoke(in AabbStreams streams, Aabb* bounds, int count)
        {
            // Reimplemented token=0x06001A2C nativeRVA=0x4A8B420.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            if (BurstCompiler.IsEnabled)
            {
                IntPtr pointer = GetFunctionPointer();
                if (pointer != IntPtr.Zero)
                {
                    ((delegate* unmanaged[Cdecl]<in AabbStreams, Aabb*, int, void>)pointer)(in streams, bounds, count);
                    return;
                }
            }
            WriteAll_0024BurstManaged(in streams, bounds, count);
        }
    }

    // Runtime declarations: C# readonly inputs gain modreqs and repeat in APM EndInvoke.
    // Original/runtime signatures remain separately retained in evidence/renderstack-bounding-burst-recovery.json; no APM recovery claim.
    [Token(Token = "0x20003E0")]
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate int Query_00001A0D_0024PostfixBurstDelegate(
        in AabbStreams bounds,
        in float3 point,
        int inverseMask,
        int start,
        int end,
        ulong* lanes,
        int* hits
    );

    [Token(Token = "0x20003E1")]
    internal static class Query_00001A0D_0024BurstDirectCall
    {
        [Token(Token = "0x400194F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static IntPtr Pointer;

        [Token(Token = "0x6001A31")]
        [Address(RVA = "0x4A8B7D0", Offset = "0x4A8A1D0", VA = "0x184A8B7D0")]
        [BurstDiscard]
        private static unsafe void GetFunctionPointerDiscard(ref IntPtr P_0)
        {
            // Reimplemented token=0x06001A31; native variants in evidence/renderstack-bounding-burst-native.json.
            // Evidence: evidence/renderstack-bounding-burst-recovery.json.
            if (Pointer == IntPtr.Zero)
            {
                Pointer = BurstCompiler.CompileFunctionPointer(new Query_00001A0D_0024PostfixBurstDelegate(Query)).Value;
            }
            P_0 = Pointer;
        }

        [Token(Token = "0x6001A32")]
        [Address(RVA = "0x4A8B9A0", Offset = "0x4A8A3A0", VA = "0x184A8B9A0")]
        private static IntPtr GetFunctionPointer()
        {
            // Reimplemented token=0x06001A32; native variants in evidence/renderstack-bounding-burst-native.json.
            // Evidence: evidence/renderstack-bounding-burst-recovery.json.
            IntPtr pointer = IntPtr.Zero;
            GetFunctionPointerDiscard(ref pointer);
            return pointer;
        }

        [Token(Token = "0x6001A33")]
        [Address(RVA = "0x4A8B9D0", Offset = "0x4A8A3D0", VA = "0x184A8B9D0")]
        public static unsafe int Invoke(
            in AabbStreams bounds,
            in float3 point,
            int inverseMask,
            int start,
            int end,
            ulong* lanes,
            int* hits
        )
        {
            // Reimplemented token=0x06001A33 nativeRVA=0x4A8B9D0.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            if (BurstCompiler.IsEnabled)
            {
                IntPtr pointer = GetFunctionPointer();
                if (pointer != IntPtr.Zero)
                {
                    return ((delegate* unmanaged[Cdecl]<in AabbStreams, in float3, int, int, int, ulong*, int*, int>)pointer)(
                        in bounds,
                        in point,
                        inverseMask,
                        start,
                        end,
                        lanes,
                        hits
                    );
                }
            }
            return Query_0024BurstManaged(in bounds, in point, inverseMask, start, end, lanes, hits);
        }
    }

    [Token(Token = "0x4001933")]
    public const int PARALLEL_MIN = 65536;

    [Token(Token = "0x4001934")]
    public const int PARALLEL_CHUNK_SIZE = 32768;

    [Token(Token = "0x4001935")]
    private const float PadValue = 1E+30f;

    [Token(Token = "0x4001936")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Allocator _allocator;

    [Token(Token = "0x4001937")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private readonly int _capacity;

    [Token(Token = "0x4001938")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly bool _inverseLogic;

    [Token(Token = "0x4001939")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private readonly float _padMin;

    [Token(Token = "0x400193A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly float _padMax;

    [Token(Token = "0x400193B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private int _count;

    [Token(Token = "0x400193C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private AabbStreams _bounds;

    [Token(Token = "0x400193D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private SearchHits _hits;

    [Token(Token = "0x17000954")]
    public int Count
    {
        [Token(Token = "0x6001A0A")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x06001A0A nativeRVA=0x70EAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._count;
        }
    }

    [Token(Token = "0x17000955")]
    public int Capacity
    {
        [Token(Token = "0x6001A0B")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get
        {
            // Reimplemented token=0x06001A0B nativeRVA=0x871A20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._capacity;
        }
    }

    [Token(Token = "0x17000956")]
    public NativeArray<int> Hits
    {
        [Token(Token = "0x6001A0C")]
        [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0")]
        get
        {
            // Reimplemented token=0x06001A0C nativeRVA=0x1254FC0.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            return _hits.Indices;
        }
    }

    [Token(Token = "0x17000957")]
    public int HitsCount
    {
        [Token(Token = "0x6001A0D")]
        [Address(RVA = "0x4A89510", Offset = "0x4A87F10", VA = "0x184A89510")]
        get
        {
            // Reimplemented token=0x06001A0D nativeRVA=0x4A89510.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            return _hits.Count;
        }
    }

    [Token(Token = "0x17000958")]
    private int GroupCount
    {
        [Token(Token = "0x6001A1A")]
        [Address(RVA = "0x4A8A550", Offset = "0x4A88F50", VA = "0x184A8A550")]
        get
        {
            // Reimplemented token=0x06001A1A nativeRVA=0x4A8A550.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            return unchecked(_count + 7) >> 3;
        }
    }

    [Token(Token = "0x17000959")]
    private int InverseMask
    {
        [Token(Token = "0x6001A1B")]
        [Address(RVA = "0x4A8A560", Offset = "0x4A88F60", VA = "0x184A8A560")]
        get
        {
            // Reimplemented token=0x06001A1B nativeRVA=0x4A8A560.
            // Evidence: evidence/renderstack-bounding-search-native.json.
            return _inverseLogic ? 255 : 0;
        }
    }

    [Token(Token = "0x6001A0E")]
    [Address(RVA = "0x4A89520", Offset = "0x4A87F20", VA = "0x184A89520")]
    public FastBoundingSearch(
        int capacity,
        bool inverseLogic = false,
        [MetadataOffset(Offset = "0x1C3768")] Allocator allocator = Allocator.Persistent
    )
    {
        // Reimplemented token=0x06001A0E nativeRVA=0x4A89520.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        _allocator = allocator;
        _inverseLogic = inverseLogic;
        _capacity = math.max(capacity, 64);
        _padMin = inverseLogic ? -PadValue : PadValue;
        _padMax = -_padMin;
        _bounds = new AabbStreams(_capacity, allocator);
        _hits = new SearchHits(_bounds.Stride, PARALLEL_CHUNK_SIZE, allocator);
        _bounds.Fill(0, _bounds.Stride, _padMin, _padMax);
        _count = 0;
    }

    [Token(Token = "0x6001A0F")]
    [Address(RVA = "0x4A89680", Offset = "0x4A88080", VA = "0x184A89680", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06001A0F nativeRVA=0x4A89680.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        _bounds.Dispose();
        _hits.Dispose();
    }

    [Token(Token = "0x6001A10")]
    [Address(RVA = "0x4A896B0", Offset = "0x4A880B0", VA = "0x184A896B0")]
    public void CopyTo(FastBoundingSearch dst)
    {
        // Reimplemented token=0x06001A10 nativeRVA=0x4A896B0.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        if (dst == null)
        {
            throw new ArgumentNullException(nameof(dst));
        }
        if (dst._capacity < _capacity)
        {
            throw new ArgumentException("Dest capacity too small");
        }
        _bounds.CopyTo(dst._bounds, _count);
        dst._bounds.Fill(_count, dst._count, dst._padMin, dst._padMax);
        dst._count = _count;
        _hits.CopyTo(dst._hits);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A11")]
    [Address(RVA = "0x4A89860", Offset = "0x4A88260", VA = "0x184A89860")]
    public int Add(in float3 min, in float3 max)
    {
        // Reimplemented token=0x06001A11 nativeRVA=0x4A89860.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        if (_count >= _capacity)
        {
            return -1;
        }
        _bounds.Write(_count, min, max);
        return _count++;
    }

    [Token(Token = "0x6001A12")]
    [Address(RVA = "0x4A89940", Offset = "0x4A88340", VA = "0x184A89940")]
    public bool Set(int index, in float3 min, in float3 max)
    {
        // Reimplemented token=0x06001A12 nativeRVA=0x4A89940.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        if ((uint)index >= (uint)_count)
        {
            return false;
        }
        _bounds.Write(index, min, max);
        return true;
    }

    [Token(Token = "0x6001A13")]
    [Address(RVA = "0x4A89A20", Offset = "0x4A88420", VA = "0x184A89A20")]
    public unsafe void SetAll(NativeArray<Aabb> bounds)
    {
        // Reimplemented token=0x06001A13 nativeRVA=0x4A89A20.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        if (bounds.Length > _capacity)
        {
            throw new ArgumentException("Bounds exceed search capacity", nameof(bounds));
        }
        WriteAll(in _bounds, (Aabb*)bounds.GetUnsafeReadOnlyPtr(), bounds.Length);
        _bounds.Fill(bounds.Length, _count, _padMin, _padMax);
        _count = bounds.Length;
    }

    [Token(Token = "0x6001A14")]
    [Address(RVA = "0x4A89B10", Offset = "0x4A88510", VA = "0x184A89B10")]
    public bool RemoveAt(int index)
    {
        // Reimplemented token=0x06001A14 nativeRVA=0x4A89B10.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        if ((uint)index >= (uint)_count)
        {
            return false;
        }
        int last = unchecked(_count - 1);
        _bounds.Move(index, last);
        _bounds.Fill(last, _count, _padMin, _padMax);
        _count = last;
        return true;
    }

    [Token(Token = "0x6001A15")]
    [Address(RVA = "0x4A89BC0", Offset = "0x4A885C0", VA = "0x184A89BC0")]
    public void Clear()
    {
        // Reimplemented token=0x06001A15 nativeRVA=0x4A89BC0.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        _bounds.Fill(0, _bounds.Stride, _padMin, _padMax);
        _count = 0;
    }

    [Token(Token = "0x6001A16")]
    [Address(RVA = "0x4A89C00", Offset = "0x4A88600", VA = "0x184A89C00")]
    public NativeSlice<int> GetResults()
    {
        // Reimplemented token=0x06001A16 nativeRVA=0x4A89C00.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        return _hits.Results;
    }

    [Token(Token = "0x6001A17")]
    [Address(RVA = "0x4A89C90", Offset = "0x4A88690", VA = "0x184A89C90")]
    public unsafe NativeSlice<int> Find(float3 point)
    {
        // Reimplemented token=0x06001A17 nativeRVA=0x4A89C90.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        if (_count == 0)
        {
            _hits.Count = 0;
        }
        else
        {
            SearchHits.Writer writer = _hits.GetWriter();
            *writer.Count = Query(in _bounds, in point, InverseMask, 0, GroupCount, writer.Lanes, writer.Indices);
        }
        return GetResults();
    }

    [Token(Token = "0x6001A18")]
    [Address(RVA = "0x4A89DD0", Offset = "0x4A887D0", VA = "0x184A89DD0")]
    public JobHandle ScheduleFind(float3 point, JobHandle dep = default)
    {
        // Reimplemented token=0x06001A18 nativeRVA=0x4A89DD0.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        if (_count == 0)
        {
            _hits.Count = 0;
            return dep;
        }
        SearchHits.Writer writer = _hits.GetWriter();
        if (_count < PARALLEL_MIN)
        {
            QueryJob job = new QueryJob
            {
                Bounds = _bounds,
                Point = point,
                InverseMask = InverseMask,
                GroupCount = GroupCount,
                Hits = writer,
            };
            return job.Schedule(dep);
        }
        int chunks = unchecked(_count + PARALLEL_CHUNK_SIZE - 1) / PARALLEL_CHUNK_SIZE;
        ChunkJob chunkJob = new ChunkJob
        {
            Bounds = _bounds,
            Point = point,
            InverseMask = InverseMask,
            GroupCount = GroupCount,
            ChunkCount = chunks,
            Hits = writer,
        };
        return chunkJob.Schedule(chunks, 1, dep);
    }

    [Token(Token = "0x6001A19")]
    [Address(RVA = "0x4A8A210", Offset = "0x4A88C10", VA = "0x184A8A210")]
    public static bool ResizeIfNeeded(FastBoundingSearch search, int requiredCapacity, out FastBoundingSearch outSearch)
    {
        // Reimplemented token=0x06001A19 nativeRVA=0x4A8A210.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        outSearch = null;
        if (search._capacity >= requiredCapacity)
        {
            return false;
        }
        int capacity = math.max(unchecked(search._capacity * 2), requiredCapacity);
        outSearch = new FastBoundingSearch(capacity, search._inverseLogic, search._allocator);
        search.CopyTo(outSearch);
        search.Dispose();
        return true;
    }

    [Token(Token = "0x6001A1C")]
    [Address(RVA = "0x4A8A570", Offset = "0x4A88F70", VA = "0x184A8A570")]
    [BurstCompile]
    [MonoPInvokeCallback(typeof(WriteAll_00001A0C_0024PostfixBurstDelegate))]
    private static unsafe void WriteAll(in AabbStreams streams, Aabb* bounds, int count)
    {
        // Reimplemented token=0x06001A1C nativeRVA=0x4A8A570.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        WriteAll_00001A0C_0024BurstDirectCall.Invoke(in streams, bounds, count);
    }

    [Token(Token = "0x6001A1D")]
    [Address(RVA = "0x4A8A720", Offset = "0x4A89120", VA = "0x184A8A720")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    [MonoPInvokeCallback(typeof(Query_00001A0D_0024PostfixBurstDelegate))]
    private static unsafe int Query(in AabbStreams bounds, in float3 point, int inverseMask, int start, int end, ulong* lanes, int* hits)
    {
        // Reimplemented token=0x06001A1D nativeRVA=0x4A8A720.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        return Query_00001A0D_0024BurstDirectCall.Invoke(in bounds, in point, inverseMask, start, end, lanes, hits);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A1E")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    private static unsafe int QueryAvx2(in AabbStreams bounds, float3 point, int inverseMask, int start, int end, ulong* lanes, int* hits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1E token=0x6001A1E RVA=0x6C36F0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A1F")]
    [Address(RVA = "0x4A8A830", Offset = "0x4A89230", VA = "0x184A8A830")]
    private static unsafe int QuerySse2(in AabbStreams bounds, float3 point, int inverseMask, int start, int end, int* hits)
    {
        // Reimplemented token=0x06001A1F nativeRVA=0x4A8A830.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        float* minX = bounds.Stream(AabbStreams.MinX);
        float* minY = bounds.Stream(AabbStreams.MinY);
        float* minZ = bounds.Stream(AabbStreams.MinZ);
        float* maxX = bounds.Stream(AabbStreams.MaxX);
        float* maxY = bounds.Stream(AabbStreams.MaxY);
        float* maxZ = bounds.Stream(AabbStreams.MaxZ);
        int count = 0;
        int first = unchecked(start * 2);
        int last = unchecked(end * 2);
        for (int vector = first; vector < last; vector++)
        {
            int offset = unchecked(vector * 4);
            int xMask = 0;
            for (int lane = 0; lane < 4; lane++)
            {
                int index = unchecked(offset + lane);
                if (point.x >= minX[index] && maxX[index] >= point.x)
                {
                    xMask |= 1 << lane;
                }
            }
            if (xMask == 0)
            {
                if (inverseMask != 0)
                {
                    hits[count++] = offset;
                    hits[count++] = unchecked(offset + 1);
                    hits[count++] = unchecked(offset + 2);
                    hits[count++] = unchecked(offset + 3);
                }
                continue;
            }
            int mask = xMask;
            for (int lane = 0; lane < 4; lane++)
            {
                int index = unchecked(offset + lane);
                if (!(point.y >= minY[index] && maxY[index] >= point.y && point.z >= minZ[index] && maxZ[index] >= point.z))
                {
                    mask &= ~(1 << lane);
                }
            }
            mask ^= inverseMask;
            if (mask != 0)
            {
                count = SearchHits.Store4(hits, count, mask, offset);
            }
        }
        return count;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A20")]
    [Address(RVA = "0x4A8ADF0", Offset = "0x4A897F0", VA = "0x184A8ADF0")]
    [BurstCompile]
    internal static unsafe void WriteAll_0024BurstManaged(in AabbStreams streams, Aabb* bounds, int count)
    {
        // Reimplemented token=0x06001A20 nativeRVA=0x4A8ADF0.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        for (int i = 0; i < count; i++)
        {
            Aabb value = bounds[i];
            streams.Write(i, value.Min, value.Max);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A21")]
    [Address(RVA = "0x4A8AF30", Offset = "0x4A89930", VA = "0x184A8AF30")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    internal static unsafe int Query_0024BurstManaged(
        in AabbStreams bounds,
        in float3 point,
        int inverseMask,
        int start,
        int end,
        ulong* lanes,
        int* hits
    )
    {
        // Reimplemented token=0x06001A21 nativeRVA=0x4A8AF30.
        // Evidence: evidence/renderstack-bounding-search-native.json.
        return QuerySse2(in bounds, point, inverseMask & 15, start, end, hits);
    }
}
