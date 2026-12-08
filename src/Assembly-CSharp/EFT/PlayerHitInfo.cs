// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BB0")]
public class PlayerHitInfo
{
    [Token(Token = "0x400A0E7")]
    [FieldOffset(Offset = "0x10")]
    public bool Penetrated;

    [Token(Token = "0x400A0E8")]
    [FieldOffset(Offset = "0x18")]
    public MongoID? HitArmorID;

    [Token(Token = "0x400A0E9")]
    [FieldOffset(Offset = "0x38")]
    public EPointOfView PoV;

    [Token(Token = "0x400A0EA")]
    [FieldOffset(Offset = "0x3C")]
    public MaterialType Material;

    [Token(Token = "0x400A0EB")]
    [FieldOffset(Offset = "0x40")]
    public bool Silent;

    [Token(Token = "0x600B551")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerHitInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B551 token=0x600B551 RVA=0x6C2000");
    }
}
