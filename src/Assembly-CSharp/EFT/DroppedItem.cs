// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C2B")]
[GenerateBinarySerialization]
public sealed class DroppedItem
{
    [Token(Token = "0x400A467")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("QuestId")]
    public string QuestId;

    [Token(Token = "0x400A468")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ItemId")]
    public MongoID ItemId;

    [Token(Token = "0x400A469")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("ZoneId")]
    public string ZoneId;

    [Token(Token = "0x600BB1E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DroppedItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB1E token=0x600BB1E RVA=0x6C2000");
    }

    [Token(Token = "0x600BB1F")]
    [Address(RVA = "0x8E6E90", Offset = "0x8E5890", VA = "0x1808E6E90")]
    public DroppedItem(string questId, string itemId, string zoneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB1F token=0x600BB1F RVA=0x8E6E90");
    }

    [Token(Token = "0x600BB20")]
    [Address(RVA = "0x8E7020", Offset = "0x8E5A20", VA = "0x1808E7020")]
    public bool Equals(string[] itemIds, string zoneId, string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB20 token=0x600BB20 RVA=0x8E7020");
    }

    [Token(Token = "0x600BB21")]
    [Address(RVA = "0x8E71C0", Offset = "0x8E5BC0", VA = "0x1808E71C0")]
    public bool Equals(string[] itemIds, string[] zoneIds, string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB21 token=0x600BB21 RVA=0x8E71C0");
    }
}
