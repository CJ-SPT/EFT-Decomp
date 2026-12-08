// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.UI;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HandBook;

[Token(Token = "0x20031E8")]
public sealed class HandbookCategoriesPanel : BrowseCategoriesPanel
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031E9")]
    [CompilerGenerated]
    private struct _003C_003CAwake_003Eb__2_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x401027F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010280")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010281")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HandbookCategoriesPanel _003C_003E4__this;

        [Token(Token = "0x4010282")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string arg;

        [Token(Token = "0x4010283")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012ED7")]
        [Address(RVA = "0x11C5E50", Offset = "0x11C4850", VA = "0x1811C5E50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED7 token=0x6012ED7 RVA=0x11C5E50");
        }

        [Token(Token = "0x6012ED8")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED8 token=0x6012ED8 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031EA")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x4010284")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010285")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010286")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HandbookCategoriesPanel _003C_003E4__this;

        [Token(Token = "0x4010287")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RagFair ragfair;

        [Token(Token = "0x4010288")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Handbook handbook;

        [Token(Token = "0x4010289")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public HandbookNodes nodes;

        [Token(Token = "0x401028A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public HandbookNodes filteredNodes;

        [Token(Token = "0x401028B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ItemUiContext itemUiContext;

        [Token(Token = "0x401028C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Action<NodeBaseView, string> onSelection;

        [Token(Token = "0x401028D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Profile profile;

        [Token(Token = "0x6012ED9")]
        [Address(RVA = "0x11C6090", Offset = "0x11C4A90", VA = "0x1811C6090", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED9 token=0x6012ED9 RVA=0x11C6090");
        }

        [Token(Token = "0x6012EDA")]
        [Address(RVA = "0x11C6470", Offset = "0x11C4E70", VA = "0x1811C6470", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EDA token=0x6012EDA RVA=0x11C6470");
        }
    }

    [Token(Token = "0x401027D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private EntitiesPanel _entitiesPanel;

    [Token(Token = "0x401027E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    protected CombinedView WishlistCombinedCategoryView;

    [Token(Token = "0x6012ECB")]
    [Address(RVA = "0x11C4F60", Offset = "0x11C3960", VA = "0x1811C4F60", Slot = "21")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ECB token=0x6012ECB RVA=0x11C4F60");
    }

    [Token(Token = "0x6012ECC")]
    [Address(RVA = "0x11C5020", Offset = "0x11C3A20", VA = "0x1811C5020")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__3))]
    public Task Show(
        RagFair ragfair,
        Handbook handbook,
        HandbookNodes nodes,
        HandbookNodes filteredNodes,
        ItemUiContext itemUiContext,
        Action<NodeBaseView, string> onSelection,
        Profile profile
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ECC token=0x6012ECC RVA=0x11C5020");
    }

    [Token(Token = "0x6012ECD")]
    [Address(RVA = "0x11C5430", Offset = "0x11C3E30", VA = "0x1811C5430")]
    public void ShowNode(NodeBaseView categoryNode, string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ECD token=0x6012ECD RVA=0x11C5430");
    }

    [Token(Token = "0x6012ECE")]
    [Address(RVA = "0x11C54A0", Offset = "0x11C3EA0", VA = "0x1811C54A0")]
    public void SelectItemNode(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ECE token=0x6012ECE RVA=0x11C54A0");
    }

    [Token(Token = "0x6012ECF")]
    [Address(RVA = "0x11C54D0", Offset = "0x11C3ED0", VA = "0x1811C54D0", Slot = "22")]
    protected override void FilterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ECF token=0x6012ECF RVA=0x11C54D0");
    }

    [Token(Token = "0x6012ED0")]
    [Address(RVA = "0x11C5580", Offset = "0x11C3F80", VA = "0x1811C5580", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED0 token=0x6012ED0 RVA=0x11C5580");
    }

    [Token(Token = "0x6012ED1")]
    [Address(RVA = "0x11C55C0", Offset = "0x11C3FC0", VA = "0x1811C55C0", Slot = "23")]
    protected override bool Allowed(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED1 token=0x6012ED1 RVA=0x11C55C0");
    }

    [Token(Token = "0x6012ED2")]
    [Address(RVA = "0x11C5850", Offset = "0x11C4250", VA = "0x1811C5850")]
    public HandbookCategoriesPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED2 token=0x6012ED2 RVA=0x11C5850");
    }

    [Token(Token = "0x6012ED3")]
    [Address(RVA = "0x11C5860", Offset = "0x11C4260", VA = "0x1811C5860")]
    [AsyncStateMachine(typeof(_003C_003CAwake_003Eb__2_0_003Ed))]
    [CompilerGenerated]
    private void _003CAwake_003Eb__2_0(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED3 token=0x6012ED3 RVA=0x11C5860");
    }

    [Token(Token = "0x6012ED4")]
    [Address(RVA = "0x11C5A80", Offset = "0x11C4480", VA = "0x1811C5A80")]
    [CompilerGenerated]
    private CombinedView _003CShow_003Eg__GetCombinedView_007C3_0(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED4 token=0x6012ED4 RVA=0x11C5A80");
    }

    [Token(Token = "0x6012ED5")]
    [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
    [CompilerGenerated]
    private Transform _003CShow_003Eb__3_1(HandbookNode arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED5 token=0x6012ED5 RVA=0x702D60");
    }

    [Token(Token = "0x6012ED6")]
    [Address(RVA = "0x11C5B80", Offset = "0x11C4580", VA = "0x1811C5B80")]
    [CompilerGenerated]
    private void _003CShow_003Eb__3_2(HandbookNode item, CombinedView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ED6 token=0x6012ED6 RVA=0x11C5B80");
    }
}
