// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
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

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002B7")]
internal sealed class Bounds2Index : IDisposable
{
    [Token(Token = "0x20002B8")]
    private struct PtrBlock
    {
        [Token(Token = "0x4001236")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MinX;

        [Token(Token = "0x4001237")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MinY;

        [Token(Token = "0x4001238")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MaxX;

        [Token(Token = "0x4001239")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe float4* MaxY;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x6001277")]
        [Address(RVA = "0x4B74BC0", Offset = "0x4B735C0", VA = "0x184B74BC0")]
        public void Set(int index, in Bounds2 bounds)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001277 token=0x6001277 RVA=0x4B74BC0");
        }
    }

    [Token(Token = "0x20002B9")]
    [BurstCompile(
        FloatMode = FloatMode.Fast,
        FloatPrecision = FloatPrecision.Low,
        OptimizeFor = OptimizeFor.Performance,
        CompileSynchronously = true
    )]
    private struct QueryAllRawJob : IJob
    {
        [Token(Token = "0x400123A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MinX;

        [Token(Token = "0x400123B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MinY;

        [Token(Token = "0x400123C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MaxX;

        [Token(Token = "0x400123D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [NativeDisableUnsafePtrRestriction]
        [NoAlias]
        [ReadOnly]
        public unsafe float4* MaxY;

        [Token(Token = "0x400123E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<int> Results;

        [Token(Token = "0x400123F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<int> ResultCount;

        [Token(Token = "0x4001240")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Bounds2 Query;

        [Token(Token = "0x4001241")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public int Count;

        [Token(Token = "0x6001278")]
        [Address(RVA = "0x4B74C30", Offset = "0x4B73630", VA = "0x184B74C30", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001278 token=0x6001278 RVA=0x4B74C30");
        }
    }

    [Token(Token = "0x20002BA")]
    [BurstCompile(
        FloatMode = FloatMode.Fast,
        FloatPrecision = FloatPrecision.Low,
        OptimizeFor = OptimizeFor.Performance,
        CompileSynchronously = true
    )]
    private struct QuerySourceRawJob : IJob
    {
        [Token(Token = "0x4001242")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [ReadOnly]
        [NoAlias]
        public NativeArray<Bounds2> Bounds;

        [Token(Token = "0x4001243")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [ReadOnly]
        [NoAlias]
        public NativeArray<int> SourceIndices;

        [Token(Token = "0x4001244")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<int> Results;

        [Token(Token = "0x4001245")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [WriteOnly]
        [NoAlias]
        public NativeArray<int> ResultCount;

        [Token(Token = "0x4001246")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Bounds2 Query;

        [Token(Token = "0x4001247")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public int SourceCount;

        [Token(Token = "0x6001279")]
        [Address(RVA = "0x4B75010", Offset = "0x4B73A10", VA = "0x184B75010", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001279 token=0x6001279 RVA=0x4B75010");
        }
    }

    [Token(Token = "0x400122E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Allocator _allocator;

    [Token(Token = "0x400122F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private NativeArray<float4> _minX;

    [Token(Token = "0x4001230")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private NativeArray<float4> _minY;

    [Token(Token = "0x4001231")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private NativeArray<float4> _maxX;

    [Token(Token = "0x4001232")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private NativeArray<float4> _maxY;

    [Token(Token = "0x4001233")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private NativeArray<Bounds2> _bounds;

    [Token(Token = "0x4001234")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private int Count__BackingField;

    [Token(Token = "0x4001235")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private int Capacity__BackingField;

    [Token(Token = "0x17000741")]
    public int Count
    {
        [Token(Token = "0x6001268")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001268 nativeRVA=0x739D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Count__BackingField;
        }
        [Token(Token = "0x6001269")]
        [Address(RVA = "0x8F0E70", Offset = "0x8EF870", VA = "0x1808F0E70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001269 nativeRVA=0x8F0E70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Count__BackingField = value;
        }
    }

    [Token(Token = "0x17000742")]
    public int Capacity
    {
        [Token(Token = "0x600126A")]
        [Address(RVA = "0xCC4400", Offset = "0xCC2E00", VA = "0x180CC4400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600126A nativeRVA=0xCC4400.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Capacity__BackingField;
        }
        [Token(Token = "0x600126B")]
        [Address(RVA = "0x1350550", Offset = "0x134EF50", VA = "0x181350550")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600126B nativeRVA=0x1350550.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Capacity__BackingField = value;
        }
    }

    [Token(Token = "0x600126C")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public Bounds2Index([Optional] [MetadataOffset(Offset = "0x1C35CF")] Allocator allocator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126C token=0x600126C RVA=0x6C2010");
    }

    [Token(Token = "0x600126D")]
    [Address(RVA = "0x4B73F50", Offset = "0x4B72950", VA = "0x184B73F50")]
    public void EnsureCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126D token=0x600126D RVA=0x4B73F50");
    }

    [Token(Token = "0x600126E")]
    [Address(RVA = "0x4B74250", Offset = "0x4B72C50", VA = "0x184B74250")]
    public void Set(int index, in Bounds2 bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126E token=0x600126E RVA=0x4B74250");
    }

    [Token(Token = "0x600126F")]
    [Address(RVA = "0x4B74320", Offset = "0x4B72D20", VA = "0x184B74320")]
    public void Find(in Bounds2 query, NativeArray<int> results, NativeArray<int> resultCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600126F token=0x600126F RVA=0x4B74320");
    }

    [Token(Token = "0x6001270")]
    [Address(RVA = "0x4B74530", Offset = "0x4B72F30", VA = "0x184B74530")]
    public void Find(
        in Bounds2 query,
        NativeArray<int> sourceIndices,
        int sourceCount,
        NativeArray<int> results,
        NativeArray<int> resultCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001270 token=0x6001270 RVA=0x4B74530");
    }

    [Token(Token = "0x6001271")]
    [Address(RVA = "0x4B74720", Offset = "0x4B73120", VA = "0x184B74720", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001271 token=0x6001271 RVA=0x4B74720");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001272")]
    [Address(RVA = "0x4B74890", Offset = "0x4B73290", VA = "0x184B74890")]
    private static int BlockCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001272 token=0x6001272 RVA=0x4B74890");
    }

    [Token(Token = "0x6001273")]
    [Address(RVA = "0x4B748A0", Offset = "0x4B732A0", VA = "0x184B748A0")]
    private void Resize(ref NativeArray<float4> array, int blockCapacity, float pad)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001273 token=0x6001273 RVA=0x4B748A0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001274")]
    [Address(RVA = "0x4B74A80", Offset = "0x4B73480", VA = "0x184B74A80")]
    private PtrBlock Ptrs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001274 token=0x6001274 RVA=0x4B74A80");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001275")]
    [Address(RVA = "0x4B74AE0", Offset = "0x4B734E0", VA = "0x184B74AE0")]
    private QueryAllRawJob QueryAllJob(NativeArray<int> results, NativeArray<int> resultCount, in Bounds2 query)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001275 token=0x6001275 RVA=0x4B74AE0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001276")]
    [Address(RVA = "0x4B74B80", Offset = "0x4B73580", VA = "0x184B74B80")]
    private QuerySourceRawJob QuerySourceJob(
        NativeArray<int> results,
        NativeArray<int> resultCount,
        in Bounds2 query,
        NativeArray<int> sourceIndices,
        int sourceCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001276 token=0x6001276 RVA=0x4B74B80");
    }
}
