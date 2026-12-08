// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000013")]
public struct GrenadePacket
{
    [Token(Token = "0x4000060")]
    [FieldOffset(Offset = "0x0")]
    public bool PlantTripwire;

    [Token(Token = "0x4000061")]
    [FieldOffset(Offset = "0x1")]
    public bool ChangeFireModeToIdle;

    [Token(Token = "0x4000062")]
    [FieldOffset(Offset = "0x2")]
    public bool ChangeFireModeToPlant;

    [Token(Token = "0x4000063")]
    [FieldOffset(Offset = "0x3")]
    public bool LowThrow;

    [Token(Token = "0x4000064")]
    [FieldOffset(Offset = "0x4")]
    public bool PullRingForLowThrow;

    [Token(Token = "0x4000065")]
    [FieldOffset(Offset = "0x5")]
    public bool ExamineWeapon;

    [Token(Token = "0x4000066")]
    [FieldOffset(Offset = "0x6")]
    public bool PullRingForHighThrow;

    [Token(Token = "0x4000067")]
    [FieldOffset(Offset = "0x7")]
    public bool HideGrenade;

    [Token(Token = "0x4000068")]
    [FieldOffset(Offset = "0x8")]
    public bool HighThrow;

    [Token(Token = "0x4000069")]
    [FieldOffset(Offset = "0x9")]
    public bool Cook;

    [Token(Token = "0x400006A")]
    [FieldOffset(Offset = "0xA")]
    public bool DiscardThrow;

    [Token(Token = "0x400006B")]
    [FieldOffset(Offset = "0xC")]
    public GrenadeThrowData GrenadeThrowData;

    [Token(Token = "0x400006C")]
    [FieldOffset(Offset = "0x3C")]
    public EnableInventoryPacket EnableInventoryPacket;

    [Token(Token = "0x400006D")]
    [FieldOffset(Offset = "0x3E")]
    public CompassPacket CompassPacket;

    [Token(Token = "0x400006E")]
    [FieldOffset(Offset = "0x40")]
    public EInteraction Gesture;

    [Token(Token = "0x17000003")]
    public bool HasCommandsForHands
    {
        [Token(Token = "0x6000010")]
        [Address(RVA = "0x486F060", Offset = "0x486DA60", VA = "0x18486F060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x486F060"); }
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x486F0C0", Offset = "0x486DAC0", VA = "0x18486F0C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x486F0C0");
    }
}
