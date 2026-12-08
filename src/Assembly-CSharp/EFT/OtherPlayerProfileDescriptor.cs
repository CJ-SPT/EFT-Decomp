// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C60")]
public sealed class OtherPlayerProfileDescriptor
{
    [Token(Token = "0x2001C61")]
    public class SeasonalProgressData
    {
        [Token(Token = "0x400A619")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("completed")]
        public int Completed;

        [Token(Token = "0x400A61A")]
        [FieldOffset(Offset = "0x14")]
        [JsonProperty("total")]
        public int Total;

        [Token(Token = "0x600BC39")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SeasonalProgressData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC39 token=0x600BC39 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001C62")]
    public sealed class BattlePassProgressData : SeasonalProgressData
    {
        [Token(Token = "0x400A61B")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("battlePassId")]
        public MongoID Id;

        [Token(Token = "0x600BC3A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BattlePassProgressData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC3A token=0x600BC3A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001C63")]
    public sealed class SeasonalRewardProgressData : SeasonalProgressData
    {
        [Token(Token = "0x400A61C")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("seasonalRewardId")]
        public MongoID Id;

        [Token(Token = "0x600BC3B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SeasonalRewardProgressData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC3B token=0x600BC3B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400A607")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("favoriteItems")]
    public FlatItem[] FavoriteItems;

    [Token(Token = "0x400A608")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("aid")]
    public string AccountId;

    [Token(Token = "0x400A609")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("info")]
    public OtherPlayerProfile.OtherPlayerInfo Info;

    [Token(Token = "0x400A60A")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("achievements")]
    public Dictionary<MongoID, int> AchievementsData;

    [Token(Token = "0x400A60B")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("customization")]
    public Dictionary<EBodyModelPart, MongoID> Customization;

    [Token(Token = "0x400A60C")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("equipment")]
    public InventoryEquipmentDescriptor Equipment;

    [Token(Token = "0x400A60D")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("pmcStats")]
    public ProfileStatsSeparatorDescriptor PmcStats;

    [Token(Token = "0x400A60E")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("scavStats")]
    public ProfileStatsSeparatorDescriptor ScavStats;

    [Token(Token = "0x400A60F")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("skills")]
    public SkillsDescriptor Skills;

    [Token(Token = "0x400A610")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("hideout")]
    public readonly HideoutInfo Hideout;

    [Token(Token = "0x400A611")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("Ending")]
    public EndingInfo Ending;

    [Token(Token = "0x400A612")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("selectedSeasonalPerkIds")]
    private MongoID[] _selectedSeasonalPerkIds;

    [Token(Token = "0x400A613")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("battlePassProgress")]
    private BattlePassProgressData[] _battlePassProgress;

    [Token(Token = "0x400A614")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("seasonalRewardsProgress")]
    private SeasonalRewardProgressData[] _seasonalRewardsProgress;

    [Token(Token = "0x400A615")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("hideoutAreaStashes", NullValueHandling = NullValueHandling.Ignore)]
    private Dictionary<EAreaType, MongoID> _hideoutAreaStashesIds;

    [Token(Token = "0x400A616")]
    [FieldOffset(Offset = "0x88")]
    [JsonProperty("customizationStash")]
    private MongoID? _customizationStashId;

    [Token(Token = "0x400A617")]
    [FieldOffset(Offset = "0xA8")]
    [JsonProperty("items")]
    private FlatItem[] _items;

    [Token(Token = "0x400A618")]
    [FieldOffset(Offset = "0xB0")]
    public HideoutData HideoutData;

    [Token(Token = "0x17001C4B")]
    public IReadOnlyList<MongoID> SelectedSeasonalPerkIds
    {
        [Token(Token = "0x600BC34")]
        [Address(RVA = "0x8F6EC0", Offset = "0x8F58C0", VA = "0x1808F6EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC34 token=0x600BC34 RVA=0x8F6EC0"); }
    }

    [Token(Token = "0x17001C4C")]
    public IReadOnlyList<BattlePassProgressData> BattlePassProgress
    {
        [Token(Token = "0x600BC35")]
        [Address(RVA = "0x8F6F40", Offset = "0x8F5940", VA = "0x1808F6F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC35 token=0x600BC35 RVA=0x8F6F40"); }
    }

    [Token(Token = "0x17001C4D")]
    public IReadOnlyList<SeasonalRewardProgressData> SeasonalRewardsProgress
    {
        [Token(Token = "0x600BC36")]
        [Address(RVA = "0x8F6FC0", Offset = "0x8F59C0", VA = "0x1808F6FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC36 token=0x600BC36 RVA=0x8F6FC0"); }
    }

    [Token(Token = "0x600BC37")]
    [Address(RVA = "0x8F7040", Offset = "0x8F5A40", VA = "0x1808F7040")]
    [OnDeserialized]
    private void OnDeserializing(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC37 token=0x600BC37 RVA=0x8F7040");
    }

    [Token(Token = "0x600BC38")]
    [Address(RVA = "0x8F7780", Offset = "0x8F6180", VA = "0x1808F7780")]
    public OtherPlayerProfileDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC38 token=0x600BC38 RVA=0x8F7780");
    }
}
