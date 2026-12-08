// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Vaulting;

[Token(Token = "0x200283F")]
public interface IVaultingSettings
{
    [Token(Token = "0x17002527")]
    bool IsActive
    {
        [Token(Token = "0x600FBCF")]
        get;
    }

    [Token(Token = "0x17002528")]
    float VaultingInputTime
    {
        [Token(Token = "0x600FBD0")]
        get;
    }

    [Token(Token = "0x17002529")]
    IGridSettings GridSettings
    {
        [Token(Token = "0x600FBD1")]
        get;
    }

    [Token(Token = "0x1700252A")]
    IMovesSettings MovesSettings
    {
        [Token(Token = "0x600FBD2")]
        get;
    }
}
