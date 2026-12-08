// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Prestige;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F3E")]
public sealed class EndingElement
{
    [Token(Token = "0x400B6DF")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public MongoID id;

    [Token(Token = "0x400B6E0")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("systemName")]
    public string systemName;

    [Token(Token = "0x400B6E1")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("conditions")]
    public List<Condition> conditions;

    [Token(Token = "0x400B6E2")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("rewards")]
    public PrestigeReward[] rewards;

    [Token(Token = "0x400B6E3")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("consequences")]
    public Consequence[] consequences;

    [Token(Token = "0x600CA59")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EndingElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA59 token=0x600CA59 RVA=0x6C2000");
    }
}
