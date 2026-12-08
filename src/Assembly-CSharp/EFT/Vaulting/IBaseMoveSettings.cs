// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Vaulting;

[Token(Token = "0x2002842")]
public interface IBaseMoveSettings
{
    [Token(Token = "0x17002537")]
    bool IsActive
    {
        [Token(Token = "0x600FBDF")]
        get;
    }

    [Token(Token = "0x17002538")]
    float MaxWithoutHandHeight
    {
        [Token(Token = "0x600FBE0")]
        get;
    }

    [Token(Token = "0x17002539")]
    IMoveRestrictions MoveRestrictions
    {
        [Token(Token = "0x600FBE1")]
        get;
    }

    [Token(Token = "0x1700253A")]
    IAutoMoveRestrictions AutoMoveRestrictions
    {
        [Token(Token = "0x600FBE2")]
        get;
    }
}
