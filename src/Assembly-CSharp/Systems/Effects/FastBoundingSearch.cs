// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace Systems.Effects;

[Token(Token = "0x2000F90")]
[BurstCompile]
public sealed class FastBoundingSearch : IDisposable
{
    [Token(Token = "0x2000F91")]
    internal struct PtrBlock
    {
        [Token(Token = "0x400614A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MinX;

        [Token(Token = "0x400614B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MinY;

        [Token(Token = "0x400614C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MinZ;

        [Token(Token = "0x400614D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MaxX;

        [Token(Token = "0x400614E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MaxY;

        [Token(Token = "0x400614F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MaxZ;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6006975")]
        [Address(RVA = "0x2121C40", Offset = "0x2120640", VA = "0x182121C40")]
        public void Set(int index, float3 min, float3 max)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006975 token=0x6006975 RVA=0x2121C40");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6006976")]
        [Address(RVA = "0x2121CF0", Offset = "0x21206F0", VA = "0x182121CF0")]
        public void Set(int index, float valMin, float valMax)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006976 token=0x6006976 RVA=0x2121CF0");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6006977")]
        [Address(RVA = "0x2121D70", Offset = "0x2120770", VA = "0x182121D70")]
        public void Copy(int dst, int src)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006977 token=0x6006977 RVA=0x2121D70");
        }
    }

    [Token(Token = "0x2000F92")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct SingleQueryRawJob : IJob
    {
        [Token(Token = "0x4006150")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float Px;

        [Token(Token = "0x4006151")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float Py;

        [Token(Token = "0x4006152")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public float Pz;

        [Token(Token = "0x4006153")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public int BlockCount;

        [Token(Token = "0x4006154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int XorMask;

        [Token(Token = "0x4006155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MinX;

        [Token(Token = "0x4006156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MinY;

        [Token(Token = "0x4006157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MinZ;

        [Token(Token = "0x4006158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MaxX;

        [Token(Token = "0x4006159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MaxY;

        [Token(Token = "0x400615A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MaxZ;

        [Token(Token = "0x400615B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [NativeDisableUnsafePtrRestriction]
        [WriteOnly]
        public unsafe int* Hits;

        [Token(Token = "0x400615C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [NativeDisableUnsafePtrRestriction]
        [WriteOnly]
        public unsafe int* HitCount;

        [Token(Token = "0x6006978")]
        [Address(RVA = "0x2121E30", Offset = "0x2120830", VA = "0x182121E30", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006978 token=0x6006978 RVA=0x2121E30");
        }
    }

    [Token(Token = "0x2000F93")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct ParallelMaskRawJob : IJobParallelFor
    {
        [Token(Token = "0x400615D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float Px;

        [Token(Token = "0x400615E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float Py;

        [Token(Token = "0x400615F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public float Pz;

        [Token(Token = "0x4006160")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public int XorMask;

        [Token(Token = "0x4006161")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MinX;

        [Token(Token = "0x4006162")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MinY;

        [Token(Token = "0x4006163")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MinZ;

        [Token(Token = "0x4006164")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MaxX;

        [Token(Token = "0x4006165")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MaxY;

        [Token(Token = "0x4006166")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MaxZ;

        [Token(Token = "0x4006167")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [WriteOnly]
        public unsafe byte* BlockMasks;

        [Token(Token = "0x6006979")]
        [Address(RVA = "0x2122410", Offset = "0x2120E10", VA = "0x182122410", Slot = "4")]
        public void Execute(int i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006979 token=0x6006979 RVA=0x2122410");
        }
    }

    [Token(Token = "0x2000F94")]
    [BurstCompile(FloatMode = FloatMode.Fast, FloatPrecision = FloatPrecision.Low, OptimizeFor = OptimizeFor.Performance)]
    private struct CompactJob : IJob
    {
        [Token(Token = "0x4006168")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int BlockCount;

        [Token(Token = "0x4006169")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe byte* BlockMasks;

        [Token(Token = "0x400616A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [NativeDisableUnsafePtrRestriction]
        [WriteOnly]
        public unsafe int* Hits;

        [Token(Token = "0x400616B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [NativeDisableUnsafePtrRestriction]
        [WriteOnly]
        public unsafe int* HitCount;

        [Token(Token = "0x600697A")]
        [Address(RVA = "0x2122870", Offset = "0x2121270", VA = "0x182122870", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600697A token=0x600697A RVA=0x2122870");
        }
    }

    [Token(Token = "0x4006139")]
    public const int PARALLEL_MIN = 8196;

    [Token(Token = "0x400613A")]
    public const int PARALLEL_BATCH_SIZE = 32;

    [Token(Token = "0x400613B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly int _capacity;

    [Token(Token = "0x400613C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private readonly int _blockCapacity;

    [Token(Token = "0x400613D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private int _count;

    [Token(Token = "0x400613E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private readonly int _xorMask;

    [Token(Token = "0x400613F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly float4 _padValMin;

    [Token(Token = "0x4006140")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly float4 _padValMax;

    [Token(Token = "0x4006141")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private NativeArray<float4> _minX;

    [Token(Token = "0x4006142")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private NativeArray<float4> _minY;

    [Token(Token = "0x4006143")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private NativeArray<float4> _minZ;

    [Token(Token = "0x4006144")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private NativeArray<float4> _maxX;

    [Token(Token = "0x4006145")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private NativeArray<float4> _maxY;

    [Token(Token = "0x4006146")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private NativeArray<float4> _maxZ;

    [Token(Token = "0x4006147")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private NativeArray<int> _hits;

    [Token(Token = "0x4006148")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private NativeArray<int> _hitCount1;

    [Token(Token = "0x4006149")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private NativeArray<byte> _blockMasks;

    [Token(Token = "0x17001037")]
    public int Count
    {
        [Token(Token = "0x6006965")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06006965 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._count;
        }
    }

    [Token(Token = "0x17001038")]
    public int Capacity
    {
        [Token(Token = "0x6006966")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06006966 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._capacity;
        }
    }

    [Token(Token = "0x17001039")]
    public NativeArray<int> Hits
    {
        [Token(Token = "0x6006967")]
        [Address(RVA = "0x2120380", Offset = "0x211ED80", VA = "0x182120380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006967 token=0x6006967 RVA=0x2120380"); }
    }

    [Token(Token = "0x1700103A")]
    public int HitsCount
    {
        [Token(Token = "0x6006968")]
        [Address(RVA = "0x2120390", Offset = "0x211ED90", VA = "0x182120390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006968 token=0x6006968 RVA=0x2120390"); }
    }

    [Token(Token = "0x6006969")]
    [Address(RVA = "0x21203A0", Offset = "0x211EDA0", VA = "0x1821203A0")]
    public FastBoundingSearch(
        int capacity,
        [Optional] [DefaultParameterValue(false)] bool inverseLogic,
        [Optional] [MetadataOffset(Offset = "0x10697E")] Allocator allocator
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006969 token=0x6006969 RVA=0x21203A0");
    }

    [Token(Token = "0x600696A")]
    [Address(RVA = "0x2120950", Offset = "0x211F350", VA = "0x182120950", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600696A token=0x600696A RVA=0x2120950");
    }

    [Token(Token = "0x600696B")]
    [Address(RVA = "0x2120AD0", Offset = "0x211F4D0", VA = "0x182120AD0")]
    public void CopyTo(FastBoundingSearch dst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600696B token=0x600696B RVA=0x2120AD0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600696C")]
    [Address(RVA = "0x2120CD0", Offset = "0x211F6D0", VA = "0x182120CD0")]
    public int Add(in float3 min, in float3 max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600696C token=0x600696C RVA=0x2120CD0");
    }

    [Token(Token = "0x600696D")]
    [Address(RVA = "0x2120DE0", Offset = "0x211F7E0", VA = "0x182120DE0")]
    public bool RemoveAt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600696D token=0x600696D RVA=0x2120DE0");
    }

    [Token(Token = "0x600696E")]
    [Address(RVA = "0x2120F60", Offset = "0x211F960", VA = "0x182120F60")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600696E token=0x600696E RVA=0x2120F60");
    }

    [Token(Token = "0x600696F")]
    [Address(RVA = "0x2121070", Offset = "0x211FA70", VA = "0x182121070")]
    public NativeSlice<int> GetResults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600696F token=0x600696F RVA=0x2121070");
    }

    [Token(Token = "0x6006970")]
    [Address(RVA = "0x2121110", Offset = "0x211FB10", VA = "0x182121110")]
    public NativeSlice<int> Find(float3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006970 token=0x6006970 RVA=0x2121110");
    }

    [Token(Token = "0x6006971")]
    [Address(RVA = "0x21213B0", Offset = "0x211FDB0", VA = "0x1821213B0")]
    public JobHandle ScheduleFind(float3 point, [Optional] JobHandle dep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006971 token=0x6006971 RVA=0x21213B0");
    }

    [Token(Token = "0x6006972")]
    [Address(RVA = "0x2121970", Offset = "0x2120370", VA = "0x182121970")]
    public static bool ResizeIfNeeded(FastBoundingSearch search, int requiredCapacity, out FastBoundingSearch outSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006972 token=0x6006972 RVA=0x2121970");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6006973")]
    [Address(RVA = "0x2121AF0", Offset = "0x21204F0", VA = "0x182121AF0")]
    private PtrBlock GetPtrBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006973 token=0x6006973 RVA=0x2121AF0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6006974")]
    [Address(RVA = "0x2121B70", Offset = "0x2120570", VA = "0x182121B70")]
    private SingleQueryRawJob CreateQueryRawJob(float3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006974 token=0x6006974 RVA=0x2121B70");
    }
}
