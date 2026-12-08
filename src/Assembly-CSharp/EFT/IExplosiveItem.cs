// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B83")]
public interface IExplosiveItem
{
    [Token(Token = "0x17001AE3")]
    Vector3 Blindness
    {
        [Token(Token = "0x600B41C")]
        get;
    }

    [Token(Token = "0x17001AE4")]
    Vector3 Contusion
    {
        [Token(Token = "0x600B41D")]
        get;
    }

    [Token(Token = "0x17001AE5")]
    Vector3 ArmorDistanceDistanceDamage
    {
        [Token(Token = "0x600B41E")]
        get;
    }

    [Token(Token = "0x17001AE6")]
    float MinExplosionDistance
    {
        [Token(Token = "0x600B41F")]
        get;
    }

    [Token(Token = "0x17001AE7")]
    float MaxExplosionDistance
    {
        [Token(Token = "0x600B420")]
        get;
    }

    [Token(Token = "0x17001AE8")]
    int FragmentsCount
    {
        [Token(Token = "0x600B421")]
        get;
    }

    [Token(Token = "0x17001AE9")]
    float GetStrength
    {
        [Token(Token = "0x600B422")]
        get;
    }

    [Token(Token = "0x17001AEA")]
    bool IsDummy
    {
        [Token(Token = "0x600B424")]
        get;
    }

    [Token(Token = "0x600B423")]
    Ammo CreateFragment();
}
