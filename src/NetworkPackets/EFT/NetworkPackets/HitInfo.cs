// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000016")]
public struct HitInfo
{
    [Token(Token = "0x4000077")]
    [FieldOffset(Offset = "0x0")]
    public EBodyPart BodyPart;

    [Token(Token = "0x4000078")]
    [FieldOffset(Offset = "0x4")]
    public EDamageType DamageType;

    [Token(Token = "0x4000079")]
    [FieldOffset(Offset = "0x8")]
    public float Damage;

    [Token(Token = "0x400007A")]
    [FieldOffset(Offset = "0xC")]
    public Vector3 HitPoint;

    [Token(Token = "0x400007B")]
    [FieldOffset(Offset = "0x18")]
    public int DamagerPlayerRaidId;

    [Token(Token = "0x400007C")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 HitNormal;

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x486F6C0", Offset = "0x486E0C0", VA = "0x18486F6C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x486F6C0");
    }
}
