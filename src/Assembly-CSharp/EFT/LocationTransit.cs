// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001C3A")]
public sealed class LocationTransit
{
    [Token(Token = "0x400A503")]
    [FieldOffset(Offset = "0x10")]
    public string hash;

    [Token(Token = "0x400A504")]
    [FieldOffset(Offset = "0x18")]
    public int playersCount;

    [Token(Token = "0x400A505")]
    [FieldOffset(Offset = "0x20")]
    public string ip;

    [Token(Token = "0x400A506")]
    [FieldOffset(Offset = "0x28")]
    public string location;

    [Token(Token = "0x400A507")]
    [FieldOffset(Offset = "0x30")]
    public Dictionary<string, ProfileKey> profiles;

    [Token(Token = "0x400A508")]
    [FieldOffset(Offset = "0x38")]
    public string transitionRaidId;

    [Token(Token = "0x400A509")]
    [FieldOffset(Offset = "0x40")]
    public ERaidMode raidMode;

    [Token(Token = "0x400A50A")]
    [FieldOffset(Offset = "0x44")]
    public ESideType side;

    [Token(Token = "0x400A50B")]
    [FieldOffset(Offset = "0x48")]
    public EDateTime dayTime;

    [Token(Token = "0x600BB38")]
    [Address(RVA = "0x8E8250", Offset = "0x8E6C50", VA = "0x1808E8250", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB38 token=0x600BB38 RVA=0x8E8250");
    }

    [Token(Token = "0x600BB39")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LocationTransit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB39 token=0x600BB39 RVA=0x6C2000");
    }
}
