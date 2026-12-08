// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Vaulting;

[Token(Token = "0x2002845")]
public interface IVaultingRestrictions
{
    [Token(Token = "0x1700253C")]
    bool IsActive
    {
        [Token(Token = "0x600FBE4")]
        get;
    }

    [Token(Token = "0x1700253D")]
    float MinDistantToInteract
    {
        [Token(Token = "0x600FBE5")]
        get;
    }

    [Token(Token = "0x1700253E")]
    float MinHeight
    {
        [Token(Token = "0x600FBE6")]
        get;
    }

    [Token(Token = "0x1700253F")]
    float MaxHeight
    {
        [Token(Token = "0x600FBE7")]
        get;
    }

    [Token(Token = "0x17002540")]
    float MinLength
    {
        [Token(Token = "0x600FBE8")]
        get;
    }

    [Token(Token = "0x17002541")]
    float MaxLength
    {
        [Token(Token = "0x600FBE9")]
        get;
    }
}
