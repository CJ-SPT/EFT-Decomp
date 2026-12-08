// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E1E")]
public sealed class ItemNotInStackSlotError : InventoryError
{
    [Token(Token = "0x400F662")]
    [FieldOffset(Offset = "0x10")]
    private readonly string _itemId;

    [Token(Token = "0x400F663")]
    [FieldOffset(Offset = "0x18")]
    private readonly Item _item;

    [Token(Token = "0x400F664")]
    [FieldOffset(Offset = "0x20")]
    private readonly StackSlot _stackSlot;

    [Token(Token = "0x6011BFF")]
    [Address(RVA = "0x1082720", Offset = "0x1081120", VA = "0x181082720")]
    public ItemNotInStackSlotError(Item item, StackSlot stackSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BFF token=0x6011BFF RVA=0x1082720");
    }

    [Token(Token = "0x6011C00")]
    [Address(RVA = "0x1092D90", Offset = "0x1091790", VA = "0x181092D90")]
    public ItemNotInStackSlotError(string itemId, StackSlot stackSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C00 token=0x6011C00 RVA=0x1092D90");
    }

    [Token(Token = "0x6011C01")]
    [Address(RVA = "0x1092EA0", Offset = "0x10918A0", VA = "0x181092EA0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C01 token=0x6011C01 RVA=0x1092EA0");
    }
}
