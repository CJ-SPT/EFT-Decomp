// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001926")]
[GenerateBinarySerialization]
public sealed class StackSlotDescriptor
{
    [Token(Token = "0x400947E")]
    [FieldOffset(Offset = "0x10")]
    public byte SlotNumber;

    [Token(Token = "0x400947F")]
    [FieldOffset(Offset = "0x18")]
    public List<ItemDescriptor> ContainedItems;

    [Token(Token = "0x6009F8B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StackSlotDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F8B token=0x6009F8B RVA=0x6C2000");
    }

    [Token(Token = "0x6009F8C")]
    [Address(RVA = "0x25A7290", Offset = "0x25A5C90", VA = "0x1825A7290")]
    public StackSlotDescriptor(byte slotNumber, List<ItemDescriptor> containedItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F8C token=0x6009F8C RVA=0x25A7290");
    }
}
