// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace BitPacking;

[Token(Token = "0x2000021")]
public interface IBitWriter
{
    [Token(Token = "0x17000038")]
    byte[] Buffer
    {
        [Token(Token = "0x6000128")]
        get;
    }

    [Token(Token = "0x17000039")]
    bool IsOverflow
    {
        [Token(Token = "0x6000129")]
        get;
    }

    [Token(Token = "0x1700003A")]
    int BitsWritten
    {
        [Token(Token = "0x600012A")]
        get;
    }

    [Token(Token = "0x1700003B")]
    int BitsCount
    {
        [Token(Token = "0x600012B")]
        get;
    }

    [Token(Token = "0x1700003C")]
    int BytesWritten
    {
        [Token(Token = "0x600012C")]
        get;
    }

    [Token(Token = "0x1700003D")]
    int TotalBytes
    {
        [Token(Token = "0x600012D")]
        get;
    }

    [Token(Token = "0x600012E")]
    void WriteBits(uint value, int bits);

    [Token(Token = "0x600012F")]
    void WriteBytes(byte[] bytes, int startIndex, int length);

    [Token(Token = "0x6000130")]
    void WriteBytes(byte[] bytes);

    [Token(Token = "0x6000131")]
    void FlushBits();

    [Token(Token = "0x6000132")]
    void WriteByteAlign();

    [Token(Token = "0x6000133")]
    void Reset();
}
