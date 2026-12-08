// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20042A1")]
public sealed class QuestControllerClientLocalGame : QuestControllerClientBackend, IActiveQuestController
{
    [Token(Token = "0x20042A2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4015824")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Quest testQuest;

        [Token(Token = "0x601949E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601949E token=0x601949E RVA=0x6C2000");
        }

        [Token(Token = "0x601949F")]
        [Address(RVA = "0x1A11E40", Offset = "0x1A10840", VA = "0x181A11E40")]
        internal bool _003CApplyReward_003Eb__0(Condition condition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601949F token=0x601949F RVA=0x1A11E40");
        }
    }

    [Token(Token = "0x20042A3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4015825")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestStatusData questStatus;

        [Token(Token = "0x60194A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A0 token=0x60194A0 RVA=0x6C2000");
        }

        [Token(Token = "0x60194A1")]
        [Address(RVA = "0x1A15A60", Offset = "0x1A14460", VA = "0x181A15A60")]
        internal bool _003CManageQuestStatusesForPveOfflineGameEnd_003Eb__0(Quest q)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A1 token=0x60194A1 RVA=0x1A15A60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042A4")]
    [CompilerGenerated]
    private struct _003CFailConditionalAsync_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4015826")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015827")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015828")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestControllerClientLocalGame _003C_003E4__this;

        [Token(Token = "0x4015829")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest quest;

        [Token(Token = "0x401582A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60194A2")]
        [Address(RVA = "0x1A15AE0", Offset = "0x1A144E0", VA = "0x181A15AE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A2 token=0x60194A2 RVA=0x1A15AE0");
        }

        [Token(Token = "0x60194A3")]
        [Address(RVA = "0x1A15DF0", Offset = "0x1A147F0", VA = "0x181A15DF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A3 token=0x60194A3 RVA=0x1A15DF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042A5")]
    [CompilerGenerated]
    private struct _003CSendQuestCompleteToBackend_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x401582B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401582C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<AutoStartQuestsDTO>> _003C_003Et__builder;

        [Token(Token = "0x401582D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestControllerClientLocalGame _003C_003E4__this;

        [Token(Token = "0x401582E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string questId;

        [Token(Token = "0x401582F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<AutoStartQuestsDTO>> _003C_003Eu__1;

        [Token(Token = "0x60194A4")]
        [Address(RVA = "0x1A15E50", Offset = "0x1A14850", VA = "0x181A15E50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A4 token=0x60194A4 RVA=0x1A15E50");
        }

        [Token(Token = "0x60194A5")]
        [Address(RVA = "0x1A16150", Offset = "0x1A14B50", VA = "0x181A16150", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A5 token=0x60194A5 RVA=0x1A16150");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042A6")]
    [CompilerGenerated]
    private struct _003CSendQuestFailToBackend_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x4015830")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015831")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<AutoStartQuestsDTO>> _003C_003Et__builder;

        [Token(Token = "0x4015832")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestControllerClientLocalGame _003C_003E4__this;

        [Token(Token = "0x4015833")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string questId;

        [Token(Token = "0x4015834")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<AutoStartQuestsDTO>> _003C_003Eu__1;

        [Token(Token = "0x60194A6")]
        [Address(RVA = "0x1A161C0", Offset = "0x1A14BC0", VA = "0x181A161C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A6 token=0x60194A6 RVA=0x1A161C0");
        }

        [Token(Token = "0x60194A7")]
        [Address(RVA = "0x1A164C0", Offset = "0x1A14EC0", VA = "0x181A164C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A7 token=0x60194A7 RVA=0x1A164C0");
        }
    }

    [Token(Token = "0x4015822")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly IPlayerSearchController _searchController;

    [Token(Token = "0x4015823")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private AutoStartConnectorsManager _autoStartConnectorManager;

    [Token(Token = "0x17003F23")]
    protected override bool InRaid
    {
        [Token(Token = "0x6019492")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "14")]
        get
        {
            // Reimplemented token=0x06019492 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6019493")]
    [Address(RVA = "0x1A13A00", Offset = "0x1A12400", VA = "0x181A13A00")]
    public QuestControllerClientLocalGame(
        Profile profile,
        InventoryController inventoryController,
        IPlayerSearchController searchController,
        IQuestSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019493 token=0x6019493 RVA=0x1A13A00");
    }

    [Token(Token = "0x6019494")]
    [Address(RVA = "0x1A13A80", Offset = "0x1A12480", VA = "0x181A13A80", Slot = "20")]
    protected override void InitConditionsConnectorsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019494 token=0x6019494 RVA=0x1A13A80");
    }

    [Token(Token = "0x6019495")]
    [Address(RVA = "0x1A13E90", Offset = "0x1A12890", VA = "0x181A13E90", Slot = "27")]
    public override OperationResult<ConditionalFinishResult<Quest>> ApplyReward(
        Quest conditional,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019495 token=0x6019495 RVA=0x1A13E90");
    }

    [Token(Token = "0x6019496")]
    [Address(RVA = "0x1A14570", Offset = "0x1A12F70", VA = "0x181A14570", Slot = "24")]
    protected override void AddQuestNote(Quest conditional, Condition condition, QuestNoteTemplate noteTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019496 token=0x6019496 RVA=0x1A14570");
    }

    [Token(Token = "0x6019497")]
    [Address(RVA = "0x1A145A0", Offset = "0x1A12FA0", VA = "0x181A145A0")]
    public void ManageQuestStatusesForPveOfflineGameEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019497 token=0x6019497 RVA=0x1A145A0");
    }

    [Token(Token = "0x6019498")]
    [Address(RVA = "0x1A14980", Offset = "0x1A13380", VA = "0x181A14980", Slot = "43")]
    [AsyncStateMachine(typeof(_003CSendQuestFailToBackend_003Ed__9))]
    protected override Task<Result<AutoStartQuestsDTO>> SendQuestFailToBackend(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019498 token=0x6019498 RVA=0x1A14980");
    }

    [Token(Token = "0x6019499")]
    [Address(RVA = "0x1A14B60", Offset = "0x1A13560", VA = "0x181A14B60", Slot = "42")]
    [AsyncStateMachine(typeof(_003CSendQuestCompleteToBackend_003Ed__10))]
    protected override Task<Result<AutoStartQuestsDTO>> SendQuestCompleteToBackend(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019499 token=0x6019499 RVA=0x1A14B60");
    }

    [Token(Token = "0x601949A")]
    [Address(RVA = "0x1A14D40", Offset = "0x1A13740", VA = "0x181A14D40", Slot = "44")]
    [AsyncStateMachine(typeof(_003CFailConditionalAsync_003Ed__11))]
    protected override Task FailConditionalAsync(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601949A token=0x601949A RVA=0x1A14D40");
    }

    [Token(Token = "0x601949B")]
    [Address(RVA = "0x1A14F40", Offset = "0x1A13940", VA = "0x181A14F40")]
    private void AutoStartQuestHandler(QuestTemplate questTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601949B token=0x601949B RVA=0x1A14F40");
    }

    [Token(Token = "0x601949C")]
    [Address(RVA = "0x1A150D0", Offset = "0x1A13AD0", VA = "0x181A150D0", Slot = "46")]
    private void EFT_002EQuests_002EIActiveQuestController_002ECompleteConditionExternal(string questTemplateId, string conditionTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601949C token=0x601949C RVA=0x1A150D0");
    }

    [Token(Token = "0x601949D")]
    [Address(RVA = "0x1A15A50", Offset = "0x1A14450", VA = "0x181A15A50")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601949D token=0x601949D RVA=0x1A15A50");
    }
}
