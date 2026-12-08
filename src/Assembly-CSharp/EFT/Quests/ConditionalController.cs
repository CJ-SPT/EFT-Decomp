// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Quests;

[Token(Token = "0x2004174")]
public abstract class ConditionalController<TConditional> : IConditionalController, IDisposable
    where TConditional : Conditional<TConditional>
{
    [Serializable]
    [Token(Token = "0x2004175")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015462")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015463")]
        [FieldOffset(Offset = "0x0")]
        public static Func<QuestReward, bool> _003C_003E9__46_2;

        [Token(Token = "0x4015464")]
        [FieldOffset(Offset = "0x0")]
        public static Func<QuestReward, bool> _003C_003E9__46_0;

        [Token(Token = "0x4015465")]
        [FieldOffset(Offset = "0x0")]
        public static Func<QuestReward, string> _003C_003E9__46_1;

        [Token(Token = "0x4015466")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Item, int> _003C_003E9__50_1;

        [Token(Token = "0x4015467")]
        [FieldOffset(Offset = "0x0")]
        public static Func<QuestReward, bool> _003C_003E9__54_0;

        [Token(Token = "0x4015468")]
        [FieldOffset(Offset = "0x0")]
        public static Func<QuestReward, bool> _003C_003E9__54_1;

        [Token(Token = "0x4015469")]
        [FieldOffset(Offset = "0x0")]
        public static Func<QuestReward, bool> _003C_003E9__54_2;

        [Token(Token = "0x401546A")]
        [FieldOffset(Offset = "0x0")]
        public static Func<QuestReward, string> _003C_003E9__54_3;

        [Token(Token = "0x401546B")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Mod, string> _003C_003E9__60_0;

        [Token(Token = "0x6018F67")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F67 token=0x6018F67 RVA=unavailable");
        }

        [Token(Token = "0x6018F68")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F68 token=0x6018F68 RVA=unavailable");
        }

        [Token(Token = "0x6018F69")]
        internal bool _003CApplyRewardInternal_003Eb__46_2(QuestReward r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F69 token=0x6018F69 RVA=unavailable");
        }

        [Token(Token = "0x6018F6A")]
        internal bool _003CApplyRewardInternal_003Eb__46_0(QuestReward r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F6A token=0x6018F6A RVA=unavailable");
        }

        [Token(Token = "0x6018F6B")]
        internal string _003CApplyRewardInternal_003Eb__46_1(QuestReward r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F6B token=0x6018F6B RVA=unavailable");
        }

        [Token(Token = "0x6018F6C")]
        internal int _003CCanHandoverItems_003Eb__50_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F6C token=0x6018F6C RVA=unavailable");
        }

        [Token(Token = "0x6018F6D")]
        internal bool _003CNotifyRewards_003Eb__54_0(QuestReward reward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F6D token=0x6018F6D RVA=unavailable");
        }

        [Token(Token = "0x6018F6E")]
        internal bool _003CNotifyRewards_003Eb__54_1(QuestReward r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F6E token=0x6018F6E RVA=unavailable");
        }

        [Token(Token = "0x6018F6F")]
        internal bool _003CNotifyRewards_003Eb__54_2(QuestReward r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F6F token=0x6018F6F RVA=unavailable");
        }

        [Token(Token = "0x6018F70")]
        internal string _003CNotifyRewards_003Eb__54_3(QuestReward r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F70 token=0x6018F70 RVA=unavailable");
        }

        [Token(Token = "0x6018F71")]
        internal string _003CCheckHitConditionCounter_003Eb__60_0(Mod x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F71 token=0x6018F71 RVA=unavailable");
        }
    }

    [Token(Token = "0x2004176")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x401546C")]
        [FieldOffset(Offset = "0x0")]
        public Profile.TraderInfo traderInfo;

        [Token(Token = "0x401546D")]
        [FieldOffset(Offset = "0x0")]
        public ConditionalController<TConditional> _003C_003E4__this;

        [Token(Token = "0x6018F72")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F72 token=0x6018F72 RVA=unavailable");
        }

        [Token(Token = "0x6018F73")]
        internal void _003CRun_003Eg__SoldToTraderHandler_007C0(string templateId, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F73 token=0x6018F73 RVA=unavailable");
        }

        [Token(Token = "0x6018F74")]
        internal void _003CRun_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F74 token=0x6018F74 RVA=unavailable");
        }
    }

    [Token(Token = "0x2004177")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass50_0
    {
        [Token(Token = "0x401546E")]
        [FieldOffset(Offset = "0x0")]
        public string conditionalId;

        [Token(Token = "0x401546F")]
        [FieldOffset(Offset = "0x0")]
        public MongoID conditionId;

        [Token(Token = "0x6018F75")]
        public _003C_003Ec__DisplayClass50_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F75 token=0x6018F75 RVA=unavailable");
        }

        [Token(Token = "0x6018F76")]
        internal bool _003CCanHandoverItems_003Eb__0(TConditional conditional)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F76 token=0x6018F76 RVA=unavailable");
        }

        [Token(Token = "0x6018F77")]
        internal bool _003CCanHandoverItems_003Eb__2(KeyValuePair<Condition, ConditionProgressChecker> checker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F77 token=0x6018F77 RVA=unavailable");
        }
    }

    [Token(Token = "0x4015458")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<Conditional<TConditional>> m_OnConditionalStatusChanged;

    [Token(Token = "0x4015459")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnTraderAssortmentChanged;

    [Token(Token = "0x401545A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<string> m_AchievementUnlocked;

    [Token(Token = "0x401545B")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<string>> m_LocationUnlocked;

    [Token(Token = "0x401545C")]
    [FieldOffset(Offset = "0x0")]
    public readonly Profile Profile;

    [Token(Token = "0x401545D")]
    [FieldOffset(Offset = "0x0")]
    protected readonly InventoryController InventoryController;

    [Token(Token = "0x401545E")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ConditionsConnectorsManager<TConditional> ConditionsConnectorsManager__BackingField;

    [Token(Token = "0x401545F")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ConditionalBook<TConditional> ConditionalBook__BackingField;

    [Token(Token = "0x4015460")]
    [FieldOffset(Offset = "0x0")]
    protected bool UpdateConditionalsOnValueChanged;

    [Token(Token = "0x4015461")]
    [FieldOffset(Offset = "0x0")]
    private readonly CompositeDisposable _disposable;

    [Token(Token = "0x17003E44")]
    public ConditionsConnectorsManager<TConditional> ConditionsConnectorsManager
    {
        [Token(Token = "0x6018F36")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F36 token=0x6018F36 RVA=unavailable"); }
        [Token(Token = "0x6018F37")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F37 token=0x6018F37 RVA=unavailable");
        }
    }

    [Token(Token = "0x17003E45")]
    public ConditionalBook<TConditional> ConditionalBook
    {
        [Token(Token = "0x6018F38")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F38 token=0x6018F38 RVA=unavailable"); }
        [Token(Token = "0x6018F39")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F39 token=0x6018F39 RVA=unavailable"); }
    }

    [Token(Token = "0x17003E46")]
    public virtual bool FromServer
    {
        [Token(Token = "0x6018F3A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F3A token=0x6018F3A RVA=unavailable"); }
    }

    [Token(Token = "0x17003E47")]
    protected virtual bool InRaid
    {
        [Token(Token = "0x6018F3B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F3B token=0x6018F3B RVA=unavailable"); }
    }

    [Token(Token = "0x17003E48")]
    protected virtual bool CanFailConditionals
    {
        [Token(Token = "0x6018F3C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F3C token=0x6018F3C RVA=unavailable"); }
    }

    [Token(Token = "0x14000514")]
    public event Action<Conditional<TConditional>> OnConditionalStatusChanged
    {
        [Token(Token = "0x6018F2E")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F2E token=0x6018F2E RVA=unavailable"); }
        [Token(Token = "0x6018F2F")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F2F token=0x6018F2F RVA=unavailable"); }
    }

    [Token(Token = "0x14000515")]
    public event Action OnTraderAssortmentChanged
    {
        [Token(Token = "0x6018F30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F30 token=0x6018F30 RVA=unavailable"); }
        [Token(Token = "0x6018F31")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F31 token=0x6018F31 RVA=unavailable"); }
    }

    [Token(Token = "0x14000516")]
    public event Action<string> AchievementUnlocked
    {
        [Token(Token = "0x6018F32")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F32 token=0x6018F32 RVA=unavailable"); }
        [Token(Token = "0x6018F33")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F33 token=0x6018F33 RVA=unavailable"); }
    }

    [Token(Token = "0x14000517")]
    public event Action<IEnumerable<string>> LocationUnlocked
    {
        [Token(Token = "0x6018F34")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F34 token=0x6018F34 RVA=unavailable"); }
        [Token(Token = "0x6018F35")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F35 token=0x6018F35 RVA=unavailable"); }
    }

    [Token(Token = "0x6018F3D")]
    protected virtual void RelayPartySharedConditionProgress(EGroupQuestCounterEvent counterEvent, int valueToAdd, ConditionCheck[] checks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F3D token=0x6018F3D RVA=unavailable");
    }

    [Token(Token = "0x6018F3E")]
    protected virtual bool IsGroupQuestCounterEventEnabledForPartyRelay(EGroupQuestCounterEvent counterEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F3E token=0x6018F3E RVA=unavailable");
    }

    [Token(Token = "0x6018F3F")]
    private void TestConditionsWithPartyRelay(EGroupQuestCounterEvent counterEvent, int valueToAdd, params ConditionCheck[] checks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F3F token=0x6018F3F RVA=unavailable");
    }

    [Token(Token = "0x6018F40")]
    protected ConditionalController(Profile profile, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F40 token=0x6018F40 RVA=unavailable");
    }

    [Token(Token = "0x6018F41")]
    public virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F41 token=0x6018F41 RVA=unavailable");
    }

    [Token(Token = "0x6018F42")]
    public virtual void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F42 token=0x6018F42 RVA=unavailable");
    }

    [Token(Token = "0x6018F43")]
    protected abstract void InitConditionsConnectorsManager();

    [Token(Token = "0x6018F44")]
    protected abstract void TryNotifyConditionalStatusChanged(TConditional conditional);

    [Token(Token = "0x6018F45")]
    protected abstract void TryNotifyConditionChanged(TConditional achievement);

    [Token(Token = "0x6018F46")]
    protected abstract Task TryToInstantComplete(TConditional conditional);

    [Token(Token = "0x6018F47")]
    private void ShowConditionChangedNotificationHandler(TConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F47 token=0x6018F47 RVA=unavailable");
    }

    [Token(Token = "0x6018F48")]
    private void QuestNoteHandler(TConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F48 token=0x6018F48 RVA=unavailable");
    }

    [Token(Token = "0x6018F49")]
    protected virtual void AddQuestNote(TConditional conditional, Condition condition, QuestNoteTemplate note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F49 token=0x6018F49 RVA=unavailable");
    }

    [Token(Token = "0x6018F4A")]
    protected abstract ConditionalBook<TConditional> CreateConditionalList();

    [Token(Token = "0x6018F4B")]
    public abstract void SetConditionalStatus(TConditional conditional, EQuestStatus status);

    [Token(Token = "0x6018F4C")]
    public abstract OperationResult<ConditionalFinishResult<TConditional>> ApplyReward(
        TConditional conditional,
        ItemController itemController,
        bool simulate
    );

    [Token(Token = "0x6018F4D")]
    protected OperationResult<ConditionalFinishResult<TConditional>> ApplyRewardInternal(
        TConditional conditional,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F4D token=0x6018F4D RVA=unavailable");
    }

    [Token(Token = "0x6018F4E")]
    public void AddStatusNote(TConditional conditional, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F4E token=0x6018F4E RVA=unavailable");
    }

    [Token(Token = "0x6018F4F")]
    public static Item[] GetItemsForCondition(Inventory inventory, ConditionItem condition, EPlayerItems source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F4F token=0x6018F4F RVA=unavailable");
    }

    [Token(Token = "0x6018F50")]
    public Item[] GetItemsForCondition(ConditionItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F50 token=0x6018F50 RVA=unavailable");
    }

    [Token(Token = "0x6018F51")]
    public bool CanHandoverItems(string conditionalId, MongoID conditionId, bool partialHandover = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F51 token=0x6018F51 RVA=unavailable");
    }

    [Token(Token = "0x6018F52")]
    protected virtual void OnConditionalStatusChangedEvent(TConditional conditional, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F52 token=0x6018F52 RVA=unavailable");
    }

    [Token(Token = "0x6018F53")]
    protected virtual void ManageConditionsConnections(TConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F53 token=0x6018F53 RVA=unavailable");
    }

    [Token(Token = "0x6018F54")]
    protected virtual void OnConditionValueChanged(TConditional conditional, EQuestStatus status, Condition condition, bool notify = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F54 token=0x6018F54 RVA=unavailable");
    }

    [Token(Token = "0x6018F55")]
    protected virtual void NotifyRewards(TConditional conditional, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F55 token=0x6018F55 RVA=unavailable");
    }

    [Token(Token = "0x6018F56")]
    public void ResetCurrentNullableCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F56 token=0x6018F56 RVA=unavailable");
    }

    [Token(Token = "0x6018F57")]
    private void IncreaseSellToTraderCounter(string traderId, string templateId, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F57 token=0x6018F57 RVA=unavailable");
    }

    [Token(Token = "0x6018F58")]
    public void CheckExitConditionCounters(
        ExitStatus exitStatus,
        float pastTime,
        string locationId,
        string exitName,
        HealthEffects effects,
        List<string> zoneIds
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F58 token=0x6018F58 RVA=unavailable");
    }

    [Token(Token = "0x6018F59")]
    public void CheckMapTransitConditions(TransitController transitController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F59 token=0x6018F59 RVA=unavailable");
    }

    [Token(Token = "0x6018F5A")]
    public void CheckTriggerConditionCounter(string target, HealthEffects effects, string locationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F5A token=0x6018F5A RVA=unavailable");
    }

    [Token(Token = "0x6018F5B")]
    [CanBeNull]
    private HitConditionCheck CheckHitConditionCounter(
        string target,
        List<string> targetEquipment,
        [CanBeNull] Item weapon,
        EBodyPart bodyPart,
        float distance,
        string role,
        int hour,
        HealthEffects enemyEffects,
        string[] enemyBuffs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F5B token=0x6018F5B RVA=unavailable");
    }

    [Token(Token = "0x6018F5C")]
    public virtual void CheckKillConditionCounter(
        string target,
        string enemyProfileId,
        List<string> targetEquipment,
        Item weapon,
        EBodyPart bodyPart,
        string locationId,
        float distance,
        string role,
        int hour,
        HealthEffects enemyEffects,
        HealthEffects effects,
        List<string> zoneIds,
        string[] buffs,
        string[] enemyBuffs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F5C token=0x6018F5C RVA=unavailable");
    }

    [Token(Token = "0x6018F5D")]
    public virtual void CheckShotConditionCounter(
        string target,
        string enemyProfileId,
        List<string> targetEquipment,
        Item weapon,
        EBodyPart bodyPart,
        string locationId,
        float distance,
        string role,
        int hour,
        HealthEffects enemyEffects,
        HealthEffects effects,
        List<string> zoneIds,
        string[] buffs,
        string[] enemyBuffs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F5D token=0x6018F5D RVA=unavailable");
    }

    [Token(Token = "0x6018F5E")]
    public virtual void CheckHealthEffectsCounter(HealthEffects effects, string locationId, List<string> zoneIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F5E token=0x6018F5E RVA=unavailable");
    }

    [Token(Token = "0x6018F5F")]
    public virtual void CheckUseItemCounter(string target, float count, string locationId, List<string> zoneIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F5F token=0x6018F5F RVA=unavailable");
    }

    [Token(Token = "0x6018F60")]
    public void CheckShootFlareCounter(string zoneID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F60 token=0x6018F60 RVA=unavailable");
    }

    [Token(Token = "0x6018F61")]
    public void CheckUnderArtillery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F61 token=0x6018F61 RVA=unavailable");
    }

    [Token(Token = "0x6018F62")]
    protected virtual void ManageConditional(TConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F62 token=0x6018F62 RVA=unavailable");
    }

    [Token(Token = "0x6018F63")]
    public void CallAchievementUnlockedEvent(string achId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F63 token=0x6018F63 RVA=unavailable");
    }

    [Token(Token = "0x6018F64")]
    public void CallLocationUnlockedEvent(IEnumerable<string> locations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F64 token=0x6018F64 RVA=unavailable");
    }

    [Token(Token = "0x6018F65")]
    private void RemovedConditionalHandlers(TConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F65 token=0x6018F65 RVA=unavailable");
    }

    [Token(Token = "0x6018F66")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F66 token=0x6018F66 RVA=unavailable");
    }
}
