// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200009F")]
public interface ITOD_Time
{
    [Token(Token = "0x17000138")]
    GameDateTime GameDateTime
    {
        [Token(Token = "0x60003C1")]
        get;
        [Token(Token = "0x60003C2")]
        set;
    }

    [Token(Token = "0x17000139")]
    bool LockCurrentTime
    {
        [Token(Token = "0x60003C3")]
        get;
        [Token(Token = "0x60003C4")]
        set;
    }

    [Token(Token = "0x60003C5")]
    void AddSeconds(float i);
}
