// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200194B")]
public sealed class GridItemAddressDescriptor : ItemAddressDescriptor
{
    [Token(Token = "0x40094D8")]
    [FieldOffset(Offset = "0x18")]
    public byte X;

    [Token(Token = "0x40094D9")]
    [FieldOffset(Offset = "0x19")]
    public byte Y;

    [Token(Token = "0x40094DA")]
    [FieldOffset(Offset = "0x1A")]
    public bool Horizontal;

    [Token(Token = "0x40094DB")]
    [FieldOffset(Offset = "0x20")]
    private LocationInGrid _location;

    [Token(Token = "0x17001853")]
    [IgnoreBinarySerialization]
    public LocationInGrid LocationInGrid
    {
        [Token(Token = "0x6009FC7")]
        [Address(RVA = "0x75FF20", Offset = "0x75E920", VA = "0x18075FF20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FC7 token=0x6009FC7 RVA=0x75FF20"); }
    }

    [Token(Token = "0x6009FC8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GridItemAddressDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FC8 token=0x6009FC8 RVA=0x6C2000");
    }

    [Token(Token = "0x6009FC9")]
    [Address(RVA = "0x760000", Offset = "0x75EA00", VA = "0x180760000")]
    public GridItemAddressDescriptor(ContainerDescriptor container, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FC9 token=0x6009FC9 RVA=0x760000");
    }

    [Token(Token = "0x6009FCA")]
    [Address(RVA = "0x7600F0", Offset = "0x75EAF0", VA = "0x1807600F0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FCA token=0x6009FCA RVA=0x7600F0");
    }
}
