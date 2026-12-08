// Native-backed managed reconstruction with explicit unrecovered erased-intrinsic logic.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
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
            // Reimplemented token=0x06001A8B nativeRVA=0x4A8F220.
            // Evidence: evidence/renderstack-search-storage-native.json.
            unsafe
            {
                ChunkCounts[chunk] = hits;
                if (Interlocked.Increment(ref UnsafeUtility.AsRef<int>(FinishedChunks)) == chunkCount)
                {
                    int count = ChunkCounts[0];
                    for (int index = 1; index < chunkCount; index++)
                    {
                        int chunkHits = ChunkCounts[index];
                        if (chunkHits != 0)
                        {
                            UnsafeUtility.MemMove(Indices + count, Indices + unchecked(index * ChunkSize), (long)chunkHits * sizeof(int));
                            count = unchecked(count + chunkHits);
                        }
                    }
                    *Count = count;
                }
            }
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
        get
        {
            // Reimplemented token=0x06001A81 nativeRVA=0x20D4E60.
            // Evidence: evidence/renderstack-search-storage-native.json.
            return _indices;
        }
    }

    [Token(Token = "0x17000966")]
    public int Count
    {
        [Token(Token = "0x6001A82")]
        [Address(RVA = "0x4A8EDE0", Offset = "0x4A8D7E0", VA = "0x184A8EDE0")]
        get
        {
            // Reimplemented token=0x06001A82 nativeRVA=0x4A8EDE0.
            // Evidence: evidence/renderstack-search-storage-native.json.
            return _counters[CountIndex];
        }
        [Token(Token = "0x6001A83")]
        [Address(RVA = "0x4A8EDF0", Offset = "0x4A8D7F0", VA = "0x184A8EDF0")]
        set
        {
            // Reimplemented token=0x06001A83 nativeRVA=0x4A8EDF0.
            // Evidence: evidence/renderstack-search-storage-native.json.
            _counters[CountIndex] = value;
        }
    }

    [Token(Token = "0x17000967")]
    public NativeSlice<int> Results
    {
        [Token(Token = "0x6001A84")]
        [Address(RVA = "0x4A8EE00", Offset = "0x4A8D800", VA = "0x184A8EE00")]
        get
        {
            // Reimplemented token=0x06001A84 nativeRVA=0x4A8EE00.
            // Evidence: evidence/renderstack-search-storage-native.json.
            return new NativeSlice<int>(_indices, 0, Count);
        }
    }

    [Token(Token = "0x6001A80")]
    [Address(RVA = "0x4A8E9C0", Offset = "0x4A8D3C0", VA = "0x184A8E9C0")]
    public SearchHits(int capacity, int chunkSize, Allocator allocator)
    {
        // Reimplemented token=0x06001A80 nativeRVA=0x4A8E9C0.
        // Evidence: evidence/renderstack-search-storage-native.json.
        _chunkSize = chunkSize;
        _indices = new NativeArray<int>(unchecked(capacity + 8), allocator, NativeArrayOptions.UninitializedMemory);
        _counters = new NativeArray<int>(2, allocator, NativeArrayOptions.ClearMemory);
        _chunkCounts = new NativeArray<int>(
            unchecked(capacity + chunkSize - 1) / chunkSize,
            allocator,
            NativeArrayOptions.UninitializedMemory
        );
        _lanes = CreateLanes(allocator);
    }

    [Token(Token = "0x6001A85")]
    [Address(RVA = "0x4A8EE90", Offset = "0x4A8D890", VA = "0x184A8EE90")]
    public Writer GetWriter()
    {
        // Reimplemented token=0x06001A85 nativeRVA=0x4A8EE90.
        // Evidence: evidence/renderstack-search-storage-native.json.
        unsafe
        {
            _counters[FinishedChunksIndex] = 0;
            int* counters = (int*)_counters.GetUnsafePtr();
            return new Writer
            {
                Indices = (int*)_indices.GetUnsafePtr(),
                Count = counters + CountIndex,
                FinishedChunks = counters + FinishedChunksIndex,
                ChunkCounts = (int*)_chunkCounts.GetUnsafePtr(),
                Lanes = (ulong*)_lanes.GetUnsafeReadOnlyPtr(),
                ChunkSize = _chunkSize,
            };
        }
    }

    [Token(Token = "0x6001A86")]
    [Address(RVA = "0x4A8EF20", Offset = "0x4A8D920", VA = "0x184A8EF20")]
    public void CopyTo(SearchHits dst)
    {
        // Reimplemented token=0x06001A86 nativeRVA=0x4A8EF20.
        // Evidence: evidence/renderstack-search-storage-native.json.
        int count = Count;
        unsafe
        {
            UnsafeUtility.MemCpy(dst._indices.GetUnsafePtr(), _indices.GetUnsafeReadOnlyPtr(), (long)count * sizeof(int));
        }
        dst.Count = count;
    }

    [Token(Token = "0x6001A87")]
    [Address(RVA = "0x4A8EFA0", Offset = "0x4A8D9A0", VA = "0x184A8EFA0", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06001A87 nativeRVA=0x4A8EFA0.
        // Evidence: evidence/renderstack-search-storage-native.json.
        if (_indices.IsCreated)
        {
            _indices.Dispose();
        }
        if (_counters.IsCreated)
        {
            _counters.Dispose();
        }
        if (_chunkCounts.IsCreated)
        {
            _chunkCounts.Dispose();
        }
        if (_lanes.IsCreated)
        {
            _lanes.Dispose();
        }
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
        // Reimplemented token=0x06001A89 nativeRVA=0x4A8F070.
        // Evidence: evidence/renderstack-search-storage-native.json.
        indices[count] = offset;
        count = unchecked(count + (mask & 1));
        indices[count] = unchecked(offset + 1);
        count = unchecked(count + ((mask >> 1) & 1));
        indices[count] = unchecked(offset + 2);
        count = unchecked(count + ((mask >> 2) & 1));
        indices[count] = unchecked(offset + 3);
        return unchecked(count + ((mask >> 3) & 1));
    }

    [Token(Token = "0x6001A8A")]
    [Address(RVA = "0x4A8F0E0", Offset = "0x4A8DAE0", VA = "0x184A8F0E0")]
    private static NativeArray<ulong> CreateLanes(Allocator allocator)
    {
        // Reimplemented token=0x06001A8A nativeRVA=0x4A8F0E0.
        // Evidence: evidence/renderstack-search-storage-native.json.
        NativeArray<ulong> lanes = new NativeArray<ulong>(256, allocator, NativeArrayOptions.UninitializedMemory);
        for (int mask = 0; mask < 256; mask++)
        {
            ulong packed = 0;
            int shift = 0;
            for (int lane = 0; lane < 8; lane++)
            {
                if ((mask & (1 << lane)) != 0)
                {
                    packed |= (ulong)lane << shift;
                    shift += 8;
                }
            }
            lanes[mask] = packed;
        }
        return lanes;
    }
}
