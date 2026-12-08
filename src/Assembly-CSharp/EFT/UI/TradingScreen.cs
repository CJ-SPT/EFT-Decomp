// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Achievements;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C0F")]
public sealed class TradingScreen : EftScreen<TradingScreen.TradingScreenController, TradingScreen>
{
    [Token(Token = "0x2003C10")]
    public enum ETradingScreenTab
    {
        [Token(Token = "0x40136CB")]
        Merchants = 1,

        [Token(Token = "0x40136CC")]
        FleaMarket,
    }

    [Token(Token = "0x2003C11")]
    public abstract class TradingScreenController : EftScreenManager.EftScreenController<TradingScreenController, TradingScreen>
    {
        [Token(Token = "0x40136CD")]
        [FieldOffset(Offset = "0x58")]
        public readonly IEftSession Session;

        [Token(Token = "0x40136CE")]
        [FieldOffset(Offset = "0x60")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x40136CF")]
        [FieldOffset(Offset = "0x68")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x40136D0")]
        [FieldOffset(Offset = "0x70")]
        public readonly QuestController QuestController;

        [Token(Token = "0x40136D1")]
        [FieldOffset(Offset = "0x78")]
        public readonly AchievementsController AchievementsController;

        [Token(Token = "0x40136D2")]
        [FieldOffset(Offset = "0x80")]
        public readonly RagfairSearch RagfairSearch;

        [Token(Token = "0x40136D3")]
        [FieldOffset(Offset = "0x88")]
        public Action<Trader> TraderSelectedEvent;

        [Token(Token = "0x17003A29")]
        public abstract ETradingScreenTab Tab
        {
            [Token(Token = "0x6016DC1")]
            get;
        }

        [Token(Token = "0x17003A2A")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016DC2")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC2 token=0x6016DC2 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003A2B")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6016DC3")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC3 token=0x6016DC3 RVA=0xB5B000"); }
        }

