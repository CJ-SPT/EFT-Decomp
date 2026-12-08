// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CB4")]
public struct ClientConfirmCallbackPacket : INestable<ClientConfirmCallbackPacket>
{
    [Token(Token = "0x400A796")]
    [FieldOffset(Offset = "0x0")]
    public uint CallbackId;

    [Token(Token = "0x400A797")]
    [FieldOffset(Offset = "0x8")]
    public string Error;

    [Token(Token = "0x400A798")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private INestable<ClientConfirmCallbackPacket> Nested__BackingField;

    [Token(Token = "0x17001C6C")]
    public INestable<ClientConfirmCallbackPacket> Nested
    {
        [Token(Token = "0x600BDA9")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDA9 token=0x600BDA9 RVA=0x747140"); }
        [Token(Token = "0x600BDAA")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDAA token=0x600BDAA RVA=0x700780"); }
    }
}
