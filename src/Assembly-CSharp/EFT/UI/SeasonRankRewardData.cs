// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Prestige;
using EFT.SeasonalRewards;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.UI;

[Token(Token = "0x2003A3E")]
public sealed class SeasonRankRewardData
{
    [Token(Token = "0x4012CEB")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly MongoID Id;

    [Token(Token = "0x4012CEC")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("reward")]
    public readonly PrestigeReward Reward;

    [Token(Token = "0x4012CED")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("location")]
    public readonly RewardLocation Location;

    [Token(Token = "0x4012CEE")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("imageUrl")]
    public readonly string ImageUrl;

    [Token(Token = "0x601645C")]
    [Address(RVA = "0x161A600", Offset = "0x1619000", VA = "0x18161A600")]
    [JsonConstructor]
    public SeasonRankRewardData(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("reward")] PrestigeReward reward,
        [JsonProperty("location")] RewardLocation location,
        [JsonProperty("imageUrl")] string imageUrl
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601645C token=0x601645C RVA=0x161A600");
    }

    [Token(Token = "0x601645D")]
    [Address(RVA = "0x161A720", Offset = "0x1619120", VA = "0x18161A720")]
    public SeasonRankRewardData Copy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601645D token=0x601645D RVA=0x161A720");
    }
}
