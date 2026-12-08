// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E1D")]
public sealed class TooLargeStackError : InventoryError
{
    [Token(Token = "0x400F65F")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400F660")]
    [FieldOffset(Offset = "0x18")]
    private readonly StackSlot _stackSlot;

    [Token(Token = "0x400F661")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _maxAllowedCount;

    [Token(Token = "0x6011BFD")]
    [Address(RVA = "0x108BDD0", Offset = "0x108A7D0", VA = "0x18108BDD0")]
    public TooLargeStackError(Item item, StackSlot stackSlot, int maxAllowedCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BFD token=0x6011BFD RVA=0x108BDD0");
    }

    [Token(Token = "0x6011BFE")]
    [Address(RVA = "0x1092B90", Offset = "0x1091590", VA = "0x181092B90", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BFE token=0x6011BFE RVA=0x1092B90");
    }
}
