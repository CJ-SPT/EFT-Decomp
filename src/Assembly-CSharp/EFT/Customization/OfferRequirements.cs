// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Customization;

[Serializable]
[Token(Token = "0x2003477")]
public class OfferRequirements
{
    [Token(Token = "0x4010C51")]
    [FieldOffset(Offset = "0x10")]
    public int loyaltyLevel;

    [Token(Token = "0x4010C52")]
    [FieldOffset(Offset = "0x14")]
    public int profileLevel;

    [Token(Token = "0x4010C53")]
    [FieldOffset(Offset = "0x18")]
    public int prestigeLevel;

    [Token(Token = "0x4010C54")]
    [FieldOffset(Offset = "0x1C")]
    public float standing;

    [Token(Token = "0x4010C55")]
    [FieldOffset(Offset = "0x20")]
    public SkillRequirements[] skillRequirements;

    [Token(Token = "0x4010C56")]
    [FieldOffset(Offset = "0x28")]
    public string[] questRequirements;

    [Token(Token = "0x4010C57")]
    [FieldOffset(Offset = "0x30")]
    public ItemRequirements[] itemRequirements;

    [Token(Token = "0x4010C58")]
    [FieldOffset(Offset = "0x38")]
    public string requiredTid;

    [Token(Token = "0x4010C59")]
    [FieldOffset(Offset = "0x40")]
    public string[] achievementRequirements;

    [Token(Token = "0x6013DF0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public OfferRequirements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DF0 token=0x6013DF0 RVA=0x6C2000");
    }
}
