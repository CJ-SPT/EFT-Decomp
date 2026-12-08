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
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BF8")]
public sealed class TraderDealScreen : UIInputNode
{
    [Token(Token = "0x2003BF9")]
    private sealed class TraderModeTabController : SimpleTabController
    {
        [Token(Token = "0x4013616")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly ETradeMode _tradeMode;

        [Token(Token = "0x4013617")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly TraderDealScreen _screen;

        [Token(Token = "0x6016D2D")]
        [Address(RVA = "0x7604D0", Offset = "0x75EED0", VA = "0x1807604D0")]
        public TraderModeTabController(ETradeMode tradeMode, TraderDealScreen traderDealScreen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D2D token=0x6016D2D RVA=0x7604D0");
        }

        [Token(Token = "0x6016D2E")]
        [Address(RVA = "0x16E4570", Offset = "0x16E2F70", VA = "0x1816E4570", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D2E token=0x6016D2E RVA=0x16E4570");
        }
    }

    [Token(Token = "0x2003BFA")]
    private sealed class TraderLoyaltyTabController : SimpleTabController
    {
        [Token(Token = "0x4013618")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly TraderDealScreen _screen;

        [Token(Token = "0x6016D2F")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public TraderLoyaltyTabController(TraderDealScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D2F token=0x6016D2F RVA=0x700780");
        }

        [Token(Token = "0x6016D30")]
        [Address(RVA = "0x16E4650", Offset = "0x16E3050", VA = "0x1816E4650", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D30 token=0x6016D30 RVA=0x16E4650");
        }
    }

    [Token(Token = "0x2003BFB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass52_0
    {
        [Token(Token = "0x4013619")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Profile profile;

        [Token(Token = "0x401361A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TraderDealScreen _003C_003E4__this;

        [Token(Token = "0x6016D31")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass52_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D31 token=0x6016D31 RVA=0x6C2000");
        }

        [Token(Token = "0x6016D32")]
        [Address(RVA = "0x16E4690", Offset = "0x16E3090", VA = "0x1816E4690")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D32 token=0x6016D32 RVA=0x16E4690");
        }

        [Token(Token = "0x6016D33")]
        [Address(RVA = "0x16E4730", Offset = "0x16E3130", VA = "0x1816E4730")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D33 token=0x6016D33 RVA=0x16E4730");
        }

        [Token(Token = "0x6016D34")]
        [Address(RVA = "0x16E47D0", Offset = "0x16E31D0", VA = "0x1816E47D0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D34 token=0x6016D34 RVA=0x16E47D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BFC")]
    [CompilerGenerated]
    private struct _003CInitAutoExchange_003Ed__54 : IAsyncStateMachine
    {
        [Token(Token = "0x401361B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401361C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401361D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Task<IResult> tradingRequestsAwaiter;

        [Token(Token = "0x401361E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AutoExchange autoExchange;

        [Token(Token = "0x401361F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6016D35")]
        [Address(RVA = "0x16E4B10", Offset = "0x16E3510", VA = "0x1816E4B10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D35 token=0x6016D35 RVA=0x16E4B10");
        }

        [Token(Token = "0x6016D36")]
        [Address(RVA = "0x16E4F90", Offset = "0x16E3990", VA = "0x1816E4F90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D36 token=0x6016D36 RVA=0x16E4F90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BFD")]
    [CompilerGenerated]
    private struct _003COnDealButtonClickAsync_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x4013620")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013621")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013622")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TraderDealScreen _003C_003E4__this;

        [Token(Token = "0x4013623")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private AutoExchange.AutoExchangeData _003CautoExchangeData_003E5__2;

        [Token(Token = "0x4013624")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Item _003CselectedItem_003E5__3;

        [Token(Token = "0x4013625")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4013626")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6016D37")]
        [Address(RVA = "0x16E4FF0", Offset = "0x16E39F0", VA = "0x1816E4FF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D37 token=0x6016D37 RVA=0x16E4FF0");
        }

        [Token(Token = "0x6016D38")]
        [Address(RVA = "0x16E5710", Offset = "0x16E4110", VA = "0x1816E5710", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D38 token=0x6016D38 RVA=0x16E5710");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BFE")]
    [CompilerGenerated]
    private struct _003CUpdateAssortment_003Ed__59 : IAsyncStateMachine
    {
        [Token(Token = "0x4013627")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013628")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013629")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TraderDealScreen _003C_003E4__this;

        [Token(Token = "0x401362A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x401362B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6016D39")]
        [Address(RVA = "0x16E5770", Offset = "0x16E4170", VA = "0x1816E5770", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D39 token=0x6016D39 RVA=0x16E5770");
        }

        [Token(Token = "0x6016D3A")]
        [Address(RVA = "0x16E5E90", Offset = "0x16E4890", VA = "0x1816E5E90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D3A token=0x6016D3A RVA=0x16E5E90");
        }
    }

    [Token(Token = "0x40135ED")]
    public const int DEFAULT_GRID_WIDTH = 10;

    [Token(Token = "0x40135EE")]
    public const int DEFAULT_GRID_HEIGHT = 25;

    [Token(Token = "0x40135EF")]
    private const int WHOLE_ASSORTMENT_LEVEL = 0;

    [Token(Token = "0x40135F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Tab _buyTab;

    [Token(Token = "0x40135F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Tab _sellTab;

    [Token(Token = "0x40135F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private FilterTab[] _levelTabs;

    [Token(Token = "0x40135F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private FilterTab _allItemsTab;

    [Token(Token = "0x40135F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private FilterTab _eliteLevelTab;

    [Token(Token = "0x40135F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TradingGridView _traderGridView;

    [Token(Token = "0x40135F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TradingGridView _stashGridView;

    [Token(Token = "0x40135F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private SimpleStashPanel _stashPanel;

    [Token(Token = "0x40135F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private BarterSchemePanel _barterSchemePanel;

    [Token(Token = "0x40135F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TradingTable _tradingTable;

    [Token(Token = "0x40135FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUIButton _dealButton;

    [Token(Token = "0x40135FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _traderGridLoader;

    [Token(Token = "0x40135FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _userGridLoader;

    [Token(Token = "0x40135FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _transactionLoader;

    [Token(Token = "0x40135FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TMP_Text[] _equivalentSumValue;

    [Token(Token = "0x40135FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private ScrollRect _traderScroll;

    [Token(Token = "0x4013600")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private ScrollRect _stashScroll;

    [Token(Token = "0x4013601")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private DefaultUIButton _updateAssort;

    [Token(Token = "0x4013602")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Rotator _rotate;

    [Token(Token = "0x4013603")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Trader _lastTrader;

    [Token(Token = "0x4013604")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Trader _trader;

    [Token(Token = "0x4013605")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private ETradeMode _tradeMode;

    [Token(Token = "0x4013606")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private AutoExchange _autoExchange;

    [Token(Token = "0x4013607")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private InventoryController _stashController;

    [Token(Token = "0x4013608")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private Stash _stash;

    [Token(Token = "0x4013609")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x401360A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private QuestController _questController;

    [Token(Token = "0x401360B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private TraderTabGroup _loyaltyTabs;

    [Token(Token = "0x401360C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private TabGroup _tradingTabs;

    [Token(Token = "0x401360D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private ReferenceGrid _traderGrid;

    [Token(Token = "0x401360E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private bool _traderGridPrepared;

    [Token(Token = "0x401360F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x174")]
    private int _traderContentHashSum;

    [Token(Token = "0x4013610")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private int _stashGridViewHashSum;

    [Token(Token = "0x4013611")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private TradingItemContext _traderContext;

    [Token(Token = "0x4013612")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private TradingItemContext _stashContext;

    [Token(Token = "0x4013613")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private bool _restrictExternalTradingScreens;

    [Token(Token = "0x4013614")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private readonly HashSet<string> _renderedTraderIds;

    [Token(Token = "0x4013615")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [CompilerGenerated]
    private Action<ETradeMode> m_OnTradingModeChanged;

    [Token(Token = "0x17003A14")]
    private bool ShowAllTabSelected
    {
        [Token(Token = "0x6016D03")]
        [Address(RVA = "0x16DF2E0", Offset = "0x16DDCE0", VA = "0x1816DF2E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D03 token=0x6016D03 RVA=0x16DF2E0"); }
    }

    [Token(Token = "0x17003A15")]
    private ETradeMode TradeMode
    {
        [Token(Token = "0x6016D04")]
        [Address(RVA = "0x729CF0", Offset = "0x7286F0", VA = "0x180729CF0")]
        get
        {
            // Reimplemented token=0x06016D04 nativeRVA=0x729CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tradeMode;
        }
        [Token(Token = "0x6016D05")]
        [Address(RVA = "0x16DF310", Offset = "0x16DDD10", VA = "0x1816DF310")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D05 token=0x6016D05 RVA=0x16DF310"); }
    }

    [Token(Token = "0x14000491")]
    public event Action<ETradeMode> OnTradingModeChanged
    {
        [Token(Token = "0x6016D01")]
        [Address(RVA = "0x16DF0A0", Offset = "0x16DDAA0", VA = "0x1816DF0A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D01 token=0x6016D01 RVA=0x16DF0A0"); }
        [Token(Token = "0x6016D02")]
        [Address(RVA = "0x16DF1C0", Offset = "0x16DDBC0", VA = "0x1816DF1C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D02 token=0x6016D02 RVA=0x16DF1C0"); }
    }

    [Token(Token = "0x6016D06")]
    [Address(RVA = "0x16DF340", Offset = "0x16DDD40", VA = "0x1816DF340")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D06 token=0x6016D06 RVA=0x16DF340");
    }

    [Token(Token = "0x6016D07")]
    [Address(RVA = "0x16DF5A0", Offset = "0x16DDFA0", VA = "0x1816DF5A0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D07 token=0x6016D07 RVA=0x16DF5A0");
    }

    [Token(Token = "0x6016D08")]
    [Address(RVA = "0x16DF630", Offset = "0x16DE030", VA = "0x1816DF630")]
    public void Show(
        Trader trader,
        Profile profile,
        InventoryController stashController,
        ETradeMode mode,
        ItemUiContext itemUiContext,
        QuestController questController,
        IEnumerable<Trader> traders,
        Task<IResult> tradingRequestsAwaiter,
        bool restrictActionsDuringDialog = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D08 token=0x6016D08 RVA=0x16DF630");
    }

    [Token(Token = "0x6016D09")]
    [Address(RVA = "0x16E09C0", Offset = "0x16DF3C0", VA = "0x1816E09C0")]
    public void SelectTab(ETradeMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D09 token=0x6016D09 RVA=0x16E09C0");
    }

    [Token(Token = "0x6016D0A")]
    [Address(RVA = "0x16E0A40", Offset = "0x16DF440", VA = "0x1816E0A40")]
    [AsyncStateMachine(typeof(_003CInitAutoExchange_003Ed__54))]
    private static Task InitAutoExchange(AutoExchange autoExchange, Task<IResult> tradingRequestsAwaiter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D0A token=0x6016D0A RVA=0x16E0A40");
    }

    [Token(Token = "0x6016D0B")]
    [Address(RVA = "0x16E0C40", Offset = "0x16DF640", VA = "0x1816E0C40")]
    private void OnDealButtonClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D0B token=0x6016D0B RVA=0x16E0C40");
    }

    [Token(Token = "0x6016D0C")]
    [Address(RVA = "0x16E0E90", Offset = "0x16DF890", VA = "0x1816E0E90")]
    [AsyncStateMachine(typeof(_003COnDealButtonClickAsync_003Ed__56))]
    private Task OnDealButtonClickAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D0C token=0x6016D0C RVA=0x16E0E90");
    }

    [Token(Token = "0x6016D0D")]
    [Address(RVA = "0x16E1050", Offset = "0x16DFA50", VA = "0x1816E1050")]
    private void TryShowWishlistPurchaseNotification(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D0D token=0x6016D0D RVA=0x16E1050");
    }

    [Token(Token = "0x6016D0E")]
    [Address(RVA = "0x16E12C0", Offset = "0x16DFCC0", VA = "0x1816E12C0")]
    private void UpdateAssortmentHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D0E token=0x6016D0E RVA=0x16E12C0");
    }

    [Token(Token = "0x6016D0F")]
    [Address(RVA = "0x16E1500", Offset = "0x16DFF00", VA = "0x1816E1500")]
    [AsyncStateMachine(typeof(_003CUpdateAssortment_003Ed__59))]
    private Task UpdateAssortment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D0F token=0x6016D0F RVA=0x16E1500");
    }

    [Token(Token = "0x6016D10")]
    [Address(RVA = "0x16E16B0", Offset = "0x16E00B0", VA = "0x1816E16B0")]
    private void TraderModeChanged(ETradeMode tradeMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D10 token=0x6016D10 RVA=0x16E16B0");
    }

    [Token(Token = "0x6016D11")]
    [Address(RVA = "0x16E1780", Offset = "0x16E0180", VA = "0x1816E1780")]
    private void UpdateTradeModeContexts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D11 token=0x6016D11 RVA=0x16E1780");
    }

    [Token(Token = "0x6016D12")]
    [Address(RVA = "0x16E17C0", Offset = "0x16E01C0", VA = "0x1816E17C0")]
    private void UpdateGridViews(bool force, bool raiseEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D12 token=0x6016D12 RVA=0x16E17C0");
    }

    [Token(Token = "0x6016D13")]
    [Address(RVA = "0x16E1FB0", Offset = "0x16E09B0", VA = "0x1816E1FB0")]
    private bool ShouldUpdateTraderGrid(out IReadOnlyCollection<Item> prepared)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D13 token=0x6016D13 RVA=0x16E1FB0");
    }

    [Token(Token = "0x6016D14")]
    [Address(RVA = "0x16E20E0", Offset = "0x16E0AE0", VA = "0x1816E20E0")]
    private bool ShouldUpdateStashGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D14 token=0x6016D14 RVA=0x16E20E0");
    }

    [Token(Token = "0x6016D15")]
    [Address(RVA = "0x16E2170", Offset = "0x16E0B70", VA = "0x1816E2170")]
    private void SubscribeToAssortment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D15 token=0x6016D15 RVA=0x16E2170");
    }

    [Token(Token = "0x6016D16")]
    [Address(RVA = "0x16E27D0", Offset = "0x16E11D0", VA = "0x1816E27D0")]
    private void AssortmentUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D16 token=0x6016D16 RVA=0x16E27D0");
    }

    [Token(Token = "0x6016D17")]
    [Address(RVA = "0x16E2820", Offset = "0x16E1220", VA = "0x1816E2820")]
    private void SetGridLoadingStatus(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D17 token=0x6016D17 RVA=0x16E2820");
    }

    [Token(Token = "0x6016D18")]
    [Address(RVA = "0x16E2870", Offset = "0x16E1270", VA = "0x1816E2870")]
    private void ShowAssortmentPanels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D18 token=0x6016D18 RVA=0x16E2870");
    }

    [Token(Token = "0x6016D19")]
    [Address(RVA = "0x16E29E0", Offset = "0x16E13E0", VA = "0x1816E29E0")]
    private void ManageLoyaltyFilterTabs(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D19 token=0x6016D19 RVA=0x16E29E0");
    }

    [Token(Token = "0x6016D1A")]
    [Address(RVA = "0x16E2AB0", Offset = "0x16E14B0", VA = "0x1816E2AB0")]
    private void SetFilterTabsInteractable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D1A token=0x6016D1A RVA=0x16E2AB0");
    }

    [Token(Token = "0x6016D1B")]
    [Address(RVA = "0x16E2C60", Offset = "0x16E1660", VA = "0x1816E2C60")]
    private void ShowLoyaltyLevel(bool raiseEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D1B token=0x6016D1B RVA=0x16E2C60");
    }

    [Token(Token = "0x6016D1C")]
    [Address(RVA = "0x16E2CA0", Offset = "0x16E16A0", VA = "0x1816E2CA0")]
    private IReadOnlyCollection<Item> PrepareTraderGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D1C token=0x6016D1C RVA=0x16E2CA0");
    }

    [Token(Token = "0x6016D1D")]
    [Address(RVA = "0x16E31E0", Offset = "0x16E1BE0", VA = "0x1816E31E0")]
    private void OnPriceChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D1D token=0x6016D1D RVA=0x16E31E0");
    }

    [Token(Token = "0x6016D1E")]
    [Address(RVA = "0x16E3580", Offset = "0x16E1F80", VA = "0x1816E3580")]
    private bool TryGetPurchasePrice(out ECurrencyType currency, out int amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D1E token=0x6016D1E RVA=0x16E3580");
    }

    [Token(Token = "0x6016D1F")]
    [Address(RVA = "0x16E3800", Offset = "0x16E2200", VA = "0x1816E3800")]
    private void UpdateDealButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D1F token=0x6016D1F RVA=0x16E3800");
    }

    [Token(Token = "0x6016D20")]
    [Address(RVA = "0x16E3AB0", Offset = "0x16E24B0", VA = "0x1816E3AB0")]
    private bool IsValidDeal(out bool withAutoExchange, out AutoExchange.AutoExchangeData exchangeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D20 token=0x6016D20 RVA=0x16E3AB0");
    }

    [Token(Token = "0x6016D21")]
    [Address(RVA = "0x16E3B50", Offset = "0x16E2550", VA = "0x1816E3B50")]
    private void HideAssortmentPanels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D21 token=0x6016D21 RVA=0x16E3B50");
    }

    [Token(Token = "0x6016D22")]
    [Address(RVA = "0x16E3C70", Offset = "0x16E2670", VA = "0x1816E3C70", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D22 token=0x6016D22 RVA=0x16E3C70");
    }

    [Token(Token = "0x6016D23")]
    [Address(RVA = "0x16E3CF0", Offset = "0x16E26F0", VA = "0x1816E3CF0")]
    private void ResetTraderGridScroll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D23 token=0x6016D23 RVA=0x16E3CF0");
    }

    [Token(Token = "0x6016D24")]
    [Address(RVA = "0x16E3D50", Offset = "0x16E2750", VA = "0x1816E3D50")]
    public void FullClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D24 token=0x6016D24 RVA=0x16E3D50");
    }

    [Token(Token = "0x6016D25")]
    [Address(RVA = "0x16E3F50", Offset = "0x16E2950", VA = "0x1816E3F50")]
    private static void ResetScroll(ScrollRect scroll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D25 token=0x6016D25 RVA=0x16E3F50");
    }

    [Token(Token = "0x6016D26")]
    [Address(RVA = "0x16E3FB0", Offset = "0x16E29B0", VA = "0x1816E3FB0")]
    private static int ItemsCollectionHashSum(IEnumerable<Item> items, bool ignoreStackCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D26 token=0x6016D26 RVA=0x16E3FB0");
    }

    [Token(Token = "0x6016D27")]
    [Address(RVA = "0x16E4220", Offset = "0x16E2C20", VA = "0x1816E4220")]
    public static string FormatPrice(int amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D27 token=0x6016D27 RVA=0x16E4220");
    }

    [Token(Token = "0x6016D28")]
    [Address(RVA = "0x16E42F0", Offset = "0x16E2CF0", VA = "0x1816E42F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D28 token=0x6016D28 RVA=0x16E42F0");
    }

    [Token(Token = "0x6016D29")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D29 token=0x6016D29 RVA=0x6C2000");
    }

    [Token(Token = "0x6016D2A")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D2A token=0x6016D2A RVA=0x6C36F0");
    }

    [Token(Token = "0x6016D2B")]
    [Address(RVA = "0x16E4330", Offset = "0x16E2D30", VA = "0x1816E4330")]
    public TraderDealScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D2B token=0x6016D2B RVA=0x16E4330");
    }

    [Token(Token = "0x6016D2C")]
    [Address(RVA = "0x16E4400", Offset = "0x16E2E00", VA = "0x1816E4400")]
    [CompilerGenerated]
    private void _003CSubscribeToAssortment_003Eb__65_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D2C token=0x6016D2C RVA=0x16E4400");
    }
}
