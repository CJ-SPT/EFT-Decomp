// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A71")]
public sealed class ByteSegmentRingBuffer
{
    [Token(Token = "0x2002A72")]
    private readonly struct TimestampedSegment
    {
        [Token(Token = "0x400EA15")]
        [FieldOffset(Offset = "0x0")]
        public readonly ArraySegment<byte> Segment;

        [Token(Token = "0x400EA16")]
        [FieldOffset(Offset = "0x10")]
        public readonly double Time;

        [Token(Token = "0x6010933")]
        [Address(RVA = "0xF636B0", Offset = "0xF620B0", VA = "0x180F636B0")]
        public TimestampedSegment(ArraySegment<byte> segment, double time)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010933 token=0x6010933 RVA=0xF636B0");
        }
    }

    [Token(Token = "0x400EA11")]
    [FieldOffset(Offset = "0x10")]
    private readonly TimestampedSegment[] _buffer;

    [Token(Token = "0x400EA12")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _capacity;

    [Token(Token = "0x400EA13")]
    [FieldOffset(Offset = "0x1C")]
    private int _head;

    [Token(Token = "0x400EA14")]
    [FieldOffset(Offset = "0x20")]
    private int _count;

    [Token(Token = "0x1700281B")]
    public int Count
    {
        [Token(Token = "0x601092A")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x0601092A nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._count;
        }
    }

    [Token(Token = "0x1700281C")]
    public int Capacity
    {
        [Token(Token = "0x601092B")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x0601092B nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._capacity;
        }
    }

    [Token(Token = "0x601092C")]
    [Address(RVA = "0xF62C30", Offset = "0xF61630", VA = "0x180F62C30")]
    public ByteSegmentRingBuffer(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601092C token=0x601092C RVA=0xF62C30");
    }

    [Token(Token = "0x601092D")]
    [Address(RVA = "0xF62CE0", Offset = "0xF616E0", VA = "0x180F62CE0")]
    public bool EnqueueOverwriteOldest(ArraySegment<byte> segment, double time, out ArraySegment<byte> overwritten)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601092D token=0x601092D RVA=0xF62CE0");
    }

    [Token(Token = "0x601092E")]
    [Address(RVA = "0xF62FC0", Offset = "0xF619C0", VA = "0x180F62FC0")]
    public bool TryEnqueue(ArraySegment<byte> segment, double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601092E token=0x601092E RVA=0xF62FC0");
    }

    [Token(Token = "0x601092F")]
    [Address(RVA = "0xF63110", Offset = "0xF61B10", VA = "0x180F63110")]
    public int CopyLastTo(ArraySegment<byte>[] destination, double[] destinationTimes, int maxCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601092F token=0x601092F RVA=0xF63110");
    }

    [Token(Token = "0x6010930")]
    [Address(RVA = "0xF632D0", Offset = "0xF61CD0", VA = "0x180F632D0")]
    public int CopyFirstTo(ArraySegment<byte>[] destination, int maxCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010930 token=0x6010930 RVA=0xF632D0");
    }

    [Token(Token = "0x6010931")]
    [Address(RVA = "0xF63440", Offset = "0xF61E40", VA = "0x180F63440")]
    public int CopyFirstTo(ArraySegment<byte>[] destination, double[] destinationTimes, int maxCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010931 token=0x6010931 RVA=0xF63440");
    }

    [Token(Token = "0x6010932")]
    [Address(RVA = "0xF635D0", Offset = "0xF61FD0", VA = "0x180F635D0")]
    public bool TryDequeue(out ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010932 token=0x6010932 RVA=0xF635D0");
    }
}
