// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200390A")]
[UsedImplicitly]
public sealed class SortingTableWindow : Window<SortingTableWindow.SortingTableWindowContext>
{
    [Token(Token = "0x200390B")]
    public sealed class SortingTableWindowContext : WindowContext
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200390C")]
        [CompilerGenerated]
        private struct _003CTryClose_003Ed__3 : IAsyncStateMachine
        {
            [Token(Token = "0x40125A5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40125A6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x40125A7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public SortingTableWindowContext _003C_003E4__this;

            [Token(Token = "0x40125A8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6015D45")]
            [Address(RVA = "0x1565B60", Offset = "0x1564560", VA = "0x181565B60", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D45 token=0x6015D45 RVA=0x1565B60");
            }

            [Token(Token = "0x6015D46")]
            [Address(RVA = "0x1565EE0", Offset = "0x15648E0", VA = "0x181565EE0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D46 token=0x6015D46 RVA=0x1565EE0");
            }
        }

        [Token(Token = "0x40125A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private SortingTableWindow _sortingTable;

        [Token(Token = "0x6015D41")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SortingTableWindowContext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D41 token=0x6015D41 RVA=0x6C2000");
        }

        [Token(Token = "0x6015D42")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        public SortingTableWindowContext(SortingTableWindow sortingTable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D42 token=0x6015D42 RVA=0x710A20");
        }

        [Token(Token = "0x6015D43")]
        [Address(RVA = "0x15657F0", Offset = "0x15641F0", VA = "0x1815657F0")]
        [AsyncStateMachine(typeof(_003CTryClose_003Ed__3))]
        public Task<bool> TryClose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D43 token=0x6015D43 RVA=0x15657F0");
        }

        [Token(Token = "0x6015D44")]
        [Address(RVA = "0x1565970", Offset = "0x1564370", VA = "0x181565970")]
        public void CloseForced()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D44 token=0x6015D44 RVA=0x1565970");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200390D")]
    [CompilerGenerated]
    private struct _003C_003CTryClose_003Eg__TryCloseAsync_007C20_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x40125A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40125AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x40125AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SortingTableWindow _003C_003E4__this;

        [Token(Token = "0x40125AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6015D47")]
        [Address(RVA = "0x1565F50", Offset = "0x1564950", VA = "0x181565F50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D47 token=0x6015D47 RVA=0x1565F50");
        }

        [Token(Token = "0x6015D48")]
        [Address(RVA = "0x1566490", Offset = "0x1564E90", VA = "0x181566490", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D48 token=0x6015D48 RVA=0x1566490");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200390E")]
    [CompilerGenerated]
    private struct _003CTryToRemoveAllFromSortingTable_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x40125AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40125AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x40125AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SortingTableWindow _003C_003E4__this;

        [Token(Token = "0x40125B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015D49")]
        [Address(RVA = "0x1566500", Offset = "0x1564F00", VA = "0x181566500", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D49 token=0x6015D49 RVA=0x1566500");
        }

        [Token(Token = "0x6015D4A")]
        [Address(RVA = "0x15668B0", Offset = "0x15652B0", VA = "0x1815668B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D4A token=0x6015D4A RVA=0x15668B0");
        }
    }

    [Token(Token = "0x4012597")]
    private const string SELL_ITEMS_CONFIRMATION_MESSAGE = "SortingTable/SellFromSortingTableConfirmation{0}";

    [Token(Token = "0x4012598")]
    public const string MOVE_FROM_SORTING_TABLE_ERROR = "SortingTable/TransferFromSortingTableError";

    [Token(Token = "0x4012599")]
    private const int DEFAULT_DIMENSION_SIZE = 7;

    [Token(Token = "0x401259A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GridView _grid;

    [Token(Token = "0x401259B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Button _sellAllButton;

    [Token(Token = "0x401259C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CanvasGroup _sellButtonCanvasGroup;

    [Token(Token = "0x401259D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _blockScreen;

    [Token(Token = "0x401259E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private SortingTable _sortingTable;

    [Token(Token = "0x401259F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private BackEndInventoryController _inventoryController;

    [Token(Token = "0x40125A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private ItemUiContext _uiContext;

    [Token(Token = "0x40125A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private ItemContext _itemContext;

    [Token(Token = "0x40125A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private bool _preparingToClose;

    [Token(Token = "0x40125A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private Task<bool> _closingTask;

    [Token(Token = "0x1700389C")]
    protected override bool ShowOnTop
    {
        [Token(Token = "0x6015D34")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "35")]
        get
        {
            // Reimplemented token=0x06015D34 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6015D35")]
    [Address(RVA = "0x1564B50", Offset = "0x1563550", VA = "0x181564B50")]
    public SortingTableWindowContext Show(
        ItemContext itemContext,
        SortingTable sortingTable,
        BackEndInventoryController inventoryController,
        ItemUiContext uiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D35 token=0x6015D35 RVA=0x1564B50");
    }

    [Token(Token = "0x6015D36")]
    [Address(RVA = "0x1564E80", Offset = "0x1563880", VA = "0x181564E80")]
    private void ShowGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D36 token=0x6015D36 RVA=0x1564E80");
    }

    [Token(Token = "0x6015D37")]
    [Address(RVA = "0x1564F50", Offset = "0x1563950", VA = "0x181564F50")]
    [AsyncStateMachine(typeof(_003CTryToRemoveAllFromSortingTable_003Ed__18))]
    private Task<bool> TryToRemoveAllFromSortingTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D37 token=0x6015D37 RVA=0x1564F50");
    }

    [Token(Token = "0x6015D38")]
    [Address(RVA = "0x15650D0", Offset = "0x1563AD0", VA = "0x1815650D0")]
    [UsedImplicitly]
    private void OnRectTransformDimensionsChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D38 token=0x6015D38 RVA=0x15650D0");
    }

    [Token(Token = "0x6015D39")]
    [Address(RVA = "0x1565110", Offset = "0x1563B10", VA = "0x181565110")]
    private Task<bool> TryClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D39 token=0x6015D39 RVA=0x1565110");
    }

    [Token(Token = "0x6015D3A")]
    [Address(RVA = "0x1565350", Offset = "0x1563D50", VA = "0x181565350", Slot = "38")]
    protected override SortingTableWindowContext CreateContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D3A token=0x6015D3A RVA=0x1565350");
    }

    [Token(Token = "0x6015D3B")]
    [Address(RVA = "0x15653E0", Offset = "0x1563DE0", VA = "0x1815653E0")]
    private void CloseForced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D3B token=0x6015D3B RVA=0x15653E0");
    }

    [Token(Token = "0x6015D3C")]
    [Address(RVA = "0x15654A0", Offset = "0x1563EA0", VA = "0x1815654A0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D3C token=0x6015D3C RVA=0x15654A0");
    }

    [Token(Token = "0x6015D3D")]
    [Address(RVA = "0x1565550", Offset = "0x1563F50", VA = "0x181565550")]
    public SortingTableWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D3D token=0x6015D3D RVA=0x1565550");
    }

    [Token(Token = "0x6015D3E")]
    [Address(RVA = "0x1565590", Offset = "0x1563F90", VA = "0x181565590")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D3E token=0x6015D3E RVA=0x1565590");
    }

    [Token(Token = "0x6015D3F")]
    [Address(RVA = "0x1565630", Offset = "0x1564030", VA = "0x181565630")]
    [AsyncStateMachine(typeof(_003C_003CTryClose_003Eg__TryCloseAsync_007C20_0_003Ed))]
    [CompilerGenerated]
    private Task<bool> _003CTryClose_003Eg__TryCloseAsync_007C20_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D3F token=0x6015D3F RVA=0x1565630");
    }

    [Token(Token = "0x6015D40")]
    [Address(RVA = "0x15657B0", Offset = "0x15641B0", VA = "0x1815657B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private void _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D40 token=0x6015D40 RVA=0x15657B0");
    }
}
