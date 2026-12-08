// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C30")]
public sealed class QuestItemsUnloadWindow : BaseMessageWindow
{
    [Token(Token = "0x2003C31")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4013772")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestItemsUnloadWindow _003C_003E4__this;

        [Token(Token = "0x4013773")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Item item;

        [Token(Token = "0x4013774")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestItemRow view;

        [Token(Token = "0x6016E4E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E4E token=0x6016E4E RVA=0x6C2000");
        }

        [Token(Token = "0x6016E4F")]
        [Address(RVA = "0x173C720", Offset = "0x173B120", VA = "0x18173C720")]
        internal void _003CTryCreateQuestItemView_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E4F token=0x6016E4F RVA=0x173C720");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C32")]
    [CompilerGenerated]
    private struct _003CMoveOut_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4013775")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013776")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013777")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public KeyValuePair<Item, QuestItemRow> pair;

        [Token(Token = "0x4013778")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public QuestItemsUnloadWindow _003C_003E4__this;

        [Token(Token = "0x4013779")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private QuestItemRow _003Cview_003E5__2;

        [Token(Token = "0x401377A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x401377B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6016E50")]
        [Address(RVA = "0x173C830", Offset = "0x173B230", VA = "0x18173C830", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E50 token=0x6016E50 RVA=0x173C830");
        }

        [Token(Token = "0x6016E51")]
        [Address(RVA = "0x173D340", Offset = "0x173BD40", VA = "0x18173D340", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E51 token=0x6016E51 RVA=0x173D340");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C33")]
    [CompilerGenerated]
    private struct _003CMoveOutAll_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x401377C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401377D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401377E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestItemsUnloadWindow _003C_003E4__this;

        [Token(Token = "0x401377F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private KeyValuePair<Item, QuestItemRow>[] _003C_003E7__wrap1;

        [Token(Token = "0x4013780")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x4013781")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016E52")]
        [Address(RVA = "0x173D3A0", Offset = "0x173BDA0", VA = "0x18173D3A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E52 token=0x6016E52 RVA=0x173D3A0");
        }

        [Token(Token = "0x6016E53")]
        [Address(RVA = "0x173D7D0", Offset = "0x173C1D0", VA = "0x18173D7D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E53 token=0x6016E53 RVA=0x173D7D0");
        }
    }

    [Token(Token = "0x401376C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private QuestItemRow _questItemRowOriginal;

    [Token(Token = "0x401376D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Transform _container;

    [Token(Token = "0x401376E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private DefaultUIButton _moveOutAll;

    [Token(Token = "0x401376F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Dictionary<Item, QuestItemRow> _questItems;

    [Token(Token = "0x4013770")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4013771")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Dictionary<string, Quest> _questsBuffer;

    [Token(Token = "0x6016E44")]
    [Address(RVA = "0x173AC70", Offset = "0x1739670", VA = "0x18173AC70")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E44 token=0x6016E44 RVA=0x173AC70");
    }

    [Token(Token = "0x6016E45")]
    [Address(RVA = "0x173AD20", Offset = "0x1739720", VA = "0x18173AD20")]
    public bool TryShow(
        InventoryController inventoryController,
        QuestController questController,
        Profile profile,
        out DialogWindowContext context
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E45 token=0x6016E45 RVA=0x173AD20");
    }

    [Token(Token = "0x6016E46")]
    [Address(RVA = "0x173AE70", Offset = "0x1739870", VA = "0x18173AE70")]
    public DialogWindowContext Show(InventoryController inventoryController, QuestController questController, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E46 token=0x6016E46 RVA=0x173AE70");
    }

    [Token(Token = "0x6016E47")]
    [Address(RVA = "0x173B220", Offset = "0x1739C20", VA = "0x18173B220")]
    private Dictionary<string, Quest> CreateQuestItemsMap(QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E47 token=0x6016E47 RVA=0x173B220");
    }

    [Token(Token = "0x6016E48")]
    [Address(RVA = "0x173B870", Offset = "0x173A270", VA = "0x18173B870")]
    private bool TryCreateQuestItemView(Quest targetQuest, Item item, out QuestItemRow questItemRow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E48 token=0x6016E48 RVA=0x173B870");
    }

    [Token(Token = "0x6016E49")]
    [Address(RVA = "0x173BC10", Offset = "0x173A610", VA = "0x18173BC10")]
    [AsyncStateMachine(typeof(_003CMoveOutAll_003Ed__11))]
    private Task MoveOutAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E49 token=0x6016E49 RVA=0x173BC10");
    }

    [Token(Token = "0x6016E4A")]
    [Address(RVA = "0x173BDC0", Offset = "0x173A7C0", VA = "0x18173BDC0")]
    [AsyncStateMachine(typeof(_003CMoveOut_003Ed__12))]
    private Task MoveOut(KeyValuePair<Item, QuestItemRow> pair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E4A token=0x6016E4A RVA=0x173BDC0");
    }

    [Token(Token = "0x6016E4B")]
    [Address(RVA = "0x173BFE0", Offset = "0x173A9E0", VA = "0x18173BFE0")]
    private void Clean()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E4B token=0x6016E4B RVA=0x173BFE0");
    }

    [Token(Token = "0x6016E4C")]
    [Address(RVA = "0x173C340", Offset = "0x173AD40", VA = "0x18173C340")]
    public QuestItemsUnloadWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E4C token=0x6016E4C RVA=0x173C340");
    }

    [Token(Token = "0x6016E4D")]
    [Address(RVA = "0x173C4E0", Offset = "0x173AEE0", VA = "0x18173C4E0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__6_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E4D token=0x6016E4D RVA=0x173C4E0");
    }
}
