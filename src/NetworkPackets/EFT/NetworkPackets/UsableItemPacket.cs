// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000028")]
public struct UsableItemPacket
{
    [Token(Token = "0x40000C6")]
    [FieldOffset(Offset = "0x0")]
    public bool ExamineWeapon;

    [Token(Token = "0x40000C7")]
    [FieldOffset(Offset = "0x1")]
    public EInteraction Gesture;

    [Token(Token = "0x40000C8")]
    [FieldOffset(Offset = "0x2")]
    public bool ToggleAim;

    [Token(Token = "0x40000C9")]
    [FieldOffset(Offset = "0x3")]
    public bool IsAiming;

    [Token(Token = "0x40000CA")]
    [FieldOffset(Offset = "0x4")]
    public bool HideItem;

    [Token(Token = "0x40000CB")]
    [FieldOffset(Offset = "0x5")]
    public EnableInventoryPacket EnableInventoryPacket;

    [Token(Token = "0x40000CC")]
    [FieldOffset(Offset = "0x7")]
    public CompassPacket CompassPacket;

    [Token(Token = "0x17000008")]
    public bool HasCommandsForHands
    {
        [Token(Token = "0x600002F")]
        [Address(RVA = "0x4871620", Offset = "0x4870020", VA = "0x184871620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x4871620"); }
    }
}
