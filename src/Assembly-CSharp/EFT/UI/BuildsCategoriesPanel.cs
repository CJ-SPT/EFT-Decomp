// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.HandBook;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CB1")]
public sealed class BuildsCategoriesPanel : BrowseCategoriesPanel
{
    [Token(Token = "0x2003CB2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x401398E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BuildsCategoriesPanel _003C_003E4__this;

        [Token(Token = "0x401398F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EViewListType viewListType;

        [Token(Token = "0x4013990")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public EWindowType windowType;

        [Token(Token = "0x4013991")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<NodeBaseView, string> onConfirmedSelection;

        [Token(Token = "0x4013992")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string initialNodeId;

        [Token(Token = "0x601711B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601711B token=0x601711B RVA=0x6C2000");
        }

        [Token(Token = "0x601711C")]
        [Address(RVA = "0x16C92D0", Offset = "0x16C7CD0", VA = "0x1816C92D0")]
        internal CombinedView _003CShow_003Eb__0(HandbookNode arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601711C token=0x601711C RVA=0x16C92D0");
        }

        [Token(Token = "0x601711D")]
        [Address(RVA = "0x8BE800", Offset = "0x8BD200", VA = "0x1808BE800")]
        internal Transform _003CShow_003Eb__1(HandbookNode arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601711D token=0x601711D RVA=0x8BE800");
        }

        [Token(Token = "0x601711E")]
        [Address(RVA = "0x175E780", Offset = "0x175D180", VA = "0x18175E780")]
        internal void _003CShow_003Eb__2(HandbookNode node, CombinedView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601711E token=0x601711E RVA=0x175E780");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003CB3")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x4013993")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013994")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013995")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BuildsCategoriesPanel _003C_003E4__this;

        [Token(Token = "0x4013996")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EViewListType viewListType;

        [Token(Token = "0x4013997")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public EWindowType windowType;

        [Token(Token = "0x4013998")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action<NodeBaseView, string> onConfirmedSelection;

        [Token(Token = "0x4013999")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string initialNodeId;

        [Token(Token = "0x401399A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public RagFair ragfair;

        [Token(Token = "0x401399B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Handbook handbook;

        [Token(Token = "0x401399C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public HandbookNodes nodes;

        [Token(Token = "0x401399D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public HandbookNodes filteredNodes;

        [Token(Token = "0x401399E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public SimpleContextMenu contextMenu;

        [Token(Token = "0x401399F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public Action<NodeBaseView, string> onSelection;

        [Token(Token = "0x40139A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601711F")]
        [Address(RVA = "0x175EB20", Offset = "0x175D520", VA = "0x18175EB20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601711F token=0x601711F RVA=0x175EB20");
        }

        [Token(Token = "0x6017120")]
        [Address(RVA = "0x175F1F0", Offset = "0x175DBF0", VA = "0x18175F1F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017120 token=0x6017120 RVA=0x175F1F0");
        }
    }

    [Token(Token = "0x401398D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private ScrollRectNoDrag _scrollRect;

    [Token(Token = "0x6017119")]
    [Address(RVA = "0x175E300", Offset = "0x175CD00", VA = "0x18175E300")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__1))]
    public Task Show(
        RagFair ragfair,
        Handbook handbook,
        HandbookNodes nodes,
        HandbookNodes filteredNodes,
        [CanBeNull] SimpleContextMenu contextMenu,
        EViewListType viewListType,
        EWindowType windowType,
        [CanBeNull] string initialNodeId,
        Action<NodeBaseView, string> onSelection,
        Action<NodeBaseView, string> onConfirmedSelection
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017119 token=0x6017119 RVA=0x175E300");
    }

    [Token(Token = "0x601711A")]
    [Address(RVA = "0x11C5850", Offset = "0x11C4250", VA = "0x1811C5850")]
    public BuildsCategoriesPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601711A token=0x601711A RVA=0x11C5850");
    }
}
