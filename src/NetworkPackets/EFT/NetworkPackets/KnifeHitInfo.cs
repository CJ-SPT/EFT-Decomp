// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000018")]
public struct KnifeHitInfo
{
    [Token(Token = "0x4000082")]
    public const int EMPTY_ID = -1;

    [Token(Token = "0x4000083")]
    [FieldOffset(Offset = "0x0")]
    public int HittedId;

    [Token(Token = "0x4000084")]
    [FieldOffset(Offset = "0x4")]
    public EBodyPart EBodyPart;

    [Token(Token = "0x4000085")]
    [FieldOffset(Offset = "0x8")]
    public EBodyPartColliderType EColliderType;

    [Token(Token = "0x4000086")]
    [FieldOffset(Offset = "0xC")]
    public EArmorPlateCollider ArmorPlateCollider;

    [Token(Token = "0x4000087")]
    [FieldOffset(Offset = "0x10")]
    public ulong ServerFrame;

    [Token(Token = "0x4000088")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 HitPosition;

    [Token(Token = "0x4000089")]
    [FieldOffset(Offset = "0x24")]
    public EHitType HitType;

    [Token(Token = "0x400008A")]
    [FieldOffset(Offset = "0x28")]
    public bool IsStab;

    [Token(Token = "0x400008B")]
    [FieldOffset(Offset = "0x2C")]
    public float TimeStamp;

    [Token(Token = "0x17000004")]
    public bool HasHitSomething
    {
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x486FE20", Offset = "0x486E820", VA = "0x18486FE20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x486FE20"); }
    }
}
