// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using EFT;
using EFT.Counters;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

[Token(Token = "0x2000954")]
public sealed class ProfileStats
{
    [Token(Token = "0x2000955")]
    public sealed class StatInfo
    {
        [Token(Token = "0x400370E")]
        [FieldOffset(Offset = "0x10")]
        public string Caption;

        [Token(Token = "0x400370F")]
        [FieldOffset(Offset = "0x18")]
        public object Value;

        [Token(Token = "0x4003710")]
        [FieldOffset(Offset = "0x20")]
        public EStatType Type;

        [Token(Token = "0x60043D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StatInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043D9 token=0x60043D9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000956")]
    public enum ESurvivorClass
    {
        [Token(Token = "0x4003712")]
        Unknown,

        [Token(Token = "0x4003713")]
        Neutralizer,

        [Token(Token = "0x4003714")]
        Marauder,

        [Token(Token = "0x4003715")]
        Paramedic,

        [Token(Token = "0x4003716")]
        Survivor,
    }

    [Token(Token = "0x2000957")]
    public enum EStatType
    {
        [Token(Token = "0x4003718")]
        Date,

        [Token(Token = "0x4003719")]
        DateTime,

        [Token(Token = "0x400371A")]
        Experience,

        [Token(Token = "0x400371B")]
        Litres,

        [Token(Token = "0x400371C")]
        Number,

        [Token(Token = "0x400371D")]
        BodyPart,

        [Token(Token = "0x400371E")]
        Health,

        [Token(Token = "0x400371F")]
        SurvivorClass,

        [Token(Token = "0x4003720")]
        Text,
    }

    [Token(Token = "0x40036FD")]
    [FieldOffset(Offset = "0x10")]
    public CountersCollection SessionCounters;

    [Token(Token = "0x40036FE")]
    [FieldOffset(Offset = "0x18")]
    public readonly CountersCollection OverallCounters;

    [Token(Token = "0x40036FF")]
    [FieldOffset(Offset = "0x20")]
    public float SessionExperienceMult;

    [Token(Token = "0x4003700")]
    [FieldOffset(Offset = "0x24")]
    public float ExperienceBonusMult;

    [Token(Token = "0x4003701")]
    [FieldOffset(Offset = "0x28")]
    public GameEditionExperienceBonus GameEditionExperienceBonus;

    [Token(Token = "0x4003702")]
    [FieldOffset(Offset = "0x30")]
    public int TotalSessionExperience;

    [Token(Token = "0x4003703")]
    [FieldOffset(Offset = "0x34")]
    [JsonIgnore]
    public int ReferralExperienceBonusPercent;

    [Token(Token = "0x4003704")]
    [FieldOffset(Offset = "0x38")]
    public int LastSessionDate;

    [Token(Token = "0x4003705")]
    [FieldOffset(Offset = "0x40")]
    public AggressorStats Aggressor;

    [Token(Token = "0x4003706")]
    [FieldOffset(Offset = "0x48")]
    public readonly List<DroppedItem> DroppedItems;

    [Token(Token = "0x4003707")]
    [FieldOffset(Offset = "0x50")]
    public readonly List<FoundInRaidItem> FoundInRaidItems;

    [Token(Token = "0x4003708")]
    [FieldOffset(Offset = "0x58")]
    public readonly UpdatableBindableList<VictimStats> Victims;

    [Token(Token = "0x4003709")]
    [FieldOffset(Offset = "0x60")]
    public readonly List<MongoID> CarriedQuestItems;

    [Token(Token = "0x400370A")]
    [FieldOffset(Offset = "0x68")]
    [CanBeNull]
    public readonly DamageHistory DamageHistory;

    [Token(Token = "0x400370B")]
    [FieldOffset(Offset = "0x70")]
    [CanBeNull]
    public DeathCause DeathCause;

    [Token(Token = "0x400370C")]
    [FieldOffset(Offset = "0x78")]
    [CanBeNull]
    public PlayerVisualRepresentation LastPlayerState;

    [Token(Token = "0x400370D")]
    [FieldOffset(Offset = "0x80")]
    public long TotalInGameTime;

    [Token(Token = "0x17000AE5")]
    public ESurvivorClass SurvivorClass
    {
        [Token(Token = "0x60043D7")]
        [Address(RVA = "0x1D74000", Offset = "0x1D72A00", VA = "0x181D74000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043D7 token=0x60043D7 RVA=0x1D74000"); }
    }

    [Token(Token = "0x60043D8")]
    [Address(RVA = "0x1D74190", Offset = "0x1D72B90", VA = "0x181D74190")]
    public ProfileStats(ProfileStatsDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043D8 token=0x60043D8 RVA=0x1D74190");
    }
}
