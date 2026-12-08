// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DEE")]
public sealed class CannotApplyItemError : InventoryError
{
    [Token(Token = "0x400F5D2")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400F5D3")]
    [FieldOffset(Offset = "0x18")]
    public readonly Item TargetItem;

    [Token(Token = "0x6011B1F")]
    [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
    public CannotApplyItemError(Item item, Item targetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B1F token=0x6011B1F RVA=0x106FBB0");
    }

    [Token(Token = "0x6011B20")]
    [Address(RVA = "0x10852B0", Offset = "0x1083CB0", VA = "0x1810852B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B20 token=0x6011B20 RVA=0x10852B0");
    }

    [Token(Token = "0x6011B21")]
    [Address(RVA = "0x1085340", Offset = "0x1083D40", VA = "0x181085340", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B21 token=0x6011B21 RVA=0x1085340");
    }
}
