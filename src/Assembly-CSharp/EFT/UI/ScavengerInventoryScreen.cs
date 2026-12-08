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
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A23")]
public sealed class ScavengerInventoryScreen
    : EftScreen<ScavengerInventoryScreen.ScavengerInventoryScreenController, ScavengerInventoryScreen>
{
    [Token(Token = "0x2003A24")]
    public sealed class ScavengerInventoryScreenController
        : EftScreenManager.EftScreenController<ScavengerInventoryScreenController, ScavengerInventoryScreen>
    {
        [Token(Token = "0x2003A25")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass21_0
        {
            [Token(Token = "0x4012C41")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public TaskCompletionSource<bool> taskSource;

            [Token(Token = "0x60163EB")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass21_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163EB token=0x60163EB RVA=0x6C2000");
            }

            [Token(Token = "0x60163EC")]
            [Address(RVA = "0x160D6A0", Offset = "0x160C0A0", VA = "0x18160D6A0")]
            internal void _003CCloseScreenInterruption_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163EC token=0x60163EC RVA=0x160D6A0");
            }

            [Token(Token = "0x60163ED")]
            [Address(RVA = "0x160D710", Offset = "0x160C110", VA = "0x18160D710")]
            internal void _003CCloseScreenInterruption_003Eb__1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163ED token=0x60163ED RVA=0x160D710");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003A26")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__21 : IAsyncStateMachine
        {
            [Token(Token = "0x4012C42")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4012C43")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4012C44")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public ScavengerInventoryScreenController _003C_003E4__this;

            [Token(Token = "0x4012C45")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool moveForward;

            [Token(Token = "0x4012C46")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

            [Token(Token = "0x4012C47")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x60163EE")]
            [Address(RVA = "0x160D780", Offset = "0x160C180", VA = "0x18160D780", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163EE token=0x60163EE RVA=0x160D780");
            }

            [Token(Token = "0x60163EF")]
            [Address(RVA = "0x160E150", Offset = "0x160CB50", VA = "0x18160E150", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163EF token=0x60163EF RVA=0x160E150");
            }
        }

        [Token(Token = "0x4012C3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private Action m_OnShowNextScreen;

        [Token(Token = "0x4012C3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly OfflineInventoryController MainController;

        [Token(Token = "0x4012C3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly OfflineInventoryController ScavController;

        [Token(Token = "0x4012C3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x4012C3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly Stash PlayerStash;

        [Token(Token = "0x4012C3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly IEftSession Session;

        [Token(Token = "0x4012C40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly ItemUiContext UiContext;

        [Token(Token = "0x17003969")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60163E0")]
            [Address(RVA = "0xF11920", Offset = "0xF10320", VA = "0x180F11920", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163E0 token=0x60163E0 RVA=0xF11920"); }
        }

        [Token(Token = "0x1700396A")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x60163E3")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "40")]
            get
            {
                // Reimplemented token=0x060163E3 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x1700396B")]
        public override bool KeyScreen
        {
            [Token(Token = "0x60163E4")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x060163E4 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x1700396C")]
        public bool HasItems
        {
            [Token(Token = "0x60163E5")]
            [Address(RVA = "0x160D1A0", Offset = "0x160BBA0", VA = "0x18160D1A0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163E5 token=0x60163E5 RVA=0x160D1A0"); }
        }

        [Token(Token = "0x1700396D")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x60163E6")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163E6 token=0x60163E6 RVA=0x90B070"); }
        }

        [Token(Token = "0x14000479")]
        public event Action OnShowNextScreen
        {
            [Token(Token = "0x60163E1")]
            [Address(RVA = "0x160CFC0", Offset = "0x160B9C0", VA = "0x18160CFC0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163E1 token=0x60163E1 RVA=0x160CFC0"); }
            [Token(Token = "0x60163E2")]
            [Address(RVA = "0x160D0B0", Offset = "0x160BAB0", VA = "0x18160D0B0")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163E2 token=0x60163E2 RVA=0x160D0B0"); }
        }

        [Token(Token = "0x60163E7")]
        [Address(RVA = "0x160D200", Offset = "0x160BC00", VA = "0x18160D200")]
        public ScavengerInventoryScreenController(
            OfflineInventoryController mainController,
            OfflineInventoryController scavController,
            IHealthController healthController,
            Stash playerStash,
            IEftSession session
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163E7 token=0x60163E7 RVA=0x160D200");
        }

        [Token(Token = "0x60163E8")]
        [Address(RVA = "0x1609C00", Offset = "0x1608600", VA = "0x181609C00")]
        public void ShowNextScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163E8 token=0x60163E8 RVA=0x1609C00");
        }

        [Token(Token = "0x60163E9")]
        [Address(RVA = "0x160D480", Offset = "0x160BE80", VA = "0x18160D480", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__21))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163E9 token=0x60163E9 RVA=0x160D480");
        }

        [Token(Token = "0x60163EA")]
        [Address(RVA = "0x160D620", Offset = "0x160C020", VA = "0x18160D620")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163EA token=0x60163EA RVA=0x160D620");
        }
    }

    [Serializable]
    [Token(Token = "0x2003A27")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012C48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012C49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__17_0;

        [Token(Token = "0x4012C4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Trader, bool> _003C_003E9__18_0;

        [Token(Token = "0x4012C4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Action _003C_003E9__18_1;

        [Token(Token = "0x4012C4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Action _003C_003E9__18_2;

        [Token(Token = "0x60163F0")]
        [Address(RVA = "0x160E1C0", Offset = "0x160CBC0", VA = "0x18160E1C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F0 token=0x60163F0 RVA=0x160E1C0");
        }

        [Token(Token = "0x60163F1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F1 token=0x60163F1 RVA=0x6C2000");
        }

        [Token(Token = "0x60163F2")]
        [Address(RVA = "0x160E260", Offset = "0x160CC60", VA = "0x18160E260")]
        internal bool _003CTryGetFirstLevelItems_003Eb__17_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F2 token=0x60163F2 RVA=0x160E260");
        }

        [Token(Token = "0x60163F3")]
        [Address(RVA = "0xCB2730", Offset = "0xCB1130", VA = "0x180CB2730")]
        internal bool _003CSellAll_003Eb__18_0(Trader x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F3 token=0x60163F3 RVA=0xCB2730");
        }

        [Token(Token = "0x60163F4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSellAll_003Eb__18_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F4 token=0x60163F4 RVA=0x6C2000");
        }

        [Token(Token = "0x60163F5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSellAll_003Eb__18_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F5 token=0x60163F5 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A28")]
    [CompilerGenerated]
    private struct _003CSellAll_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4012C4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012C4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012C4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ScavengerInventoryScreen _003C_003E4__this;

        [Token(Token = "0x4012C50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancelToken_003E5__2;

        [Token(Token = "0x4012C51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Trader _003Ctrader_003E5__3;

        [Token(Token = "0x4012C52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<Item> _003CfirstLevelItems_003E5__4;

        [Token(Token = "0x4012C53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private List<RemoveResult> _003CremoveResults_003E5__5;

        [Token(Token = "0x4012C54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4012C55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x60163F6")]
        [Address(RVA = "0x160E2B0", Offset = "0x160CCB0", VA = "0x18160E2B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F6 token=0x60163F6 RVA=0x160E2B0");
        }

        [Token(Token = "0x60163F7")]
        [Address(RVA = "0x16104C0", Offset = "0x160EEC0", VA = "0x1816104C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163F7 token=0x60163F7 RVA=0x16104C0");
        }
    }

    [Token(Token = "0x4012C2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ItemsPanel _itemsPanel;

    [Token(Token = "0x4012C2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private SimpleStashPanel _simpleStashPanel;

    [Token(Token = "0x4012C2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012C30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4012C31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _sellAllButton;

    [Token(Token = "0x4012C32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _scavCaption;

    [Token(Token = "0x4012C33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TagBank _scavPhrases;

    [Token(Token = "0x4012C34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _loadingPanel;

    [Token(Token = "0x4012C35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _loadingSpinner;

    [Token(Token = "0x4012C36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private BackEndInventoryController _playerInventoryController;

    [Token(Token = "0x4012C37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private BackEndInventoryController _scavInventoryController;

    [Token(Token = "0x4012C38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private IEftSession _backendSession;

    [Token(Token = "0x4012C39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private bool _assortmentRefreshed;

    [Token(Token = "0x60163D2")]
    [Address(RVA = "0x160BD00", Offset = "0x160A700", VA = "0x18160BD00")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D2 token=0x60163D2 RVA=0x160BD00");
    }

    [Token(Token = "0x60163D3")]
    [Address(RVA = "0x160BE70", Offset = "0x160A870", VA = "0x18160BE70", Slot = "25")]
    public override void Show(ScavengerInventoryScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D3 token=0x60163D3 RVA=0x160BE70");
    }

    [Token(Token = "0x60163D4")]
    [Address(RVA = "0x160BEC0", Offset = "0x160A8C0", VA = "0x18160BEC0")]
    private void Show(
        OfflineInventoryController mainController,
        OfflineInventoryController scavController,
        IHealthController healthController,
        Stash playerStash,
        IEftSession session,
        ItemUiContext uiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D4 token=0x60163D4 RVA=0x160BEC0");
    }

    [Token(Token = "0x60163D5")]
    [Address(RVA = "0x160C5E0", Offset = "0x160AFE0", VA = "0x18160C5E0")]
    private bool TryGetFirstLevelItems(out IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D5 token=0x60163D5 RVA=0x160C5E0");
    }

    [Token(Token = "0x60163D6")]
    [Address(RVA = "0x160C810", Offset = "0x160B210", VA = "0x18160C810")]
    [AsyncStateMachine(typeof(_003CSellAll_003Ed__18))]
    private Task SellAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D6 token=0x60163D6 RVA=0x160C810");
    }

    [Token(Token = "0x60163D7")]
    [Address(RVA = "0x160C9D0", Offset = "0x160B3D0", VA = "0x18160C9D0")]
    private void RemoveItemHandler(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D7 token=0x60163D7 RVA=0x160C9D0");
    }

    [Token(Token = "0x60163D8")]
    [Address(RVA = "0x160CA40", Offset = "0x160B440", VA = "0x18160CA40")]
    private void UpdateSellAllButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D8 token=0x60163D8 RVA=0x160CA40");
    }

    [Token(Token = "0x60163D9")]
    [Address(RVA = "0x160CA90", Offset = "0x160B490", VA = "0x18160CA90", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163D9 token=0x60163D9 RVA=0x160CA90");
    }

    [Token(Token = "0x60163DA")]
    [Address(RVA = "0x160CBE0", Offset = "0x160B5E0", VA = "0x18160CBE0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163DA token=0x60163DA RVA=0x160CBE0");
    }

    [Token(Token = "0x60163DB")]
    [Address(RVA = "0x160CC40", Offset = "0x160B640", VA = "0x18160CC40")]
    public ScavengerInventoryScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163DB token=0x60163DB RVA=0x160CC40");
    }

    [Token(Token = "0x60163DC")]
    [Address(RVA = "0x160CC80", Offset = "0x160B680", VA = "0x18160CC80")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163DC token=0x60163DC RVA=0x160CC80");
    }

    [Token(Token = "0x60163DD")]
    [Address(RVA = "0x1609560", Offset = "0x1607F60", VA = "0x181609560")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__14_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163DD token=0x60163DD RVA=0x1609560");
    }

    [Token(Token = "0x60163DE")]
    [Address(RVA = "0x160CCD0", Offset = "0x160B6D0", VA = "0x18160CCD0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__14_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163DE token=0x60163DE RVA=0x160CCD0");
    }

    [Token(Token = "0x60163DF")]
    [Address(RVA = "0x160CF20", Offset = "0x160B920", VA = "0x18160CF20")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163DF token=0x60163DF RVA=0x160CF20");
    }
}
