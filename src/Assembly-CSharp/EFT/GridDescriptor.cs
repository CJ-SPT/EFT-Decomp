// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001925")]
[GenerateBinarySerialization]
public sealed class GridDescriptor
{
    [Token(Token = "0x400947C")]
    [FieldOffset(Offset = "0x10")]
    public byte GridNumber;

    [Token(Token = "0x400947D")]
    [FieldOffset(Offset = "0x18")]
    public List<ItemInGridDescriptor> ContainedItems;

    [Token(Token = "0x6009F89")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GridDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F89 token=0x6009F89 RVA=0x6C2000");
    }

    [Token(Token = "0x6009F8A")]
    [Address(RVA = "0x25A7290", Offset = "0x25A5C90", VA = "0x1825A7290")]
    public GridDescriptor(byte gridNumber, List<ItemInGridDescriptor> containedItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F8A token=0x6009F8A RVA=0x25A7290");
    }
}
