// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Hideout;
using EFT.Quests;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001FDF")]
public sealed class ProfileChanges
{
    [Token(Token = "0x400B9C5")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("experience")]
    public int Experience;

    [Token(Token = "0x400B9C6")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("items")]
    public StashChangesResponse Stash;

    [Token(Token = "0x400B9C7")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("quests")]
    public QuestTemplate[] Quests;

    [Token(Token = "0x400B9C8")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("repeatableQuests")]
    public RepeatableQuestsRange[] RepeatableQuests;

    [Token(Token = "0x400B9C9")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("ragFairOffers")]
    public Offer[] RagFairOffers;

    [Token(Token = "0x400B9CA")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("traderRelations")]
    public Dictionary<string, TraderData> TradersData;

    [Token(Token = "0x400B9CB")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("recipeUnlocked")]
    public Dictionary<string, bool> UnlockedRecipes;

    [Token(Token = "0x400B9CC")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("production")]
    public Dictionary<string, ProductionData> Production;

    [Token(Token = "0x400B9CD")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("improvements")]
    public Dictionary<string, ImprovementData> Improvements;

    [Token(Token = "0x400B9CE")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("skills")]
    public SkillsDescriptor Skills;

    [Token(Token = "0x400B9CF")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("questsStatus")]
    public QuestStatusData[] QuestsStatus;

    [Token(Token = "0x400B9D0")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("changedHideoutStashes")]
    public Dictionary<EAreaType, HideoutAreaStashInfo> HideoutAreaStashes;

    [Token(Token = "0x400B9D1")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("moneyTransferLimitData")]
    public TransferLimitsData TransferLimitsData;

    [Token(Token = "0x400B9D2")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("completableItems")]
    public Dictionary<MongoID, bool> CompletableItems;

    [Token(Token = "0x400B9D3")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("newQuestNotes")]
    public MongoID[] NewQuestNotes;

    [Token(Token = "0x400B9D4")]
    [FieldOffset(Offset = "0x88")]
    [JsonProperty("variableValues")]
    public Dictionary<MongoID, int> VariableValues;

    [Token(Token = "0x400B9D5")]
    [FieldOffset(Offset = "0x90")]
    [JsonProperty("SeasonalPerks")]
    public MongoID[] PerkIds;

    [Token(Token = "0x400B9D6")]
    [FieldOffset(Offset = "0x98")]
    [JsonProperty("SeasonalPerkEffectParameters")]
    public SeasonalPerkEffectParametersData PerkEffectParameters;

    [Token(Token = "0x400B9D7")]
    [FieldOffset(Offset = "0xA0")]
    [JsonProperty("SeasonalRewards")]
    public Dictionary<MongoID, MongoID[]> SeasonalRewards;

    [Token(Token = "0x400B9D8")]
    [FieldOffset(Offset = "0xA8")]
    [JsonProperty("battlePassUniversalDocumentBalance")]
    public int? BattlePassUniversalDocs;

    [Token(Token = "0x600CD80")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProfileChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD80 token=0x600CD80 RVA=0x6C2000");
    }
}
