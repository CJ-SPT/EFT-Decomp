// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D66")]
public interface IExplosiveAmmoTemplate : IItemTemplate
{
    [Token(Token = "0x17002B3D")]
    float FuzeArmTimeSec
    {
        [Token(Token = "0x60118E8")]
        get;
    }

    [Token(Token = "0x17002B3E")]
    float MinExplosionDistance
    {
        [Token(Token = "0x60118E9")]
        get;
    }

    [Token(Token = "0x17002B3F")]
    float MaxExplosionDistance
    {
        [Token(Token = "0x60118EA")]
        get;
    }

    [Token(Token = "0x17002B40")]
    int FragmentsCount
    {
        [Token(Token = "0x60118EB")]
        get;
    }

    [Token(Token = "0x17002B41")]
    string FragmentType
    {
        [Token(Token = "0x60118EC")]
        get;
    }

    [Token(Token = "0x17002B42")]
    string ExplosionType
    {
        [Token(Token = "0x60118ED")]
        get;
    }

    [Token(Token = "0x17002B43")]
    float ExplosionStrength
    {
        [Token(Token = "0x60118EE")]
        get;
    }

    [Token(Token = "0x17002B44")]
    bool ShowHitEffectOnExplode
    {
        [Token(Token = "0x60118EF")]
        get;
    }

    [Token(Token = "0x17002B45")]
    Vector3 ArmorDistanceDistanceDamage
    {
        [Token(Token = "0x60118F0")]
        get;
    }

    [Token(Token = "0x17002B46")]
    Vector3 Contusion
    {
        [Token(Token = "0x60118F1")]
        get;
    }

    [Token(Token = "0x17002B47")]
    Vector3 Blindness
    {
        [Token(Token = "0x60118F2")]
        get;
    }

    [Token(Token = "0x17002B48")]
    bool GrenadeComponentIsDummy
    {
        [Token(Token = "0x60118F3")]
        get;
    }
}
