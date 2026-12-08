// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DF7")]
public sealed class UnknownItemError : InventoryError
{
    [Token(Token = "0x400F5DF")]
    private const string UNKNOWN_ITEM = "InventoryError/UnknownItemManipulation";

    [Token(Token = "0x400F5E0")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400F5E1")]
    [FieldOffset(Offset = "0x18")]
    private readonly EObserverItemState _state;

    [Token(Token = "0x6011B37")]
    [Address(RVA = "0x1085B60", Offset = "0x1084560", VA = "0x181085B60")]
    public UnknownItemError(Item item, EObserverItemState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B37 token=0x6011B37 RVA=0x1085B60");
    }

    [Token(Token = "0x6011B38")]
    [Address(RVA = "0x1085C20", Offset = "0x1084620", VA = "0x181085C20", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B38 token=0x6011B38 RVA=0x1085C20");
    }

    [Token(Token = "0x6011B39")]
    [Address(RVA = "0x1085D30", Offset = "0x1084730", VA = "0x181085D30", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B39 token=0x6011B39 RVA=0x1085D30");
    }
}
