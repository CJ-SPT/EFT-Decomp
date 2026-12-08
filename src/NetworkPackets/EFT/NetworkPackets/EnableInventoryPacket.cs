// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x2000011")]
public struct EnableInventoryPacket
{
    [Token(Token = "0x400005A")]
    [FieldOffset(Offset = "0x0")]
    public bool EnableInventory;

    [Token(Token = "0x400005B")]
    [FieldOffset(Offset = "0x1")]
    public bool InventoryStatus;

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x1C97160", Offset = "0x1C95B60", VA = "0x181C97160")]
    public EnableInventoryPacket(bool enableInventory, bool inventoryStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x1C97160");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x486ED40", Offset = "0x486D740", VA = "0x18486ED40", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x486ED40");
    }
}
