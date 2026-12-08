// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000026")]
public struct InventoryHashPacket
{
    [Token(Token = "0x40000B7")]
    [FieldOffset(Offset = "0x0")]
    public int Hash;

    [Token(Token = "0x40000B8")]
    [FieldOffset(Offset = "0x4")]
    public int PrimarySlotHash;

    [Token(Token = "0x40000B9")]
    [FieldOffset(Offset = "0x8")]
    public int PrimarySlotMagHash;

    [Token(Token = "0x40000BA")]
    [FieldOffset(Offset = "0xC")]
    public int PrimarySlotChamberHash;

    [Token(Token = "0x40000BB")]
    [FieldOffset(Offset = "0x10")]
    public int SecondarySlotHash;

    [Token(Token = "0x40000BC")]
    [FieldOffset(Offset = "0x14")]
    public int SecondarySlotMagHash;

    [Token(Token = "0x40000BD")]
    [FieldOffset(Offset = "0x18")]
    public int SecondarySlotChamberHash;

    [Token(Token = "0x40000BE")]
    [FieldOffset(Offset = "0x1C")]
    public int PistolSlotHash;

    [Token(Token = "0x40000BF")]
    [FieldOffset(Offset = "0x20")]
    public int PistolSlotMagHash;

    [Token(Token = "0x40000C0")]
    [FieldOffset(Offset = "0x24")]
    public int PistolSlotChamberHash;

    [Token(Token = "0x40000C1")]
    [FieldOffset(Offset = "0x28")]
    public int VestSlotHash;

    [Token(Token = "0x40000C2")]
    [FieldOffset(Offset = "0x2C")]
    public int BackpackSlotHash;

    [Token(Token = "0x40000C3")]
    [FieldOffset(Offset = "0x30")]
    public int SafeContainerSlotHash;

    [Token(Token = "0x40000C4")]
    [FieldOffset(Offset = "0x34")]
    public int PocketsSlotHash;

    [Token(Token = "0x600002B")]
    [Address(RVA = "0x4870790", Offset = "0x486F190", VA = "0x184870790")]
    public bool Equals(InventoryHashPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x4870790");
    }

    [Token(Token = "0x600002C")]
    [Address(RVA = "0x48708A0", Offset = "0x486F2A0", VA = "0x1848708A0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x48708A0");
    }

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x4870950", Offset = "0x486F350", VA = "0x184870950", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x4870950");
    }

    [Token(Token = "0x600002E")]
    [Address(RVA = "0x48709D0", Offset = "0x486F3D0", VA = "0x1848709D0")]
    public string GetMismatchedData(InventoryHashPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x48709D0");
    }
}
