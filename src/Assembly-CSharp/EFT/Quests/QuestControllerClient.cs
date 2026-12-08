// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004295")]
public abstract class QuestControllerClient : QuestController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004296")]
    [CompilerGenerated]
    private struct _003CAcceptQuest_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x40157F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40157F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<OperationResult<QuestAcceptResult>> _003C_003Et__builder;

        [Token(Token = "0x40157F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestControllerClient _003C_003E4__this;

        [Token(Token = "0x40157F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest quest;

        [Token(Token = "0x40157F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool simulate;

        [Token(Token = "0x40157F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<OperationResult<QuestAcceptResult>> _003C_003Eu__1;

        [Token(Token = "0x601946C")]
        [Address(RVA = "0x1A0EFB0", Offset = "0x1A0D9B0", VA = "0x181A0EFB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601946C token=0x601946C RVA=0x1A0EFB0");
        }

        [Token(Token = "0x601946D")]
        [Address(RVA = "0x1A0F3D0", Offset = "0x1A0DDD0", VA = "0x181A0F3D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601946D token=0x601946D RVA=0x1A0F3D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004297")]
    [CompilerGenerated]
    private struct _003CFinishQuest_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x40157F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40157F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<OperationResult<ConditionalFinishResult<Quest>>> _003C_003Et__builder;

        [Token(Token = "0x40157F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestControllerClient _003C_003E4__this;

        [Token(Token = "0x40157FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest quest;

        [Token(Token = "0x40157FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool simulate;

        [Token(Token = "0x40157FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<OperationResult<ConditionalFinishResult<Quest>>> _003C_003Eu__1;

        [Token(Token = "0x601946E")]
        [Address(RVA = "0x1A0F440", Offset = "0x1A0DE40", VA = "0x181A0F440", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601946E token=0x601946E RVA=0x1A0F440");
        }

        [Token(Token = "0x601946F")]
        [Address(RVA = "0x1A0F790", Offset = "0x1A0E190", VA = "0x181A0F790", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601946F token=0x601946F RVA=0x1A0F790");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004298")]
    [CompilerGenerated]
    private struct _003CTryCreateNewAutoStartQuests_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x40157FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40157FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40157FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEnumerable<QuestTemplate> questTemplates;

        [Token(Token = "0x4015800")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuestControllerClient _003C_003E4__this;

        [Token(Token = "0x4015801")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEnumerator<QuestTemplate> _003C_003E7__wrap1;

        [Token(Token = "0x4015802")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Option<Quest> _003Cresult_003E5__3;

        [Token(Token = "0x4015803")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<OperationResult<QuestAcceptResult>> _003C_003Eu__1;

        [Token(Token = "0x4015804")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6019470")]
        [Address(RVA = "0x1A0F800", Offset = "0x1A0E200", VA = "0x181A0F800", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019470 token=0x6019470 RVA=0x1A0F800");
        }

        [Token(Token = "0x6019471")]
        [Address(RVA = "0x1A102F0", Offset = "0x1A0ECF0", VA = "0x181A102F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019471 token=0x6019471 RVA=0x1A102F0");
        }
    }

    [Token(Token = "0x40157EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly IQuestSession Session__BackingField;

    [Token(Token = "0x40157EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private ConditionsConnectorsManagerClient<Quest> _conditionsConnectorsManagerClient;

    [Token(Token = "0x40157F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private IConditionalNotificationManager<Quest> _notificationManager;

    [Token(Token = "0x17003F1E")]
    protected IQuestSession Session
    {
        [Token(Token = "0x601945B")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601945B nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Session__BackingField;
        }
    }

    [Token(Token = "0x17003F1F")]
    public ConditionsConnectorsManagerClient<Quest> ConditionsConnectorsManagerClient
    {
        [Token(Token = "0x601945C")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get
        {
            // Reimplemented token=0x0601945C nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditionsConnectorsManagerClient;
        }
        [Token(Token = "0x601945D")]
        [Address(RVA = "0x1A0DAB0", Offset = "0x1A0C4B0", VA = "0x181A0DAB0")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601945D token=0x601945D RVA=0x1A0DAB0"); }
    }

    [Token(Token = "0x601945E")]
    [Address(RVA = "0x1A0DD60", Offset = "0x1A0C760", VA = "0x181A0DD60")]
    protected QuestControllerClient(Profile profile, InventoryController inventoryController, IQuestSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601945E token=0x601945E RVA=0x1A0DD60");
    }

    [Token(Token = "0x601945F")]
    [Address(RVA = "0x1A0DED0", Offset = "0x1A0C8D0", VA = "0x181A0DED0", Slot = "19")]
    public override void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601945F token=0x601945F RVA=0x1A0DED0");
    }

    [Token(Token = "0x6019460")]
    [Address(RVA = "0x1A0E070", Offset = "0x1A0CA70", VA = "0x181A0E070", Slot = "21")]
    protected override void TryNotifyConditionalStatusChanged(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019460 token=0x6019460 RVA=0x1A0E070");
    }

    [Token(Token = "0x6019461")]
    [Address(RVA = "0x1A0E0D0", Offset = "0x1A0CAD0", VA = "0x181A0E0D0", Slot = "22")]
    protected override void TryNotifyConditionChanged(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019461 token=0x6019461 RVA=0x1A0E0D0");
    }

    [Token(Token = "0x6019462")]
    [Address(RVA = "0x1A0E130", Offset = "0x1A0CB30", VA = "0x181A0E130", Slot = "38")]
    [AsyncStateMachine(typeof(_003CAcceptQuest_003Ed__12))]
    public override Task<OperationResult<QuestAcceptResult>> AcceptQuest(Quest quest, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019462 token=0x6019462 RVA=0x1A0E130");
    }

    [Token(Token = "0x6019463")]
    [Address(RVA = "0x1A0E330", Offset = "0x1A0CD30", VA = "0x181A0E330", Slot = "40")]
    public override OperationResult<QuestHandoverResult> HandoverItem(
        Quest quest,
        ConditionItem condition,
        IReadOnlyCollection<ItemsCount> items,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019463 token=0x6019463 RVA=0x1A0E330");
    }

    [Token(Token = "0x6019464")]
    [Address(RVA = "0x1A0E440", Offset = "0x1A0CE40", VA = "0x181A0E440", Slot = "39")]
    [AsyncStateMachine(typeof(_003CFinishQuest_003Ed__14))]
    public override Task<OperationResult<ConditionalFinishResult<Quest>>> FinishQuest(Quest quest, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019464 token=0x6019464 RVA=0x1A0E440");
    }

    [Token(Token = "0x6019465")]
    [Address(RVA = "0x1A0E640", Offset = "0x1A0D040", VA = "0x181A0E640", Slot = "41")]
    [AsyncStateMachine(typeof(_003CTryCreateNewAutoStartQuests_003Ed__15))]
    protected override Task TryCreateNewAutoStartQuests(IEnumerable<QuestTemplate> questTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019465 token=0x6019465 RVA=0x1A0E640");
    }

    [Token(Token = "0x6019466")]
    [Address(RVA = "0x1A0E860", Offset = "0x1A0D260", VA = "0x181A0E860")]
    private void TimeRangeExpiredHandler(DailyQuest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019466 token=0x6019466 RVA=0x1A0E860");
    }

    [Token(Token = "0x6019467")]
    [Address(RVA = "0x1A0E9E0", Offset = "0x1A0D3E0", VA = "0x181A0E9E0", Slot = "26")]
    public override void SetConditionalStatus(Quest conditional, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019467 token=0x6019467 RVA=0x1A0E9E0");
    }

    [Token(Token = "0x6019468")]
    [Address(RVA = "0x1A0EAD0", Offset = "0x1A0D4D0", VA = "0x181A0EAD0", Slot = "31")]
    protected override void NotifyRewards(Quest quest, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019468 token=0x6019468 RVA=0x1A0EAD0");
    }

    [Token(Token = "0x6019469")]
    [Address(RVA = "0x1A0EC30", Offset = "0x1A0D630", VA = "0x181A0EC30", Slot = "37")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019469 token=0x6019469 RVA=0x1A0EC30");
    }

    [Token(Token = "0x601946A")]
    [Address(RVA = "0x19F4BD0", Offset = "0x19F35D0", VA = "0x1819F4BD0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<OperationResult<QuestAcceptResult>> _003C_003En__0(Quest quest, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601946A token=0x601946A RVA=0x19F4BD0");
    }

    [Token(Token = "0x601946B")]
    [Address(RVA = "0x1A0EFA0", Offset = "0x1A0D9A0", VA = "0x181A0EFA0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<OperationResult<ConditionalFinishResult<Quest>>> _003C_003En__1(Quest quest, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601946B token=0x601946B RVA=0x1A0EFA0");
    }
}
