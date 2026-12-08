// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonBP;

[Token(Token = "0x2002424")]
public sealed class BattlePassItemExchangeSettingsData
{
    [Token(Token = "0x400CD00")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("requiredDocuments")]
    public readonly int RequiredDocuments;

    [Token(Token = "0x400CD01")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("receivedItems")]
    public readonly int ReceivedItems;

    [Token(Token = "0x400CD02")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("image")]
    public readonly string Image;

    [Token(Token = "0x400CD03")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("itemId")]
    public readonly string ItemId;

    [Token(Token = "0x600E43C")]
    [Address(RVA = "0xCA8E40", Offset = "0xCA7840", VA = "0x180CA8E40")]
    public BattlePassItemExchangeSettingsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E43C token=0x600E43C RVA=0xCA8E40");
    }
}
