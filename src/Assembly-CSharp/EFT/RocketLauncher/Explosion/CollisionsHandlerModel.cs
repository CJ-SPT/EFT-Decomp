// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004145")]
public class CollisionsHandlerModel : ICollisionsHandler
{
    [Token(Token = "0x40153D5")]
    [FieldOffset(Offset = "0x10")]
    private readonly Collider[] _playerCollidersParts;

    [Token(Token = "0x40153D6")]
    [FieldOffset(Offset = "0x18")]
    private IPlayer _player;

    [Token(Token = "0x40153D7")]
    [FieldOffset(Offset = "0x20")]
    private Weapon _weapon;

    [Token(Token = "0x40153D8")]
    [FieldOffset(Offset = "0x28")]
    private IComputableUnitSettings _computableUnitSettings;

    [Token(Token = "0x40153D9")]
    [FieldOffset(Offset = "0x30")]
    private WeightMultipliers _weightMultipliers;

    [Token(Token = "0x6018E02")]
    [Address(RVA = "0x19C4E40", Offset = "0x19C3840", VA = "0x1819C4E40")]
    public CollisionsHandlerModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E02 token=0x6018E02 RVA=0x19C4E40");
    }

    [Token(Token = "0x6018E03")]
    [Address(RVA = "0x19C4ED0", Offset = "0x19C38D0", VA = "0x1819C4ED0")]
    public void Initialize(Weapon weapon, IPlayer player, IComputableUnitSettings settings, WeightMultipliers weightMultipliers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E03 token=0x6018E03 RVA=0x19C4ED0");
    }

    [Token(Token = "0x6018E04")]
    [Address(RVA = "0x19C5040", Offset = "0x19C3A40", VA = "0x1819C5040", Slot = "4")]
    public bool HandleCollider(Collider collider, ComputableUnit unit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E04 token=0x6018E04 RVA=0x19C5040");
    }

    [Token(Token = "0x6018E05")]
    [Address(RVA = "0x19C5330", Offset = "0x19C3D30", VA = "0x1819C5330")]
    private bool TryGlassCollision(Collider collision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E05 token=0x6018E05 RVA=0x19C5330");
    }

    [Token(Token = "0x6018E06")]
    [Address(RVA = "0x19C5730", Offset = "0x19C4130", VA = "0x1819C5730")]
    private void TryPlayerCollision(Collider collision, ComputableUnit unit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E06 token=0x6018E06 RVA=0x19C5730");
    }

    [Token(Token = "0x6018E07")]
    [Address(RVA = "0x19C6320", Offset = "0x19C4D20", VA = "0x1819C6320")]
    private bool IsInLayerMask(Collider collider, LayerMask layerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E07 token=0x6018E07 RVA=0x19C6320");
    }

    [Token(Token = "0x6018E08")]
    [Address(RVA = "0x19C63F0", Offset = "0x19C4DF0", VA = "0x1819C63F0")]
    private float CalculateWeightMultiplier(float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E08 token=0x6018E08 RVA=0x19C63F0");
    }
}
