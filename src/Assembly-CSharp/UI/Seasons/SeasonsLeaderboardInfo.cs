// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace UI.Seasons;

[Token(Token = "0x2000FD0")]
public sealed class SeasonsLeaderboardInfo
{
    [Token(Token = "0x2000FD1")]
    public class LeaderboardPlayerInfo
    {
        [Token(Token = "0x40062B5")]
        [FieldOffset(Offset = "0x10")]
        [JsonIgnore]
        public int Place;

        [Token(Token = "0x40062B6")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("aid")]
        public string AccountId;

        [Token(Token = "0x40062B7")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("nickname")]
        public string Nickname;

        [Token(Token = "0x40062B8")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("selectedGameVersion")]
        public EMemberCategory MemberCategory;

        [Token(Token = "0x40062B9")]
        [FieldOffset(Offset = "0x2C")]
        [JsonProperty("prestigeLevel")]
        public int PrestigeLevel;

        [Token(Token = "0x40062BA")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("prestigeGameMode")]
        public EGameMode PrestigeGameMode;

        [Token(Token = "0x40062BB")]
        [FieldOffset(Offset = "0x34")]
        [JsonProperty("score")]
        public int Score;

        [Token(Token = "0x6006AA6")]
        [Address(RVA = "0x213BE00", Offset = "0x213A800", VA = "0x18213BE00")]
        [JsonConstructor]
        public LeaderboardPlayerInfo(
            [JsonProperty("aid")] string accountId,
            [JsonProperty("nickname")] string nickname,
            [JsonProperty("selectedGameVersion")] EMemberCategory memberCategory,
            [JsonProperty("prestigeLevel")] int prestigeLevel,
            [JsonProperty("score")] int score
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA6 token=0x6006AA6 RVA=0x213BE00");
        }

        [Token(Token = "0x6006AA7")]
        [Address(RVA = "0x213BED0", Offset = "0x213A8D0", VA = "0x18213BED0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA7 token=0x6006AA7 RVA=0x213BED0");
        }
    }

    [Token(Token = "0x40062AF")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("roundEndTime")]
    public int RoundEndTime;

    [Token(Token = "0x40062B0")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("promoteCount")]
    public int PromoteCount;

    [Token(Token = "0x40062B1")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("demoteCount")]
    public int DemoteCount;

    [Token(Token = "0x40062B2")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("notChangedCount")]
    public int NotChangedCount;

    [Token(Token = "0x40062B3")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("cohortSize")]
    public int CohortSize;

    [Token(Token = "0x40062B4")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("rating")]
    public LeaderboardPlayerInfo[] Players;

    [Token(Token = "0x6006AA4")]
    [Address(RVA = "0x213BAE0", Offset = "0x213A4E0", VA = "0x18213BAE0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA4 token=0x6006AA4 RVA=0x213BAE0");
    }

    [Token(Token = "0x6006AA5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SeasonsLeaderboardInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA5 token=0x6006AA5 RVA=0x6C2000");
    }
}
