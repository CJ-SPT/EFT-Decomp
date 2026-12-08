// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A8D")]
public sealed class SimpleStashPanel : UIInputNode, SelectableItemContext.ISelectionContext, IDisposable
{
    [Token(Token = "0x2003A8E")]
    public enum EStashSearchAvailability
    {
        [Token(Token = "0x4012E78")]
        Unavailable,

        [Token(Token = "0x4012E79")]
        StashOnly,

        [Token(Token = "0x4012E7A")]
        All,
    }

    [Token(Token = "0x2003A8F")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4012E7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__CloseTooltip;
    }

    [Serializable]
    [Token(Token = "0x2003A90")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012E7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012E7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__34_0;

        [Token(Token = "0x4012E7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__35_1;

        [Token(Token = "0x60165B3")]
        [Address(RVA = "0x163FEA0", Offset = "0x163E8A0", VA = "0x18163FEA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B3 token=0x60165B3 RVA=0x163FEA0");
        }

        [Token(Token = "0x60165B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B4 token=0x60165B4 RVA=0x6C2000");
        }

        [Token(Token = "0x60165B5")]
        [Address(RVA = "0x163FF40", Offset = "0x163E940", VA = "0x18163FF40")]
        internal void _003CSetupExternalObtainButton_003Eb__34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B5 token=0x60165B5 RVA=0x163FF40");
        }

        [Token(Token = "0x60165B6")]
        [Address(RVA = "0x163FFB0", Offset = "0x163E9B0", VA = "0x18163FFB0")]
        internal void _003CSetupLinesCountButton_003Eb__35_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B6 token=0x60165B6 RVA=0x163FFB0");
        }
    }

