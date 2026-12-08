// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A3D")]
public class ObservedPlayerArmorInfo
{
    [Token(Token = "0x400E91F")]
    [FieldOffset(Offset = "0x10")]
    public MongoID itemID;

    [Token(Token = "0x400E920")]
    [FieldOffset(Offset = "0x28")]
    public EArmorType armorType;

    [Token(Token = "0x400E921")]
    [FieldOffset(Offset = "0x2C")]
    public float maxDurability;

    [Token(Token = "0x400E922")]
    [FieldOffset(Offset = "0x30")]
    public float durability;

    [Token(Token = "0x400E923")]
    [FieldOffset(Offset = "0x34")]
    public int templateDurability;

    [Token(Token = "0x400E924")]
    [FieldOffset(Offset = "0x38")]
    public List<EBodyPartColliderType> armorColliders;

    [Token(Token = "0x400E925")]
    [FieldOffset(Offset = "0x40")]
    public EArmorPlateCollider armorPlateColliderMask;

    [Token(Token = "0x400E926")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 ricochetValues;

    [Token(Token = "0x400E927")]
    [FieldOffset(Offset = "0x50")]
    public int armorClass;

    [Token(Token = "0x400E928")]
    [FieldOffset(Offset = "0x54")]
    public MaterialType material;

    [Token(Token = "0x400E929")]
    [FieldOffset(Offset = "0x58")]
    public bool isComposite;

    [Token(Token = "0x400E92A")]
    [FieldOffset(Offset = "0x59")]
    public bool isToggledAndOff;

    [Token(Token = "0x60107B4")]
    [Address(RVA = "0xF44DF0", Offset = "0xF437F0", VA = "0x180F44DF0")]
    public bool ShotMatches(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B4 token=0x60107B4 RVA=0xF44DF0");
    }

    [Token(Token = "0x60107B5")]
    [Address(RVA = "0xF44EE0", Offset = "0xF438E0", VA = "0x180F44EE0")]
    public ObservedPlayerArmorInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B5 token=0x60107B5 RVA=0xF44EE0");
    }
}
