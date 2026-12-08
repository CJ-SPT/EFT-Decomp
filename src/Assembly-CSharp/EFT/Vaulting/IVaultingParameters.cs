// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x2002855")]
public interface IVaultingParameters
{
    [Token(Token = "0x17002562")]
    float VaultingLength
    {
        [Token(Token = "0x600FC57")]
        get;
    }

    [Token(Token = "0x17002563")]
    float VaultingHeight
    {
        [Token(Token = "0x600FC58")]
        get;
    }

    [Token(Token = "0x17002564")]
    float BehindObstacleRatio
    {
        [Token(Token = "0x600FC59")]
        get;
    }

    [Token(Token = "0x17002565")]
    float AbsoluteForwardVelocity
    {
        [Token(Token = "0x600FC5A")]
        get;
    }

    [Token(Token = "0x17002566")]
    Vector3 MaxWeightPointPosition
    {
        [Token(Token = "0x600FC5B")]
        get;
    }

    [Token(Token = "0x600FC5C")]
    EVaultingStrategy GetVaultingStrategy();

    [Token(Token = "0x600FC5D")]
    EVaultingStrategy GetAutoVaultingStrategy();
}
