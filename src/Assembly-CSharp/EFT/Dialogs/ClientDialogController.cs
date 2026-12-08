// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.AnimationSequencePlayer;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003443")]
public class ClientDialogController : BaseTraderDialogController
{
    [Serializable]
    [Token(Token = "0x2003444")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010B71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010B72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<DialogAction, bool> _003C_003E9__19_0;

        [Token(Token = "0x4010B73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__21_1;

        [Token(Token = "0x6013D34")]
        [Address(RVA = "0x12A5C30", Offset = "0x12A4630", VA = "0x1812A5C30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D34 token=0x6013D34 RVA=0x12A5C30");
        }

        [Token(Token = "0x6013D35")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D35 token=0x6013D35 RVA=0x6C2000");
        }

        [Token(Token = "0x6013D36")]
        [Address(RVA = "0xD240F0", Offset = "0xD22AF0", VA = "0x180D240F0")]
        internal bool _003CExecuteLine_003Eb__19_0(DialogAction action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D36 token=0x6013D36 RVA=0xD240F0");
        }

        [Token(Token = "0x6013D37")]
        [Address(RVA = "0x12A5CD0", Offset = "0x12A46D0", VA = "0x1812A5CD0")]
        internal bool _003CTryHandleHandoverSelection_003Eb__21_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D37 token=0x6013D37 RVA=0x12A5CD0");
        }
    }

    [Token(Token = "0x2003445")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4010B74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DialogHandoverItemAction handoverAction;

        [Token(Token = "0x4010B75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TaskCompletionSource<Item[]> taskSource;

        [Token(Token = "0x4010B76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialogWindowContext context;

        [Token(Token = "0x6013D38")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D38 token=0x6013D38 RVA=0x6C2000");
        }

        [Token(Token = "0x6013D39")]
        [Address(RVA = "0x12A5DA0", Offset = "0x12A47A0", VA = "0x1812A5DA0")]
        internal bool _003CTryHandleHandoverSelection_003Eb__0(KeyValuePair<Condition, ConditionProgressChecker> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D39 token=0x6013D39 RVA=0x12A5DA0");
        }

        [Token(Token = "0x6013D3A")]
        [Address(RVA = "0x12A5EE0", Offset = "0x12A48E0", VA = "0x1812A5EE0")]
        internal void _003CTryHandleHandoverSelection_003Eg__DeclineHandler_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D3A token=0x6013D3A RVA=0x12A5EE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003446")]
    [CompilerGenerated]
    private struct _003CAwaitAnimation_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010B79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Task animationTask;

        [Token(Token = "0x4010B7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ClientDialogController _003C_003E4__this;

        [Token(Token = "0x4010B7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationTokenRegistration _003Cregistration_003E5__2;

        [Token(Token = "0x4010B7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x4010B7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private ValueTaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6013D3B")]
        [Address(RVA = "0x12A5FD0", Offset = "0x12A49D0", VA = "0x1812A5FD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D3B token=0x6013D3B RVA=0x12A5FD0");
        }

        [Token(Token = "0x6013D3C")]
        [Address(RVA = "0x12A68C0", Offset = "0x12A52C0", VA = "0x1812A68C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D3C token=0x6013D3C RVA=0x12A68C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003447")]
    [CompilerGenerated]
    private struct _003CExecuteLine_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010B80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientDialogController _003C_003E4__this;

        [Token(Token = "0x4010B81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BaseTraderDialogLine line;

        [Token(Token = "0x4010B82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CombinedAnimationData _003CanimationInfo_003E5__2;

        [Token(Token = "0x4010B83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4010B84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Option<IReadOnlyCollection<ItemsCount>>> _003C_003Eu__2;

        [Token(Token = "0x4010B85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x4010B86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__4;

        [Token(Token = "0x6013D3D")]
        [Address(RVA = "0x12A6920", Offset = "0x12A5320", VA = "0x1812A6920", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D3D token=0x6013D3D RVA=0x12A6920");
        }

        [Token(Token = "0x6013D3E")]
        [Address(RVA = "0x12A79B0", Offset = "0x12A63B0", VA = "0x1812A79B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D3E token=0x6013D3E RVA=0x12A79B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003448")]
    [CompilerGenerated]
    private struct _003CExecuteLineInternal_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010B89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientDialogController _003C_003E4__this;

        [Token(Token = "0x4010B8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ProgressDialogData dialogData;

        [Token(Token = "0x4010B8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BaseTraderDialogLine line;

        [Token(Token = "0x4010B8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6013D3F")]
        [Address(RVA = "0x12A7A10", Offset = "0x12A6410", VA = "0x1812A7A10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D3F token=0x6013D3F RVA=0x12A7A10");
        }

        [Token(Token = "0x6013D40")]
        [Address(RVA = "0x12A80A0", Offset = "0x12A6AA0", VA = "0x1812A80A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D40 token=0x6013D40 RVA=0x12A80A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003449")]
    [CompilerGenerated]
    private struct _003CTryHandleHandoverSelection_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Option<IReadOnlyCollection<ItemsCount>>> _003C_003Et__builder;

        [Token(Token = "0x4010B8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BaseTraderDialogLine line;

        [Token(Token = "0x4010B90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ClientDialogController _003C_003E4__this;

        [Token(Token = "0x4010B91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Quest _003Cquest_003E5__2;

        [Token(Token = "0x4010B92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private ConditionItem _003Ccondition_003E5__3;

        [Token(Token = "0x4010B93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Item[]> _003C_003Eu__1;

        [Token(Token = "0x6013D41")]
        [Address(RVA = "0x12A8100", Offset = "0x12A6B00", VA = "0x1812A8100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D41 token=0x6013D41 RVA=0x12A8100");
        }

        [Token(Token = "0x6013D42")]
        [Address(RVA = "0x12A9080", Offset = "0x12A7A80", VA = "0x1812A9080", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D42 token=0x6013D42 RVA=0x12A9080");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200344A")]
    [CompilerGenerated]
    private struct _003CTryWaitForConfirmation_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4010B96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BaseTraderDialogLine line;

        [Token(Token = "0x4010B97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6013D43")]
        [Address(RVA = "0x12A90F0", Offset = "0x12A7AF0", VA = "0x1812A90F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D43 token=0x6013D43 RVA=0x12A90F0");
        }

        [Token(Token = "0x6013D44")]
        [Address(RVA = "0x12A94D0", Offset = "0x12A7ED0", VA = "0x1812A94D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D44 token=0x6013D44 RVA=0x12A94D0");
        }
    }

    [Token(Token = "0x4010B6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private ITraderAnimationController _animationController;

    [Token(Token = "0x4010B6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private TaskCompletionSource _animationTaskSource;

    [Token(Token = "0x4010B6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private IEnumerable<DialogAction> _actionsToNotify;

    [Token(Token = "0x4010B6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private bool _hidePlayerChoices;

    [Token(Token = "0x4010B6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Action<bool> m_OnSetHidePlayerChoices;

    [Token(Token = "0x4010B70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action m_OnLineExecuted;

    [Token(Token = "0x170033F0")]
    public bool HidePlayerChoices
    {
        [Token(Token = "0x6013D25")]
        [Address(RVA = "0x7D7860", Offset = "0x7D6260", VA = "0x1807D7860")]
        get
        {
            // Reimplemented token=0x06013D25 nativeRVA=0x7D7860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hidePlayerChoices;
        }
        [Token(Token = "0x6013D26")]
        [Address(RVA = "0x12A44B0", Offset = "0x12A2EB0", VA = "0x1812A44B0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D26 token=0x6013D26 RVA=0x12A44B0"); }
    }

    [Token(Token = "0x140003ED")]
    public event Action<bool> OnSetHidePlayerChoices
    {
        [Token(Token = "0x6013D21")]
        [Address(RVA = "0x12A4070", Offset = "0x12A2A70", VA = "0x1812A4070")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D21 token=0x6013D21 RVA=0x12A4070"); }
        [Token(Token = "0x6013D22")]
        [Address(RVA = "0x12A4190", Offset = "0x12A2B90", VA = "0x1812A4190")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D22 token=0x6013D22 RVA=0x12A4190"); }
    }

    [Token(Token = "0x140003EE")]
    public event Action OnLineExecuted
    {
        [Token(Token = "0x6013D23")]
        [Address(RVA = "0x12A42B0", Offset = "0x12A2CB0", VA = "0x1812A42B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D23 token=0x6013D23 RVA=0x12A42B0"); }
        [Token(Token = "0x6013D24")]
        [Address(RVA = "0x12A43B0", Offset = "0x12A2DB0", VA = "0x1812A43B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D24 token=0x6013D24 RVA=0x12A43B0"); }
    }

    [Token(Token = "0x6013D20")]
    [Address(RVA = "0x12A3F30", Offset = "0x12A2930", VA = "0x1812A3F30")]
    public ClientDialogController(
        Profile profile,
        QuestController questController,
        InventoryController inventoryController,
        [Optional] Dictionary<MongoID, int> globalSaveStates
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D20 token=0x6013D20 RVA=0x12A3F30");
    }

    [Token(Token = "0x6013D27")]
    [Address(RVA = "0x12A44E0", Offset = "0x12A2EE0", VA = "0x1812A44E0", Slot = "31")]
    public virtual void StartDialog(
        MongoID traderId,
        [Optional] MongoID? entryDialogId,
        [Optional] ITraderAnimationController animationController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D27 token=0x6013D27 RVA=0x12A44E0");
    }

    [Token(Token = "0x6013D28")]
    [Address(RVA = "0x12A4A60", Offset = "0x12A3460", VA = "0x1812A4A60")]
    public void StopDialog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D28 token=0x6013D28 RVA=0x12A4A60");
    }

    [Token(Token = "0x6013D29")]
    [Address(RVA = "0x12A4BC0", Offset = "0x12A35C0", VA = "0x1812A4BC0", Slot = "27")]
    protected override void ClearTempData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D29 token=0x6013D29 RVA=0x12A4BC0");
    }

    [Token(Token = "0x6013D2A")]
    [Address(RVA = "0x12A2D70", Offset = "0x12A1770", VA = "0x1812A2D70", Slot = "28")]
    protected override void OnExecuteLineHandler(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D2A token=0x6013D2A RVA=0x12A2D70");
    }

    [Token(Token = "0x6013D2B")]
    [Address(RVA = "0x12A4D50", Offset = "0x12A3750", VA = "0x1812A4D50")]
    [AsyncStateMachine(typeof(_003CTryWaitForConfirmation_003Ed__18))]
    private Task<bool> TryWaitForConfirmation(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D2B token=0x6013D2B RVA=0x12A4D50");
    }

    [Token(Token = "0x6013D2C")]
    [Address(RVA = "0x12A4ED0", Offset = "0x12A38D0", VA = "0x1812A4ED0")]
    [AsyncStateMachine(typeof(_003CExecuteLine_003Ed__19))]
    private Task ExecuteLine(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D2C token=0x6013D2C RVA=0x12A4ED0");
    }

    [Token(Token = "0x6013D2D")]
    [Address(RVA = "0x12A50F0", Offset = "0x12A3AF0", VA = "0x1812A50F0")]
    [AsyncStateMachine(typeof(_003CExecuteLineInternal_003Ed__20))]
    private Task ExecuteLineInternal(BaseTraderDialogLine line, ProgressDialogData dialogData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D2D token=0x6013D2D RVA=0x12A50F0");
    }

    [Token(Token = "0x6013D2E")]
    [Address(RVA = "0x12A5360", Offset = "0x12A3D60", VA = "0x1812A5360")]
    [AsyncStateMachine(typeof(_003CTryHandleHandoverSelection_003Ed__21))]
    private Task<Option<IReadOnlyCollection<ItemsCount>>> TryHandleHandoverSelection(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D2E token=0x6013D2E RVA=0x12A5360");
    }

    [Token(Token = "0x6013D2F")]
    [Address(RVA = "0x12A5550", Offset = "0x12A3F50", VA = "0x1812A5550")]
    [AsyncStateMachine(typeof(_003CAwaitAnimation_003Ed__22))]
    private Task AwaitAnimation(Task animationTask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D2F token=0x6013D2F RVA=0x12A5550");
    }

    [Token(Token = "0x6013D30")]
    [Address(RVA = "0x12A5770", Offset = "0x12A4170", VA = "0x1812A5770")]
    public bool ExecuteLineByIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D30 token=0x6013D30 RVA=0x12A5770");
    }

    [Token(Token = "0x6013D31")]
    [Address(RVA = "0x12A58D0", Offset = "0x12A42D0", VA = "0x1812A58D0")]
    public bool TrySkipAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D31 token=0x6013D31 RVA=0x12A58D0");
    }

    [Token(Token = "0x6013D32")]
    [Address(RVA = "0x12A5990", Offset = "0x12A4390", VA = "0x1812A5990")]
    private void InvokeActionEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D32 token=0x6013D32 RVA=0x12A5990");
    }

    [Token(Token = "0x6013D33")]
    [Address(RVA = "0x12A5C00", Offset = "0x12A4600", VA = "0x1812A5C00", Slot = "30")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D33 token=0x6013D33 RVA=0x12A5C00");
    }
}
