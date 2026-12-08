// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20005E4")]
public interface IAIDataGrenedaThrowPlace
{
    [Token(Token = "0x1700070A")]
    List<AIDataGrenedaThrowPair> PointToThrowA
    {
        [Token(Token = "0x6002C47")]
        get;
    }

    [Token(Token = "0x1700070B")]
    AIGreandeAng AIGreandeAng
    {
        [Token(Token = "0x6002C48")]
        get;
    }

    [Token(Token = "0x1700070C")]
    string Name
    {
        [Token(Token = "0x6002C49")]
        get;
    }

    [Token(Token = "0x1700070D")]
    bool IsActive
    {
        [Token(Token = "0x6002C4A")]
        get;
    }

    [Token(Token = "0x6002C4B")]
    bool CanThrowTo();

    [Token(Token = "0x6002C4C")]
    void SetStartThrow();
}
