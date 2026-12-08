// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DE7")]
public sealed class NoPossibleActionsError : InventoryError
{
    [Token(Token = "0x400F5C9")]
    private const string LOCALIZE_KEY = "InventoryError/NoPossibleActions";

    [Token(Token = "0x400F5CA")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x6011B0A")]
    [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
    public NoPossibleActionsError(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B0A token=0x6011B0A RVA=0xCC7F00");
    }

    [Token(Token = "0x6011B0B")]
    [Address(RVA = "0x1084AA0", Offset = "0x10834A0", VA = "0x181084AA0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B0B token=0x6011B0B RVA=0x1084AA0");
    }

    [Token(Token = "0x6011B0C")]
    [Address(RVA = "0x1084B00", Offset = "0x1083500", VA = "0x181084B00", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B0C token=0x6011B0C RVA=0x1084B00");
    }
}
