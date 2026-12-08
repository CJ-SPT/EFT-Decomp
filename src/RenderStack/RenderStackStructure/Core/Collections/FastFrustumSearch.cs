// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-frustum-search-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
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
using UnityEngine;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003E2")]
[BurstCompile]
public sealed class FastFrustumSearch : IDisposable
{
    [Token(Token = "0x20003E3")]
    // Original NestedPrivate flag restored in verifier; generated internal Burst ABI requires legal C# visibility.
    internal struct FrustumPlane
    {
        [Token(Token = "0x4001959")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* X;

        [Token(Token = "0x400195A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* Y;

        [Token(Token = "0x400195B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* Z;

        [Token(Token = "0x400195C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float4 Normal;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001A51")]
        [Address(RVA = "0x4A8DD20", Offset = "0x4A8C720", VA = "0x184A8DD20")]
        public float4 Distance(int block)
        {
            // Reimplemented token=0x06001A51; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            unsafe
            {
                float4 normal = Normal;
                float4 x = ((float4*)X)[block];
                float4 y = ((float4*)Y)[block];
                float4 z = ((float4*)Z)[block];
                return ((normal.y * y + normal.x * x) + normal.z * z) + normal.w;
            }
        }
    }

    [Token(Token = "0x20003E4")]
    // Original NestedPrivate flag restored in verifier; generated internal Burst ABI requires legal C# visibility.
    internal struct Frustum
    {
        [Token(Token = "0x400195D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public FrustumPlane Left;

        [Token(Token = "0x400195E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public FrustumPlane Right;

        [Token(Token = "0x400195F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public FrustumPlane Bottom;

        [Token(Token = "0x4001960")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public FrustumPlane Top;

        [Token(Token = "0x4001961")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public FrustumPlane Near;

        [Token(Token = "0x4001962")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public FrustumPlane Far;
    }

    [Token(Token = "0x20003E5")]
    // Original NestedPrivate flag restored in verifier; generated internal Burst ABI requires legal C# visibility.
    internal struct DistanceLimit
    {
        [Token(Token = "0x4001963")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* MinX;

        [Token(Token = "0x4001964")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* MinY;

        [Token(Token = "0x4001965")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* MinZ;

        [Token(Token = "0x4001966")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* MaxX;

        [Token(Token = "0x4001967")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* MaxY;

        [Token(Token = "0x4001968")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* MaxZ;

        [Token(Token = "0x4001969")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float* MaxDistanceSq;

        [Token(Token = "0x400196A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float3 Position;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001A52")]
        [Address(RVA = "0x4A8DEC0", Offset = "0x4A8C8C0", VA = "0x184A8DEC0")]
        public int Inside(int block)
        {
            // Reimplemented token=0x06001A52; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            unsafe
            {
                if (MaxDistanceSq == null)
                {
                    return 15;
                }
                float4 x = (((float4*)MaxX)[block] + ((float4*)MinX)[block]) * 0.5f - Position.x;
                float4 y = (((float4*)MaxY)[block] + ((float4*)MinY)[block]) * 0.5f - Position.y;
                float4 z = (((float4*)MaxZ)[block] + ((float4*)MinZ)[block]) * 0.5f - Position.z;
                float4 square = (y * y + x * x) + z * z;
                float4 maximum = ((float4*)MaxDistanceSq)[block];
                int mask = 0;
                for (int lane = 0; lane < 4; lane++)
                {
                    if (((float*)&maximum)[lane] >= ((float*)&square)[lane])
                    {
                        mask |= 1 << lane;
                    }
                }
                return mask;
            }
        }
    }

    [Token(Token = "0x20003E6")]
    private readonly struct WidePlane
    {
        [Token(Token = "0x400196B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly unsafe float* _x;

        [Token(Token = "0x400196C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private readonly unsafe float* _y;

        [Token(Token = "0x400196D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly unsafe float* _z;

        [Token(Token = "0x400196E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly v256 _nx;

        [Token(Token = "0x400196F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly v256 _ny;

        [Token(Token = "0x4001970")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private readonly v256 _nz;

        [Token(Token = "0x4001971")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private readonly v256 _d;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001A53")]
        [Address(RVA = "0x4A8E1F0", Offset = "0x4A8CBF0", VA = "0x184A8E1F0")]
        public WidePlane(in FrustumPlane plane)
        {
            // Reimplemented token=0x06001A53; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            unsafe
            {
                _x = plane.X;
                _y = plane.Y;
                _z = plane.Z;
                _nx = new v256(plane.Normal.x);
                _ny = new v256(plane.Normal.y);
                _nz = new v256(plane.Normal.z);
                _d = new v256(plane.Normal.w);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001A54")]
        [Address(RVA = "0x376F790", Offset = "0x376E190", VA = "0x18376F790")]
        public v256 Distance(int offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A54 token=0x6001A54 RVA=0x376F790");
        }
    }

    [Token(Token = "0x20003E7")]
    private readonly struct WideLimit
    {
        [Token(Token = "0x4001972")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly unsafe float* _minX;

        [Token(Token = "0x4001973")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private readonly unsafe float* _minY;

        [Token(Token = "0x4001974")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly unsafe float* _minZ;

        [Token(Token = "0x4001975")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly unsafe float* _maxX;

        [Token(Token = "0x4001976")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly unsafe float* _maxY;

        [Token(Token = "0x4001977")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private readonly unsafe float* _maxZ;

        [Token(Token = "0x4001978")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly unsafe float* _maxDistanceSq;

        [Token(Token = "0x4001979")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly v256 _x;

        [Token(Token = "0x400197A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private readonly v256 _y;

        [Token(Token = "0x400197B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private readonly v256 _z;

        [Token(Token = "0x400197C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private readonly v256 _half;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001A55")]
        [Address(RVA = "0x4A8E290", Offset = "0x4A8CC90", VA = "0x184A8E290")]
        public WideLimit(in DistanceLimit limit)
        {
            // Reimplemented token=0x06001A55; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            unsafe
            {
                _minX = limit.MinX;
                _minY = limit.MinY;
                _minZ = limit.MinZ;
                _maxX = limit.MaxX;
                _maxY = limit.MaxY;
                _maxZ = limit.MaxZ;
                _maxDistanceSq = limit.MaxDistanceSq;
                _x = new v256(limit.Position.x);
                _y = new v256(limit.Position.y);
                _z = new v256(limit.Position.z);
                _half = new v256(0.5f);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001A56")]
        [Address(RVA = "0x4A8E380", Offset = "0x4A8CD80", VA = "0x184A8E380")]
        public int Inside(int offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A56 token=0x6001A56 RVA=0x4A8E380");
        }
    }

    [Token(Token = "0x20003E8")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct QueryJob : IJob
    {
        [Token(Token = "0x400197D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Frustum Frustum;

        [Token(Token = "0x400197E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        public DistanceLimit Limit;

        [Token(Token = "0x400197F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
        public int GroupCount;

        [Token(Token = "0x4001980")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
        public SearchHits.Writer Hits;

        [Token(Token = "0x6001A57")]
        [Address(RVA = "0x4A8E390", Offset = "0x4A8CD90", VA = "0x184A8E390", Slot = "4")]
        public void Execute()
        {
            // Reimplemented token=0x06001A57; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            unsafe
            {
                *Hits.Count = Query(in Frustum, in Limit, 0, GroupCount, Hits.Lanes, Hits.Indices);
            }
        }
    }

    [Token(Token = "0x20003E9")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct ChunkJob : IJobParallelFor
    {
        [Token(Token = "0x4001981")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Frustum Frustum;

        [Token(Token = "0x4001982")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        public DistanceLimit Limit;

        [Token(Token = "0x4001983")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
        public int GroupCount;

        [Token(Token = "0x4001984")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
        public int ChunkCount;

        [Token(Token = "0x4001985")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
        public SearchHits.Writer Hits;

        [Token(Token = "0x6001A58")]
        [Address(RVA = "0x4A8E3E0", Offset = "0x4A8CDE0", VA = "0x184A8E3E0", Slot = "4")]
        public void Execute(int chunk)
        {
            // Reimplemented token=0x06001A58; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            unsafe
            {
                int start = unchecked(chunk * (PARALLEL_CHUNK_SIZE / 8));
                int end = math.min(unchecked(start + PARALLEL_CHUNK_SIZE / 8), GroupCount);
                int chunkCount = ChunkCount;
                int count = Query(in Frustum, in Limit, start, end, Hits.Lanes, Hits.Indices + unchecked(start * 8));
                Hits.FinishChunk(chunk, chunkCount, count);
            }
        }
    }

    [Token(Token = "0x20003EA")]
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    // Runtime-generated delegate members remain unpromoted. Current C# adds readonly input modifiers
    // and repeats those inputs in EndInvoke; original native/Cecil APM declarations are retained in the proof.
    internal unsafe delegate int Query_00001A2D_0024PostfixBurstDelegate(
        in Frustum frustum,
        in DistanceLimit limit,
        int start,
        int end,
        ulong* lanes,
        int* hits
    );

    [Token(Token = "0x20003EB")]
    internal static class Query_00001A2D_0024BurstDirectCall
    {
        [Token(Token = "0x4001986")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static IntPtr Pointer;

        [Token(Token = "0x6001A5D")]
        [Address(RVA = "0x4A8E670", Offset = "0x4A8D070", VA = "0x184A8E670")]
        [BurstDiscard]
        private static void GetFunctionPointerDiscard(ref IntPtr P_0)
        {
            // Reimplemented token=0x06001A5D; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            unsafe
            {
                if (Pointer == IntPtr.Zero)
                {
                    Pointer = BurstCompiler
                        .CompileFunctionPointer<Query_00001A2D_0024PostfixBurstDelegate>(new Query_00001A2D_0024PostfixBurstDelegate(Query))
                        .Value;
                }
                P_0 = Pointer;
            }
        }

        [Token(Token = "0x6001A5E")]
        [Address(RVA = "0x4A8E840", Offset = "0x4A8D240", VA = "0x184A8E840")]
        private static IntPtr GetFunctionPointer()
        {
            // Reimplemented token=0x06001A5E; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            IntPtr pointer = IntPtr.Zero;
            GetFunctionPointerDiscard(ref pointer);
            return pointer;
        }

        [Token(Token = "0x6001A5F")]
        [Address(RVA = "0x4A8E870", Offset = "0x4A8D270", VA = "0x184A8E870")]
        public static unsafe int Invoke(in Frustum frustum, in DistanceLimit limit, int start, int end, ulong* lanes, int* hits)
        {
            // Reimplemented token=0x06001A5F; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            if (BurstCompiler.IsEnabled)
            {
                IntPtr pointer = GetFunctionPointer();
                if (pointer != IntPtr.Zero)
                {
                    return ((delegate* unmanaged[Cdecl]<in Frustum, in DistanceLimit, int, int, ulong*, int*, int>)pointer)(
                        in frustum,
                        in limit,
                        start,
                        end,
                        lanes,
                        hits
                    );
                }
            }
            return QuerySse2(in frustum, in limit, start, end, hits);
        }
    }

    [Token(Token = "0x4001950")]
    public const int PARALLEL_MIN = 32768;

    [Token(Token = "0x4001951")]
    public const int PARALLEL_CHUNK_SIZE = 4096;

    [Token(Token = "0x4001952")]
    private const int MaxDistanceSq = 6;

    [Token(Token = "0x4001953")]
    private const float PadValue = 1E+30f;

    [Token(Token = "0x4001954")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Allocator _allocator;

    [Token(Token = "0x4001955")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private readonly int _capacity;

    [Token(Token = "0x4001956")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private int _count;

    [Token(Token = "0x4001957")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private AabbStreams _bounds;

    [Token(Token = "0x4001958")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private SearchHits _hits;

    [Token(Token = "0x1700095A")]
    public int Count
    {
        [Token(Token = "0x6001A34")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06001A34 nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._count;
        }
    }

    [Token(Token = "0x1700095B")]
    public int Capacity
    {
        [Token(Token = "0x6001A35")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get
        {
            // Reimplemented token=0x06001A35 nativeRVA=0x871A20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._capacity;
        }
    }

    [Token(Token = "0x1700095C")]
    public NativeArray<int> Hits
    {
        [Token(Token = "0x6001A36")]
        [Address(RVA = "0x8E9D10", Offset = "0x8E8710", VA = "0x1808E9D10")]
        get
        {
            // Reimplemented token=0x06001A36; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            return _hits.Indices;
        }
    }

    [Token(Token = "0x1700095D")]
    public int HitsCount
    {
        [Token(Token = "0x6001A37")]
        [Address(RVA = "0x4A8BAE0", Offset = "0x4A8A4E0", VA = "0x184A8BAE0")]
        get
        {
            // Reimplemented token=0x06001A37; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            return _hits.Count;
        }
    }

    [Token(Token = "0x1700095E")]
    private int GroupCount
    {
        [Token(Token = "0x6001A45")]
        [Address(RVA = "0x4A8C650", Offset = "0x4A8B050", VA = "0x184A8C650")]
        get
        {
            // Reimplemented token=0x06001A45; native variants in evidence/renderstack-frustum-search-native.json.
            // Evidence: evidence/renderstack-frustum-search-recovery.json.
            return unchecked(_count + 7) >> 3;
        }
    }

    [Token(Token = "0x6001A38")]
    [Address(RVA = "0x4A8BAF0", Offset = "0x4A8A4F0", VA = "0x184A8BAF0")]
    public FastFrustumSearch(int capacity, Allocator allocator = Allocator.Persistent)
    {
        // Reimplemented token=0x06001A38; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        _allocator = allocator;
        _capacity = math.max(capacity, 64);
        _bounds = new AabbStreams(_capacity, allocator, 1);
        _hits = new SearchHits(_bounds.Stride, PARALLEL_CHUNK_SIZE, allocator);
        Pad(0, _bounds.Stride);
        _count = 0;
    }

    [Token(Token = "0x6001A39")]
    [Address(RVA = "0x4A8BC10", Offset = "0x4A8A610", VA = "0x184A8BC10", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06001A39; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        _bounds.Dispose();
        _hits.Dispose();
    }

    [Token(Token = "0x6001A3A")]
    [Address(RVA = "0x4A8BC40", Offset = "0x4A8A640", VA = "0x184A8BC40")]
    public void CopyTo(FastFrustumSearch dst)
    {
        // Reimplemented token=0x06001A3A; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        if (dst == null)
        {
            throw new ArgumentNullException(nameof(dst));
        }
        if (dst._capacity < _count)
        {
            throw new ArgumentException("Dest capacity too small");
        }
        _bounds.CopyTo(dst._bounds, _count);
        dst.Pad(_count, dst._count);
        dst._count = _count;
        dst._hits.Count = 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A3B")]
    [Address(RVA = "0x49A1470", Offset = "0x499FE70", VA = "0x1849A1470")]
    public int Add(in float3 min, in float3 max, float maxDistance = 3.4028235E+38f)
    {
        // Reimplemented token=0x06001A3B; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        if (_count >= _capacity)
        {
            return -1;
        }
        Write(_count, min, max, maxDistance);
        return _count++;
    }

    [Token(Token = "0x6001A3C")]
    [Address(RVA = "0x4A8BD50", Offset = "0x4A8A750", VA = "0x184A8BD50")]
    public bool Set(int index, in float3 min, in float3 max, float maxDistance = 3.4028235E+38f)
    {
        // Reimplemented token=0x06001A3C; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        if ((uint)index >= (uint)_count)
        {
            return false;
        }
        Write(index, min, max, maxDistance);
        return true;
    }

    [Token(Token = "0x6001A3D")]
    [Address(RVA = "0x4A8BDC0", Offset = "0x4A8A7C0", VA = "0x184A8BDC0")]
    public bool RemoveAt(int index)
    {
        // Reimplemented token=0x06001A3D; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        if ((uint)index >= (uint)_count)
        {
            return false;
        }
        int last = unchecked(_count - 1);
        _bounds.Move(index, last);
        Pad(last, _count);
        _count = last;
        return true;
    }

    [Token(Token = "0x6001A3E")]
    [Address(RVA = "0x4A8BE50", Offset = "0x4A8A850", VA = "0x184A8BE50")]
    public void Clear()
    {
        // Reimplemented token=0x06001A3E; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        Pad(0, _bounds.Stride);
        _count = 0;
    }

    [Token(Token = "0x6001A3F")]
    [Address(RVA = "0x4A8BE80", Offset = "0x4A8A880", VA = "0x184A8BE80")]
    public NativeSlice<int> GetResults()
    {
        // Reimplemented token=0x06001A3F; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        return _hits.Results;
    }

    [Token(Token = "0x6001A40")]
    [Address(RVA = "0x4A8BF10", Offset = "0x4A8A910", VA = "0x184A8BF10")]
    public NativeSlice<int> Find(Plane[] planes)
    {
        // Reimplemented token=0x06001A40; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        unsafe
        {
            return Find(planes, CreateLimit(default, null));
        }
    }

    [Token(Token = "0x6001A41")]
    [Address(RVA = "0x4A8C060", Offset = "0x4A8AA60", VA = "0x184A8C060")]
    public NativeSlice<int> Find(Plane[] planes, float3 position)
    {
        // Reimplemented token=0x06001A41; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        unsafe
        {
            return Find(planes, CreateLimit(position, _bounds.Stream(MaxDistanceSq)));
        }
    }

    [Token(Token = "0x6001A42")]
    [Address(RVA = "0x4A8C190", Offset = "0x4A8AB90", VA = "0x184A8C190")]
    public JobHandle ScheduleFind(Plane[] planes, JobHandle dep = default)
    {
        // Reimplemented token=0x06001A42; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        unsafe
        {
            return ScheduleFind(planes, CreateLimit(default, null), dep);
        }
    }

    [Token(Token = "0x6001A43")]
    [Address(RVA = "0x4A8C2E0", Offset = "0x4A8ACE0", VA = "0x184A8C2E0")]
    public JobHandle ScheduleFind(Plane[] planes, float3 position, JobHandle dep = default)
    {
        // Reimplemented token=0x06001A43; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        unsafe
        {
            return ScheduleFind(planes, CreateLimit(position, _bounds.Stream(MaxDistanceSq)), dep);
        }
    }

    [Token(Token = "0x6001A44")]
    [Address(RVA = "0x4A8C3F0", Offset = "0x4A8ADF0", VA = "0x184A8C3F0")]
    public static bool ResizeIfNeeded(FastFrustumSearch search, int requiredCapacity, out FastFrustumSearch outSearch)
    {
        // Reimplemented token=0x06001A44; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        outSearch = null;
        if (search._capacity >= requiredCapacity)
        {
            return false;
        }
        int capacity = math.max(unchecked(search._capacity * 2), requiredCapacity);
        outSearch = new FastFrustumSearch(capacity, search._allocator);
        search.CopyTo(outSearch);
        search.Dispose();
        return true;
    }

    [Token(Token = "0x6001A46")]
    [Address(RVA = "0x4A8C660", Offset = "0x4A8B060", VA = "0x184A8C660")]
    private NativeSlice<int> Find(Plane[] planes, DistanceLimit limit)
    {
        // Reimplemented token=0x06001A46; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        unsafe
        {
            if (_count == 0)
            {
                _hits.Count = 0;
            }
            else
            {
                SearchHits.Writer writer = _hits.GetWriter();
                Frustum frustum = CreateFrustum(planes);
                *writer.Count = Query(in frustum, in limit, 0, GroupCount, writer.Lanes, writer.Indices);
            }
            return GetResults();
        }
    }

    [Token(Token = "0x6001A47")]
    [Address(RVA = "0x4A8C870", Offset = "0x4A8B270", VA = "0x184A8C870")]
    private JobHandle ScheduleFind(Plane[] planes, DistanceLimit limit, JobHandle dep)
    {
        // Reimplemented token=0x06001A47; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        if (_count == 0)
        {
            _hits.Count = 0;
            return dep;
        }
        Frustum frustum = CreateFrustum(planes);
        SearchHits.Writer writer = _hits.GetWriter();
        if (_count < PARALLEL_MIN)
        {
            QueryJob job = new QueryJob
            {
                Frustum = frustum,
                Limit = limit,
                GroupCount = GroupCount,
                Hits = writer,
            };
            return job.Schedule(dep);
        }
        int chunks = unchecked(_count + PARALLEL_CHUNK_SIZE - 1) / PARALLEL_CHUNK_SIZE;
        ChunkJob chunkJob = new ChunkJob
        {
            Frustum = frustum,
            Limit = limit,
            GroupCount = GroupCount,
            ChunkCount = chunks,
            Hits = writer,
        };
        return chunkJob.Schedule(chunks, 1, dep);
    }

    [Token(Token = "0x6001A48")]
    [Address(RVA = "0x4A8CFE0", Offset = "0x4A8B9E0", VA = "0x184A8CFE0")]
    private void Write(int index, float3 min, float3 max, float maxDistance)
    {
        // Reimplemented token=0x06001A48; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        unsafe
        {
            _bounds.Write(index, min, max);
            float square = maxDistance * maxDistance;
            _bounds.Stream(MaxDistanceSq)[index] = square < float.MaxValue ? square : float.MaxValue;
        }
    }

    [Token(Token = "0x6001A49")]
    [Address(RVA = "0x4A8D110", Offset = "0x4A8BB10", VA = "0x184A8D110")]
    private void Pad(int start, int end)
    {
        // Reimplemented token=0x06001A49; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        unsafe
        {
            _bounds.Fill(start, end, PadValue, -PadValue);
            if (end > start)
            {
                float zero = 0f;
                UnsafeUtility.MemCpyReplicate(_bounds.Stream(MaxDistanceSq) + start, &zero, sizeof(float), unchecked(end - start));
            }
        }
    }

    [Token(Token = "0x6001A4A")]
    [Address(RVA = "0x4A8D1A0", Offset = "0x4A8BBA0", VA = "0x184A8D1A0")]
    private Frustum CreateFrustum(Plane[] planes)
    {
        // Reimplemented token=0x06001A4A; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        return new Frustum
        {
            Left = CreatePlane(planes[0]),
            Right = CreatePlane(planes[1]),
            Bottom = CreatePlane(planes[2]),
            Top = CreatePlane(planes[3]),
            Near = CreatePlane(planes[4]),
            Far = CreatePlane(planes[5]),
        };
    }

    [Token(Token = "0x6001A4B")]
    [Address(RVA = "0x4A8D610", Offset = "0x4A8C010", VA = "0x184A8D610")]
    private FrustumPlane CreatePlane(Plane plane)
    {
        // Reimplemented token=0x06001A4B; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        unsafe
        {
            Vector3 normal = plane.normal;
            return new FrustumPlane
            {
                X = _bounds.Stream(normal.x >= 0f ? AabbStreams.MaxX : AabbStreams.MinX),
                Y = _bounds.Stream(normal.y >= 0f ? AabbStreams.MaxY : AabbStreams.MinY),
                Z = _bounds.Stream(normal.z >= 0f ? AabbStreams.MaxZ : AabbStreams.MinZ),
                Normal = new float4(normal.x, normal.y, normal.z, plane.distance),
            };
        }
    }

    [Token(Token = "0x6001A4C")]
    [Address(RVA = "0x4A8D6D0", Offset = "0x4A8C0D0", VA = "0x184A8D6D0")]
    private unsafe DistanceLimit CreateLimit(float3 position, float* maxDistanceSq)
    {
        // Reimplemented token=0x06001A4C; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        return new DistanceLimit
        {
            MinX = _bounds.Stream(AabbStreams.MinX),
            MinY = _bounds.Stream(AabbStreams.MinY),
            MinZ = _bounds.Stream(AabbStreams.MinZ),
            MaxX = _bounds.Stream(AabbStreams.MaxX),
            MaxY = _bounds.Stream(AabbStreams.MaxY),
            MaxZ = _bounds.Stream(AabbStreams.MaxZ),
            MaxDistanceSq = maxDistanceSq,
            Position = position,
        };
    }

    [Token(Token = "0x6001A4D")]
    [Address(RVA = "0x4A8D760", Offset = "0x4A8C160", VA = "0x184A8D760")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    [MonoPInvokeCallback(typeof(Query_00001A2D_0024PostfixBurstDelegate))]
    private static unsafe int Query(in Frustum frustum, in DistanceLimit limit, int start, int end, ulong* lanes, int* hits)
    {
        // Reimplemented token=0x06001A4D; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        return Query_00001A2D_0024BurstDirectCall.Invoke(in frustum, in limit, start, end, lanes, hits);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A4E")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    private static unsafe int QueryAvx2(in Frustum frustum, in DistanceLimit limit, int start, int end, ulong* lanes, int* hits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A4E token=0x6001A4E RVA=0x6C36F0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A4F")]
    [Address(RVA = "0x4A8D840", Offset = "0x4A8C240", VA = "0x184A8D840")]
    private static unsafe int QuerySse2(in Frustum frustum, in DistanceLimit limit, int start, int end, int* hits)
    {
        // Reimplemented token=0x06001A4F; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        Frustum snapshot = frustum;
        DistanceLimit distance = limit;
        int count = 0;
        int first = unchecked(start * 2);
        int last = unchecked(end * 2);
        for (int block = first; block < last; block++)
        {
            int limitMask = distance.Inside(block);
            if (limitMask == 0)
            {
                continue;
            }
            float4 left = snapshot.Left.Distance(block);
            float4 right = snapshot.Right.Distance(block);
            int outside = 0;
            for (int lane = 0; lane < 4; lane++)
            {
                if ((((int*)&left)[lane] | ((int*)&right)[lane]) < 0)
                {
                    outside |= 1 << lane;
                }
            }
            if (outside == 15)
            {
                continue;
            }
            float4 bottom = snapshot.Bottom.Distance(block);
            float4 top = snapshot.Top.Distance(block);
            float4 near = snapshot.Near.Distance(block);
            float4 far = snapshot.Far.Distance(block);
            int mask = 0;
            for (int lane = 0; lane < 4; lane++)
            {
                int signs =
                    ((int*)&left)[lane]
                    | ((int*)&right)[lane]
                    | ((int*)&bottom)[lane]
                    | ((int*)&top)[lane]
                    | ((int*)&near)[lane]
                    | ((int*)&far)[lane];
                if (signs >= 0)
                {
                    mask |= 1 << lane;
                }
            }
            count = SearchHits.Store4(hits, count, mask & limitMask, unchecked(block * 4));
        }
        return count;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A50")]
    [Address(RVA = "0x4A8DD10", Offset = "0x4A8C710", VA = "0x184A8DD10")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    internal static unsafe int Query_0024BurstManaged(
        in Frustum frustum,
        in DistanceLimit limit,
        int start,
        int end,
        ulong* lanes,
        int* hits
    )
    {
        // Reimplemented token=0x06001A50; native variants in evidence/renderstack-frustum-search-native.json.
        // Evidence: evidence/renderstack-frustum-search-recovery.json.
        return QuerySse2(in frustum, in limit, start, end, hits);
    }
}
