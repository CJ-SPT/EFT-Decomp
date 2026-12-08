// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Prestige;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.SeasonalRewards;

[Token(Token = "0x2002807")]
public sealed class SeasonalReward : Conditional<SeasonalReward>, ISeasonalReward
{
    [Token(Token = "0x400E016")]
    [FieldOffset(Offset = "0x58")]
    public readonly SeasonalRewardTemplate Template;

    [Token(Token = "0x400E017")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> STATUS_TRANSITION;

    [Token(Token = "0x400E018")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly ConditionsDict Conditions__BackingField;

    [Token(Token = "0x400E019")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards__BackingField;

    [Token(Token = "0x400E01A")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly RewardLocation Location__BackingField;

    [Token(Token = "0x400E01B")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly ImageData Icon__BackingField;

    [Token(Token = "0x400E01C")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly ImageData Image__BackingField;

    [Token(Token = "0x400E01D")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly PrestigeReward PrestigeReward__BackingField;

    [Token(Token = "0x1700248B")]
    public override bool ReadyToFail
    {
        [Token(Token = "0x600FA0C")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "25")]
        get
        {
            // Reimplemented token=0x0600FA0C nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700248C")]
    public override bool InstantComplete
    {
        [Token(Token = "0x600FA0D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "27")]
        get
        {
            // Reimplemented token=0x0600FA0D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700248D")]
    public override bool ServerOnly
    {
        [Token(Token = "0x600FA0E")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "26")]
        get
        {
            // Reimplemented token=0x0600FA0E nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700248E")]
    public override ConditionsDict Conditions
    {
        [Token(Token = "0x600FA0F")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "22")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA0F nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Conditions__BackingField;
        }
    }

    [Token(Token = "0x1700248F")]
    public override ETaskPlayerSide PlayerSide
    {
        [Token(Token = "0x600FA10")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA10 token=0x600FA10 RVA=0xB5B940"); }
    }

    [Token(Token = "0x17002490")]
    public override Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards
    {
        [Token(Token = "0x600FA11")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "24")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA11 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Rewards__BackingField;
        }
    }

    [Token(Token = "0x17002491")]
    public override IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition
    {
        [Token(Token = "0x600FA12")]
        [Address(RVA = "0xE75B70", Offset = "0xE74570", VA = "0x180E75B70", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA12 token=0x600FA12 RVA=0xE75B70"); }
    }

    [Token(Token = "0x17002492")]
    public override string Description
    {
        [Token(Token = "0x600FA13")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA13 token=0x600FA13 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x17002493")]
    public override Sprite Sprite
    {
        [Token(Token = "0x600FA14")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "31")]
        get
        {
            // Reimplemented token=0x0600FA14 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17002494")]
    public string Name
    {
        [Token(Token = "0x600FA15")]
        [Address(RVA = "0xE75BD0", Offset = "0xE745D0", VA = "0x180E75BD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA15 token=0x600FA15 RVA=0xE75BD0"); }
    }

    [Token(Token = "0x17002495")]
    public RewardLocation Location
    {
        [Token(Token = "0x600FA16")]
        [Address(RVA = "0xE75C60", Offset = "0xE74660", VA = "0x180E75C60", Slot = "39")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA16 token=0x600FA16 RVA=0xE75C60"); }
    }

    [Token(Token = "0x17002496")]
    public bool Claimed
    {
        [Token(Token = "0x600FA17")]
        [Address(RVA = "0xE75C70", Offset = "0xE74670", VA = "0x180E75C70", Slot = "40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA17 token=0x600FA17 RVA=0xE75C70"); }
    }

    [Token(Token = "0x17002497")]
    public string NameLocalizationKey
    {
        [Token(Token = "0x600FA18")]
        [Address(RVA = "0xE75CB0", Offset = "0xE746B0", VA = "0x180E75CB0", Slot = "41")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA18 token=0x600FA18 RVA=0xE75CB0"); }
    }

    [Token(Token = "0x17002498")]
    public ImageData Icon
    {
        [Token(Token = "0x600FA19")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "42")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA19 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Icon__BackingField;
        }
    }

    [Token(Token = "0x17002499")]
    public ImageData Image
    {
        [Token(Token = "0x600FA1A")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "43")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA1A nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Image__BackingField;
        }
    }

    [Token(Token = "0x1700249A")]
    public PrestigeReward PrestigeReward
    {
        [Token(Token = "0x600FA1B")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "44")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA1B nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrestigeReward__BackingField;
        }
    }

    [Token(Token = "0x1700249B")]
    private MongoID EFT_002ESeasonalRewards_002EISeasonalReward_002EId
    {
        [Token(Token = "0x600FA1F")]
        [Address(RVA = "0xE76790", Offset = "0xE75190", VA = "0x180E76790", Slot = "38")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA1F token=0x600FA1F RVA=0xE76790"); }
    }

    [Token(Token = "0x600FA1C")]
    [Address(RVA = "0xE75CD0", Offset = "0xE746D0", VA = "0x180E75CD0")]
    public SeasonalReward(SeasonalRewardTemplate template, Dictionary<MongoID, TaskConditionCounter> conditionCounters, bool claimed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA1C token=0x600FA1C RVA=0xE75CD0");
    }

    [Token(Token = "0x600FA1D")]
    [Address(RVA = "0xE763F0", Offset = "0xE74DF0", VA = "0x180E763F0", Slot = "33")]
    public override void SetStatus(EQuestStatus status, bool notify, bool fromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA1D token=0x600FA1D RVA=0xE763F0");
    }

    [Token(Token = "0x600FA1E")]
    [Address(RVA = "0xE76490", Offset = "0xE74E90", VA = "0x180E76490", Slot = "34")]
    public override void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, bool recursive = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA1E token=0x600FA1E RVA=0xE76490");
    }

    [Token(Token = "0x600FA20")]
    [Address(RVA = "0xE767C0", Offset = "0xE751C0", VA = "0x180E767C0", Slot = "35")]
    public override Task LoadSprite(IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA20 token=0x600FA20 RVA=0xE767C0");
    }

    [Token(Token = "0x600FA21")]
    [Address(RVA = "0xE76860", Offset = "0xE75260", VA = "0x180E76860")]
    static SeasonalReward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA21 token=0x600FA21 RVA=0xE76860");
    }
}
