// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x200288C")]
public interface IAutomaticVaultingModel
{
    [Token(Token = "0x170025AC")]
    float MinVaultHeight
    {
        [Token(Token = "0x600FE48")]
        get;
    }

    [Token(Token = "0x170025AD")]
    float MaxVaultHeight
    {
        [Token(Token = "0x600FE49")]
        get;
    }

    [Token(Token = "0x170025AE")]
    float MinVaultLength
    {
        [Token(Token = "0x600FE4A")]
        get;
    }

    [Token(Token = "0x170025AF")]
    float MaxVaultLength
    {
        [Token(Token = "0x600FE4B")]
        get;
    }

    [Token(Token = "0x170025B0")]
    float MinClimbHeight
    {
        [Token(Token = "0x600FE4C")]
        get;
    }

    [Token(Token = "0x170025B1")]
    float MaxClimbHeight
    {
        [Token(Token = "0x600FE4D")]
        get;
    }

    [Token(Token = "0x170025B2")]
    float MinClimbLength
    {
        [Token(Token = "0x600FE4E")]
        get;
    }

    [Token(Token = "0x170025B3")]
    float MaxClimbLength
    {
        [Token(Token = "0x600FE4F")]
        get;
    }

    [Token(Token = "0x170025B4")]
    bool IsEnableAutoVault
    {
        [Token(Token = "0x600FE50")]
        get;
    }

    [Token(Token = "0x170025B5")]
    bool IsEnableAutoClimb
    {
        [Token(Token = "0x600FE51")]
        get;
    }
}
