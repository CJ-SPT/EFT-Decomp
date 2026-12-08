// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Prestige;
using EFT.Quests;
using EFT.SeasonalRewards;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20017DA")]
public sealed class SeasonalRewardTemplate
{
    [Token(Token = "0x4008EF1")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public MongoID Id;

    [Token(Token = "0x4008EF2")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("seasonId")]
    public MongoID SeasonId;

    [Token(Token = "0x4008EF3")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("conditions")]
    public List<Condition> Conditions;

    [Token(Token = "0x4008EF4")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("rewards")]
    public PrestigeReward[] Rewards;

    [Token(Token = "0x4008EF5")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("imageUrl")]
    public string ImageUrl;

    [Token(Token = "0x4008EF6")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("bigImageUrl")]
    public string BigImageUrl;

    [Token(Token = "0x4008EF7")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("location")]
    public RewardLocation Location;

    [Token(Token = "0x1700175B")]
    public string Name
    {
        [Token(Token = "0x6009959")]
        [Address(RVA = "0x252D150", Offset = "0x252BB50", VA = "0x18252D150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009959 token=0x6009959 RVA=0x252D150"); }
    }

    [Token(Token = "0x1700175C")]
    public string NameLocaleKey
    {
        [Token(Token = "0x600995A")]
        [Address(RVA = "0x252D1D0", Offset = "0x252BBD0", VA = "0x18252D1D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600995A token=0x600995A RVA=0x252D1D0"); }
    }

    [Token(Token = "0x600995B")]
    [Address(RVA = "0x252D280", Offset = "0x252BC80", VA = "0x18252D280")]
    public SeasonalRewardTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600995B token=0x600995B RVA=0x252D280");
    }
}
