// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000021")]
public struct ShotTrajectoryPart
{
    [Token(Token = "0x40000A3")]
    [FieldOffset(Offset = "0x0")]
    public Vector3 StartPosition;

    [Token(Token = "0x40000A4")]
    [FieldOffset(Offset = "0xC")]
    public Vector3 StartVelocity;

    [Token(Token = "0x40000A5")]
    [FieldOffset(Offset = "0x18")]
    public float BulletMassGram;

    [Token(Token = "0x40000A6")]
    [FieldOffset(Offset = "0x1C")]
    public float BulletDiameterMilimeters;

    [Token(Token = "0x40000A7")]
    [FieldOffset(Offset = "0x20")]
    public float BallisticCoefficient;

    [Token(Token = "0x40000A8")]
    [FieldOffset(Offset = "0x24")]
    public float Duration;

    [Token(Token = "0x40000A9")]
    [FieldOffset(Offset = "0x28")]
    public int RandomSeed;

    [Token(Token = "0x40000AA")]
    [FieldOffset(Offset = "0x2C")]
    public bool HitObstacleAtTheEnd;

    [Token(Token = "0x600002A")]
    [Address(RVA = "0x4870110", Offset = "0x486EB10", VA = "0x184870110", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x4870110");
    }
}
