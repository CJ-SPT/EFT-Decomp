// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C6D")]
[GenerateBinarySerialization]
public sealed class ProfileStatsDescriptor
{
    [Token(Token = "0x2001C6E")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400A649")]
        [FieldOffset(Offset = "0x0")]
        public static Func<DroppedItem, DroppedItem> _003C0_003E__ClonePolymorph;

        [Token(Token = "0x400A64A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<FoundInRaidItem, FoundInRaidItem> _003C1_003E__ClonePolymorph;

        [Token(Token = "0x400A64B")]
        [FieldOffset(Offset = "0x10")]
        public static Func<VictimStats, VictimStats> _003C2_003E__ClonePolymorph;
    }

    [Token(Token = "0x400A638")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("SessionCounters", NullValueHandling = NullValueHandling.Ignore)]
    public CounterCollectionDescriptor SessionCounters;

    [Token(Token = "0x400A639")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("OverallCounters", NullValueHandling = NullValueHandling.Ignore)]
    public CounterCollectionDescriptor OverallCounters;

    [Token(Token = "0x400A63A")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("SessionExperienceMult")]
    public float SessionExperienceMult;

    [Token(Token = "0x400A63B")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("ExperienceBonusMult")]
    public float ExperienceBonusMult;

    [Token(Token = "0x400A63C")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("GameEditionExperienceBonus", NullValueHandling = NullValueHandling.Ignore)]
    public GameEditionExperienceBonus GameEditionExperienceBonus;

    [Token(Token = "0x400A63D")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("TotalSessionExperience")]
    public int TotalSessionExperience;

    [Token(Token = "0x400A63E")]
    [FieldOffset(Offset = "0x34")]
    [JsonProperty("LastSessionDate")]
    public int LastSessionDate;

    [Token(Token = "0x400A63F")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("Aggressor", NullValueHandling = NullValueHandling.Ignore)]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public AggressorStats Aggressor;

    [Token(Token = "0x400A640")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("DroppedItems", NullValueHandling = NullValueHandling.Ignore)]
    public List<DroppedItem> DroppedItems;

    [Token(Token = "0x400A641")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("FoundInRaidItems", NullValueHandling = NullValueHandling.Ignore)]
    public List<FoundInRaidItem> FoundInRaidItems;

    [Token(Token = "0x400A642")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("Victims", NullValueHandling = NullValueHandling.Ignore)]
    public List<VictimStats> Victims;

    [Token(Token = "0x400A643")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("CarriedQuestItems", NullValueHandling = NullValueHandling.Ignore)]
    public List<MongoID> CarriedQuestItems;

    [Token(Token = "0x400A644")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("DamageHistory", NullValueHandling = NullValueHandling.Ignore)]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public DamageHistoryDescriptor DamageHistory;

    [Token(Token = "0x400A645")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("DeathCause", NullValueHandling = NullValueHandling.Ignore)]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public DeathCause DeathCause;

    [Token(Token = "0x400A646")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("LastPlayerState", NullValueHandling = NullValueHandling.Ignore)]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public PlayerVisualRepresentationDescriptor LastPlayerState;

    [Token(Token = "0x400A647")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("TotalInGameTime")]
    public long TotalInGameTime;

    [Token(Token = "0x400A648")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("SurvivorClass")]
    public ProfileStats.ESurvivorClass SurvivorClass;

    [Token(Token = "0x600BC57")]
    [Address(RVA = "0x8F9B40", Offset = "0x8F8540", VA = "0x1808F9B40")]
    public ProfileStatsDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC57 token=0x600BC57 RVA=0x8F9B40");
    }

    [Token(Token = "0x600BC58")]
    [Address(RVA = "0x8F9EB0", Offset = "0x8F88B0", VA = "0x1808F9EB0")]
    public ProfileStatsDescriptor(ProfileStats stats)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC58 token=0x600BC58 RVA=0x8F9EB0");
    }
}
