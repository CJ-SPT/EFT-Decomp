// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001923")]
[GenerateBinarySerialization]
public sealed class MalfunctionDescriptor
{
    [Token(Token = "0x400946D")]
    [FieldOffset(Offset = "0x10")]
    public byte Malfunction;

    [Token(Token = "0x400946E")]
    [FieldOffset(Offset = "0x14")]
    public float LastShotOverheat;

    [Token(Token = "0x400946F")]
    [FieldOffset(Offset = "0x18")]
    public float LastShotTime;

    [Token(Token = "0x4009470")]
    [FieldOffset(Offset = "0x1C")]
    public bool SlideOnOverheatReached;

    [Token(Token = "0x4009471")]
    [FieldOffset(Offset = "0x20")]
    public List<int> PlayersWhoKnowAboutMalfunction;

    [Token(Token = "0x4009472")]
    [FieldOffset(Offset = "0x28")]
    public List<int> PlayersWhoKnowMalfType;

    [Token(Token = "0x4009473")]
    [FieldOffset(Offset = "0x30")]
    public Dictionary<int, byte> PlayersReducedMalfChances;

    [Token(Token = "0x4009474")]
    [FieldOffset(Offset = "0x38")]
    public MongoID? AmmoToFireTemplateId;

    [Token(Token = "0x4009475")]
    [FieldOffset(Offset = "0x58")]
    public MongoID? AmmoWillBeLoadedToChamberTemplateId;

    [Token(Token = "0x4009476")]
    [FieldOffset(Offset = "0x78")]
    public MongoID? AmmoMalfunctionedTemplateId;

    [Token(Token = "0x6009F85")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MalfunctionDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F85 token=0x6009F85 RVA=0x6C2000");
    }
}
