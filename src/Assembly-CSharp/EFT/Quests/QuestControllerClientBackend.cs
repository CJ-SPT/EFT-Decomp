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

[Token(Token = "0x2004299")]
public class QuestControllerClientBackend : QuestControllerClient
{
    [Token(Token = "0x200429A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4015806")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Quest testQuest;

        [Token(Token = "0x601947F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601947F token=0x601947F RVA=0x6C2000");
        }

        [Token(Token = "0x6019480")]
        [Address(RVA = "0x1A11E40", Offset = "0x1A10840", VA = "0x181A11E40")]
        internal bool _003CApplyReward_003Eb__0(Condition condition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019480 token=0x6019480 RVA=0x1A11E40");
        }
    }

    [Token(Token = "0x200429B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200429C")]
        private struct _003C_003CLoadAssociatedQuestsAsync_003Eb__0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x401580A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401580B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

            [Token(Token = "0x401580C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass9_0 _003C_003E4__this;

            [Token(Token = "0x401580D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<List<QuestTemplate>> _003C_003Eu__1;

            [Token(Token = "0x6019483")]
            [Address(RVA = "0x1A11FF0", Offset = "0x1A109F0", VA = "0x181A11FF0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019483 token=0x6019483 RVA=0x1A11FF0");
            }

            [Token(Token = "0x6019484")]
            [Address(RVA = "0x1A12420", Offset = "0x1A10E20", VA = "0x181A12420", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019484 token=0x6019484 RVA=0x1A12420");
            }
        }

        [Token(Token = "0x4015807")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestControllerClientBackend _003C_003E4__this;

        [Token(Token = "0x4015808")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MongoID itemId;

        [Token(Token = "0x4015809")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<QuestTemplate> result;

        [Token(Token = "0x6019481")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019481 token=0x6019481 RVA=0x6C2000");
        }

        [Token(Token = "0x6019482")]
        [Address(RVA = "0x1A11E70", Offset = "0x1A10870", VA = "0x181A11E70")]
        [AsyncStateMachine(typeof(_003C_003CLoadAssociatedQuestsAsync_003Eb__0_003Ed))]
        internal Task<IResult> _003CLoadAssociatedQuestsAsync_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019482 token=0x6019482 RVA=0x1A11E70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200429D")]
    [CompilerGenerated]
    private struct _003CLoadAssociatedQuestsAsync_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x401580E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401580F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<List<QuestTemplate>> _003C_003Et__builder;

        [Token(Token = "0x4015810")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestControllerClientBackend _003C_003E4__this;

        [Token(Token = "0x4015811")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID itemId;

        [Token(Token = "0x4015812")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

        [Token(Token = "0x4015813")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6019485")]
        [Address(RVA = "0x1A12490", Offset = "0x1A10E90", VA = "0x181A12490", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019485 token=0x6019485 RVA=0x1A12490");
        }

        [Token(Token = "0x6019486")]
        [Address(RVA = "0x1A12A10", Offset = "0x1A11410", VA = "0x181A12A10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019486 token=0x6019486 RVA=0x1A12A10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200429E")]
    [CompilerGenerated]
    private struct _003CRestartFailedRestartableQuests_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4015814")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015815")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015816")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestControllerClientBackend _003C_003E4__this;

        [Token(Token = "0x4015817")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Quest[] _003C_003E7__wrap1;

        [Token(Token = "0x4015818")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x4015819")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Quest _003Cquest_003E5__4;

        [Token(Token = "0x401581A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<OperationResult<QuestAcceptResult>> _003C_003Eu__1;

        [Token(Token = "0x401581B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6019487")]
        [Address(RVA = "0x1A12A80", Offset = "0x1A11480", VA = "0x181A12A80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019487 token=0x6019487 RVA=0x1A12A80");
        }

        [Token(Token = "0x6019488")]
        [Address(RVA = "0x1A13370", Offset = "0x1A11D70", VA = "0x181A13370", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019488 token=0x6019488 RVA=0x1A13370");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200429F")]
    [CompilerGenerated]
    private struct _003CSendQuestFailToBackend_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x401581C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401581D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<AutoStartQuestsDTO>> _003C_003Et__builder;

        [Token(Token = "0x401581E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestControllerClientBackend _003C_003E4__this;

        [Token(Token = "0x401581F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string questId;

        [Token(Token = "0x4015820")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6019489")]
        [Address(RVA = "0x1A133D0", Offset = "0x1A11DD0", VA = "0x181A133D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019489 token=0x6019489 RVA=0x1A133D0");
        }

        [Token(Token = "0x601948A")]
        [Address(RVA = "0x1A13740", Offset = "0x1A12140", VA = "0x181A13740", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601948A token=0x601948A RVA=0x1A13740");
        }
    }

    [Token(Token = "0x4015805")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private ConditionsConnectorsManagerQuestClientBackend _conditionsConnectorsManagerQuestClientBackend;

    [Token(Token = "0x17003F20")]
    public ConditionsConnectorsManagerQuestClientBackend ConditionsConnectorsManagerClientBackend
    {
        [Token(Token = "0x6019472")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        get
        {
            // Reimplemented token=0x06019472 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditionsConnectorsManagerQuestClientBackend;
        }
        [Token(Token = "0x6019473")]
        [Address(RVA = "0x1A10350", Offset = "0x1A0ED50", VA = "0x181A10350")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019473 token=0x6019473 RVA=0x1A10350"); }
    }

    [Token(Token = "0x6019474")]
    [Address(RVA = "0x1A103B0", Offset = "0x1A0EDB0", VA = "0x181A103B0")]
    public QuestControllerClientBackend(Profile profile, InventoryController inventoryController, IQuestSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019474 token=0x6019474 RVA=0x1A103B0");
    }

    [Token(Token = "0x6019475")]
    [Address(RVA = "0x1A103C0", Offset = "0x1A0EDC0", VA = "0x181A103C0", Slot = "19")]
    public override void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019475 token=0x6019475 RVA=0x1A103C0");
    }

    [Token(Token = "0x6019476")]
    [Address(RVA = "0x1A107D0", Offset = "0x1A0F1D0", VA = "0x181A107D0", Slot = "24")]
    protected override void AddQuestNote(Quest conditional, Condition condition, QuestNoteTemplate noteTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019476 token=0x6019476 RVA=0x1A107D0");
    }

    [Token(Token = "0x6019477")]
    [Address(RVA = "0x1A10950", Offset = "0x1A0F350", VA = "0x181A10950")]
    [AsyncStateMachine(typeof(_003CRestartFailedRestartableQuests_003Ed__7))]
    private Task RestartFailedRestartableQuests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019477 token=0x6019477 RVA=0x1A10950");
    }

    [Token(Token = "0x6019478")]
    [Address(RVA = "0x1A10B10", Offset = "0x1A0F510", VA = "0x181A10B10", Slot = "20")]
    protected override void InitConditionsConnectorsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019478 token=0x6019478 RVA=0x1A10B10");
    }

    [Token(Token = "0x6019479")]
    [Address(RVA = "0x1A10CC0", Offset = "0x1A0F6C0", VA = "0x181A10CC0")]
    [AsyncStateMachine(typeof(_003CLoadAssociatedQuestsAsync_003Ed__9))]
    public Task<List<QuestTemplate>> LoadAssociatedQuestsAsync(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019479 token=0x6019479 RVA=0x1A10CC0");
    }

    [Token(Token = "0x601947A")]
    [Address(RVA = "0x1A10EC0", Offset = "0x1A0F8C0", VA = "0x181A10EC0", Slot = "26")]
    public override void SetConditionalStatus(Quest quest, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601947A token=0x601947A RVA=0x1A10EC0");
    }

    [Token(Token = "0x601947B")]
    [Address(RVA = "0x1A10F80", Offset = "0x1A0F980", VA = "0x181A10F80", Slot = "27")]
    public override OperationResult<ConditionalFinishResult<Quest>> ApplyReward(
        Quest conditional,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601947B token=0x601947B RVA=0x1A10F80");
    }

    [Token(Token = "0x601947C")]
    [Address(RVA = "0x1A11470", Offset = "0x1A0FE70", VA = "0x181A11470", Slot = "40")]
    public override OperationResult<QuestHandoverResult> HandoverItem(
        Quest quest,
        ConditionItem condition,
        IReadOnlyCollection<ItemsCount> items,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601947C token=0x601947C RVA=0x1A11470");
    }

    [Token(Token = "0x601947D")]
    [Address(RVA = "0x1A11B80", Offset = "0x1A10580", VA = "0x181A11B80", Slot = "43")]
    [AsyncStateMachine(typeof(_003CSendQuestFailToBackend_003Ed__13))]
    protected override Task<Result<AutoStartQuestsDTO>> SendQuestFailToBackend(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601947D token=0x601947D RVA=0x1A11B80");
    }

    [Token(Token = "0x601947E")]
    [Address(RVA = "0x1A11D60", Offset = "0x1A10760", VA = "0x181A11D60")]
    public void NotifyAutoStartedQuests(QuestTemplate[] questTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601947E token=0x601947E RVA=0x1A11D60");
    }
}
