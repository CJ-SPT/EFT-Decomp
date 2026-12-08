// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.PrefabSettings;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008FC")]
[DisallowMultipleComponent]
public class GrenadePrefab : WeaponPrefab
{
    [Token(Token = "0x4003493")]
    [FieldOffset(Offset = "0x228")]
    [Header("Element 0 defines grenade initial position!")]
    public string[] ThrowingParts;

    [Token(Token = "0x4003494")]
    [FieldOffset(Offset = "0x230")]
    public GrenadeSettings GrenadeItself;

    [Token(Token = "0x4003495")]
    [FieldOffset(Offset = "0x238")]
    public TripwireVisual TripwireItself;

    [Token(Token = "0x60040BD")]
    [Address(RVA = "0x1D406D0", Offset = "0x1D3F0D0", VA = "0x181D406D0", Slot = "5")]
    protected override void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040BD token=0x60040BD RVA=0x1D406D0");
    }

    [Token(Token = "0x60040BE")]
    [Address(RVA = "0x1D40810", Offset = "0x1D3F210", VA = "0x181D40810")]
    public GrenadePrefab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040BE token=0x60040BE RVA=0x1D40810");
    }
}
