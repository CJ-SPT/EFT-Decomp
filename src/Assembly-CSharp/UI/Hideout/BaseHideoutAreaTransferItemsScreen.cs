// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Hideout;

[Token(Token = "0x2000FD6")]
public abstract class BaseHideoutAreaTransferItemsScreen<TController, TScreen> : EftScreen<TController, TScreen>
    where TController : BaseHideoutAreaTransferItemsScreen<TController, TScreen>.BaseHideoutAreaTransferItemsScreenController
    where TScreen : BaseHideoutAreaTransferItemsScreen<TController, TScreen>
{
    [Token(Token = "0x2000FD7")]
    protected sealed class TransferScreenSwitcherTabController : SimpleTabController
    {
        [Token(Token = "0x40062E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly BaseHideoutAreaTransferItemsScreen<TController, TScreen> _screen;

        [Token(Token = "0x40062E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly AreaData _areaData;

        [Token(Token = "0x40062E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly CompoundItem _stash;

        [Token(Token = "0x6006ACC")]
        public TransferScreenSwitcherTabController(
            AreaData areaData,
            CompoundItem stash,
            BaseHideoutAreaTransferItemsScreen<TController, TScreen> screen
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ACC token=0x6006ACC RVA=unavailable");
        }

        [Token(Token = "0x6006ACD")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ACD token=0x6006ACD RVA=unavailable");
        }
    }

    [Token(Token = "0x2000FD8")]
    public abstract class BaseHideoutAreaTransferItemsScreenController : EftSequenceScreenController<TController, TScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2000FD9")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__13 : IAsyncStateMachine
        {
            [Token(Token = "0x40062EB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40062EC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x40062ED")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public BaseHideoutAreaTransferItemsScreenController _003C_003E4__this;

            [Token(Token = "0x40062EE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public bool moveForward;

            [Token(Token = "0x40062EF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6006AD6")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD6 token=0x6006AD6 RVA=unavailable");
            }

            [Token(Token = "0x6006AD7")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD7 token=0x6006AD7 RVA=unavailable");
            }
        }

        [Token(Token = "0x40062E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private AreaData AreaData__BackingField;

        [Token(Token = "0x40062E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x40062EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly IEftSession Session;

        [Token(Token = "0x1700105D")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6006ACE")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ACE token=0x6006ACE RVA=unavailable"); }
        }

        [Token(Token = "0x1700105E")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6006ACF")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ACF token=0x6006ACF RVA=unavailable"); }
        }

        [Token(Token = "0x1700105F")]
        public AreaData AreaData
        {
            [Token(Token = "0x6006AD0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD0 token=0x6006AD0 RVA=unavailable"); }
            [Token(Token = "0x6006AD1")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD1 token=0x6006AD1 RVA=unavailable");
            }
        }

        [Token(Token = "0x17001060")]
        public virtual bool ShowSortingTable
        {
            [Token(Token = "0x6006AD2")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD2 token=0x6006AD2 RVA=unavailable"); }
        }

        [Token(Token = "0x6006AD3")]
        protected BaseHideoutAreaTransferItemsScreenController(
            AreaData areaData,
            InventoryController inventoryController,
            IEftSession session
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD3 token=0x6006AD3 RVA=unavailable");
        }

        [Token(Token = "0x6006AD4")]
        [AsyncStateMachine(
            typeof(BaseHideoutAreaTransferItemsScreen<,>.BaseHideoutAreaTransferItemsScreenController._003CCloseScreenInterruption_003Ed__13)
        )]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD4 token=0x6006AD4 RVA=unavailable");
        }

        [Token(Token = "0x6006AD5")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD5 token=0x6006AD5 RVA=unavailable");
        }
    }

    [Token(Token = "0x40062D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected InventoryController _inventoryController;

    [Token(Token = "0x40062D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected CompoundItem _playerStash;

    [Token(Token = "0x40062D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected CompoundItem _areaStash;

    [Token(Token = "0x40062D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected AreaData _mainAreaData;

    [Token(Token = "0x40062D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected AreaData _selectedAreaData;

    [Token(Token = "0x40062D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ItemUiContext _itemUiContext;

    [Token(Token = "0x40062D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ItemContext _inventoryItemContext;

    [Token(Token = "0x40062DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected IEftSession _backEndSession;

    [Token(Token = "0x40062DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected Toggle _uiHiddenToggle;

    [Token(Token = "0x40062DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected Tab[] _tabs;

    [Token(Token = "0x40062DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected Transform _tabsRoot;

    [Token(Token = "0x40062DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected CanvasGroup _areaStashCanvasGroup;

    [Token(Token = "0x40062DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected CanvasGroup _inventoryCanvasGroup;

    [Token(Token = "0x40062E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected CanvasGroup _handoverItemsWindowCanvasGroup;

    [Token(Token = "0x40062E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected SimpleStashPanel _stashPanel;

    [Token(Token = "0x40062E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _closeButton;

    [Token(Token = "0x40062E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected TabGroup _tabGroup;

    [Token(Token = "0x40062E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected List<AreaData> _linkedAreaDatas;

    [Token(Token = "0x1700105C")]
    protected virtual bool SetAsLastSiblingTabGroup
    {
        [Token(Token = "0x6006AC1")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC1 token=0x6006AC1 RVA=unavailable"); }
    }

    [Token(Token = "0x6006AC2")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC2 token=0x6006AC2 RVA=unavailable");
    }

    [Token(Token = "0x6006AC3")]
    private void SetStashUiVisibility(bool hide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC3 token=0x6006AC3 RVA=unavailable");
    }

    [Token(Token = "0x6006AC4")]
    protected void Show(CompoundItem stashToShow, int selectedTabIndex = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC4 token=0x6006AC4 RVA=unavailable");
    }

    [Token(Token = "0x6006AC5")]
    private void CollectLinkedAreas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC5 token=0x6006AC5 RVA=unavailable");
    }

    [Token(Token = "0x6006AC6")]
    protected void CreateTabGroupAndShow(Tab selectedTab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC6 token=0x6006AC6 RVA=unavailable");
    }

    [Token(Token = "0x6006AC7")]
    protected virtual void UpdateTabGroup(int selectedTabIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC7 token=0x6006AC7 RVA=unavailable");
    }

    [Token(Token = "0x6006AC8")]
    protected virtual void UpdateAreaStashView(AreaData areaData, CompoundItem stash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC8 token=0x6006AC8 RVA=unavailable");
    }

    [Token(Token = "0x6006AC9")]
    protected BaseHideoutAreaTransferItemsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AC9 token=0x6006AC9 RVA=unavailable");
    }

    [Token(Token = "0x6006ACA")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__21_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ACA token=0x6006ACA RVA=unavailable");
    }

    [Token(Token = "0x6006ACB")]
    [CompilerGenerated]
    private void _003CCreateTabGroupAndShow_003Eb__25_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ACB token=0x6006ACB RVA=unavailable");
    }
}
