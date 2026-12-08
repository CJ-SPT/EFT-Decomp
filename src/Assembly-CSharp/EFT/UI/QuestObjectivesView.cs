// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B92")]
public sealed class QuestObjectivesView : ConditionalObjectivesView<QuestObjectiveView>
{
    [Token(Token = "0x2003B93")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4013399")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ConditionCollection conditions;

        [Token(Token = "0x401339A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public QuestObjectivesView _003C_003E4__this;

        [Token(Token = "0x6016AB8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB8 token=0x6016AB8 RVA=0x6C2000");
        }

        [Token(Token = "0x6016AB9")]
        [Address(RVA = "0x16A8690", Offset = "0x16A7090", VA = "0x1816A8690")]
        internal bool _003CStartCreateViewListOperation_003Eb__0(Condition x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB9 token=0x6016AB9 RVA=0x16A8690");
        }

        [Token(Token = "0x6016ABA")]
        [Address(RVA = "0x16A8750", Offset = "0x16A7150", VA = "0x1816A8750")]
        internal void _003CStartCreateViewListOperation_003Eb__1(Condition condition, QuestObjectiveView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ABA token=0x6016ABA RVA=0x16A8750");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B94")]
    [CompilerGenerated]
    private struct _003CCreateViewList_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x401339B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401339C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401339D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuestObjectivesView _003C_003E4__this;

        [Token(Token = "0x401339E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ConditionCollection conditions;

        [Token(Token = "0x401339F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationTokenSource _003CcancellationTokenSource_003E5__2;

        [Token(Token = "0x40133A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<ViewList<Condition, QuestObjectiveView>> _003C_003Eu__1;

        [Token(Token = "0x6016ABB")]
        [Address(RVA = "0x16A8890", Offset = "0x16A7290", VA = "0x1816A8890", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ABB token=0x6016ABB RVA=0x16A8890");
        }

        [Token(Token = "0x6016ABC")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ABC token=0x6016ABC RVA=0x9C8840");
        }
    }

    [Token(Token = "0x4013390")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private QuestObjectiveView _objectivePrefab;

    [Token(Token = "0x4013391")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _failtyBlock;

    [Token(Token = "0x4013392")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _timer;

    [Token(Token = "0x4013393")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _penaltyIcon;

    [Token(Token = "0x4013394")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private QuestController _questController;

    [Token(Token = "0x4013395")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private ItemController _inventoryController;

    [Token(Token = "0x4013396")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Quest _quest;

    [Token(Token = "0x4013397")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private IEnumerator _timerWorker;

    [Token(Token = "0x4013398")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private CancellationTokenSource _cancellationTokenViewListCreation;

    [Token(Token = "0x6016AB3")]
    public override void Show<TConditional>(
        ConditionalController<TConditional> controller,
        ItemController itemController,
        ConditionCollection conditions,
        IConditional conditional
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB3 token=0x6016AB3 RVA=unavailable");
    }

    [Token(Token = "0x6016AB4")]
    [Address(RVA = "0x16A7F80", Offset = "0x16A6980", VA = "0x1816A7F80", Slot = "21")]
    [AsyncStateMachine(typeof(_003CCreateViewList_003Ed__10))]
    protected override void CreateViewList(ConditionCollection conditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB4 token=0x6016AB4 RVA=0x16A7F80");
    }

    [Token(Token = "0x6016AB5")]
    [Address(RVA = "0x16A81A0", Offset = "0x16A6BA0", VA = "0x1816A81A0")]
    private void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB5 token=0x6016AB5 RVA=0x16A81A0");
    }

    [Token(Token = "0x6016AB6")]
    [Address(RVA = "0x16A8350", Offset = "0x16A6D50", VA = "0x1816A8350")]
    private Task<ViewList<Condition, QuestObjectiveView>> StartCreateViewListOperation(ConditionCollection conditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB6 token=0x6016AB6 RVA=0x16A8350");
    }

    [Token(Token = "0x6016AB7")]
    [Address(RVA = "0x16A8650", Offset = "0x16A7050", VA = "0x1816A8650")]
    public QuestObjectivesView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB7 token=0x6016AB7 RVA=0x16A8650");
    }
}
