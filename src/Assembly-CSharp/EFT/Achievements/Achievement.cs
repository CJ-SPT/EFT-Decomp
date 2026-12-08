// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Achievements;

[Token(Token = "0x20042B3")]
public sealed class Achievement : Conditional<Achievement>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042B4")]
    [CompilerGenerated]
    private struct _003CLoadSprite_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x4015865")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015866")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015867")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Achievement _003C_003E4__this;

        [Token(Token = "0x4015868")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IImageLoader session;

        [Token(Token = "0x4015869")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60194EE")]
        [Address(RVA = "0x1A1D8E0", Offset = "0x1A1C2E0", VA = "0x181A1D8E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194EE token=0x60194EE RVA=0x1A1D8E0");
        }

        [Token(Token = "0x60194EF")]
        [Address(RVA = "0x1A1DBD0", Offset = "0x1A1C5D0", VA = "0x181A1DBD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194EF token=0x60194EF RVA=0x1A1DBD0");
        }
    }

    [Token(Token = "0x4015861")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> _rewards;

    [Token(Token = "0x4015862")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly AchievementTemplate Template__BackingField;

    [Token(Token = "0x4015863")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly AchievementStatusData StatusData__BackingField;

    [Token(Token = "0x4015864")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> _statusTransition;

    [Token(Token = "0x17003F28")]
    public AchievementTemplate Template
    {
        [Token(Token = "0x60194DC")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194DC nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Template__BackingField;
        }
    }

    [Token(Token = "0x17003F29")]
    public AchievementStatusData StatusData
    {
        [Token(Token = "0x60194DD")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194DD nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StatusData__BackingField;
        }
    }

    [Token(Token = "0x17003F2A")]
    public override ConditionsDict Conditions
    {
        [Token(Token = "0x60194DE")]
        [Address(RVA = "0x1A1C5D0", Offset = "0x1A1AFD0", VA = "0x181A1C5D0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194DE token=0x60194DE RVA=0x1A1C5D0"); }
    }

    [Token(Token = "0x17003F2B")]
    public override IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition
    {
        [Token(Token = "0x60194DF")]
        [Address(RVA = "0x1A1C5F0", Offset = "0x1A1AFF0", VA = "0x181A1C5F0", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194DF token=0x60194DF RVA=0x1A1C5F0"); }
    }

    [Token(Token = "0x17003F2C")]
    public override Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards
    {
        [Token(Token = "0x60194E0")]
        [Address(RVA = "0x1A1C650", Offset = "0x1A1B050", VA = "0x181A1C650", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194E0 token=0x60194E0 RVA=0x1A1C650"); }
    }

    [Token(Token = "0x17003F2D")]
    public override bool ReadyToFail
    {
        [Token(Token = "0x60194E1")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "25")]
        get
        {
            // Reimplemented token=0x060194E1 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003F2E")]
    public override bool ServerOnly
    {
        [Token(Token = "0x60194E2")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "26")]
        get
        {
            // Reimplemented token=0x060194E2 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003F2F")]
    public override bool InstantComplete
    {
        [Token(Token = "0x60194E3")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "27")]
        get
        {
            // Reimplemented token=0x060194E3 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003F30")]
    public override ETaskPlayerSide PlayerSide
    {
        [Token(Token = "0x60194E4")]
        [Address(RVA = "0x1A1C780", Offset = "0x1A1B180", VA = "0x181A1C780", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194E4 token=0x60194E4 RVA=0x1A1C780"); }
    }

    [Token(Token = "0x17003F31")]
    public override string Description
    {
        [Token(Token = "0x60194E5")]
        [Address(RVA = "0x1A1C7A0", Offset = "0x1A1B1A0", VA = "0x181A1C7A0", Slot = "30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194E5 token=0x60194E5 RVA=0x1A1C7A0"); }
    }

    [Token(Token = "0x17003F32")]
    public override Sprite Sprite
    {
        [Token(Token = "0x60194E6")]
        [Address(RVA = "0x1A1C7C0", Offset = "0x1A1B1C0", VA = "0x181A1C7C0", Slot = "31")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194E6 token=0x60194E6 RVA=0x1A1C7C0"); }
    }

    [Token(Token = "0x60194E7")]
    [Address(RVA = "0x1A1C7E0", Offset = "0x1A1B1E0", VA = "0x181A1C7E0")]
    public Achievement(
        AchievementTemplate template,
        AchievementStatusData statusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194E7 token=0x60194E7 RVA=0x1A1C7E0");
    }

    [Token(Token = "0x60194E8")]
    [Address(RVA = "0x1A1CA10", Offset = "0x1A1B410", VA = "0x181A1CA10", Slot = "33")]
    public override void SetStatus(EQuestStatus status, bool notify, bool fromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194E8 token=0x60194E8 RVA=0x1A1CA10");
    }

    [Token(Token = "0x60194E9")]
    [Address(RVA = "0x1A1CB00", Offset = "0x1A1B500", VA = "0x181A1CB00", Slot = "34")]
    public override void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, bool recursive = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194E9 token=0x60194E9 RVA=0x1A1CB00");
    }

    [Token(Token = "0x60194EA")]
    [Address(RVA = "0x1A1CE30", Offset = "0x1A1B830", VA = "0x181A1CE30", Slot = "35")]
    [AsyncStateMachine(typeof(_003CLoadSprite_003Ed__29))]
    public override Task LoadSprite(IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194EA token=0x60194EA RVA=0x1A1CE30");
    }

    [Token(Token = "0x60194EB")]
    [Address(RVA = "0x1A1D030", Offset = "0x1A1BA30", VA = "0x181A1D030")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194EB token=0x60194EB RVA=0x1A1D030");
    }

    [Token(Token = "0x60194EC")]
    [Address(RVA = "0x1A1D070", Offset = "0x1A1BA70", VA = "0x181A1D070")]
    private void ResetConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194EC token=0x60194EC RVA=0x1A1D070");
    }

    [Token(Token = "0x60194ED")]
    [Address(RVA = "0x1A1D5E0", Offset = "0x1A1BFE0", VA = "0x181A1D5E0")]
    static Achievement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194ED token=0x60194ED RVA=0x1A1D5E0");
    }
}
