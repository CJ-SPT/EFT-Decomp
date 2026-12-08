// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E1A")]
public sealed class ItemAlreadyInStackSlotError : InventoryError
{
    [Token(Token = "0x400F658")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400F659")]
    [FieldOffset(Offset = "0x18")]
    private readonly StackSlot _stackSlot;

    [Token(Token = "0x6011BF4")]
    [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
    public ItemAlreadyInStackSlotError(Item item, StackSlot stackSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF4 token=0x6011BF4 RVA=0x106FBB0");
    }

    [Token(Token = "0x6011BF5")]
    [Address(RVA = "0x10922C0", Offset = "0x1090CC0", VA = "0x1810922C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF5 token=0x6011BF5 RVA=0x10922C0");
    }
}
