// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DEA")]
public sealed class ItemNotApplicable : InventoryError
{
    [Token(Token = "0x400F5CD")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400F5CE")]
    [FieldOffset(Offset = "0x18")]
    public readonly Item TargetItem;

    [Token(Token = "0x6011B13")]
    [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
    public ItemNotApplicable(Item item, Item targetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B13 token=0x6011B13 RVA=0x106FBB0");
    }

    [Token(Token = "0x6011B14")]
    [Address(RVA = "0x1084E00", Offset = "0x1083800", VA = "0x181084E00", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B14 token=0x6011B14 RVA=0x1084E00");
    }

    [Token(Token = "0x6011B15")]
    [Address(RVA = "0x1084E90", Offset = "0x1083890", VA = "0x181084E90", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B15 token=0x6011B15 RVA=0x1084E90");
    }
}