    [Token(Token = "0x2003A91")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x4012E7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int availableLinesCount;

        [Token(Token = "0x60165B7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B7 token=0x60165B7 RVA=0x6C2000");
        }

        [Token(Token = "0x60165B8")]
        [Address(RVA = "0x1640020", Offset = "0x163EA20", VA = "0x181640020")]
        internal void _003CSetupExternalObtainButton_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B8 token=0x60165B8 RVA=0x1640020");
        }
    }

    [Token(Token = "0x2003A92")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x4012E80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int availableLinesCount;

        [Token(Token = "0x60165B9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B9 token=0x60165B9 RVA=0x6C2000");
        }

        [Token(Token = "0x60165BA")]
        [Address(RVA = "0x1640070", Offset = "0x163EA70", VA = "0x181640070")]
        internal void _003CSetupLinesCountButton_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165BA token=0x60165BA RVA=0x1640070");
        }
    }

    [Token(Token = "0x2003A93")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass41_0
    {
        [Token(Token = "0x4012E81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public WindowContext searchWindowContext;

        [Token(Token = "0x4012E82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SimpleStashPanel _003C_003E4__this;

        [Token(Token = "0x60165BB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass41_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165BB token=0x60165BB RVA=0x6C2000");
        }

        [Token(Token = "0x60165BC")]
        [Address(RVA = "0x16400C0", Offset = "0x163EAC0", VA = "0x1816400C0")]
        internal void _003CSearchHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165BC token=0x60165BC RVA=0x16400C0");
        }

        [Token(Token = "0x60165BD")]
        [Address(RVA = "0x1640160", Offset = "0x163EB60", VA = "0x181640160")]
        internal void _003CSearchHandler_003Eg__SearchCloseHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165BD token=0x60165BD RVA=0x1640160");
        }
    }

    [Token(Token = "0x2003A94")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x4012E83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SortingTableWindow.SortingTableWindowContext sortingTableContext;

        [Token(Token = "0x4012E84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SimpleStashPanel _003C_003E4__this;

        [Token(Token = "0x60165BE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165BE token=0x60165BE RVA=0x6C2000");
        }

        [Token(Token = "0x60165BF")]
        [Address(RVA = "0x1640190", Offset = "0x163EB90", VA = "0x181640190")]
        internal void _003CShowSortingTable_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165BF token=0x60165BF RVA=0x1640190");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A95")]
    [CompilerGenerated]
    private struct _003CTryClose_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x4012E85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012E86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4012E87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SimpleStashPanel _003C_003E4__this;

        [Token(Token = "0x4012E88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60165C0")]
        [Address(RVA = "0x1640230", Offset = "0x163EC30", VA = "0x181640230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165C0 token=0x60165C0 RVA=0x1640230");
        }

        [Token(Token = "0x60165C1")]
        [Address(RVA = "0x16404B0", Offset = "0x163EEB0", VA = "0x1816404B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165C1 token=0x60165C1 RVA=0x16404B0");
        }
    }

    [Token(Token = "0x4012E58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _header;

    [Token(Token = "0x4012E59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SearchableItemView _simplePanel;

    [Token(Token = "0x4012E5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _simpleGridName;

    [Token(Token = "0x4012E5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private FilterPanel _filterPanel;

    [Token(Token = "0x4012E5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DisplayMoneyPanel _moneyCountPanel;

    [Token(Token = "0x4012E5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _containerNamePanel;

    [Token(Token = "0x4012E5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _containerName;

    [Token(Token = "0x4012E5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private List<GameObject> _lobbyOnlyElements;

    [Token(Token = "0x4012E60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GridSortPanel _gridSortPanel;

    [Token(Token = "0x4012E61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ToggleEFT _sortingTableTab;

    [Token(Token = "0x4012E62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private ToggleEFT _searchTab;

    [Token(Token = "0x4012E63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private ScrollRect _stashScroll;

    [Token(Token = "0x4012E64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private DefaultUiButtonNewStyle _externalObtainButton;

    [Token(Token = "0x4012E65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private ToggleButton _pinModeButton;

    [Token(Token = "0x4012E66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private ToggleButton _lockModeButton;

    [Token(Token = "0x4012E67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private ToggleButton _priorityButton;

    [Token(Token = "0x4012E68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private DefaultUiButtonNewStyle _linesCountButton;

    [Token(Token = "0x4012E69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private StashMoneyController _stashMoneyController;

    [Token(Token = "0x4012E6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4012E6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private CompoundItem _item;

    [Token(Token = "0x4012E6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private InventorySelectableItemContext _itemContext;

    [Token(Token = "0x4012E6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4012E6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private InventoryController _leftSideInventoryController;

    [Token(Token = "0x4012E6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private bool _lobbyMode;

    [Token(Token = "0x4012E70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private SortingTable _sortingTable;

    [Token(Token = "0x4012E71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private EStashSearchAvailability _searchAvailability;

    [Token(Token = "0x4012E72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    private EItemPinLockState _pinLockSelectionMode;

    [Token(Token = "0x4012E73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private readonly CompositeDisposable _searchUnsubscriber;

    [Token(Token = "0x4012E74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private readonly CompositeDisposable _sortingTableUnsubscriber;

    [Token(Token = "0x4012E75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private SortingTableWindow.SortingTableWindowContext _sortingTableContext;

    [Token(Token = "0x4012E76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x17003994")]
    private bool IsShopAccessBlocked
    {
        [Token(Token = "0x6016592")]
        [Address(RVA = "0x163B280", Offset = "0x1639C80", VA = "0x18163B280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016592 token=0x6016592 RVA=0x163B280"); }
    }

    [Token(Token = "0x1400047B")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x60165A4")]
        [Address(RVA = "0x163F310", Offset = "0x163DD10", VA = "0x18163F310", Slot = "24")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A4 token=0x60165A4 RVA=0x163F310"); }
        [Token(Token = "0x60165A5")]
        [Address(RVA = "0x163F430", Offset = "0x163DE30", VA = "0x18163F430", Slot = "25")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A5 token=0x60165A5 RVA=0x163F430"); }
    }

    [Token(Token = "0x6016593")]
    [Address(RVA = "0x163B2A0", Offset = "0x1639CA0", VA = "0x18163B2A0")]
    public void Show(
        CompoundItem item,
        InventoryController inventoryController,
        ItemContext itemContext,
        SortingTable sortingTable,
        EStashSearchAvailability searchAvailability,
        [Optional] InventoryController leftSideInventoryController,
        [Optional] [MetadataOffset(Offset = "0x111963")] ItemsPanel.EItemsTab tab
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016593 token=0x6016593 RVA=0x163B2A0");
    }

    [Token(Token = "0x6016594")]
    [Address(RVA = "0x163C740", Offset = "0x163B140", VA = "0x18163C740")]
    private void SetupExternalObtainButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016594 token=0x6016594 RVA=0x163C740");
    }

    [Token(Token = "0x6016595")]
    [Address(RVA = "0x163CD40", Offset = "0x163B740", VA = "0x18163CD40")]
    private void SetupLinesCountButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016595 token=0x6016595 RVA=0x163CD40");
    }

    [Token(Token = "0x6016596")]
    [Address(RVA = "0x163D380", Offset = "0x163BD80", VA = "0x18163D380")]
    private void ExternalObtainButtonClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016596 token=0x6016596 RVA=0x163D380");
    }

    [Token(Token = "0x6016597")]
    [Address(RVA = "0x163D490", Offset = "0x163BE90", VA = "0x18163D490")]
    private void PriorityGridWindowStateChanged(GridWindowContext gridWindow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016597 token=0x6016597 RVA=0x163D490");
    }

    [Token(Token = "0x6016598")]
    [Address(RVA = "0x163D5D0", Offset = "0x163BFD0", VA = "0x18163D5D0")]
    private void ChangePriority(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016598 token=0x6016598 RVA=0x163D5D0");
    }

    [Token(Token = "0x6016599")]
    [Address(RVA = "0x163D610", Offset = "0x163C010", VA = "0x18163D610")]
    private void TogglePinLockMode(EItemPinLockState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016599 token=0x6016599 RVA=0x163D610");
    }

    [Token(Token = "0x601659A")]
    [Address(RVA = "0x163D980", Offset = "0x163C380", VA = "0x18163D980")]
    private void InitSearch(ItemsPanel.EItemsTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601659A token=0x601659A RVA=0x163D980");
    }

    [Token(Token = "0x601659B")]
    [Address(RVA = "0x163DD60", Offset = "0x163C760", VA = "0x18163DD60")]
    private void SearchHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601659B token=0x601659B RVA=0x163DD60");
    }

    [Token(Token = "0x601659C")]
    [Address(RVA = "0x163E080", Offset = "0x163CA80", VA = "0x18163E080")]
    private void InitSorting(ItemsPanel.EItemsTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601659C token=0x601659C RVA=0x163E080");
    }

    [Token(Token = "0x601659D")]
    [Address(RVA = "0x163E1C0", Offset = "0x163CBC0", VA = "0x18163E1C0")]
    private void InitSortingTable(ItemsPanel.EItemsTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601659D token=0x601659D RVA=0x163E1C0");
    }

    [Token(Token = "0x601659E")]
    [Address(RVA = "0x163E650", Offset = "0x163D050", VA = "0x18163E650")]
    private void SetLobbyOnlyElementsStatus(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601659E token=0x601659E RVA=0x163E650");
    }

    [Token(Token = "0x601659F")]
    [Address(RVA = "0x163E840", Offset = "0x163D240", VA = "0x18163E840")]
    private void SortingTableTabSelectionChangedHandler(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601659F token=0x601659F RVA=0x163E840");
    }

    [Token(Token = "0x60165A0")]
    [Address(RVA = "0x163E920", Offset = "0x163D320", VA = "0x18163E920")]
    private void ShowSortingTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A0 token=0x60165A0 RVA=0x163E920");
    }

    [Token(Token = "0x60165A1")]
    [Address(RVA = "0x163ED50", Offset = "0x163D750", VA = "0x18163ED50")]
    private void SortingTableCloseHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A1 token=0x60165A1 RVA=0x163ED50");
    }

    [Token(Token = "0x60165A2")]
    [Address(RVA = "0x163EE70", Offset = "0x163D870", VA = "0x18163EE70")]
    private void CloseSortingTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A2 token=0x60165A2 RVA=0x163EE70");
    }

    [Token(Token = "0x60165A3")]
    [Address(RVA = "0x163EF30", Offset = "0x163D930", VA = "0x18163EF30", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A3 token=0x60165A3 RVA=0x163EF30");
    }

    [Token(Token = "0x60165A6")]
    [Address(RVA = "0x163F550", Offset = "0x163DF50", VA = "0x18163F550", Slot = "26")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
        ItemContext context,
        out string tooltip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A6 token=0x60165A6 RVA=0x163F550");
    }

    [Token(Token = "0x60165A7")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "27")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A7 token=0x60165A7 RVA=0x6C3680");
    }

    [Token(Token = "0x60165A8")]
    [Address(RVA = "0x163F640", Offset = "0x163E040", VA = "0x18163F640", Slot = "28")]
    private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A8 token=0x60165A8 RVA=0x163F640");
    }

    [Token(Token = "0x60165A9")]
    [Address(RVA = "0x163F770", Offset = "0x163E170", VA = "0x18163F770", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165A9 token=0x60165A9 RVA=0x163F770");
    }

    [Token(Token = "0x60165AA")]
    [Address(RVA = "0x163F970", Offset = "0x163E370", VA = "0x18163F970")]
    [AsyncStateMachine(typeof(_003CTryClose_003Ed__57))]
    public Task<bool> TryClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165AA token=0x60165AA RVA=0x163F970");
    }

    [Token(Token = "0x60165AB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165AB token=0x60165AB RVA=0x6C2000");
    }

    [Token(Token = "0x60165AC")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165AC token=0x60165AC RVA=0x6C36F0");
    }

    [Token(Token = "0x60165AD")]
    [Address(RVA = "0x1544870", Offset = "0x1543270", VA = "0x181544870", Slot = "18")]
    private void System_002EIDisposable_002EDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165AD token=0x60165AD RVA=0x1544870");
    }

    [Token(Token = "0x60165AE")]
    [Address(RVA = "0x163FAF0", Offset = "0x163E4F0", VA = "0x18163FAF0")]
    public SimpleStashPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165AE token=0x60165AE RVA=0x163FAF0");
    }

    [Token(Token = "0x60165AF")]
    [Address(RVA = "0x163FCB0", Offset = "0x163E6B0", VA = "0x18163FCB0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__33_0(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165AF token=0x60165AF RVA=0x163FCB0");
    }

    [Token(Token = "0x60165B0")]
    [Address(RVA = "0x163FCD0", Offset = "0x163E6D0", VA = "0x18163FCD0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__33_1(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B0 token=0x60165B0 RVA=0x163FCD0");
    }

    [Token(Token = "0x60165B1")]
    [Address(RVA = "0x163FCF0", Offset = "0x163E6F0", VA = "0x18163FCF0")]
    [CompilerGenerated]
    private void _003CInitSortingTable_003Eb__43_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B1 token=0x60165B1 RVA=0x163FCF0");
    }

    [Token(Token = "0x60165B2")]
    [Address(RVA = "0x163FE60", Offset = "0x163E860", VA = "0x18163FE60")]
    [CompilerGenerated]
    private void _003CInitSortingTable_003Eg__OnProfileUpdate_007C43_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165B2 token=0x60165B2 RVA=0x163FE60");
    }
}
