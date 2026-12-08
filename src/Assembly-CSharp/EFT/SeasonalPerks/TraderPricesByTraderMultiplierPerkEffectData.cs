// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002957")]
public sealed class TraderPricesByTraderMultiplierPerkEffectData
    : SeasonalPerkMultiplierEffectData<TraderPricesByTraderMultiplierPerkEffect, TraderPricesByTraderMultiplierPerkEffectData>
{
    [Token(Token = "0x400E448")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("traderIds", NullValueHandling = NullValueHandling.Ignore)]
    public readonly MongoID[] TraderIds;

    [Token(Token = "0x400E449")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("tradeAction")]
    public readonly EPerkTradeAction TradeAction;

    [Token(Token = "0x60101D5")]
    [Address(RVA = "0xED8D40", Offset = "0xED7740", VA = "0x180ED8D40", Slot = "5")]
    public override TraderPricesByTraderMultiplierPerkEffect CreateEffect(
        ISeasonalPerk parent,
        SeasonalPerkEffectParametersData effectParameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101D5 token=0x60101D5 RVA=0xED8D40");
    }

    [Token(Token = "0x60101D6")]
    [Address(RVA = "0xED8DE0", Offset = "0xED77E0", VA = "0x180ED8DE0")]
    public TraderPricesByTraderMultiplierPerkEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101D6 token=0x60101D6 RVA=0xED8DE0");
    }
}
