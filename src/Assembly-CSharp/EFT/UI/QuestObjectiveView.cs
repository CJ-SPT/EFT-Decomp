// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B8E")]
public sealed class QuestObjectiveView : ObjectiveView<QuestObjectiveView>
{
    [Serializable]
    [Token(Token = "0x2003B8F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013382")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013383")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__11_0;

        [Token(Token = "0x6016AAC")]
        [Address(RVA = "0x16A6F00", Offset = "0x16A5900", VA = "0x1816A6F00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AAC token=0x6016AAC RVA=0x16A6F00");
        }

        [Token(Token = "0x6016AAD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AAD token=0x6016AAD RVA=0x6C2000");
        }

        [Token(Token = "0x6016AAE")]
        [Address(RVA = "0x16A6FA0", Offset = "0x16A59A0", VA = "0x1816A6FA0")]
        internal bool _003CQuestHandover_003Eb__11_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AAE token=0x6016AAE RVA=0x16A6FA0");
        }
    }

    [Token(Token = "0x2003B90")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4013384")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<Item[]> taskSource;

        [Token(Token = "0x4013385")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public DialogWindowContext context;

        [Token(Token = "0x6016AAF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AAF token=0x6016AAF RVA=0x6C2000");
        }

        [Token(Token = "0x6016AB0")]
        [Address(RVA = "0x16A7070", Offset = "0x16A5A70", VA = "0x1816A7070")]
        internal void _003CQuestHandover_003Eg__DeclineHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB0 token=0x6016AB0 RVA=0x16A7070");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B91")]
    [CompilerGenerated]
    private struct _003CQuestHandover_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4013386")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013387")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013388")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestObjectiveView _003C_003E4__this;

        [Token(Token = "0x4013389")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest selectedQuest;

        [Token(Token = "0x401338A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Item[] _003CitemsToHandover_003E5__2;

        [Token(Token = "0x401338B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private ConditionItem _003CitemCondition_003E5__3;

        [Token(Token = "0x401338C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private object _003C_003E7__wrap3;

        [Token(Token = "0x401338D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003C_003E7__wrap4;

        [Token(Token = "0x401338E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<Item[]> _003C_003Eu__1;

        [Token(Token = "0x401338F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6016AB1")]
        [Address(RVA = "0x16A7180", Offset = "0x16A5B80", VA = "0x1816A7180", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB1 token=0x6016AB1 RVA=0x16A7180");
        }

        [Token(Token = "0x6016AB2")]
        [Address(RVA = "0x16A7F20", Offset = "0x16A6920", VA = "0x1816A7F20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AB2 token=0x6016AB2 RVA=0x16A7F20");
        }
    }

    [Token(Token = "0x401337C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private DefaultUIButton _handoverButton;

    [Token(Token = "0x401337D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private HandoverQuestItemsWindow _handoverItemsWindow;

    [Token(Token = "0x401337E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Quest _quest;

    [Token(Token = "0x401337F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private QuestController _questController;

    [Token(Token = "0x4013380")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private bool _performingAction;

    [Token(Token = "0x4013381")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private ItemController _itemController;

    [Token(Token = "0x6016AA2")]
    [Address(RVA = "0x16A5DF0", Offset = "0x16A47F0", VA = "0x1816A5DF0", Slot = "19")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA2 token=0x6016AA2 RVA=0x16A5DF0");
    }

    [Token(Token = "0x6016AA3")]
    [Address(RVA = "0x16A5F40", Offset = "0x16A4940", VA = "0x1816A5F40")]
    public void Show(
        Quest quest,
        Condition condition,
        QuestController questController,
        ItemController itemController,
        [CanBeNull] Sprite icon,
        bool childCondition = false,
        string prefix = ""
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA3 token=0x6016AA3 RVA=0x16A5F40");
    }

    [Token(Token = "0x6016AA4")]
    [Address(RVA = "0x16A6190", Offset = "0x16A4B90", VA = "0x1816A6190", Slot = "20")]
    protected override void CreateViewList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA4 token=0x6016AA4 RVA=0x16A6190");
    }

    [Token(Token = "0x6016AA5")]
    [Address(RVA = "0x16A6240", Offset = "0x16A4C40", VA = "0x1816A6240", Slot = "21")]
    protected override void OnConditionChanged(ConditionProgressChecker conditionProgressChecker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA5 token=0x6016AA5 RVA=0x16A6240");
    }

    [Token(Token = "0x6016AA6")]
    [Address(RVA = "0x16A6620", Offset = "0x16A5020", VA = "0x1816A6620")]
    private void QuestHandover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA6 token=0x6016AA6 RVA=0x16A6620");
    }

    [Token(Token = "0x6016AA7")]
    [Address(RVA = "0x16A66E0", Offset = "0x16A50E0", VA = "0x1816A66E0")]
    [AsyncStateMachine(typeof(_003CQuestHandover_003Ed__11))]
    private Task QuestHandover(Quest selectedQuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA7 token=0x6016AA7 RVA=0x16A66E0");
    }

    [Token(Token = "0x6016AA8")]
    [Address(RVA = "0x16A6900", Offset = "0x16A5300", VA = "0x1816A6900", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA8 token=0x6016AA8 RVA=0x16A6900");
    }

    [Token(Token = "0x6016AA9")]
    [Address(RVA = "0x16A6B00", Offset = "0x16A5500", VA = "0x1816A6B00")]
    public QuestObjectiveView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA9 token=0x6016AA9 RVA=0x16A6B00");
    }

    [Token(Token = "0x6016AAA")]
    [Address(RVA = "0x16A6B40", Offset = "0x16A5540", VA = "0x1816A6B40")]
    [CompilerGenerated]
    private void _003CCreateViewList_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AAA token=0x6016AAA RVA=0x16A6B40");
    }

    [Token(Token = "0x6016AAB")]
    [Address(RVA = "0x16A6E20", Offset = "0x16A5820", VA = "0x1816A6E20")]
    [CompilerGenerated]
    private void _003CCreateViewList_003Eb__8_1(Condition item, QuestObjectiveView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AAB token=0x6016AAB RVA=0x16A6E20");
    }
}
