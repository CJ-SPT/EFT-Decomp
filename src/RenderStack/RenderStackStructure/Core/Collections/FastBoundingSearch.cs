// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A22 token=0x6001A22 RVA=0x4A8AF70");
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
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A24 token=0x6001A24 RVA=0x4A8AFA0");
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
        public void Execute(int chunk)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A25 token=0x6001A25 RVA=0x4A8AFF0");
        }
    }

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
        private static void GetFunctionPointerDiscard(ref IntPtr P_0)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A2A token=0x6001A2A RVA=0x4A8B220");
        }

        [Token(Token = "0x6001A2B")]
        [Address(RVA = "0x4A8B3F0", Offset = "0x4A89DF0", VA = "0x184A8B3F0")]
        private static IntPtr GetFunctionPointer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A2B token=0x6001A2B RVA=0x4A8B3F0");
        }

        [Token(Token = "0x6001A2C")]
        [Address(RVA = "0x4A8B420", Offset = "0x4A89E20", VA = "0x184A8B420")]
        public static unsafe void Invoke(in AabbStreams streams, Aabb* bounds, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A2C token=0x6001A2C RVA=0x4A8B420");
        }
    }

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
        private static void GetFunctionPointerDiscard(ref IntPtr P_0)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A31 token=0x6001A31 RVA=0x4A8B7D0");
        }

        [Token(Token = "0x6001A32")]
        [Address(RVA = "0x4A8B9A0", Offset = "0x4A8A3A0", VA = "0x184A8B9A0")]
        private static IntPtr GetFunctionPointer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A32 token=0x6001A32 RVA=0x4A8B9A0");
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A33 token=0x6001A33 RVA=0x4A8B9D0");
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A0C token=0x6001A0C RVA=0x1254FC0"); }
    }

    [Token(Token = "0x17000957")]
    public int HitsCount
    {
        [Token(Token = "0x6001A0D")]
        [Address(RVA = "0x4A89510", Offset = "0x4A87F10", VA = "0x184A89510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A0D token=0x6001A0D RVA=0x4A89510"); }
    }

    [Token(Token = "0x17000958")]
    private int GroupCount
    {
        [Token(Token = "0x6001A1A")]
        [Address(RVA = "0x4A8A550", Offset = "0x4A88F50", VA = "0x184A8A550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1A token=0x6001A1A RVA=0x4A8A550"); }
    }

    [Token(Token = "0x17000959")]
    private int InverseMask
    {
        [Token(Token = "0x6001A1B")]
        [Address(RVA = "0x4A8A560", Offset = "0x4A88F60", VA = "0x184A8A560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1B token=0x6001A1B RVA=0x4A8A560"); }
    }

    [Token(Token = "0x6001A0E")]
    [Address(RVA = "0x4A89520", Offset = "0x4A87F20", VA = "0x184A89520")]
    public FastBoundingSearch(
        int capacity,
        [Optional] [DefaultParameterValue(false)] bool inverseLogic,
        [Optional] [MetadataOffset(Offset = "0x1C3768")] Allocator allocator
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A0E token=0x6001A0E RVA=0x4A89520");
    }

    [Token(Token = "0x6001A0F")]
    [Address(RVA = "0x4A89680", Offset = "0x4A88080", VA = "0x184A89680", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A0F token=0x6001A0F RVA=0x4A89680");
    }

    [Token(Token = "0x6001A10")]
    [Address(RVA = "0x4A896B0", Offset = "0x4A880B0", VA = "0x184A896B0")]
    public void CopyTo(FastBoundingSearch dst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A10 token=0x6001A10 RVA=0x4A896B0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A11")]
    [Address(RVA = "0x4A89860", Offset = "0x4A88260", VA = "0x184A89860")]
    public int Add(in float3 min, in float3 max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A11 token=0x6001A11 RVA=0x4A89860");
    }

    [Token(Token = "0x6001A12")]
    [Address(RVA = "0x4A89940", Offset = "0x4A88340", VA = "0x184A89940")]
    public bool Set(int index, in float3 min, in float3 max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A12 token=0x6001A12 RVA=0x4A89940");
    }

    [Token(Token = "0x6001A13")]
    [Address(RVA = "0x4A89A20", Offset = "0x4A88420", VA = "0x184A89A20")]
    public void SetAll(NativeArray<Aabb> bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A13 token=0x6001A13 RVA=0x4A89A20");
    }

    [Token(Token = "0x6001A14")]
    [Address(RVA = "0x4A89B10", Offset = "0x4A88510", VA = "0x184A89B10")]
    public bool RemoveAt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A14 token=0x6001A14 RVA=0x4A89B10");
    }

    [Token(Token = "0x6001A15")]
    [Address(RVA = "0x4A89BC0", Offset = "0x4A885C0", VA = "0x184A89BC0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A15 token=0x6001A15 RVA=0x4A89BC0");
    }

    [Token(Token = "0x6001A16")]
    [Address(RVA = "0x4A89C00", Offset = "0x4A88600", VA = "0x184A89C00")]
    public NativeSlice<int> GetResults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A16 token=0x6001A16 RVA=0x4A89C00");
    }

    [Token(Token = "0x6001A17")]
    [Address(RVA = "0x4A89C90", Offset = "0x4A88690", VA = "0x184A89C90")]
    public NativeSlice<int> Find(float3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A17 token=0x6001A17 RVA=0x4A89C90");
    }

    [Token(Token = "0x6001A18")]
    [Address(RVA = "0x4A89DD0", Offset = "0x4A887D0", VA = "0x184A89DD0")]
    public JobHandle ScheduleFind(float3 point, [Optional] JobHandle dep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A18 token=0x6001A18 RVA=0x4A89DD0");
    }

    [Token(Token = "0x6001A19")]
    [Address(RVA = "0x4A8A210", Offset = "0x4A88C10", VA = "0x184A8A210")]
    public static bool ResizeIfNeeded(FastBoundingSearch search, int requiredCapacity, out FastBoundingSearch outSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A19 token=0x6001A19 RVA=0x4A8A210");
    }

    [Token(Token = "0x6001A1C")]
    [Address(RVA = "0x4A8A570", Offset = "0x4A88F70", VA = "0x184A8A570")]
    [BurstCompile]
    [MonoPInvokeCallback(typeof(RenderStackStructure_002ECore_002ECollections_002EWriteAll_00001A0C_0024PostfixBurstDelegate))]
    private static unsafe void WriteAll(in AabbStreams streams, Aabb* bounds, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1C token=0x6001A1C RVA=0x4A8A570");
    }

    [Token(Token = "0x6001A1D")]
    [Address(RVA = "0x4A8A720", Offset = "0x4A89120", VA = "0x184A8A720")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    [MonoPInvokeCallback(typeof(RenderStackStructure_002ECore_002ECollections_002EQuery_00001A0D_0024PostfixBurstDelegate))]
    private static unsafe int Query(in AabbStreams bounds, in float3 point, int inverseMask, int start, int end, ulong* lanes, int* hits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1D token=0x6001A1D RVA=0x4A8A720");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1F token=0x6001A1F RVA=0x4A8A830");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A20")]
    [Address(RVA = "0x4A8ADF0", Offset = "0x4A897F0", VA = "0x184A8ADF0")]
    [BurstCompile]
    internal static unsafe void WriteAll_0024BurstManaged(in AabbStreams streams, Aabb* bounds, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A20 token=0x6001A20 RVA=0x4A8ADF0");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A21 token=0x6001A21 RVA=0x4A8AF30");
    }
}
