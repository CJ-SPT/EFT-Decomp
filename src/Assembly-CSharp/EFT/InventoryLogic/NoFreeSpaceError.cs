// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DE6")]
public sealed class NoFreeSpaceError : InventoryError
{
    [Token(Token = "0x400F5C7")]
    private const string LOCALIZE_KEY = "No free room for that item";

    [Token(Token = "0x400F5C8")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x6011B07")]
    [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
    public NoFreeSpaceError(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B07 token=0x6011B07 RVA=0xCC7F00");
    }

    [Token(Token = "0x6011B08")]
    [Address(RVA = "0x10849A0", Offset = "0x10833A0", VA = "0x1810849A0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B08 token=0x6011B08 RVA=0x10849A0");
    }

    [Token(Token = "0x6011B09")]
    [Address(RVA = "0x1084A00", Offset = "0x1083400", VA = "0x181084A00", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B09 token=0x6011B09 RVA=0x1084A00");
    }
}
