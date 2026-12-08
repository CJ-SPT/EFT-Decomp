// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x2003644")]
public struct DamageInfo
{
    [Token(Token = "0x40115C5")]
    [FieldOffset(Offset = "0x0")]
    public EDamageType DamageType;

    [Token(Token = "0x40115C6")]
    [FieldOffset(Offset = "0x4")]
    public float Damage;

    [Token(Token = "0x40115C7")]
    [FieldOffset(Offset = "0x8")]
    public float PenetrationPower;

    [Token(Token = "0x40115C8")]
    [FieldOffset(Offset = "0x10")]
    public Collider HitCollider;

    [Token(Token = "0x40115C9")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 Direction;

    [Token(Token = "0x40115CA")]
    [FieldOffset(Offset = "0x24")]
    public Vector3 HitPoint;

    [Token(Token = "0x40115CB")]
    [FieldOffset(Offset = "0x30")]
    public Vector3 MasterOrigin;

    [Token(Token = "0x40115CC")]
    [FieldOffset(Offset = "0x3C")]
    public Vector3 HitNormal;

    [Token(Token = "0x40115CD")]
    [FieldOffset(Offset = "0x48")]
    public BallisticCollider HittedBallisticCollider;

    [Token(Token = "0x40115CE")]
    [FieldOffset(Offset = "0x50")]
    public IObserverToPlayerBridge Player;

    [Token(Token = "0x40115CF")]
    [FieldOffset(Offset = "0x58")]
    public Item Weapon;

    [Token(Token = "0x40115D0")]
    [FieldOffset(Offset = "0x60")]
    public int FireIndex;

    [Token(Token = "0x40115D1")]
    [FieldOffset(Offset = "0x64")]
    public float ArmorDamage;

    [Token(Token = "0x40115D2")]
    [FieldOffset(Offset = "0x68")]
    public bool IsForwardHit;

    [Token(Token = "0x40115D3")]
    [FieldOffset(Offset = "0x6C")]
    public float HeavyBleedingDelta;

    [Token(Token = "0x40115D4")]
    [FieldOffset(Offset = "0x70")]
    public float LightBleedingDelta;

    [Token(Token = "0x40115D5")]
    [FieldOffset(Offset = "0x74")]
    public bool BleedBlock;

    [Token(Token = "0x40115D6")]
    [FieldOffset(Offset = "0x75")]
    public bool DelayedDamage;

    [Token(Token = "0x40115D7")]
    [FieldOffset(Offset = "0x78")]
    public MongoID? DeflectedBy;

    [Token(Token = "0x40115D8")]
    [FieldOffset(Offset = "0x98")]
    public MongoID? BlockedBy;

    [Token(Token = "0x40115D9")]
    [FieldOffset(Offset = "0xB8")]
    public float StaminaBurnRate;

    [Token(Token = "0x40115DA")]
    [FieldOffset(Offset = "0xBC")]
    public float DidBodyDamage;

    [Token(Token = "0x40115DB")]
    [FieldOffset(Offset = "0xC0")]
    public float DidArmorDamage;

    [Token(Token = "0x40115DC")]
    [FieldOffset(Offset = "0xC8")]
    public string SourceId;

    [Token(Token = "0x40115DD")]
    [FieldOffset(Offset = "0xD0")]
    public EBodyPart? OverDamageFrom;

    [Token(Token = "0x40115DE")]
    [FieldOffset(Offset = "0xD8")]
    public EBodyPartColliderType BodyPartColliderType;

    [Token(Token = "0x1700367B")]
    public bool Blunt
    {
        [Token(Token = "0x6014CBC")]
        [Address(RVA = "0x1409D90", Offset = "0x1408790", VA = "0x181409D90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CBC token=0x6014CBC RVA=0x1409D90"); }
    }

    [Token(Token = "0x1700367C")]
    public bool HaveOwner
    {
        [Token(Token = "0x6014CBD")]
        [Address(RVA = "0x1409DD0", Offset = "0x14087D0", VA = "0x181409DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CBD token=0x6014CBD RVA=0x1409DD0"); }
    }

    [Token(Token = "0x1700367D")]
    public bool Penetrated
    {
        [Token(Token = "0x6014CBE")]
        [Address(RVA = "0x1409E30", Offset = "0x1408830", VA = "0x181409E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CBE token=0x6014CBE RVA=0x1409E30"); }
    }

    [Token(Token = "0x6014CBF")]
    [Address(RVA = "0x1409E80", Offset = "0x1408880", VA = "0x181409E80")]
    public DamageInfo(EDamageType damageType, Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CBF token=0x6014CBF RVA=0x1409E80");
    }

    [Token(Token = "0x6014CC0")]
    [Address(RVA = "0x140A4C0", Offset = "0x1408EC0", VA = "0x18140A4C0")]
    public DamageInfo GetOverDamage(EBodyPart sourceBodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CC0 token=0x6014CC0 RVA=0x140A4C0");
    }
}
