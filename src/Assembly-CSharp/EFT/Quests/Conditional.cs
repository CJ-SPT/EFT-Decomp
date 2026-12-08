// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Quests;

[Token(Token = "0x200416C")]
public abstract class Conditional<TConditional> : IConditional, IDisposable
    where TConditional : Conditional<TConditional>
{
    [Serializable]
    [Token(Token = "0x200416D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401544E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401544F")]
        [FieldOffset(Offset = "0x0")]
        public static Func<KeyValuePair<EQuestStatus, ConditionCollection>, IEnumerable<Condition>> _003C_003E9__65_0;

        [Token(Token = "0x4015450")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Condition, IEnumerable<Condition>> _003C_003E9__65_1;

        [Token(Token = "0x6018F17")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F17 token=0x6018F17 RVA=unavailable");
        }

        [Token(Token = "0x6018F18")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F18 token=0x6018F18 RVA=unavailable");
        }

        [Token(Token = "0x6018F19")]
        internal IEnumerable<Condition> _003CGetVisibilityCondition_003Eb__65_0(KeyValuePair<EQuestStatus, ConditionCollection> collection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F19 token=0x6018F19 RVA=unavailable");
        }

        [Token(Token = "0x6018F1A")]
        internal IEnumerable<Condition> _003CGetVisibilityCondition_003Eb__65_1(Condition x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F1A token=0x6018F1A RVA=unavailable");
        }
    }

    [Token(Token = "0x200416E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass65_0
    {
        [Token(Token = "0x4015451")]
        [FieldOffset(Offset = "0x0")]
        public MongoID conditionId;

        [Token(Token = "0x6018F1B")]
        public _003C_003Ec__DisplayClass65_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F1B token=0x6018F1B RVA=unavailable");
        }

        [Token(Token = "0x6018F1C")]
        internal bool _003CGetVisibilityCondition_003Eb__2(Condition cond)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F1C token=0x6018F1C RVA=unavailable");
        }
    }

    [Token(Token = "0x200416F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass72_0
    {
        [Token(Token = "0x4015452")]
        [FieldOffset(Offset = "0x0")]
        public MongoID completedConditionId;

        [Token(Token = "0x6018F1D")]
        public _003C_003Ec__DisplayClass72_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F1D token=0x6018F1D RVA=unavailable");
        }

        [Token(Token = "0x6018F1E")]
        internal bool _003CUpdateCompletedConditions_003Eb__0(Condition cond)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F1E token=0x6018F1E RVA=unavailable");
        }

        [Token(Token = "0x6018F1F")]
        internal bool _003CUpdateCompletedConditions_003Eb__1(Condition condition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F1F token=0x6018F1F RVA=unavailable");
        }
    }

    [Token(Token = "0x4015445")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TConditional, bool> m_OnStatusChanged;

    [Token(Token = "0x4015446")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TConditional> m_OnShowConditionChangedNotification;

    [Token(Token = "0x4015447")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TConditional> m_OnConditionChanged;

    [Token(Token = "0x4015448")]
    [FieldOffset(Offset = "0x0")]
    protected readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x4015449")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly string Id__BackingField;

    [Token(Token = "0x401544A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly ConditionCounterManager ConditionCountersManager__BackingField;

    [Token(Token = "0x401544B")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly Dictionary<Condition, ConditionProgressChecker> ProgressCheckers__BackingField;

    [Token(Token = "0x401544C")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private CompletedConditionsCollection CompletedConditions__BackingField;

    [Token(Token = "0x401544D")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private EQuestStatus QuestStatus__BackingField;

    [Token(Token = "0x17003E32")]
    public string Id
    {
        [Token(Token = "0x6018EEA")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EEA token=0x6018EEA RVA=unavailable"); }
    }

    [Token(Token = "0x17003E33")]
    public abstract ConditionsDict Conditions
    {
        [Token(Token = "0x6018EEB")]
        get;
    }

    [Token(Token = "0x17003E34")]
    public ConditionCounterManager ConditionCountersManager
    {
        [Token(Token = "0x6018EEC")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EEC token=0x6018EEC RVA=unavailable"); }
    }

    [Token(Token = "0x17003E35")]
    public Dictionary<Condition, ConditionProgressChecker> ProgressCheckers
    {
        [Token(Token = "0x6018EED")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EED token=0x6018EED RVA=unavailable"); }
    }

    [Token(Token = "0x17003E36")]
    public CompletedConditionsCollection CompletedConditions
    {
        [Token(Token = "0x6018EEE")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EEE token=0x6018EEE RVA=unavailable"); }
        [Token(Token = "0x6018EEF")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EEF token=0x6018EEF RVA=unavailable");
        }
    }

    [Token(Token = "0x17003E37")]
    public abstract ETaskPlayerSide PlayerSide
    {
        [Token(Token = "0x6018EF0")]
        get;
    }

    [Token(Token = "0x17003E38")]
    public abstract Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> Rewards
    {
        [Token(Token = "0x6018EF1")]
        get;
    }

    [Token(Token = "0x17003E39")]
    public abstract bool ReadyToFail
    {
        [Token(Token = "0x6018EF2")]
        get;
    }

    [Token(Token = "0x17003E3A")]
    public abstract bool ServerOnly
    {
        [Token(Token = "0x6018EF3")]
        get;
    }

    [Token(Token = "0x17003E3B")]
    public abstract bool InstantComplete
    {
        [Token(Token = "0x6018EF4")]
        get;
    }

    [Token(Token = "0x17003E3C")]
    public EQuestStatus QuestStatus
    {
        [Token(Token = "0x6018EF5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EF5 token=0x6018EF5 RVA=unavailable"); }
        [Token(Token = "0x6018EF6")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EF6 token=0x6018EF6 RVA=unavailable");
        }
    }

    [Token(Token = "0x17003E3D")]
    public abstract IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition
    {
        [Token(Token = "0x6018EF7")]
        get;
    }

    [Token(Token = "0x17003E3E")]
    public virtual EQuestStatus[] CurrentStatusTransitions
    {
        [Token(Token = "0x6018EF8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EF8 token=0x6018EF8 RVA=unavailable"); }
    }

    [Token(Token = "0x17003E3F")]
    public abstract string Description
    {
        [Token(Token = "0x6018EF9")]
        get;
    }

    [Token(Token = "0x17003E40")]
    public abstract Sprite Sprite
    {
        [Token(Token = "0x6018EFA")]
        get;
    }

    [Token(Token = "0x17003E41")]
    public bool IsComplete
    {
        [Token(Token = "0x6018EFB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EFB token=0x6018EFB RVA=unavailable"); }
    }

    [Token(Token = "0x17003E42")]
    public bool IsActive
    {
        [Token(Token = "0x6018EFC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EFC token=0x6018EFC RVA=unavailable"); }
    }

    [Token(Token = "0x17003E43")]
    public bool IsFailed
    {
        [Token(Token = "0x6018EFD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EFD token=0x6018EFD RVA=unavailable"); }
    }

    [Token(Token = "0x14000511")]
    public event Action<TConditional, bool> OnStatusChanged
    {
        [Token(Token = "0x6018EE4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE4 token=0x6018EE4 RVA=unavailable"); }
        [Token(Token = "0x6018EE5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE5 token=0x6018EE5 RVA=unavailable"); }
    }

    [Token(Token = "0x14000512")]
    public event Action<TConditional> OnShowConditionChangedNotification
    {
        [Token(Token = "0x6018EE6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE6 token=0x6018EE6 RVA=unavailable"); }
        [Token(Token = "0x6018EE7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE7 token=0x6018EE7 RVA=unavailable"); }
    }

    [Token(Token = "0x14000513")]
    public event Action<TConditional> OnConditionChanged
    {
        [Token(Token = "0x6018EE8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE8 token=0x6018EE8 RVA=unavailable"); }
        [Token(Token = "0x6018EE9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EE9 token=0x6018EE9 RVA=unavailable"); }
    }

    [Token(Token = "0x6018EFE")]
    protected Conditional(string id, Dictionary<MongoID, TaskConditionCounter> conditionCounters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EFE token=0x6018EFE RVA=unavailable");
    }

    [Token(Token = "0x6018EFF")]
    public virtual bool IsDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EFF token=0x6018EFF RVA=unavailable");
    }

    [Token(Token = "0x6018F00")]
    public abstract void SetStatus(EQuestStatus status, bool notify, bool fromServer);

    [Token(Token = "0x6018F01")]
    public abstract void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, bool recursive = false);

    [Token(Token = "0x6018F02")]
    public void ResetCounter(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F02 token=0x6018F02 RVA=unavailable");
    }

    [Token(Token = "0x6018F03")]
    public abstract Task LoadSprite(IImageLoader session);

    [Token(Token = "0x6018F04")]
    protected void CallOnStatusChangedEvent(TConditional conditional, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F04 token=0x6018F04 RVA=unavailable");
    }

    [Token(Token = "0x6018F05")]
    protected void CallOnConditionChangedEvent(TConditional conditional, bool showNotification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F05 token=0x6018F05 RVA=unavailable");
    }

    [Token(Token = "0x6018F06")]
    protected void CheckForNextStatusChange(bool fromServer, bool canFail)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F06 token=0x6018F06 RVA=unavailable");
    }

    [Token(Token = "0x6018F07")]
    public IEnumerable<TCondition> GetConditions<TCondition>(EQuestStatus status)
        where TCondition : Condition
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F07 token=0x6018F07 RVA=unavailable");
    }

    [Token(Token = "0x6018F08")]
    [CanBeNull]
    public Condition GetCondition(MongoID conditionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F08 token=0x6018F08 RVA=unavailable");
    }

    [Token(Token = "0x6018F09")]
    [CanBeNull]
    protected TCondition GetCondition<TCondition>(EQuestStatus status)
        where TCondition : Condition
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F09 token=0x6018F09 RVA=unavailable");
    }

    [Token(Token = "0x6018F0A")]
    [CanBeNull]
    public Condition GetVisibilityCondition(MongoID conditionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F0A token=0x6018F0A RVA=unavailable");
    }

    [Token(Token = "0x6018F0B")]
    public void CheckForStatusChange(bool fromServer, bool canFail, bool notify = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F0B token=0x6018F0B RVA=unavailable");
    }

    [Token(Token = "0x6018F0C")]
    protected void CreateConditionHandlers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F0C token=0x6018F0C RVA=unavailable");
    }

    [Token(Token = "0x6018F0D")]
    public bool CheckVisibilityStatus(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F0D token=0x6018F0D RVA=unavailable");
    }

    [Token(Token = "0x6018F0E")]
    public virtual bool IsConditionDone(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F0E token=0x6018F0E RVA=unavailable");
    }

    [Token(Token = "0x6018F0F")]
    protected bool CheckConditionDone(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F0F token=0x6018F0F RVA=unavailable");
    }

    [Token(Token = "0x6018F10")]
    public void TransitionStatus(EQuestStatus status, bool fromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F10 token=0x6018F10 RVA=unavailable");
    }

    [Token(Token = "0x6018F11")]
    protected bool UpdateCompletedConditions(EQuestStatus status, out bool showNotification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F11 token=0x6018F11 RVA=unavailable");
    }

    [Token(Token = "0x6018F12")]
    public void DisconnectConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F12 token=0x6018F12 RVA=unavailable");
    }

    [Token(Token = "0x6018F13")]
    public virtual bool TryGetStatusNote(EQuestStatus status, out MongoID noteId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F13 token=0x6018F13 RVA=unavailable");
    }

    [Token(Token = "0x6018F14")]
    public override bool Equals(object otherConditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F14 token=0x6018F14 RVA=unavailable");
    }

    [Token(Token = "0x6018F15")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F15 token=0x6018F15 RVA=unavailable");
    }

    [Token(Token = "0x6018F16")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F16 token=0x6018F16 RVA=unavailable");
    }
}
