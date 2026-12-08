// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonBP;

[Token(Token = "0x2002418")]
public sealed class BattlePassData
{
    [Token(Token = "0x400CCD7")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly MongoID Id;

    [Token(Token = "0x400CCD8")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("pages")]
    public readonly IReadOnlyList<BattlePassPageData> Pages;

    [Token(Token = "0x400CCD9")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("exchangeRate")]
    public readonly int ExchangeRate;

    [Token(Token = "0x400CCDA")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("documents")]
    public readonly IReadOnlyList<BattlePassDocumentSchemeData> Documents;

    [Token(Token = "0x400CCDB")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("itemExchangeSettings")]
    public readonly BattlePassItemExchangeSettingsData ItemExchangeSettings;

    [Token(Token = "0x400CCDC")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("documentLimits")]
    public readonly BattlePassDocumentLimitSettingsData DocumentLimits;

    [Token(Token = "0x600E40C")]
    [Address(RVA = "0xCA2B10", Offset = "0xCA1510", VA = "0x180CA2B10")]
    [JsonConstructor]
    public BattlePassData(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("exchangeRate")] int exchangeRate,
        [JsonProperty("documents")] IReadOnlyList<BattlePassDocumentSchemeData> documents,
        [JsonProperty("itemExchangeSettings")] BattlePassItemExchangeSettingsData itemExchangeSettings,
        [JsonProperty("pages")] IReadOnlyList<BattlePassPageData> pages,
        [JsonProperty("documentLimits")] BattlePassDocumentLimitSettingsData documentLimits
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E40C token=0x600E40C RVA=0xCA2B10");
    }
}
