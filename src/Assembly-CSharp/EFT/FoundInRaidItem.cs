// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C2C")]
[GenerateBinarySerialization]
public sealed class FoundInRaidItem
{
    [Token(Token = "0x400A46A")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("QuestId")]
    public string QuestId;

    [Token(Token = "0x400A46B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ItemId")]
    public MongoID ItemId;

    [Token(Token = "0x600BB22")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FoundInRaidItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB22 token=0x600BB22 RVA=0x6C2000");
    }

    [Token(Token = "0x600BB23")]
    [Address(RVA = "0x8E7350", Offset = "0x8E5D50", VA = "0x1808E7350")]
    public FoundInRaidItem(string questId, string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB23 token=0x600BB23 RVA=0x8E7350");
    }
}
