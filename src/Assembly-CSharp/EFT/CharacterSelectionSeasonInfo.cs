// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20021D5")]
public sealed class CharacterSelectionSeasonInfo
{
    [Token(Token = "0x400C307")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("leagueRank")]
    public int? Rank;

    [Token(Token = "0x400C308")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("seasonNameLocalizationKey")]
    public string SeasonName;

    [Token(Token = "0x400C309")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("seasonEndAt")]
    public DateTime? EndsAt;

    [Token(Token = "0x400C30A")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("selectedSeasonalPerkIds")]
    public MongoID[] SelectedSeasonalPerkIds;

    [Token(Token = "0x400C30B")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("battlePassRewards")]
    public CharacterSelectionBattlePassRewardsInfo[] BattlePassRewards;

    [Token(Token = "0x400C30C")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("storyChapters")]
    public CharacterSelectionStoryChaptersInfo StoryChapters;

    [Token(Token = "0x400C30D")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("kdPmc")]
    public float KdPmc;

    [Token(Token = "0x400C30E")]
    [FieldOffset(Offset = "0x4C")]
    [JsonProperty("raidsSurvivedPmc")]
    public int RaidsSurvivedPmc;

    [Token(Token = "0x400C30F")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("achievements")]
    public CharacterSelectionAchievementsInfo Achievements;

    [Token(Token = "0x600DA8C")]
    [Address(RVA = "0xBD4020", Offset = "0xBD2A20", VA = "0x180BD4020")]
    public CharacterSelectionSeasonInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA8C token=0x600DA8C RVA=0xBD4020");
    }
}
