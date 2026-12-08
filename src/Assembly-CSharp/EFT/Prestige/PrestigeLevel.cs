// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Prestige;

[Token(Token = "0x2002815")]
public sealed class PrestigeLevel : Conditional<PrestigeLevel>
{
    [Token(Token = "0x400E035")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public readonly PrestigeTemplate Template;

    [Token(Token = "0x400E036")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private bool? _isViewed;

    [Token(Token = "0x400E037")]
    private const string IS_COMPLETION_VIEWED_KEY = "prestige_complete_{0}_isViewed";

    [Token(Token = "0x400E038")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> _statusTransition;

    [Token(Token = "0x400E039")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly ConditionsDict Conditions__BackingField;

    [Token(Token = "0x400E03A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards__BackingField;

    [Token(Token = "0x170024A5")]
    [JsonIgnore]
    public bool IsCompletionViewed
    {
        [Token(Token = "0x600FA67")]
        [Address(RVA = "0xE7B270", Offset = "0xE79C70", VA = "0x180E7B270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA67 token=0x600FA67 RVA=0xE7B270"); }
        [Token(Token = "0x600FA68")]
        [Address(RVA = "0xE7B3F0", Offset = "0xE79DF0", VA = "0x180E7B3F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA68 token=0x600FA68 RVA=0xE7B3F0"); }
    }

    [Token(Token = "0x170024A6")]
    public override bool ReadyToFail
    {
        [Token(Token = "0x600FA69")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "25")]
        get
        {
            // Reimplemented token=0x0600FA69 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170024A7")]
    public override bool InstantComplete
    {
        [Token(Token = "0x600FA6A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "27")]
        get
        {
            // Reimplemented token=0x0600FA6A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170024A8")]
    public override IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition
    {
        [Token(Token = "0x600FA6B")]
        [Address(RVA = "0xE7B560", Offset = "0xE79F60", VA = "0x180E7B560", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA6B token=0x600FA6B RVA=0xE7B560"); }
    }

    [Token(Token = "0x170024A9")]
    public override ConditionsDict Conditions
    {
        [Token(Token = "0x600FA6C")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "22")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA6C nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Conditions__BackingField;
        }
    }

    [Token(Token = "0x170024AA")]
    public override ETaskPlayerSide PlayerSide
    {
        [Token(Token = "0x600FA6D")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA6D token=0x600FA6D RVA=0xB5B940"); }
    }

    [Token(Token = "0x170024AB")]
    public override Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards
    {
        [Token(Token = "0x600FA6E")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "24")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA6E nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Rewards__BackingField;
        }
    }

    [Token(Token = "0x170024AC")]
    public override string Description
    {
        [Token(Token = "0x600FA6F")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA6F token=0x600FA6F RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x170024AD")]
    public override Sprite Sprite
    {
        [Token(Token = "0x600FA70")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "31")]
        get
        {
            // Reimplemented token=0x0600FA70 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170024AE")]
    public override bool ServerOnly
    {
        [Token(Token = "0x600FA75")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "26")]
        get
        {
            // Reimplemented token=0x0600FA75 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600FA71")]
    [Address(RVA = "0xE7B5C0", Offset = "0xE79FC0", VA = "0x180E7B5C0")]
    public PrestigeLevel(
        PrestigeTemplate template,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters,
        [Optional] PrestigeStatusData statusData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA71 token=0x600FA71 RVA=0xE7B5C0");
    }

    [Token(Token = "0x600FA72")]
    [Address(RVA = "0xE7B9F0", Offset = "0xE7A3F0", VA = "0x180E7B9F0", Slot = "33")]
    public override void SetStatus(EQuestStatus status, bool notify, bool fromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA72 token=0x600FA72 RVA=0xE7B9F0");
    }

    [Token(Token = "0x600FA73")]
    [Address(RVA = "0xE7BA90", Offset = "0xE7A490", VA = "0x180E7BA90", Slot = "34")]
    public override void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, bool recursive = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA73 token=0x600FA73 RVA=0xE7BA90");
    }

    [Token(Token = "0x600FA74")]
    [Address(RVA = "0xE7BD90", Offset = "0xE7A790", VA = "0x180E7BD90", Slot = "35")]
    public override Task LoadSprite(IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA74 token=0x600FA74 RVA=0xE7BD90");
    }

    [Token(Token = "0x600FA76")]
    [Address(RVA = "0xE7BE30", Offset = "0xE7A830", VA = "0x180E7BE30")]
    static PrestigeLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA76 token=0x600FA76 RVA=0xE7BE30");
    }
}
