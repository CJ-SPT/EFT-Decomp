// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C7A")]
[GenerateBinarySerialization]
public sealed class BonusDescriptor
{
    [Token(Token = "0x400A67C")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("type")]
    public EBonusType BonusType;

    [Token(Token = "0x400A67D")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("id")]
    public MongoID Id;

    [Token(Token = "0x400A67E")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("value")]
    public double Value;

    [Token(Token = "0x400A67F")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("visible")]
    public bool IsVisible;

    [Token(Token = "0x400A680")]
    [FieldOffset(Offset = "0x39")]
    [JsonProperty("passive")]
    public bool Passive;

    [Token(Token = "0x400A681")]
    [FieldOffset(Offset = "0x3A")]
    [JsonProperty("production")]
    public bool Production;

    [Token(Token = "0x400A682")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("icon")]
    public string Icon;

    [Token(Token = "0x400A683")]
    [FieldOffset(Offset = "0x48")]
    [Nullable]
    [JsonProperty("filter", NullValueHandling = NullValueHandling.Ignore)]
    public List<MongoID> Filters;

    [Token(Token = "0x400A684")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("skillType", NullValueHandling = NullValueHandling.Ignore)]
    public ESkillClass? SkillType;

    [Token(Token = "0x400A685")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("skillName", NullValueHandling = NullValueHandling.Ignore)]
    public ESkillId? SkillName;

    [Token(Token = "0x400A686")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("templateId", NullValueHandling = NullValueHandling.Ignore)]
    public MongoID? TemplateId;

    [Token(Token = "0x600BC6D")]
    [Address(RVA = "0x8FCEB0", Offset = "0x8FB8B0", VA = "0x1808FCEB0")]
    public Bonus ToBonus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC6D token=0x600BC6D RVA=0x8FCEB0");
    }

    [Token(Token = "0x600BC6E")]
    [Address(RVA = "0x8FD570", Offset = "0x8FBF70", VA = "0x1808FD570")]
    public BonusDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC6E token=0x600BC6E RVA=0x8FD570");
    }
}
