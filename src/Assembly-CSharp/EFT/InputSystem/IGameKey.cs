// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x2002326")]
public interface IGameKey
{
    [Token(Token = "0x17001FFC")]
    bool ReleaseNextFrame
    {
        [Token(Token = "0x600E09D")]
        get;
        [Token(Token = "0x600E09E")]
        set;
    }

    [Token(Token = "0x17001FFD")]
    bool IsAxis
    {
        [Token(Token = "0x600E09F")]
        get;
    }

    [Token(Token = "0x17001FFE")]
    InputCombination InUseBy
    {
        [Token(Token = "0x600E0A1")]
        get;
        [Token(Token = "0x600E0A2")]
        set;
    }

    [Token(Token = "0x17001FFF")]
    EKeyPress Press
    {
        [Token(Token = "0x600E0A3")]
        get;
        [Token(Token = "0x600E0A4")]
        set;
    }

    [Token(Token = "0x600E0A0")]
    float GetValue();
}
