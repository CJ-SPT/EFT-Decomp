// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001927")]
[GenerateBinarySerialization]
public sealed class NestedItemDescriptor
{
    [Token(Token = "0x4009480")]
    [FieldOffset(Offset = "0x10")]
    public ItemAddressDescriptor Address;

    [Token(Token = "0x4009481")]
    [FieldOffset(Offset = "0x18")]
    public ItemDescriptor Item;

    [Token(Token = "0x6009F8D")]
    [Address(RVA = "0x25A73D0", Offset = "0x25A5DD0", VA = "0x1825A73D0")]
    public void Deconstruct(out ItemDescriptor item, out ItemAddressDescriptor address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F8D token=0x6009F8D RVA=0x25A73D0");
    }

    [Token(Token = "0x6009F8E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public NestedItemDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F8E token=0x6009F8E RVA=0x6C2000");
    }
}
