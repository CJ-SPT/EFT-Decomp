// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DF9")]
public sealed class ItemRestrictionsError : InventoryError
{
    [Token(Token = "0x400F5E4")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400F5E5")]
    [FieldOffset(Offset = "0x18")]
    private readonly ItemAddress _itemAddress;

    [Token(Token = "0x6011B3D")]
    [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
    public ItemRestrictionsError(Item item, ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B3D token=0x6011B3D RVA=0x106FBB0");
    }

    [Token(Token = "0x6011B3E")]
    [Address(RVA = "0x1085F70", Offset = "0x1084970", VA = "0x181085F70", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B3E token=0x6011B3E RVA=0x1085F70");
    }

    [Token(Token = "0x6011B3F")]
    [Address(RVA = "0x1086000", Offset = "0x1084A00", VA = "0x181086000", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B3F token=0x6011B3F RVA=0x1086000");
    }
}
