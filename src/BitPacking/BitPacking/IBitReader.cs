// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace BitPacking;

[Token(Token = "0x200001C")]
public interface IBitReader
{
    [Token(Token = "0x1700002C")]
    byte[] Buffer
    {
        [Token(Token = "0x60000E3")]
        get;
    }

    [Token(Token = "0x1700002D")]
    bool IsOverflow
    {
        [Token(Token = "0x60000E4")]
        get;
    }

    [Token(Token = "0x1700002E")]
    int BitsRead
    {
        [Token(Token = "0x60000E5")]
        get;
    }

    [Token(Token = "0x1700002F")]
    int BitsCount
    {
        [Token(Token = "0x60000E6")]
        get;
    }

    [Token(Token = "0x17000030")]
    int BytesRead
    {
        [Token(Token = "0x60000E7")]
        get;
    }

    [Token(Token = "0x60000E8")]
    uint ReadBits(int bits);

    [Token(Token = "0x60000E9")]
    void ReadBytes(byte[] destination, int destinationStartIndex, int bytesCount);

    [Token(Token = "0x60000EA")]
    int GetAlignBits();

    [Token(Token = "0x60000EB")]
    void ReadAlign();

    [Token(Token = "0x60000EC")]
    void Reset();
}
