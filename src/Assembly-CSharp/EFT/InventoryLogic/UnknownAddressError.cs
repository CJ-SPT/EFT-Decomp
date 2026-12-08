// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DF6")]
public sealed class UnknownAddressError : InventoryError
{
    [Token(Token = "0x400F5DD")]
    private const string UNKNOWN_LOCATION = "InventoryError/TransferToUnknownLocation";

    [Token(Token = "0x400F5DE")]
    [FieldOffset(Offset = "0x10")]
    private readonly ItemAddress _address;

    [Token(Token = "0x6011B34")]
    [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
    public UnknownAddressError(ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B34 token=0x6011B34 RVA=0xCC7F00");
    }

    [Token(Token = "0x6011B35")]
    [Address(RVA = "0x1085A00", Offset = "0x1084400", VA = "0x181085A00", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B35 token=0x6011B35 RVA=0x1085A00");
    }

    [Token(Token = "0x6011B36")]
    [Address(RVA = "0x1085AC0", Offset = "0x10844C0", VA = "0x181085AC0", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B36 token=0x6011B36 RVA=0x1085AC0");
    }
}
