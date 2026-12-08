// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DF2")]
public sealed class PlayerIsBusyError : InventoryError
{
    [Token(Token = "0x400F5D8")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400F5D9")]
    [FieldOffset(Offset = "0x18")]
    private readonly Item _targetItem;

    [Token(Token = "0x6011B28")]
    [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
    public PlayerIsBusyError(Item item, Item targetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B28 token=0x6011B28 RVA=0x106FBB0");
    }

    [Token(Token = "0x6011B29")]
    [Address(RVA = "0x10856B0", Offset = "0x10840B0", VA = "0x1810856B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B29 token=0x6011B29 RVA=0x10856B0");
    }

    [Token(Token = "0x6011B2A")]
    [Address(RVA = "0x1085740", Offset = "0x1084140", VA = "0x181085740", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B2A token=0x6011B2A RVA=0x1085740");
    }
}
