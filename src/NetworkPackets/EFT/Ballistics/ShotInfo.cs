// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x2000007")]
public struct ShotInfo
{
    [Token(Token = "0x400000A")]
    public const int EMPTY_ID = -1;

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x0")]
    public Vector3 HitPosition;

    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0xC")]
    public bool AvoidAdditionalDamage;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0x10")]
    public float Damage;

    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x14")]
    public int AmmoId;

    [Token(Token = "0x400000F")]
    [FieldOffset(Offset = "0x18")]
    public byte FragmentId;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x1C")]
    public EHitType HitType;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x20")]
    public int HittedId;

    [Token(Token = "0x4000012")]
    [FieldOffset(Offset = "0x24")]
    public int FireIndex;

    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x28")]
    public EBodyPart BodyPart;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x2C")]
    public EBodyPartColliderType BodyPartColliderType;

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x30")]
    public EArmorPlateCollider ArmorPlateCollider;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x38")]
    public ulong ServerFrame;

    [Token(Token = "0x4000017")]
    [FieldOffset(Offset = "0x40")]
    public float PenetrationPower;

    [Token(Token = "0x4000018")]
    [FieldOffset(Offset = "0x44")]
    public float ArmorDamage;

    [Token(Token = "0x4000019")]
    [FieldOffset(Offset = "0x48")]
    public ShotTrajectoryPart[] ShotTrajectoryParts;

    [Token(Token = "0x400001A")]
    [FieldOffset(Offset = "0x50")]
    public float HitCos;

    [Token(Token = "0x400001B")]
    [FieldOffset(Offset = "0x54")]
    public int Seed;

    [Token(Token = "0x400001C")]
    [FieldOffset(Offset = "0x58")]
    public float TimeStamp;

    [Token(Token = "0x400001D")]
    [FieldOffset(Offset = "0x5C")]
    public float StaminaBurnRate;

    [Token(Token = "0x400001E")]
    [FieldOffset(Offset = "0x60")]
    public string NullableHitArmorID;

    [Token(Token = "0x400001F")]
    [FieldOffset(Offset = "0x68")]
    public float A;

    [Token(Token = "0x4000020")]
    [FieldOffset(Offset = "0x6C")]
    public float B;

    [Token(Token = "0x4000021")]
    [FieldOffset(Offset = "0x70")]
    public float C;

    [Token(Token = "0x17000001")]
    public bool HasHitSomething
    {
        [Token(Token = "0x6000005")]
        [Address(RVA = "0x486DAD0", Offset = "0x486C4D0", VA = "0x18486DAD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x486DAD0"); }
    }

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x486DAE0", Offset = "0x486C4E0", VA = "0x18486DAE0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x486DAE0");
    }
}
