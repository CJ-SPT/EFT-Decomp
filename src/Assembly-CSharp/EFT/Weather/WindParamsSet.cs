// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Weather;

[Token(Token = "0x2002764")]
public struct WindParamsSet
{
    [Token(Token = "0x400DCF3")]
    [FieldOffset(Offset = "0x0")]
    public WindParams Global;

    [Token(Token = "0x400DCF4")]
    [FieldOffset(Offset = "0x40")]
    public WindParams Branch;

    [Token(Token = "0x400DCF5")]
    [FieldOffset(Offset = "0x80")]
    public WindParams Leaf1Ripple;

    [Token(Token = "0x400DCF6")]
    [FieldOffset(Offset = "0xC0")]
    public WindParams Leaf2Ripple;

    [Token(Token = "0x400DCF7")]
    [FieldOffset(Offset = "0x100")]
    public WindParams Leaf1Tumble;

    [Token(Token = "0x400DCF8")]
    [FieldOffset(Offset = "0x140")]
    public WindParams Leaf2Tumble;

    [Token(Token = "0x400DCF9")]
    [FieldOffset(Offset = "0x180")]
    public WindParams Leaf1Twitch;

    [Token(Token = "0x400DCFA")]
    [FieldOffset(Offset = "0x1C0")]
    public WindParams Leaf2Twitch;

    [Token(Token = "0x400DCFB")]
    [FieldOffset(Offset = "0x200")]
    public WindParams FrondRipple;

    [Token(Token = "0x170023C9")]
    public static int Stride
    {
        [Token(Token = "0x600F652")]
        [Address(RVA = "0xE29170", Offset = "0xE27B70", VA = "0x180E29170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F652 token=0x600F652 RVA=0xE29170"); }
    }
}
