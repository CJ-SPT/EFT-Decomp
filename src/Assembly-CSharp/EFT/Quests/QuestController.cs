// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.Achievements;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004241")]
public abstract class QuestController : ConditionalController<Quest>
{
    [Token(Token = "0x2004242")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004243")]
        private struct _003C_003CFinishQuest_003Eb__0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4015685")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4015686")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

            [Token(Token = "0x4015687")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass26_0 _003C_003E4__this;

            [Token(Token = "0x4015688")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x60192F6")]
            [Address(RVA = "0x19FA5F0", Offset = "0x19F8FF0", VA = "0x1819FA5F0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F6 token=0x60192F6 RVA=0x19FA5F0");
            }

            [Token(Token = "0x60192F7")]
            [Address(RVA = "0x19FAA70", Offset = "0x19F9470", VA = "0x1819FAA70", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F7 token=0x60192F7 RVA=0x19FAA70");
            }
        }

        [Token(Token = "0x4015682")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x4015683")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Quest quest;

        [Token(Token = "0x4015684")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public OperationResult<ConditionalFinishResult<Quest>> finishResult;

        [Token(Token = "0x60192F4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F4 token=0x60192F4 RVA=0x6C2000");
        }

        [Token(Token = "0x60192F5")]
        [Address(RVA = "0x19FA470", Offset = "0x19F8E70", VA = "0x1819FA470")]
        [AsyncStateMachine(typeof(_003C_003CFinishQuest_003Eb__0_003Ed))]
        internal Task<IResult> _003CFinishQuest_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F5 token=0x60192F5 RVA=0x19FA470");
        }
    }

    [Token(Token = "0x2004244")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004245")]
        private struct _003C_003CFailConditionalAsync_003Eb__0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x401568B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401568C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

            [Token(Token = "0x401568D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass46_0 _003C_003E4__this;

            [Token(Token = "0x401568E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<Result<AutoStartQuestsDTO>> _003C_003Eu__1;

            [Token(Token = "0x401568F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__2;

            [Token(Token = "0x60192FA")]
            [Address(RVA = "0x19FAC60", Offset = "0x19F9660", VA = "0x1819FAC60", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192FA token=0x60192FA RVA=0x19FAC60");
            }

            [Token(Token = "0x60192FB")]
            [Address(RVA = "0x19FB250", Offset = "0x19F9C50", VA = "0x1819FB250", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192FB token=0x60192FB RVA=0x19FB250");
            }
        }

        [Token(Token = "0x4015689")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x401568A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Quest quest;

        [Token(Token = "0x60192F8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F8 token=0x60192F8 RVA=0x6C2000");
        }

        [Token(Token = "0x60192F9")]
        [Address(RVA = "0x19FAAE0", Offset = "0x19F94E0", VA = "0x1819FAAE0")]
        [AsyncStateMachine(typeof(_003C_003CFailConditionalAsync_003Eb__0_003Ed))]
        internal Task<IResult> _003CFailConditionalAsync_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F9 token=0x60192F9 RVA=0x19FAAE0");
        }
    }

    [Token(Token = "0x2004246")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x4015690")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string questTemplateId;

        [Token(Token = "0x60192FC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192FC token=0x60192FC RVA=0x6C2000");
        }

        [Token(Token = "0x60192FD")]
        [Address(RVA = "0x19FB2C0", Offset = "0x19F9CC0", VA = "0x1819FB2C0")]
        internal bool _003CCompleteConditionById_003Eb__0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192FD token=0x60192FD RVA=0x19FB2C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004247")]
    [CompilerGenerated]
    private struct _003CCompleteQuestOnBackend_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4015691")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015692")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4015693")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x4015694")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest quest;

        [Token(Token = "0x4015695")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<AutoStartQuestsDTO>> _003C_003Eu__1;

        [Token(Token = "0x4015696")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60192FE")]
        [Address(RVA = "0x19FB3B0", Offset = "0x19F9DB0", VA = "0x1819FB3B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192FE token=0x60192FE RVA=0x19FB3B0");
        }

        [Token(Token = "0x60192FF")]
        [Address(RVA = "0x19FB9C0", Offset = "0x19FA3C0", VA = "0x1819FB9C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192FF token=0x60192FF RVA=0x19FB9C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004248")]
    [CompilerGenerated]
    private struct _003CFailConditionalAsync_003Ed__46 : IAsyncStateMachine
    {
        [Token(Token = "0x4015697")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015698")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015699")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x401569A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest quest;

        [Token(Token = "0x401569B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6019300")]
        [Address(RVA = "0x19FBA30", Offset = "0x19FA430", VA = "0x1819FBA30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019300 token=0x6019300 RVA=0x19FBA30");
        }

        [Token(Token = "0x6019301")]
        [Address(RVA = "0x19FBEA0", Offset = "0x19FA8A0", VA = "0x1819FBEA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019301 token=0x6019301 RVA=0x19FBEA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004249")]
    [CompilerGenerated]
    private struct _003CFinishQuest_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x401569C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401569D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<OperationResult<ConditionalFinishResult<Quest>>> _003C_003Et__builder;

        [Token(Token = "0x401569E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x401569F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest quest;

        [Token(Token = "0x40156A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool simulate;

        [Token(Token = "0x40156A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

        [Token(Token = "0x40156A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6019302")]
        [Address(RVA = "0x19FBF00", Offset = "0x19FA900", VA = "0x1819FBF00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019302 token=0x6019302 RVA=0x19FBF00");
        }

        [Token(Token = "0x6019303")]
        [Address(RVA = "0x19FC6B0", Offset = "0x19FB0B0", VA = "0x1819FC6B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019303 token=0x6019303 RVA=0x19FC6B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200424A")]
    [CompilerGenerated]
    private struct _003CHandleAutoStartQuestsDTO_003Ed__43 : IAsyncStateMachine
    {
        [Token(Token = "0x40156A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40156A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40156A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AutoStartQuestsDTO autoStartQuestsDto;

        [Token(Token = "0x40156A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x40156A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6019304")]
        [Address(RVA = "0x19FC720", Offset = "0x19FB120", VA = "0x1819FC720", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019304 token=0x6019304 RVA=0x19FC720");
        }

        [Token(Token = "0x6019305")]
        [Address(RVA = "0x19FCB00", Offset = "0x19FB500", VA = "0x1819FCB00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019305 token=0x6019305 RVA=0x19FCB00");
        }
    }

    [Token(Token = "0x200424B")]
    [CompilerGenerated]
    private sealed class _003CNewQuests_003Ed__37 : IEnumerable<Quest>, IEnumerable, IEnumerator<Quest>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40156A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40156A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Quest _003C_003E2__current;

        [Token(Token = "0x40156AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40156AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x40156AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private string traderId;

        [Token(Token = "0x40156AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string _003C_003E3__traderId;

        [Token(Token = "0x40156AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<Quest> _003C_003E7__wrap1;

        [Token(Token = "0x17003EDC")]
        private Quest System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EQuests_002EQuest_003E_002ECurrent
        {
            [Token(Token = "0x601930A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601930A token=0x601930A RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003EDD")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601930C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601930C token=0x601930C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6019306")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CNewQuests_003Ed__37(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019306 token=0x6019306 RVA=0x76B320");
        }

        [Token(Token = "0x6019307")]
        [Address(RVA = "0x19FCB60", Offset = "0x19FB560", VA = "0x1819FCB60", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019307 token=0x6019307 RVA=0x19FCB60");
        }

        [Token(Token = "0x6019308")]
        [Address(RVA = "0x19FCC30", Offset = "0x19FB630", VA = "0x1819FCC30", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019308 token=0x6019308 RVA=0x19FCC30");
        }

        [Token(Token = "0x6019309")]
        [Address(RVA = "0x19FCFC0", Offset = "0x19FB9C0", VA = "0x1819FCFC0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019309 token=0x6019309 RVA=0x19FCFC0");
        }

        [Token(Token = "0x601930B")]
        [Address(RVA = "0x19FD020", Offset = "0x19FBA20", VA = "0x1819FD020", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601930B token=0x601930B RVA=0x19FD020");
        }

        [Token(Token = "0x601930D")]
        [Address(RVA = "0x19FD060", Offset = "0x19FBA60", VA = "0x1819FD060", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Quest> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EQuests_002EQuest_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601930D token=0x601930D RVA=0x19FD060");
        }

        [Token(Token = "0x601930E")]
        [Address(RVA = "0x19FD060", Offset = "0x19FBA60", VA = "0x1819FD060", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601930E token=0x601930E RVA=0x19FD060");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200424C")]
    [CompilerGenerated]
    private struct _003CTryFinishQuestAsync_003Ed__45 : IAsyncStateMachine
    {
        [Token(Token = "0x40156AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40156B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40156B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Quest quest;

        [Token(Token = "0x40156B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x40156B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<OperationResult<ConditionalFinishResult<Quest>>> _003C_003Eu__1;

        [Token(Token = "0x40156B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x601930F")]
        [Address(RVA = "0x19FD1B0", Offset = "0x19FBBB0", VA = "0x1819FD1B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601930F token=0x601930F RVA=0x19FD1B0");
        }

        [Token(Token = "0x6019310")]
        [Address(RVA = "0x19FD7F0", Offset = "0x19FC1F0", VA = "0x1819FD7F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019310 token=0x6019310 RVA=0x19FD7F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200424D")]
    [CompilerGenerated]
    private struct _003CTryInstantFinishQuest_003Ed__47 : IAsyncStateMachine
    {
        [Token(Token = "0x40156B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40156B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40156B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x40156B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest conditional;

        [Token(Token = "0x40156B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6019311")]
        [Address(RVA = "0x19FD860", Offset = "0x19FC260", VA = "0x1819FD860", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019311 token=0x6019311 RVA=0x19FD860");
        }

        [Token(Token = "0x6019312")]
        [Address(RVA = "0x19FE110", Offset = "0x19FCB10", VA = "0x1819FE110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019312 token=0x6019312 RVA=0x19FE110");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200424E")]
    [CompilerGenerated]
    private struct _003CWaitAndExecuteAsync_003Ed__44 : IAsyncStateMachine
    {
        [Token(Token = "0x40156BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40156BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40156BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestController _003C_003E4__this;

        [Token(Token = "0x40156BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<Task<IResult>> action;

        [Token(Token = "0x40156BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private bool _003ChasEnteredSemaphore_003E5__2;

        [Token(Token = "0x40156BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40156C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6019313")]
        [Address(RVA = "0x19FE170", Offset = "0x19FCB70", VA = "0x1819FE170", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019313 token=0x6019313 RVA=0x19FE170");
        }

        [Token(Token = "0x6019314")]
        [Address(RVA = "0x19FEC10", Offset = "0x19FD610", VA = "0x1819FEC10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019314 token=0x6019314 RVA=0x19FEC10");
        }
    }

    [Token(Token = "0x4015679")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<Quest> m_OnNewQuestsAdded;

    [Token(Token = "0x401567A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private QuestBook Quests__BackingField;

    [Token(Token = "0x401567B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public AchievementsBook Achievements;

    [Token(Token = "0x401567C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly HashSet<MongoID> QuestItemIdsRemoveInRaidList__BackingField;

    [Token(Token = "0x401567D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly SemaphoreSlim _questFinalizeSemaphore;

    [Token(Token = "0x401567E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private TaskCompletionSource _questFinalizeTaskCompletionSource;

    [Token(Token = "0x401567F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly object _taskLock;

    [Token(Token = "0x4015680")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly List<Item> _handoverItems;

    [Token(Token = "0x4015681")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private readonly HashSet<string> _instantFinishInProgress;

    [Token(Token = "0x17003ED7")]
    public QuestBook Quests
    {
        [Token(Token = "0x60192C9")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060192C9 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Quests__BackingField;
        }
        [Token(Token = "0x60192CA")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192CA token=0x60192CA RVA=0x722840"); }
    }

    [Token(Token = "0x17003ED8")]
    public HashSet<MongoID> QuestItemIdsRemoveInRaidList
    {
        [Token(Token = "0x60192CB")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060192CB nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestItemIdsRemoveInRaidList__BackingField;
        }
    }

    [Token(Token = "0x17003ED9")]
    protected override bool CanFailConditionals
    {
        [Token(Token = "0x60192CC")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "15")]
        get
        {
            // Reimplemented token=0x060192CC nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003EDA")]
    public Task BackendAwaitFinishQuestTask
    {
        [Token(Token = "0x60192CD")]
        [Address(RVA = "0x19F4250", Offset = "0x19F2C50", VA = "0x1819F4250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192CD token=0x60192CD RVA=0x19F4250"); }
    }

    [Token(Token = "0x17003EDB")]
    public InventoryController PlayerInventoryController
    {
        [Token(Token = "0x60192CE")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192CE token=0x60192CE RVA=0x72C150"); }
    }

    [Token(Token = "0x14000521")]
    public event Action<Quest> OnNewQuestsAdded
    {
        [Token(Token = "0x60192C7")]
        [Address(RVA = "0x19F4030", Offset = "0x19F2A30", VA = "0x1819F4030")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192C7 token=0x60192C7 RVA=0x19F4030"); }
        [Token(Token = "0x60192C8")]
        [Address(RVA = "0x19F4140", Offset = "0x19F2B40", VA = "0x1819F4140")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192C8 token=0x60192C8 RVA=0x19F4140"); }
    }

    [Token(Token = "0x60192CF")]
    [Address(RVA = "0x19F43E0", Offset = "0x19F2DE0", VA = "0x1819F43E0")]
    protected QuestController(Profile profile, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192CF token=0x60192CF RVA=0x19F43E0");
    }

    [Token(Token = "0x60192D0")]
    [Address(RVA = "0x19F4780", Offset = "0x19F3180", VA = "0x1819F4780", Slot = "23")]
    protected sealed override Task TryToInstantComplete(Quest conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D0 token=0x60192D0 RVA=0x19F4780");
    }

    [Token(Token = "0x60192D1")]
    [Address(RVA = "0x19F47A0", Offset = "0x19F31A0", VA = "0x1819F47A0", Slot = "25")]
    protected override ConditionalBook<Quest> CreateConditionalList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D1 token=0x60192D1 RVA=0x19F47A0");
    }

    [Token(Token = "0x60192D2")]
    [Address(RVA = "0x19F4BD0", Offset = "0x19F35D0", VA = "0x1819F4BD0", Slot = "38")]
    public virtual Task<OperationResult<QuestAcceptResult>> AcceptQuest(Quest quest, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D2 token=0x60192D2 RVA=0x19F4BD0");
    }

    [Token(Token = "0x60192D3")]
    [Address(RVA = "0x19F4CD0", Offset = "0x19F36D0", VA = "0x1819F4CD0", Slot = "39")]
    [AsyncStateMachine(typeof(_003CFinishQuest_003Ed__26))]
    public virtual Task<OperationResult<ConditionalFinishResult<Quest>>> FinishQuest(Quest quest, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D3 token=0x60192D3 RVA=0x19F4CD0");
    }

    [Token(Token = "0x60192D4")]
    [Address(RVA = "0x19F4EE0", Offset = "0x19F38E0", VA = "0x1819F4EE0")]
    [AsyncStateMachine(typeof(_003CCompleteQuestOnBackend_003Ed__27))]
    private Task<IResult> CompleteQuestOnBackend(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D4 token=0x60192D4 RVA=0x19F4EE0");
    }

    [Token(Token = "0x60192D5")]
    [Address(RVA = "0x19F50D0", Offset = "0x19F3AD0", VA = "0x1819F50D0", Slot = "40")]
    public virtual OperationResult<QuestHandoverResult> HandoverItem(
        Quest quest,
        ConditionItem condition,
        IReadOnlyCollection<ItemsCount> items,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D5 token=0x60192D5 RVA=0x19F50D0");
    }

    [Token(Token = "0x60192D6")]
    [Address(RVA = "0x19F6140", Offset = "0x19F4B40", VA = "0x1819F6140")]
    public bool CanHandoverAnyItems(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D6 token=0x60192D6 RVA=0x19F6140");
    }

    [Token(Token = "0x60192D7")]
    [Address(RVA = "0x19F6510", Offset = "0x19F4F10", VA = "0x1819F6510")]
    public void GetTraderQuestAvailability(
        string traderId,
        out bool hasAvailableToStart,
        out bool hasAvailableToFinish,
        out bool hasAvailableToHandover
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D7 token=0x60192D7 RVA=0x19F6510");
    }

    [Token(Token = "0x60192D8")]
    [Address(RVA = "0x19F6770", Offset = "0x19F5170", VA = "0x1819F6770")]
    public bool CanHandoverItems(Quest quest, ConditionItem condition, bool partialHandover, bool displayWeaponAssemblyLog = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D8 token=0x60192D8 RVA=0x19F6770");
    }

    [Token(Token = "0x60192D9")]
    [Address(RVA = "0x19F6950", Offset = "0x19F5350", VA = "0x1819F6950")]
    private bool HasEnoughWeaponAssemblies(ConditionWeaponAssembly condition, double requiredItems, bool displayLog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192D9 token=0x60192D9 RVA=0x19F6950");
    }

    [Token(Token = "0x60192DA")]
    [Address(RVA = "0x19F6D50", Offset = "0x19F5750", VA = "0x1819F6D50")]
    private bool HasEnoughHandoverItems(ConditionItem condition, double requiredItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192DA token=0x60192DA RVA=0x19F6D50");
    }

    [Token(Token = "0x60192DB")]
    [Address(RVA = "0x19F7030", Offset = "0x19F5A30", VA = "0x1819F7030")]
    public bool TryToFindQuestWithItem(Item item, out Quest questWithItem, out ConditionItem conditionItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192DB token=0x60192DB RVA=0x19F7030");
    }

    [Token(Token = "0x60192DC")]
    [Address(RVA = "0x19F7510", Offset = "0x19F5F10", VA = "0x1819F7510")]
    private static bool ItemMatchesCondition(Item item, ConditionItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192DC token=0x60192DC RVA=0x19F7510");
    }

    [Token(Token = "0x60192DD")]
    [Address(RVA = "0x19F77B0", Offset = "0x19F61B0", VA = "0x1819F77B0")]
    public bool IsQuestForCurrentProfile(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192DD token=0x60192DD RVA=0x19F77B0");
    }

    [Token(Token = "0x60192DE")]
    [Address(RVA = "0x19F77F0", Offset = "0x19F61F0", VA = "0x1819F77F0")]
    [IteratorStateMachine(typeof(_003CNewQuests_003Ed__37))]
    public IEnumerable<Quest> NewQuests([Optional] string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192DE token=0x60192DE RVA=0x19F77F0");
    }

    [Token(Token = "0x60192DF")]
    [Address(RVA = "0x19F7900", Offset = "0x19F6300", VA = "0x1819F7900")]
    public Option<IReadOnlyList<Quest>> TryAddNewQuestsByTemplate(params QuestTemplate[] questTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192DF token=0x60192DF RVA=0x19F7900");
    }

    [Token(Token = "0x60192E0")]
    [Address(RVA = "0x19F7F70", Offset = "0x19F6970", VA = "0x1819F7F70")]
    private void FailConditionalHandler(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E0 token=0x60192E0 RVA=0x19F7F70");
    }

    [Token(Token = "0x60192E1")]
    [Address(RVA = "0x19F8040", Offset = "0x19F6A40", VA = "0x1819F8040", Slot = "41")]
    protected virtual Task TryCreateNewAutoStartQuests(IEnumerable<QuestTemplate> questTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E1 token=0x60192E1 RVA=0x19F8040");
    }

    [Token(Token = "0x60192E2")]
    [Address(RVA = "0x19F80E0", Offset = "0x19F6AE0", VA = "0x1819F80E0", Slot = "42")]
    protected virtual Task<Result<AutoStartQuestsDTO>> SendQuestCompleteToBackend(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E2 token=0x60192E2 RVA=0x19F80E0");
    }

    [Token(Token = "0x60192E3")]
    [Address(RVA = "0x19F8280", Offset = "0x19F6C80", VA = "0x1819F8280", Slot = "43")]
    protected virtual Task<Result<AutoStartQuestsDTO>> SendQuestFailToBackend(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E3 token=0x60192E3 RVA=0x19F8280");
    }

    [Token(Token = "0x60192E4")]
    [Address(RVA = "0x19F8420", Offset = "0x19F6E20", VA = "0x1819F8420")]
    [AsyncStateMachine(typeof(_003CHandleAutoStartQuestsDTO_003Ed__43))]
    protected Task HandleAutoStartQuestsDTO(AutoStartQuestsDTO autoStartQuestsDto)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E4 token=0x60192E4 RVA=0x19F8420");
    }

    [Token(Token = "0x60192E5")]
    [Address(RVA = "0x19F8620", Offset = "0x19F7020", VA = "0x1819F8620")]
    [AsyncStateMachine(typeof(_003CWaitAndExecuteAsync_003Ed__44))]
    protected Task<IResult> WaitAndExecuteAsync(Func<Task<IResult>> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E5 token=0x60192E5 RVA=0x19F8620");
    }

    [Token(Token = "0x60192E6")]
    [Address(RVA = "0x19F8810", Offset = "0x19F7210", VA = "0x1819F8810")]
    [AsyncStateMachine(typeof(_003CTryFinishQuestAsync_003Ed__45))]
    public Task<IResult> TryFinishQuestAsync(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E6 token=0x60192E6 RVA=0x19F8810");
    }

    [Token(Token = "0x60192E7")]
    [Address(RVA = "0x19F8A00", Offset = "0x19F7400", VA = "0x1819F8A00", Slot = "44")]
    [AsyncStateMachine(typeof(_003CFailConditionalAsync_003Ed__46))]
    protected virtual Task FailConditionalAsync(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E7 token=0x60192E7 RVA=0x19F8A00");
    }

    [Token(Token = "0x60192E8")]
    [Address(RVA = "0x19F8C00", Offset = "0x19F7600", VA = "0x1819F8C00", Slot = "45")]
    [AsyncStateMachine(typeof(_003CTryInstantFinishQuest_003Ed__47))]
    protected virtual Task TryInstantFinishQuest(Quest conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E8 token=0x60192E8 RVA=0x19F8C00");
    }

    [Token(Token = "0x60192E9")]
    [Address(RVA = "0x19F8E00", Offset = "0x19F7800", VA = "0x1819F8E00")]
    private static bool IsAwaitingInstantFinish(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192E9 token=0x60192E9 RVA=0x19F8E00");
    }

    [Token(Token = "0x60192EA")]
    [Address(RVA = "0x19F8E70", Offset = "0x19F7870", VA = "0x1819F8E70")]
    public Task FinishPendingQuestsAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192EA token=0x60192EA RVA=0x19F8E70");
    }

    [Token(Token = "0x60192EB")]
    [Address(RVA = "0x19F9320", Offset = "0x19F7D20", VA = "0x1819F9320")]
    private bool ValidateSide(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192EB token=0x60192EB RVA=0x19F9320");
    }

    [Token(Token = "0x60192EC")]
    [Address(RVA = "0x19F9370", Offset = "0x19F7D70", VA = "0x1819F9370", Slot = "36")]
    protected override void ManageConditional(Quest conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192EC token=0x60192EC RVA=0x19F9370");
    }

    [Token(Token = "0x60192ED")]
    [Address(RVA = "0x19F94F0", Offset = "0x19F7EF0", VA = "0x1819F94F0", Slot = "29")]
    protected override void ManageConditionsConnections(Quest conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192ED token=0x60192ED RVA=0x19F94F0");
    }

    [Token(Token = "0x60192EE")]
    [Address(RVA = "0x19F95C0", Offset = "0x19F7FC0", VA = "0x1819F95C0", Slot = "28")]
    protected override void OnConditionalStatusChangedEvent(Quest conditional, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192EE token=0x60192EE RVA=0x19F95C0");
    }

    [Token(Token = "0x60192EF")]
    [Address(RVA = "0xD31900", Offset = "0xD30300", VA = "0x180D31900")]
    protected void CallOnNewQuestsAdded(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192EF token=0x60192EF RVA=0xD31900");
    }

    [Token(Token = "0x60192F0")]
    [Address(RVA = "0x19F9A20", Offset = "0x19F8420", VA = "0x1819F9A20", Slot = "37")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F0 token=0x60192F0 RVA=0x19F9A20");
    }

    [Token(Token = "0x60192F1")]
    [Address(RVA = "0x19F9BC0", Offset = "0x19F85C0", VA = "0x1819F9BC0")]
    public void CompleteConditionById(string questTemplateId, string conditionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F1 token=0x60192F1 RVA=0x19F9BC0");
    }

    [Token(Token = "0x60192F2")]
    [Address(RVA = "0x19F9EA0", Offset = "0x19F88A0", VA = "0x1819F9EA0")]
    private void CompleteConditionGeneric(Quest quest, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F2 token=0x60192F2 RVA=0x19F9EA0");
    }

    [Token(Token = "0x60192F3")]
    [Address(RVA = "0x19F9FC0", Offset = "0x19F89C0", VA = "0x1819F9FC0")]
    private static EQuestStatus GetConditionStatus(Quest quest, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192F3 token=0x60192F3 RVA=0x19F9FC0");
    }
}
