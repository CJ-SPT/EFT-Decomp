// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Prestige;
using EFT.SeasonalRewards;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonBP;

[Token(Token = "0x200242C")]
public sealed class BattlePassRewardData
{
    [Token(Token = "0x400CD1D")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly MongoID Id;

    [Token(Token = "0x400CD1E")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("reward")]
    public readonly PrestigeReward Reward;

    [Token(Token = "0x400CD1F")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("cost")]
    public readonly Dictionary<MongoID, int> Cost;

    [Token(Token = "0x400CD20")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("location")]
    public readonly RewardLocation Location;

    [Token(Token = "0x400CD21")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("imageUrl")]
    public readonly string ImageUrl;

    [Token(Token = "0x400CD22")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("bigImageUrl")]
    public readonly string BigImageUrl;

    [Token(Token = "0x600E462")]
    [Address(RVA = "0xCAA740", Offset = "0xCA9140", VA = "0x180CAA740")]
    [JsonConstructor]
    public BattlePassRewardData(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("rewards")] IReadOnlyCollection<PrestigeReward> rewards,
        [JsonProperty("cost")] Dictionary<MongoID, int> cost,
        [JsonProperty("imageUrl")] string imageUrl,
        [JsonProperty("bigImageUrl")] string bigImageUrl,
        [JsonProperty("location")] RewardLocation location
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E462 token=0x600E462 RVA=0xCAA740");
    }
}
