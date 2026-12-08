// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace BitPacking;

[Token(Token = "0x2000008")]
public class BitWriter : IBitWriter
{
    [Token(Token = "0x40000F4")]
    [FieldOffset(Offset = "0x10")]
    private readonly unsafe uint* _data;

    [Token(Token = "0x40000F5")]
    [FieldOffset(Offset = "0x18")]
    private readonly byte[] _bufferBytes;

    [Token(Token = "0x40000F6")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _wordsCount;

    [Token(Token = "0x40000F7")]
    [FieldOffset(Offset = "0x24")]
    private readonly int _bitsCount;

    [Token(Token = "0x40000F8")]
    [FieldOffset(Offset = "0x28")]
    private ulong _scratch;

    [Token(Token = "0x40000F9")]
    [FieldOffset(Offset = "0x30")]
    private int _bitIndex;

    [Token(Token = "0x40000FA")]
    [FieldOffset(Offset = "0x34")]
    private int _wordIndex;

    [Token(Token = "0x40000FB")]
    [FieldOffset(Offset = "0x38")]
    private bool _isOverflow;

    [Token(Token = "0x40000FC")]
    [FieldOffset(Offset = "0x3C")]
    private int _bitsWritten;

    [Token(Token = "0x1700000E")]
    public byte[] Buffer
    {
        [Token(Token = "0x600004C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=0x765DD0"); }
    }

    [Token(Token = "0x1700000F")]
    public bool IsOverflow
    {
        [Token(Token = "0x600004D")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=0x73CB70"); }
    }

    [Token(Token = "0x17000010")]
    public int BitsWritten
    {
        [Token(Token = "0x600004E")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=0x871A80"); }
    }

    [Token(Token = "0x17000011")]
    public int BitsCount
    {
        [Token(Token = "0x600004F")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=0x70EAE0"); }
    }

    [Token(Token = "0x17000012")]
    public int BytesWritten
    {
        [Token(Token = "0x6000050")]
        [Address(RVA = "0x260BA60", Offset = "0x260A460", VA = "0x18260BA60", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=0x260BA60"); }
    }

    [Token(Token = "0x17000013")]
    public int TotalBytes
    {
        [Token(Token = "0x6000051")]
        [Address(RVA = "0x260BA70", Offset = "0x260A470", VA = "0x18260BA70", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=0x260BA70"); }
    }

    [Token(Token = "0x600004B")]
    [Address(RVA = "0x260B9B0", Offset = "0x260A3B0", VA = "0x18260B9B0")]
    public BitWriter(byte[] bufferBytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=0x260B9B0");
    }

    [Token(Token = "0x6000052")]
    [Address(RVA = "0x260BA80", Offset = "0x260A480", VA = "0x18260BA80", Slot = "10")]
    public void WriteBits(uint value, int bits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=0x260BA80");
    }

    [Token(Token = "0x6000053")]
    [Address(RVA = "0x260BB00", Offset = "0x260A500", VA = "0x18260BB00", Slot = "11")]
    public void WriteBytes(byte[] bytes, int startIndex, int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000053 token=0x6000053 RVA=0x260BB00");
    }

    [Token(Token = "0x6000054")]
    [Address(RVA = "0x260BD20", Offset = "0x260A720", VA = "0x18260BD20", Slot = "12")]
    public void WriteBytes(byte[] bytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000054 token=0x6000054 RVA=0x260BD20");
    }

    [Token(Token = "0x6000055")]
    [Address(RVA = "0x260BD50", Offset = "0x260A750", VA = "0x18260BD50", Slot = "14")]
    public void WriteByteAlign()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000055 token=0x6000055 RVA=0x260BD50");
    }

    [Token(Token = "0x6000056")]
    [Address(RVA = "0x260BDC0", Offset = "0x260A7C0", VA = "0x18260BDC0", Slot = "15")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000056 token=0x6000056 RVA=0x260BDC0");
    }

    [Token(Token = "0x6000057")]
    [Address(RVA = "0x260BDE0", Offset = "0x260A7E0", VA = "0x18260BDE0", Slot = "13")]
    public void FlushBits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000057 token=0x6000057 RVA=0x260BDE0");
    }

    [Token(Token = "0x6000058")]
    [Address(RVA = "0x260BE10", Offset = "0x260A810", VA = "0x18260BE10")]
    private int GetAlignBits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=0x260BE10");
    }
}
