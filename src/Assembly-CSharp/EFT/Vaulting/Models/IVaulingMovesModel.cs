// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028AD")]
public interface IVaulingMovesModel
{
    [Token(Token = "0x1700266A")]
    float MinVaultingHeight
    {
        [Token(Token = "0x600FF98")]
        get;
    }

    [Token(Token = "0x1700266B")]
    float MaxVaultingHeight
    {
        [Token(Token = "0x600FF99")]
        get;
    }

    [Token(Token = "0x1700266C")]
    float MinVaultingLength
    {
        [Token(Token = "0x600FF9A")]
        get;
    }

    [Token(Token = "0x1700266D")]
    float MaxVaultingLength
    {
        [Token(Token = "0x600FF9B")]
        get;
    }

    [Token(Token = "0x1700266E")]
    IVaultingMove VaultState
    {
        [Token(Token = "0x600FF9C")]
        get;
    }

    [Token(Token = "0x1700266F")]
    IVaultingMove ClimbState
    {
        [Token(Token = "0x600FF9D")]
        get;
    }
}
