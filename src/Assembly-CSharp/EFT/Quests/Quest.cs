// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Quests;

[Token(Token = "0x2004224")]
public abstract class Quest : Conditional<Quest>
{
    [Serializable]
    [Token(Token = "0x2004225")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015617")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015618")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Condition, bool> _003C_003E9__17_0;

        [Token(Token = "0x6019245")]
        [Address(RVA = "0x19EAD70", Offset = "0x19E9770", VA = "0x1819EAD70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019245 token=0x6019245 RVA=0x19EAD70");
        }

        [Token(Token = "0x6019246")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019246 token=0x6019246 RVA=0x6C2000");
        }

        [Token(Token = "0x6019247")]
        [Address(RVA = "0x19D6320", Offset = "0x19D4D20", VA = "0x1819D6320")]
        internal bool _003Cget_NecessaryConditions_003Eb__17_0(Condition x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019247 token=0x6019247 RVA=0x19D6320");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004226")]
    [CompilerGenerated]
    private struct _003CAwaitVisible_003Ed__68 : IAsyncStateMachine
    {
        [Token(Token = "0x4015619")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401561A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x401561B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Quest _003C_003E4__this;

        [Token(Token = "0x401561C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private bool _003Cvisible_003E5__2;

        [Token(Token = "0x401561D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6019248")]
        [Address(RVA = "0x19EAE10", Offset = "0x19E9810", VA = "0x1819EAE10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019248 token=0x6019248 RVA=0x19EAE10");
        }

        [Token(Token = "0x6019249")]
        [Address(RVA = "0x19EB200", Offset = "0x19E9C00", VA = "0x1819EB200", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019249 token=0x6019249 RVA=0x19EB200");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004227")]
    [CompilerGenerated]
    private struct _003CLoadSprite_003Ed__74 : IAsyncStateMachine
    {
        [Token(Token = "0x401561E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401561F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015620")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Quest _003C_003E4__this;

        [Token(Token = "0x4015621")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IImageLoader session;

        [Token(Token = "0x4015622")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601924A")]
        [Address(RVA = "0x19EB270", Offset = "0x19E9C70", VA = "0x1819EB270", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601924A token=0x601924A RVA=0x19EB270");
        }

        [Token(Token = "0x601924B")]
        [Address(RVA = "0x19EB560", Offset = "0x19E9F60", VA = "0x1819EB560", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601924B token=0x601924B RVA=0x19EB560");
        }
    }

    [Token(Token = "0x401560A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> _statusTransition;

    [Token(Token = "0x401560B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnFailed;

    [Token(Token = "0x401560C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public readonly Dictionary<EQuestStatus, double> StatusStartTimestamps;

    [Token(Token = "0x401560D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly QuestStatusData _statusData;

    [Token(Token = "0x401560E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private QuestTemplate _template;

    [Token(Token = "0x401560F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _invisibleOnClient;

    [Token(Token = "0x4015610")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private int StartTime__BackingField;

    [Token(Token = "0x4015611")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool IsVisible__BackingField;

    [Token(Token = "0x4015612")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly Task<bool> IsVisibleTask__BackingField;

    [Token(Token = "0x4015613")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private bool StatusHasBeenChangedInPveOffline__BackingField;

    [Token(Token = "0x4015614")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x91")]
    protected readonly bool InRaid;

    [Token(Token = "0x4015615")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x92")]
    private bool? _isViewed;

    [Token(Token = "0x4015616")]
    private const string IS_VIEWED_KEY = "quest_{0}_isViewed";

    [Token(Token = "0x17003EB8")]
    public override IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition
    {
        [Token(Token = "0x601921E")]
        [Address(RVA = "0x19E86F0", Offset = "0x19E70F0", VA = "0x1819E86F0", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601921E token=0x601921E RVA=0x19E86F0"); }
    }

    [Token(Token = "0x17003EB9")]
    public int StartTime
    {
        [Token(Token = "0x601921F")]
        [Address(RVA = "0x104A1F0", Offset = "0x1048BF0", VA = "0x18104A1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601921F nativeRVA=0x104A1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartTime__BackingField;
        }
        [Token(Token = "0x6019220")]
        [Address(RVA = "0x19E8750", Offset = "0x19E7150", VA = "0x1819E8750")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019220 nativeRVA=0x19E8750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StartTime__BackingField = value;
        }
    }

    [Token(Token = "0x17003EBA")]
    public override Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards
    {
        [Token(Token = "0x6019221")]
        [Address(RVA = "0x19E8760", Offset = "0x19E7160", VA = "0x1819E8760", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019221 token=0x6019221 RVA=0x19E8760"); }
    }

    [Token(Token = "0x17003EBB")]
    public IEnumerable<Condition> NecessaryConditions
    {
        [Token(Token = "0x6019222")]
        [Address(RVA = "0x19E8780", Offset = "0x19E7180", VA = "0x1819E8780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019222 token=0x6019222 RVA=0x19E8780"); }
    }

    [Token(Token = "0x17003EBC")]
    public override ETaskPlayerSide PlayerSide
    {
        [Token(Token = "0x6019223")]
        [Address(RVA = "0x19E8980", Offset = "0x19E7380", VA = "0x1819E8980", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019223 token=0x6019223 RVA=0x19E8980"); }
    }

    [Token(Token = "0x17003EBD")]
    public override string Description
    {
        [Token(Token = "0x6019224")]
        [Address(RVA = "0x19E89B0", Offset = "0x19E73B0", VA = "0x1819E89B0", Slot = "30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019224 token=0x6019224 RVA=0x19E89B0"); }
    }

    [Token(Token = "0x17003EBE")]
    public override Sprite Sprite
    {
        [Token(Token = "0x6019225")]
        [Address(RVA = "0x19E89D0", Offset = "0x19E73D0", VA = "0x1819E89D0", Slot = "31")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019225 token=0x6019225 RVA=0x19E89D0"); }
    }

    [Token(Token = "0x17003EBF")]
    public Sprite IconSprite
    {
        [Token(Token = "0x6019226")]
        [Address(RVA = "0x19E89F0", Offset = "0x19E73F0", VA = "0x1819E89F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019226 token=0x6019226 RVA=0x19E89F0"); }
    }

    [Token(Token = "0x17003EC0")]
    public QuestTemplate Template
    {
        [Token(Token = "0x6019227")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06019227 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._template;
        }
        [Token(Token = "0x6019228")]
        [Address(RVA = "0x19E8A10", Offset = "0x19E7410", VA = "0x1819E8A10")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019228 token=0x6019228 RVA=0x19E8A10"); }
    }

    [Token(Token = "0x17003EC1")]
    public (double absolute, double current) Progress
    {
        [Token(Token = "0x6019229")]
        [Address(RVA = "0x19E8AF0", Offset = "0x19E74F0", VA = "0x1819E8AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019229 token=0x6019229 RVA=0x19E8AF0"); }
    }

    [Token(Token = "0x17003EC2")]
    public bool IsChangeAllowed
    {
        [Token(Token = "0x601922B")]
        [Address(RVA = "0x19E8FB0", Offset = "0x19E79B0", VA = "0x1819E8FB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601922B token=0x601922B RVA=0x19E8FB0"); }
    }

    [Token(Token = "0x17003EC3")]
    public override bool ReadyToFail
    {
        [Token(Token = "0x601922C")]
        [Address(RVA = "0x19E9030", Offset = "0x19E7A30", VA = "0x1819E9030", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601922C token=0x601922C RVA=0x19E9030"); }
    }

    [Token(Token = "0x17003EC4")]
    public override bool ServerOnly
    {
        [Token(Token = "0x601922D")]
        [Address(RVA = "0x19E9080", Offset = "0x19E7A80", VA = "0x1819E9080", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601922D token=0x601922D RVA=0x19E9080"); }
    }

    [Token(Token = "0x17003EC5")]
    public override bool InstantComplete
    {
        [Token(Token = "0x601922E")]
        [Address(RVA = "0x19E90A0", Offset = "0x19E7AA0", VA = "0x1819E90A0", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601922E token=0x601922E RVA=0x19E90A0"); }
    }

    [Token(Token = "0x17003EC6")]
    public int FailTime
    {
        [Token(Token = "0x601922F")]
        [Address(RVA = "0x19E90C0", Offset = "0x19E7AC0", VA = "0x1819E90C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601922F token=0x601922F RVA=0x19E90C0"); }
    }

    [Token(Token = "0x17003EC7")]
    public virtual EQuestIconType IconType
    {
        [Token(Token = "0x6019230")]
        [Address(RVA = "0x19E91A0", Offset = "0x19E7BA0", VA = "0x1819E91A0", Slot = "38")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019230 token=0x6019230 RVA=0x19E91A0"); }
    }

    [Token(Token = "0x17003EC8")]
    public virtual string QuestTypeName
    {
        [Token(Token = "0x6019231")]
        [Address(RVA = "0x19E91C0", Offset = "0x19E7BC0", VA = "0x1819E91C0", Slot = "39")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019231 token=0x6019231 RVA=0x19E91C0"); }
    }

    [Token(Token = "0x17003EC9")]
    public bool IsVisible
    {
        [Token(Token = "0x6019232")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019232 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisible__BackingField;
        }
        [Token(Token = "0x6019233")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019233 nativeRVA=0xA53B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVisible__BackingField = value;
        }
    }

    [Token(Token = "0x17003ECA")]
    public Task<bool> IsVisibleTask
    {
        [Token(Token = "0x6019234")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019234 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisibleTask__BackingField;
        }
    }

    [Token(Token = "0x17003ECB")]
    public override ConditionsDict Conditions
    {
        [Token(Token = "0x6019235")]
        [Address(RVA = "0x8F0F30", Offset = "0x8EF930", VA = "0x1808F0F30", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019235 token=0x6019235 RVA=0x8F0F30"); }
    }

    [Token(Token = "0x17003ECC")]
    public bool StatusHasBeenChangedInPveOffline
    {
        [Token(Token = "0x6019236")]
        [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019236 nativeRVA=0xD53260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StatusHasBeenChangedInPveOffline__BackingField;
        }
        [Token(Token = "0x6019237")]
        [Address(RVA = "0xDC1FC0", Offset = "0xDC09C0", VA = "0x180DC1FC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019237 nativeRVA=0xDC1FC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StatusHasBeenChangedInPveOffline__BackingField = value;
        }
    }

    [Token(Token = "0x17003ECD")]
    public virtual string Name
    {
        [Token(Token = "0x6019238")]
        [Address(RVA = "0x19E9250", Offset = "0x19E7C50", VA = "0x1819E9250", Slot = "40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019238 token=0x6019238 RVA=0x19E9250"); }
    }

    [Token(Token = "0x17003ECE")]
    [JsonIgnore]
    public bool IsViewed
    {
        [Token(Token = "0x6019239")]
        [Address(RVA = "0x19E9270", Offset = "0x19E7C70", VA = "0x1819E9270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019239 token=0x6019239 RVA=0x19E9270"); }
        [Token(Token = "0x601923A")]
        [Address(RVA = "0x19E93B0", Offset = "0x19E7DB0", VA = "0x1819E93B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601923A token=0x601923A RVA=0x19E93B0"); }
    }

    [Token(Token = "0x1400051E")]
    public event Action OnFailed
    {
        [Token(Token = "0x601921C")]
        [Address(RVA = "0x19E8510", Offset = "0x19E6F10", VA = "0x1819E8510")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601921C token=0x601921C RVA=0x19E8510"); }
        [Token(Token = "0x601921D")]
        [Address(RVA = "0x19E8600", Offset = "0x19E7000", VA = "0x1819E8600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601921D token=0x601921D RVA=0x19E8600"); }
    }

    [Token(Token = "0x601922A")]
    [Address(RVA = "0x19E8E50", Offset = "0x19E7850", VA = "0x1819E8E50")]
    private (float, float) CalculateConditionProgress(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601922A token=0x601922A RVA=0x19E8E50");
    }

    [Token(Token = "0x601923B")]
    [Address(RVA = "0x19E94F0", Offset = "0x19E7EF0", VA = "0x1819E94F0")]
    protected Quest(
        QuestTemplate template,
        QuestStatusData statusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters,
        bool fromServer,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601923B token=0x601923B RVA=0x19E94F0");
    }

    [Token(Token = "0x601923C")]
    [Address(RVA = "0x19E9B60", Offset = "0x19E8560", VA = "0x1819E9B60")]
    [AsyncStateMachine(typeof(_003CAwaitVisible_003Ed__68))]
    private Task<bool> AwaitVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601923C token=0x601923C RVA=0x19E9B60");
    }

    [Token(Token = "0x601923D")]
    [Address(RVA = "0x19E9CE0", Offset = "0x19E86E0", VA = "0x1819E9CE0")]
    private bool IsAvailabilityDelayReached(QuestStatusData questStatusData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601923D token=0x601923D RVA=0x19E9CE0");
    }

    [Token(Token = "0x601923E")]
    [Address(RVA = "0x19E9D80", Offset = "0x19E8780", VA = "0x1819E9D80")]
    private TimeSpan GetQuestAvailabilityDelay(QuestStatusData questStatusData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601923E token=0x601923E RVA=0x19E9D80");
    }

    [Token(Token = "0x601923F")]
    [Address(RVA = "0x19E9EE0", Offset = "0x19E88E0", VA = "0x1819E9EE0", Slot = "34")]
    public override void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, bool recursive = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601923F token=0x601923F RVA=0x19E9EE0");
    }

    [Token(Token = "0x6019240")]
    [Address(RVA = "0x19EA200", Offset = "0x19E8C00", VA = "0x1819EA200", Slot = "32")]
    public override bool IsDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019240 token=0x6019240 RVA=0x19EA200");
    }

    [Token(Token = "0x6019241")]
    [Address(RVA = "0x19EA250", Offset = "0x19E8C50", VA = "0x1819EA250", Slot = "33")]
    public sealed override void SetStatus(EQuestStatus status, bool notify, bool fromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019241 token=0x6019241 RVA=0x19EA250");
    }

    [Token(Token = "0x6019242")]
    [Address(RVA = "0x19EA4C0", Offset = "0x19E8EC0", VA = "0x1819EA4C0", Slot = "35")]
    [AsyncStateMachine(typeof(_003CLoadSprite_003Ed__74))]
    public override Task LoadSprite(IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019242 token=0x6019242 RVA=0x19EA4C0");
    }

    [Token(Token = "0x6019243")]
    [Address(RVA = "0x19EA6C0", Offset = "0x19E90C0", VA = "0x1819EA6C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019243 token=0x6019243 RVA=0x19EA6C0");
    }

    [Token(Token = "0x6019244")]
    [Address(RVA = "0x19EA800", Offset = "0x19E9200", VA = "0x1819EA800")]
    static Quest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019244 token=0x6019244 RVA=0x19EA800");
    }
}
