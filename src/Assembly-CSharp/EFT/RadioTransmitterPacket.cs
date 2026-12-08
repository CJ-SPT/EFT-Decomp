// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CA7")]
public struct RadioTransmitterPacket : INestable<RadioTransmitterPacket>
{
    [Token(Token = "0x400A76D")]
    [FieldOffset(Offset = "0x0")]
    public bool IsEncoded;

    [Token(Token = "0x400A76E")]
    [FieldOffset(Offset = "0x4")]
    public RadioTransmitterStatus Status;

    [Token(Token = "0x400A76F")]
    [FieldOffset(Offset = "0x8")]
    public bool IsAggressor;

    [Token(Token = "0x400A770")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private INestable<RadioTransmitterPacket> Nested__BackingField;

    [Token(Token = "0x17001C67")]
    public INestable<RadioTransmitterPacket> Nested
    {
        [Token(Token = "0x600BD92")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD92 token=0x600BD92 RVA=0x747140"); }
        [Token(Token = "0x600BD93")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD93 token=0x600BD93 RVA=0x700780"); }
    }
}