        [Token(Token = "0x6016DC4")]
        [Address(RVA = "0x16F1290", Offset = "0x16EFC90", VA = "0x1816F1290")]
        protected TradingScreenController(
            IEftSession session,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController,
            RagfairSearch ragfairSearch
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC4 token=0x6016DC4 RVA=0x16F1290");
        }
    }

    [Token(Token = "0x2003C12")]
    public sealed class TradersScreenController : TradingScreenController
    {
        [Token(Token = "0x17003A2C")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016DC5")]
            [Address(RVA = "0xF16970", Offset = "0xF15370", VA = "0x180F16970", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC5 token=0x6016DC5 RVA=0xF16970"); }
        }

        [Token(Token = "0x17003A2D")]
        public override ETradingScreenTab Tab
        {
            [Token(Token = "0x6016DC6")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC6 token=0x6016DC6 RVA=0xB5B000"); }
        }

        [Token(Token = "0x6016DC7")]
        [Address(RVA = "0x16F14E0", Offset = "0x16EFEE0", VA = "0x1816F14E0")]
        public TradersScreenController(
            IEftSession session,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC7 token=0x6016DC7 RVA=0x16F14E0");
        }
    }

    [Token(Token = "0x2003C13")]
    public sealed class RagfairScreenController : TradingScreenController
    {
        [Token(Token = "0x17003A2E")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016DC8")]
            [Address(RVA = "0xF16B60", Offset = "0xF15560", VA = "0x180F16B60", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC8 token=0x6016DC8 RVA=0xF16B60"); }
        }

        [Token(Token = "0x17003A2F")]
        public override ETradingScreenTab Tab
        {
            [Token(Token = "0x6016DC9")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "51")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC9 token=0x6016DC9 RVA=0x90B070"); }
        }

        [Token(Token = "0x6016DCA")]
        [Address(RVA = "0x16F1510", Offset = "0x16EFF10", VA = "0x1816F1510")]
        public RagfairScreenController(
            IEftSession session,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController,
            RagfairSearch ragfairSearch
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DCA token=0x6016DCA RVA=0x16F1510");
        }

        [Token(Token = "0x6016DCB")]
        [Address(RVA = "0x16F1520", Offset = "0x16EFF20", VA = "0x1816F1520", Slot = "36")]
        protected override void ShowAction(TradingScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DCB token=0x6016DCB RVA=0x16F1520");
        }
    }

    [Serializable]
    [Token(Token = "0x2003C14")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40136D4")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40136D5")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Trader, bool> _003C_003E9__28_0;

        [Token(Token = "0x6016DCC")]
        [Address(RVA = "0x16F16A0", Offset = "0x16F00A0", VA = "0x1816F16A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DCC token=0x6016DCC RVA=0x16F16A0");
        }

        [Token(Token = "0x6016DCD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DCD token=0x6016DCD RVA=0x6C2000");
        }

        [Token(Token = "0x6016DCE")]
        [Address(RVA = "0xA2FA40", Offset = "0xA2E440", VA = "0x180A2FA40")]
        internal bool _003CInitMerchantsTab_003Eb__28_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DCE token=0x6016DCE RVA=0xA2FA40");
        }
    }

    [Token(Token = "0x2003C15")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x40136D6")]
        [FieldOffset(Offset = "0x10")]
        public string traderId;

        [Token(Token = "0x6016DCF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DCF token=0x6016DCF RVA=0x6C2000");
        }

        [Token(Token = "0x6016DD0")]
        [Address(RVA = "0x16F1740", Offset = "0x16F0140", VA = "0x1816F1740")]
        internal bool _003CGetTraderPanelById_003Eb__0(TraderPanel e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DD0 token=0x6016DD0 RVA=0x16F1740");
        }
    }

    [Token(Token = "0x2003C16")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x40136D7")]
        [FieldOffset(Offset = "0x10")]
        public TradingScreen _003C_003E4__this;

        [Token(Token = "0x40136D8")]
        [FieldOffset(Offset = "0x18")]
        public TradersScreenController merchantsScreenController;

        [Token(Token = "0x6016DD1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DD1 token=0x6016DD1 RVA=0x6C2000");
        }

        [Token(Token = "0x6016DD2")]
        [Address(RVA = "0x16F17B0", Offset = "0x16F01B0", VA = "0x1816F17B0")]
        internal void _003CShowScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DD2 token=0x6016DD2 RVA=0x16F17B0");
        }
    }

    [Token(Token = "0x40136B5")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _exitButton;

    [Token(Token = "0x40136B6")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private UIAnimatedToggleSpawner _merchantsToggle;

    [Token(Token = "0x40136B7")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _ragfairToggle;

    [Token(Token = "0x40136B8")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _ragfairLockIcon;

    [Token(Token = "0x40136B9")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private MerchantsList _merchantsList;

    [Token(Token = "0x40136BA")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private RagfairScreen _ragfairScreen;

    [Token(Token = "0x40136BB")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private HoverTooltipArea _tooltipArea;

    [Token(Token = "0x40136BC")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40136BD")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    public TraderScreensGroup TraderScreensGroup;

    [Token(Token = "0x40136BE")]
    [FieldOffset(Offset = "0xE8")]
    private IEftSession _session;

    [Token(Token = "0x40136BF")]
    [FieldOffset(Offset = "0xF0")]
    private IHealthController _healthController;

    [Token(Token = "0x40136C0")]
    [FieldOffset(Offset = "0xF8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x40136C1")]
    [FieldOffset(Offset = "0x100")]
    private QuestController _questController;

    [Token(Token = "0x40136C2")]
    [FieldOffset(Offset = "0x108")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x40136C3")]
    [FieldOffset(Offset = "0x110")]
    private Profile _profile;

    [Token(Token = "0x40136C4")]
    [FieldOffset(Offset = "0x118")]
    private RagFair _ragfair;

    [Token(Token = "0x40136C5")]
    [FieldOffset(Offset = "0x120")]
    private RagfairSearch _ragfairSearch;

    [Token(Token = "0x40136C6")]
    [FieldOffset(Offset = "0x128")]
    private ToggleTab _merchantsTab;

    [Token(Token = "0x40136C7")]
    [FieldOffset(Offset = "0x130")]
    private ToggleTab _ragfairTab;

    [Token(Token = "0x40136C8")]
    [FieldOffset(Offset = "0x138")]
    private DateTime _lastUpdate;

    [Token(Token = "0x40136C9")]
    [FieldOffset(Offset = "0x140")]
    private Action<Trader> _traderSelectedEvent;

    [Token(Token = "0x6016DAB")]
    [Address(RVA = "0x16EF230", Offset = "0x16EDC30", VA = "0x1816EF230", Slot = "25")]
    public override void Show(TradingScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DAB token=0x6016DAB RVA=0x16EF230");
    }

    [Token(Token = "0x6016DAC")]
    [Address(RVA = "0x16EF360", Offset = "0x16EDD60", VA = "0x1816EF360")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DAC token=0x6016DAC RVA=0x16EF360");
    }

    [Token(Token = "0x6016DAD")]
    [Address(RVA = "0x16EF800", Offset = "0x16EE200", VA = "0x1816EF800")]
    private void InitRagfairScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DAD token=0x6016DAD RVA=0x16EF800");
    }

    [Token(Token = "0x6016DAE")]
    [Address(RVA = "0x16EF910", Offset = "0x16EE310", VA = "0x1816EF910")]
    private void InitMerchantsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DAE token=0x6016DAE RVA=0x16EF910");
    }

    [Token(Token = "0x6016DAF")]
    [Address(RVA = "0x16EFCF0", Offset = "0x16EE6F0", VA = "0x1816EFCF0")]
    private void OnTraderSelected(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DAF token=0x6016DAF RVA=0x16EFCF0");
    }

    [Token(Token = "0x6016DB0")]
    [Address(RVA = "0x16EFD10", Offset = "0x16EE710", VA = "0x1816EFD10")]
    private void Show(
        IEftSession session,
        IHealthController healthController,
        InventoryController inventoryController,
        QuestController questController,
        AchievementsController achievementsController,
        Profile profile,
        RagfairSearch ragfairSearch,
        ETradingScreenTab tab,
        Action<Trader> traderSelectedEvent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB0 token=0x6016DB0 RVA=0x16EFD10");
    }

    [Token(Token = "0x6016DB1")]
    [Address(RVA = "0x16F04B0", Offset = "0x16EEEB0", VA = "0x1816F04B0")]
    private void UpdateRagfairAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB1 token=0x6016DB1 RVA=0x16F04B0");
    }

    [Token(Token = "0x6016DB2")]
    [Address(RVA = "0x16F05D0", Offset = "0x16EEFD0", VA = "0x1816F05D0")]
    [CanBeNull]
    internal TraderPanel GetTraderPanelById(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB2 token=0x6016DB2 RVA=0x16F05D0");
    }

    [Token(Token = "0x6016DB3")]
    [Address(RVA = "0x16F0710", Offset = "0x16EF110", VA = "0x1816F0710")]
    private void OnCancellableFilterAdded(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB3 token=0x6016DB3 RVA=0x16F0710");
    }

    [Token(Token = "0x6016DB4")]
    [Address(RVA = "0x16F0770", Offset = "0x16EF170", VA = "0x1816F0770")]
    private void OnCancellableFilterRemoved(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB4 token=0x6016DB4 RVA=0x16F0770");
    }

    [Token(Token = "0x6016DB5")]
    [Address(RVA = "0x16F0800", Offset = "0x16EF200", VA = "0x1816F0800")]
    private ToggleTab GetTab(ETradingScreenTab tabType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB5 token=0x6016DB5 RVA=0x16F0800");
    }

    [Token(Token = "0x6016DB6")]
    [Address(RVA = "0x16F0820", Offset = "0x16EF220", VA = "0x1816F0820")]
    private void ShowScreen(ETradingScreenTab tabType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB6 token=0x6016DB6 RVA=0x16F0820");
    }

    [Token(Token = "0x6016DB7")]
    [Address(RVA = "0x16F0C30", Offset = "0x16EF630", VA = "0x1816F0C30", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB7 token=0x6016DB7 RVA=0x16F0C30");
    }

    [Token(Token = "0x6016DB8")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB8 token=0x6016DB8 RVA=0x142C8A0");
    }

    [Token(Token = "0x6016DB9")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DB9 token=0x6016DB9 RVA=0x90B070");
    }

    [Token(Token = "0x6016DBA")]
    [Address(RVA = "0x16F0D50", Offset = "0x16EF750", VA = "0x1816F0D50", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DBA token=0x6016DBA RVA=0x16F0D50");
    }

    [Token(Token = "0x6016DBB")]
    [Address(RVA = "0x16F1040", Offset = "0x16EFA40", VA = "0x1816F1040")]
    public TradingScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DBB token=0x6016DBB RVA=0x16F1040");
    }

    [Token(Token = "0x6016DBC")]
    [Address(RVA = "0x16F1080", Offset = "0x16EFA80", VA = "0x1816F1080")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__26_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DBC token=0x6016DBC RVA=0x16F1080");
    }

    [Token(Token = "0x6016DBD")]
    [Address(RVA = "0x16F10D0", Offset = "0x16EFAD0", VA = "0x1816F10D0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__26_1(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DBD token=0x6016DBD RVA=0x16F10D0");
    }

    [Token(Token = "0x6016DBE")]
    [Address(RVA = "0x16F10F0", Offset = "0x16EFAF0", VA = "0x1816F10F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__26_2(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DBE token=0x6016DBE RVA=0x16F10F0");
    }

    [Token(Token = "0x6016DBF")]
    [Address(RVA = "0x16F1110", Offset = "0x16EFB10", VA = "0x1816F1110")]
    [CompilerGenerated]
    private void _003CInitMerchantsTab_003Eb__28_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DBF token=0x6016DBF RVA=0x16F1110");
    }

    [Token(Token = "0x6016DC0")]
    [Address(RVA = "0x16F04B0", Offset = "0x16EEEB0", VA = "0x1816F04B0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__30_0(RagFair.ERagFairStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DC0 token=0x6016DC0 RVA=0x16F04B0");
    }
}
