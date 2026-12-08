// Native-backed managed reconstruction; external Unity allocation/memory APIs remain dependencies.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003D5")]
internal struct AabbStreams : IDisposable
{
    [Token(Token = "0x400191D")]
    public const int MinX = 0;

    [Token(Token = "0x400191E")]
    public const int MinY = 1;

    [Token(Token = "0x400191F")]
    public const int MinZ = 2;

    [Token(Token = "0x4001920")]
    public const int MaxX = 3;

    [Token(Token = "0x4001921")]
    public const int MaxY = 4;

    [Token(Token = "0x4001922")]
    public const int MaxZ = 5;

    [Token(Token = "0x4001923")]
    public const int Extra = 6;

    [Token(Token = "0x4001924")]
    private const int BoundsStreamCount = 6;

    [Token(Token = "0x4001925")]
    private const int Alignment = 64;

    [Token(Token = "0x4001926")]
    [FieldOffset(Offset = "0x0")]
    private readonly Allocator _allocator;

    [Token(Token = "0x4001927")]
    [FieldOffset(Offset = "0x4")]
    private readonly int _streamCount;

    [Token(Token = "0x4001928")]
    [FieldOffset(Offset = "0x8")]
    [NativeDisableUnsafePtrRestriction]
    private unsafe float* _data;

    [Token(Token = "0x4001929")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly int Stride__BackingField;

    [Token(Token = "0x17000950")]
    public readonly int Stride
    {
        [Token(Token = "0x60019E3")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019E3 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-search-storage-native.json.
            return Stride__BackingField;
        }
    }

    [Token(Token = "0x60019E2")]
    [Address(RVA = "0x4A890C0", Offset = "0x4A87AC0", VA = "0x184A890C0")]
    public AabbStreams(int capacity, Allocator allocator, int extraStreams = 0)
    {
        // Reimplemented token=0x060019E2 nativeRVA=0x4A890C0.
        // Evidence: evidence/renderstack-search-storage-native.json.
        _allocator = allocator;
        _streamCount = unchecked(BoundsStreamCount + extraStreams);
        Stride__BackingField = unchecked(capacity + 15) & ~15;
        unsafe
        {
            _data = (float*)
                UnsafeUtility.Malloc(unchecked((long)_streamCount * Stride__BackingField * sizeof(float)), Alignment, allocator);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60019E4")]
    [Address(RVA = "0x4A89110", Offset = "0x4A87B10", VA = "0x184A89110")]
    public unsafe float* Stream(int index)
    {
        // Reimplemented token=0x060019E4 nativeRVA=0x4A89110.
        // Evidence: evidence/renderstack-search-storage-native.json.
        return _data + (long)Stride * index;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60019E5")]
    [Address(RVA = "0x4A89130", Offset = "0x4A87B30", VA = "0x184A89130")]
    public void Write(int index, float3 min, float3 max)
    {
        // Reimplemented token=0x060019E5 nativeRVA=0x4A89130.
        // Evidence: evidence/renderstack-search-storage-native.json.
        unsafe
        {
            Stream(MinX)[index] = min.x;
            Stream(MinY)[index] = min.y;
            Stream(MinZ)[index] = min.z;
            Stream(MaxX)[index] = max.x;
            Stream(MaxY)[index] = max.y;
            Stream(MaxZ)[index] = max.z;
        }
    }

    [Token(Token = "0x60019E6")]
    [Address(RVA = "0x4A89210", Offset = "0x4A87C10", VA = "0x184A89210")]
    public void Move(int dst, int src)
    {
        // Reimplemented token=0x060019E6 nativeRVA=0x4A89210.
        // Evidence: evidence/renderstack-search-storage-native.json.
        unsafe
        {
            for (int stream = 0; stream < _streamCount; stream++)
            {
                float* data = Stream(stream);
                data[dst] = data[src];
            }
        }
    }

    [Token(Token = "0x60019E7")]
    [Address(RVA = "0x4A89270", Offset = "0x4A87C70", VA = "0x184A89270")]
    public void Fill(int start, int end, float min, float max)
    {
        // Reimplemented token=0x060019E7 nativeRVA=0x4A89270.
        // Evidence: evidence/renderstack-search-storage-native.json.
        for (int stream = MinX; stream <= MinZ; stream++)
        {
            Fill(stream, start, end, min);
        }
        for (int stream = MaxX; stream <= MaxZ; stream++)
        {
            Fill(stream, start, end, max);
        }
    }

    [Token(Token = "0x60019E8")]
    [Address(RVA = "0x4A89370", Offset = "0x4A87D70", VA = "0x184A89370")]
    public void Fill(int stream, int start, int end, float value)
    {
        // Reimplemented token=0x060019E8 nativeRVA=0x4A89370.
        // Evidence: evidence/renderstack-search-storage-native.json.
        if (end > start)
        {
            unsafe
            {
                UnsafeUtility.MemCpyReplicate(Stream(stream) + start, &value, sizeof(float), unchecked(end - start));
            }
        }
    }

    [Token(Token = "0x60019E9")]
    [Address(RVA = "0x4A893C0", Offset = "0x4A87DC0", VA = "0x184A893C0")]
    public void CopyTo(AabbStreams dst, int count)
    {
        // Reimplemented token=0x060019E9 nativeRVA=0x4A893C0.
        // Evidence: evidence/renderstack-search-storage-native.json.
        unsafe
        {
            for (int stream = 0; stream < _streamCount; stream++)
            {
                UnsafeUtility.MemCpy(dst.Stream(stream), Stream(stream), (long)count * sizeof(float));
            }
        }
    }

    [Token(Token = "0x60019EA")]
    [Address(RVA = "0x4A89490", Offset = "0x4A87E90", VA = "0x184A89490", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x060019EA nativeRVA=0x4A89490.
        // Evidence: evidence/renderstack-search-storage-native.json.
        unsafe
        {
            if (_data != null)
            {
                UnsafeUtility.Free(_data, _allocator);
                _data = null;
            }
        }
    }
}
