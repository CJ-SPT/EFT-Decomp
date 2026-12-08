// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CB5")]
public struct WeaponOverheatPacket : INestable<WeaponOverheatPacket>
{
    [Token(Token = "0x400A799")]
    [FieldOffset(Offset = "0x0")]
    public string WeaponId;

    [Token(Token = "0x400A79A")]
    [FieldOffset(Offset = "0x8")]
    public float LastShotTime;

    [Token(Token = "0x400A79B")]
    [FieldOffset(Offset = "0xC")]
    public float LastOverheat;

    [Token(Token = "0x400A79C")]
    [FieldOffset(Offset = "0x10")]
    public bool SlideOnOverheatReached;

    [Token(Token = "0x400A79D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private INestable<WeaponOverheatPacket> Nested__BackingField;

    [Token(Token = "0x17001C6D")]
    public INestable<WeaponOverheatPacket> Nested
    {
        [Token(Token = "0x600BDAB")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDAB token=0x600BDAB RVA=0x765DD0"); }
        [Token(Token = "0x600BDAC")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDAC token=0x600BDAC RVA=0x759C30"); }
    }
}
