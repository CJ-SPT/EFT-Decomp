// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CA5")]
public struct KeyUsagePacket : INestable<KeyUsagePacket>
{
    [Token(Token = "0x400A767")]
    [FieldOffset(Offset = "0x0")]
    public string ItemId;

    [Token(Token = "0x400A768")]
    [FieldOffset(Offset = "0x8")]
    public int NumberOfUsages;

    [Token(Token = "0x400A769")]
    [FieldOffset(Offset = "0xC")]
    public bool Removed;

    [Token(Token = "0x400A76A")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private INestable<KeyUsagePacket> Nested__BackingField;

    [Token(Token = "0x17001C65")]
    public INestable<KeyUsagePacket> Nested
    {
        [Token(Token = "0x600BD8E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD8E token=0x600BD8E RVA=0x747140"); }
        [Token(Token = "0x600BD8F")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD8F token=0x600BD8F RVA=0x700780"); }
    }
}
