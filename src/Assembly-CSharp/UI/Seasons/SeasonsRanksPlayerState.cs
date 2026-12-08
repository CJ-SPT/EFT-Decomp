// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace UI.Seasons;

[Token(Token = "0x2000FCF")]
public sealed class SeasonsRanksPlayerState
{
    [Token(Token = "0x40062A9")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("rank")]
    public int Rank;

    [Token(Token = "0x40062AA")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("rankChange")]
    public int ChangeRank;

    [Token(Token = "0x40062AB")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("maxRank")]
    public int MaxRank;

    [Token(Token = "0x40062AC")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("playerNotified")]
    public bool PlayerNotified;

    [Token(Token = "0x40062AD")]
    [FieldOffset(Offset = "0x1D")]
    [JsonProperty("hasRewards")]
    public bool HasRewards;

    [Token(Token = "0x40062AE")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("roundEndTime")]
    public int? RoundEndTime;

    [Token(Token = "0x6006AA2")]
    [Address(RVA = "0x213B860", Offset = "0x213A260", VA = "0x18213B860", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA2 token=0x6006AA2 RVA=0x213B860");
    }

    [Token(Token = "0x6006AA3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SeasonsRanksPlayerState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA3 token=0x6006AA3 RVA=0x6C2000");
    }
}
