// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace BitPacking;

[Token(Token = "0x2000006")]
public class BitReader : IBitReader
{
    [Token(Token = "0x40000E9")]
    [FieldOffset(Offset = "0x10")]
    private readonly unsafe uint* _data;

    [Token(Token = "0x40000EA")]
    [FieldOffset(Offset = "0x18")]
    private readonly byte[] _bufferBytes;

    [Token(Token = "0x40000EB")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _wordsCount;

    [Token(Token = "0x40000EC")]
    [FieldOffset(Offset = "0x24")]
    private readonly int _bitsCount;

    [Token(Token = "0x40000ED")]
    [FieldOffset(Offset = "0x28")]
    private int _bitsRead;

    [Token(Token = "0x40000EE")]
    [FieldOffset(Offset = "0x30")]
    private ulong _scratch;

    [Token(Token = "0x40000EF")]
    [FieldOffset(Offset = "0x38")]
    private int _bitIndex;

    [Token(Token = "0x40000F0")]
    [FieldOffset(Offset = "0x3C")]
    private int _wordIndex;

    [Token(Token = "0x40000F1")]
    [FieldOffset(Offset = "0x40")]
    private bool _isOverflow;

    [Token(Token = "0x40000F2")]
    [FieldOffset(Offset = "0x41")]
    private bool _isVirgin;

    [Token(Token = "0x17000001")]
    public byte[] Buffer
    {
        [Token(Token = "0x6000005")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000002")]
    public bool IsOverflow
    {
        [Token(Token = "0x6000006")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x756830"); }
    }

    [Token(Token = "0x17000003")]
    public int BitsRead
    {
        [Token(Token = "0x6000007")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x75EB90"); }
    }

    [Token(Token = "0x17000004")]
    public int BitsCount
    {
        [Token(Token = "0x6000008")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x70EAE0"); }
    }

    [Token(Token = "0x17000005")]
    public int BytesRead
    {
        [Token(Token = "0x6000009")]
        [Address(RVA = "0x26090D0", Offset = "0x2607AD0", VA = "0x1826090D0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x26090D0"); }
    }

    [Token(Token = "0x17000006")]
    public int TotalBytes
    {
        [Token(Token = "0x600000A")]
        [Address(RVA = "0x26090E0", Offset = "0x2607AE0", VA = "0x1826090E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x26090E0"); }
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x2609020", Offset = "0x2607A20", VA = "0x182609020")]
    public BitReader(byte[] bufferBytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x2609020");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x26090F0", Offset = "0x2607AF0", VA = "0x1826090F0", Slot = "9")]
    public uint ReadBits(int bits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x26090F0");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x26091A0", Offset = "0x2607BA0", VA = "0x1826091A0", Slot = "10")]
    public void ReadBytes(byte[] destination, int destinationStartIndex, int bytesCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x26091A0");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x2609480", Offset = "0x2607E80", VA = "0x182609480", Slot = "11")]
    public int GetAlignBits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x2609480");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x26094B0", Offset = "0x2607EB0", VA = "0x1826094B0", Slot = "12")]
    public void ReadAlign()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x26094B0");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x26094E0", Offset = "0x2607EE0", VA = "0x1826094E0", Slot = "13")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x26094E0");
    }
}
