// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001924")]
[GenerateBinarySerialization]
public sealed class ItemInGridDescriptor
{
    [Token(Token = "0x4009477")]
    [FieldOffset(Offset = "0x10")]
    public ItemDescriptor Item;

    [Token(Token = "0x4009478")]
    [FieldOffset(Offset = "0x18")]
    public byte X;

    [Token(Token = "0x4009479")]
    [FieldOffset(Offset = "0x19")]
    public byte Y;

    [Token(Token = "0x400947A")]
    [FieldOffset(Offset = "0x1A")]
    public bool Horizontal;

    [Token(Token = "0x400947B")]
    [FieldOffset(Offset = "0x20")]
    private LocationInGrid _location;

    [Token(Token = "0x17001852")]
    [IgnoreBinarySerialization]
    public LocationInGrid Location
    {
        [Token(Token = "0x6009F86")]
        [Address(RVA = "0x25A72F0", Offset = "0x25A5CF0", VA = "0x1825A72F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F86 token=0x6009F86 RVA=0x25A72F0"); }
    }

    [Token(Token = "0x6009F87")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ItemInGridDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F87 token=0x6009F87 RVA=0x6C2000");
    }

    [Token(Token = "0x6009F88")]
    [Address(RVA = "0x760000", Offset = "0x75EA00", VA = "0x180760000")]
    public ItemInGridDescriptor(ItemDescriptor item, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F88 token=0x6009F88 RVA=0x760000");
    }
}
