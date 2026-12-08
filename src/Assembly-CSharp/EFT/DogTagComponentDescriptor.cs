// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001938")]
public sealed class DogTagComponentDescriptor : ItemComponentDescriptor
{
    [Token(Token = "0x40094A6")]
    [FieldOffset(Offset = "0x10")]
    public uint AccountId;

    [Token(Token = "0x40094A7")]
    [FieldOffset(Offset = "0x18")]
    public MongoID ProfileId;

    [Token(Token = "0x40094A8")]
    [FieldOffset(Offset = "0x30")]
    public string Nickname;

    [Token(Token = "0x40094A9")]
    [FieldOffset(Offset = "0x38")]
    public EPlayerSide Side;

    [Token(Token = "0x40094AA")]
    [FieldOffset(Offset = "0x3C")]
    public byte Level;

    [Token(Token = "0x40094AB")]
    [FieldOffset(Offset = "0x40")]
    public double Time;

    [Token(Token = "0x40094AC")]
    [FieldOffset(Offset = "0x48")]
    public EDogtagStatus Status;

    [Token(Token = "0x40094AD")]
    [FieldOffset(Offset = "0x4C")]
    public uint? KillerAccountId;

    [Token(Token = "0x40094AE")]
    [FieldOffset(Offset = "0x58")]
    public MongoID? KillerProfileId;

    [Token(Token = "0x40094AF")]
    [FieldOffset(Offset = "0x78")]
    public string KillerName;

    [Token(Token = "0x40094B0")]
    [FieldOffset(Offset = "0x80")]
    public string WeaponName;

    [Token(Token = "0x40094B1")]
    [FieldOffset(Offset = "0x88")]
    public bool CarriedByGroupMember;

    [Token(Token = "0x6009FA0")]
    [Address(RVA = "0x25A74D0", Offset = "0x25A5ED0", VA = "0x1825A74D0")]
    public DogTagComponentDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FA0 token=0x6009FA0 RVA=0x25A74D0");
    }
}
