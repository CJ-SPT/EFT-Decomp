// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DF8")]
public sealed class ReachingBusyItemError : InventoryError
{
    [Token(Token = "0x400F5E2")]
    public const string ITEM_BUSY = "InventoryError/ItemIsBusy";

    [Token(Token = "0x400F5E3")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x6011B3A")]
    [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
    public ReachingBusyItemError(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B3A token=0x6011B3A RVA=0xCC7F00");
    }

    [Token(Token = "0x6011B3B")]
    [Address(RVA = "0x1085DD0", Offset = "0x10847D0", VA = "0x181085DD0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B3B token=0x6011B3B RVA=0x1085DD0");
    }

    [Token(Token = "0x6011B3C")]
    [Address(RVA = "0x1085ED0", Offset = "0x10848D0", VA = "0x181085ED0", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B3C token=0x6011B3C RVA=0x1085ED0");
    }
}
