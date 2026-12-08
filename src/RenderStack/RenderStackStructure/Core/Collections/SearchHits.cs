// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003EE")]
internal struct SearchHits : IDisposable
{
    [Token(Token = "0x20003EF")]
    public struct Writer
    {
        [Token(Token = "0x4001999")]
        [FieldOffset(Offset = "0x0")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe int* Indices;

        [Token(Token = "0x400199A")]
        [FieldOffset(Offset = "0x8")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe int* Count;

        [Token(Token = "0x400199B")]
        [FieldOffset(Offset = "0x10")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe int* FinishedChunks;

        [Token(Token = "0x400199C")]
        [FieldOffset(Offset = "0x18")]
        [NativeDisableUnsafePtrRestriction]
        public unsafe int* ChunkCounts;

        [Token(Token = "0x400199D")]
        [FieldOffset(Offset = "0x20")]
        [NativeDisableUnsafePtrRestriction]
        [ReadOnly]
        public unsafe ulong* Lanes;

        [Token(Token = "0x400199E")]
        [FieldOffset(Offset = "0x28")]
        public int ChunkSize;

        [Token(Token = "0x6001A8B")]
        [Address(RVA = "0x4A8F220", Offset = "0x4A8DC20", VA = "0x184A8F220")]
        public void FinishChunk(int chunk, int chunkCount, int hits)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8B token=0x6001A8B RVA=0x4A8F220");
        }
    }

    [Token(Token = "0x4001992")]
    private const int CountIndex = 0;

    [Token(Token = "0x4001993")]
    private const int FinishedChunksIndex = 1;

    [Token(Token = "0x4001994")]
    [FieldOffset(Offset = "0x0")]
    private readonly int _chunkSize;

    [Token(Token = "0x4001995")]
    [FieldOffset(Offset = "0x8")]
    private NativeArray<int> _indices;

    [Token(Token = "0x4001996")]
    [FieldOffset(Offset = "0x18")]
    private NativeArray<int> _counters;

    [Token(Token = "0x4001997")]
    [FieldOffset(Offset = "0x28")]
    private NativeArray<int> _chunkCounts;

    [Token(Token = "0x4001998")]
    [FieldOffset(Offset = "0x38")]
    private NativeArray<ulong> _lanes;

    [Token(Token = "0x17000965")]
    public NativeArray<int> Indices
    {
        [Token(Token = "0x6001A81")]
        [Address(RVA = "0x20D4E60", Offset = "0x20D3860", VA = "0x1820D4E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A81 token=0x6001A81 RVA=0x20D4E60"); }
    }

    [Token(Token = "0x17000966")]
    public int Count
    {
        [Token(Token = "0x6001A82")]
        [Address(RVA = "0x4A8EDE0", Offset = "0x4A8D7E0", VA = "0x184A8EDE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A82 token=0x6001A82 RVA=0x4A8EDE0"); }
        [Token(Token = "0x6001A83")]
        [Address(RVA = "0x4A8EDF0", Offset = "0x4A8D7F0", VA = "0x184A8EDF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A83 token=0x6001A83 RVA=0x4A8EDF0"); }
    }

    [Token(Token = "0x17000967")]
    public NativeSlice<int> Results
    {
        [Token(Token = "0x6001A84")]
        [Address(RVA = "0x4A8EE00", Offset = "0x4A8D800", VA = "0x184A8EE00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A84 token=0x6001A84 RVA=0x4A8EE00"); }
    }

    [Token(Token = "0x6001A80")]
    [Address(RVA = "0x4A8E9C0", Offset = "0x4A8D3C0", VA = "0x184A8E9C0")]
    public SearchHits(int capacity, int chunkSize, Allocator allocator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A80 token=0x6001A80 RVA=0x4A8E9C0");
    }

    [Token(Token = "0x6001A85")]
    [Address(RVA = "0x4A8EE90", Offset = "0x4A8D890", VA = "0x184A8EE90")]
    public Writer GetWriter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A85 token=0x6001A85 RVA=0x4A8EE90");
    }

    [Token(Token = "0x6001A86")]
    [Address(RVA = "0x4A8EF20", Offset = "0x4A8D920", VA = "0x184A8EF20")]
    public void CopyTo(SearchHits dst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A86 token=0x6001A86 RVA=0x4A8EF20");
    }

    [Token(Token = "0x6001A87")]
    [Address(RVA = "0x4A8EFA0", Offset = "0x4A8D9A0", VA = "0x184A8EFA0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A87 token=0x6001A87 RVA=0x4A8EFA0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A88")]
    [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
    public static unsafe int Store8(int* indices, int count, ulong* lanes, int mask, int offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A88 token=0x6001A88 RVA=0x947D40");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001A89")]
    [Address(RVA = "0x4A8F070", Offset = "0x4A8DA70", VA = "0x184A8F070")]
    public static unsafe int Store4(int* indices, int count, int mask, int offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A89 token=0x6001A89 RVA=0x4A8F070");
    }

    [Token(Token = "0x6001A8A")]
    [Address(RVA = "0x4A8F0E0", Offset = "0x4A8DAE0", VA = "0x184A8F0E0")]
    private static NativeArray<ulong> CreateLanes(Allocator allocator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8A token=0x6001A8A RVA=0x4A8F0E0");
    }
}
