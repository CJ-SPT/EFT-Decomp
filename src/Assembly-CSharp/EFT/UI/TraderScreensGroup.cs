// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using EFT.Achievements;
using EFT.Dialogs;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C01")]
[UsedImplicitly]
public sealed class TraderScreensGroup
    : EftScreen<TraderScreensGroup.TraderScreenController, TraderScreensGroup>,
        IAddHandler,
        IItemRelatedView,
        IRemoveHandler,
        IRefreshHandler
{
    [Token(Token = "0x2003C02")]
    public enum ETraderMode
    {
        [Token(Token = "0x4013660")]
        Trade,

        [Token(Token = "0x4013661")]
        Tasks,

        [Token(Token = "0x4013662")]
        Services,
    }

    [Token(Token = "0x2003C03")]
    public sealed class DialogTraderScreenController : TraderScreenController
    {
        [Token(Token = "0x17003A20")]
        public override bool UseUnderlay
        {
            [Token(Token = "0x6016D71")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "51")]
            get
            {
                // Reimplemented token=0x06016D71 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003A21")]
        public override bool ShowDialogStartButton
        {
            [Token(Token = "0x6016D72")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "52")]
            get
            {
                // Reimplemented token=0x06016D72 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003A22")]
        public override bool RestrictScreenTransitions
        {
            [Token(Token = "0x6016D73")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "53")]
            get
            {
                // Reimplemented token=0x06016D73 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003A23")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016D74")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D74 token=0x6016D74 RVA=0x90B070"); }
        }

        [Token(Token = "0x6016D70")]
        [Address(RVA = "0x16EAC40", Offset = "0x16E9640", VA = "0x1816EAC40")]
        public DialogTraderScreenController(
            Trader trader,
            IEnumerable<Trader> tradersList,
            Profile profile,
            InventoryController stashController,
            IHealthController healthController,
            QuestController questController,
            AchievementsController achievementsController,
            IEftSession session,
            ETraderMode initialMode
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D70 token=0x6016D70 RVA=0x16EAC40");
        }
    }

    [Token(Token = "0x2003C04")]
    public class TraderScreenController : EftScreenManager.EftScreenController<TraderScreenController, TraderScreensGroup>
    {
        [Token(Token = "0x4013663")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly ETraderMode InitialMode;

        [Token(Token = "0x4013664")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Trader Trader__BackingField;

        [Token(Token = "0x4013665")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly Profile Profile;

        [Token(Token = "0x4013666")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly InventoryController StashController;

        [Token(Token = "0x4013667")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x4013668")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly QuestController QuestController;

        [Token(Token = "0x4013669")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly AchievementsController AchievementsController;

        [Token(Token = "0x401366A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public readonly IEftSession Session;

        [Token(Token = "0x401366B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public readonly IEnumerable<Trader> TradersList;

        [Token(Token = "0x401366C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public Action<DialogStartData> StartDialogAction;

        [Token(Token = "0x17003A24")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016D76")]
            [Address(RVA = "0xF0F2D0", Offset = "0xF0DCD0", VA = "0x180F0F2D0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D76 token=0x6016D76 RVA=0xF0F2D0"); }
        }

        [Token(Token = "0x17003A25")]
        public Trader Trader
        {
            [Token(Token = "0x6016D77")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016D77 nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Trader__BackingField;
            }
            [Token(Token = "0x6016D78")]
            [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D78 token=0x6016D78 RVA=0x7227D0"); }
        }

        [Token(Token = "0x17003A26")]
        public virtual bool UseUnderlay
        {
            [Token(Token = "0x6016D79")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "51")]
            get
            {
                // Reimplemented token=0x06016D79 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003A27")]
        public virtual bool ShowDialogStartButton
        {
            [Token(Token = "0x6016D7A")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "52")]
            get
            {
                // Reimplemented token=0x06016D7A nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003A28")]
        public virtual bool RestrictScreenTransitions
        {
            [Token(Token = "0x6016D7B")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "53")]
            get
            {
                // Reimplemented token=0x06016D7B nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x6016D75")]
        [Address(RVA = "0x16EAC50", Offset = "0x16E9650", VA = "0x1816EAC50")]
        public TraderScreenController(
            [CanBeNull] Trader trader,
            IEnumerable<Trader> tradersList,
            Profile profile,
            InventoryController stashController,
            IHealthController healthController,
            QuestController questController,
            AchievementsController achievementsController,
            IEftSession session,
            ETraderMode initialMode = ETraderMode.Trade
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D75 token=0x6016D75 RVA=0x16EAC50");
        }

        [Token(Token = "0x6016D7C")]
        [Address(RVA = "0x16EAF80", Offset = "0x16E9980", VA = "0x1816EAF80", Slot = "36")]
        protected override void ShowAction(TraderScreensGroup screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D7C token=0x6016D7C RVA=0x16EAF80");
        }

        [Token(Token = "0x6016D7D")]
        [Address(RVA = "0x16EB050", Offset = "0x16E9A50", VA = "0x1816EB050", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D7D token=0x6016D7D RVA=0x16EB050");
        }
    }

    [Serializable]
    [Token(Token = "0x2003C05")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401366D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401366E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<DialogInvitationMessageData, bool> _003C_003E9__46_0;

        [Token(Token = "0x401366F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Trader, bool> _003C_003E9__47_4;

        [Token(Token = "0x6016D7E")]
        [Address(RVA = "0x16EB100", Offset = "0x16E9B00", VA = "0x1816EB100")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D7E token=0x6016D7E RVA=0x16EB100");
        }

        [Token(Token = "0x6016D7F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D7F token=0x6016D7F RVA=0x6C2000");
        }

        [Token(Token = "0x6016D80")]
        [Address(RVA = "0x16EB1A0", Offset = "0x16E9BA0", VA = "0x1816EB1A0")]
        internal bool _003CStartDialogue_003Eb__46_0(DialogInvitationMessageData messageData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D80 token=0x6016D80 RVA=0x16EB1A0");
        }

        [Token(Token = "0x6016D81")]
        [Address(RVA = "0xA96DD0", Offset = "0xA957D0", VA = "0x180A96DD0")]
        internal bool _003CShow_003Eb__47_4(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D81 token=0x6016D81 RVA=0xA96DD0");
        }
    }

    [Token(Token = "0x2003C06")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x4013670")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TraderScreensGroup _003C_003E4__this;

        [Token(Token = "0x4013671")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TaskCompletionSource<IResult> tradingRequestAwaiter;

        [Token(Token = "0x6016D82")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D82 token=0x6016D82 RVA=0x6C2000");
        }

        [Token(Token = "0x6016D83")]
        [Address(RVA = "0x16EB1B0", Offset = "0x16E9BB0", VA = "0x1816EB1B0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D83 token=0x6016D83 RVA=0x16EB1B0");
        }

        [Token(Token = "0x6016D84")]
        [Address(RVA = "0x16EB280", Offset = "0x16E9C80", VA = "0x1816EB280")]
        internal void _003CShow_003Eb__1(TraderDealScreen dealScreen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D84 token=0x6016D84 RVA=0x16EB280");
        }

        [Token(Token = "0x6016D85")]
        [Address(RVA = "0x16EB6E0", Offset = "0x16EA0E0", VA = "0x1816EB6E0")]
        internal void _003CShow_003Eg__TradingModeChanged_007C6(ETradeMode mode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D85 token=0x6016D85 RVA=0x16EB6E0");
        }

        [Token(Token = "0x6016D86")]
        [Address(RVA = "0x16EB700", Offset = "0x16EA100", VA = "0x1816EB700")]
        internal void _003CShow_003Eb__2(QuestsScreen questsScreen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D86 token=0x6016D86 RVA=0x16EB700");
        }

        [Token(Token = "0x6016D87")]
        [Address(RVA = "0x16EB800", Offset = "0x16EA200", VA = "0x1816EB800")]
        internal void _003CShow_003Eb__3(ServicesScreen servicesScreen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D87 token=0x6016D87 RVA=0x16EB800");
        }
    }

    [Token(Token = "0x2003C07")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_1
    {
        [Token(Token = "0x4013672")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TraderDealScreen dealScreen;

        [Token(Token = "0x4013673")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass47_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6016D88")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D88 token=0x6016D88 RVA=0x6C2000");
        }

        [Token(Token = "0x6016D89")]
        [Address(RVA = "0x16EB8F0", Offset = "0x16EA2F0", VA = "0x1816EB8F0")]
        internal void _003CShow_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D89 token=0x6016D89 RVA=0x16EB8F0");
        }
    }

    [Token(Token = "0x2003C08")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass49_0
    {
        [Token(Token = "0x4013674")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Trader nextTrader;

        [Token(Token = "0x4013675")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TraderScreensGroup _003C_003E4__this;

        [Token(Token = "0x6016D8A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass49_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D8A token=0x6016D8A RVA=0x6C2000");
        }

        [Token(Token = "0x6016D8B")]
        [Address(RVA = "0x16EBA70", Offset = "0x16EA470", VA = "0x1816EBA70")]
        internal void _003CSpawnCards_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D8B token=0x6016D8B RVA=0x16EBA70");
        }
    }

    [Token(Token = "0x2003C09")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass51_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003C0A")]
        private struct _003C_003CSelectTrader_003Eg__RefreshAssortment_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4013678")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013679")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x401367A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass51_0 _003C_003E4__this;

            [Token(Token = "0x401367B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private IResult _003Cresult_003E5__2;

            [Token(Token = "0x401367C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x401367D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

            [Token(Token = "0x6016D8E")]
            [Address(RVA = "0x16EBC60", Offset = "0x16EA660", VA = "0x1816EBC60", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D8E token=0x6016D8E RVA=0x16EBC60");
            }

            [Token(Token = "0x6016D8F")]
            [Address(RVA = "0x16EC190", Offset = "0x16EAB90", VA = "0x1816EC190", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D8F token=0x6016D8F RVA=0x16EC190");
            }
        }

        [Token(Token = "0x4013676")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TraderScreensGroup _003C_003E4__this;

        [Token(Token = "0x4013677")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TaskCompletionSource<IResult> tradingRequestCompletionSource;

        [Token(Token = "0x6016D8C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass51_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D8C token=0x6016D8C RVA=0x6C2000");
        }

        [Token(Token = "0x6016D8D")]
        [Address(RVA = "0x16EBAB0", Offset = "0x16EA4B0", VA = "0x1816EBAB0")]
        [AsyncStateMachine(typeof(_003C_003CSelectTrader_003Eg__RefreshAssortment_007C0_003Ed))]
        internal Task _003CSelectTrader_003Eg__RefreshAssortment_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D8D token=0x6016D8D RVA=0x16EBAB0");
        }
    }

    [Token(Token = "0x4013649")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _closeButton;

    [Token(Token = "0x401364A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DialogStartButton _dialogueStartButton;

    [Token(Token = "0x401364B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Tab _tradingTab;

    [Token(Token = "0x401364C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Tab _tasksTab;

    [Token(Token = "0x401364D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Tab _servicesTab;

    [Token(Token = "0x401364E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TraderDealScreen _traderDealScreen;

    [Token(Token = "0x401364F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private QuestsScreen _questsScreen;

    [Token(Token = "0x4013650")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private ServicesScreen _servicesScreen;

    [Token(Token = "0x4013651")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Transform _traderCardsContainer;

    [Token(Token = "0x4013652")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TradingPlayerPanel _playerPanel;

    [Token(Token = "0x4013653")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TraderCard _traderCardPrefab;

    [Token(Token = "0x4013654")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _alpha;

    [Token(Token = "0x4013655")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TraderTooltip _traderTooltip;

    [Token(Token = "0x4013656")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GameObject _underlay;

    [Token(Token = "0x4013657")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4013658")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private TabGroup _tabsHeader;

    [Token(Token = "0x4013659")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private TraderScreenController _traderScreenController;

    [Token(Token = "0x401365A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private readonly List<TraderCard> _spawnedCards;

    [Token(Token = "0x401365B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private ETradeMode _lastTradeMode;

    [Token(Token = "0x401365C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Action<DialogStartData> _startDialogueAction;

    [Token(Token = "0x401365D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private ETraderMode _traderMode;

    [Token(Token = "0x401365E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private Trader Trader__BackingField;

    [Token(Token = "0x17003A17")]
    private ETraderMode TraderMode
    {
        [Token(Token = "0x6016D50")]
        [Address(RVA = "0x729DB0", Offset = "0x7287B0", VA = "0x180729DB0")]
        get
        {
            // Reimplemented token=0x06016D50 nativeRVA=0x729DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._traderMode;
        }
        [Token(Token = "0x6016D51")]
        [Address(RVA = "0x16E76F0", Offset = "0x16E60F0", VA = "0x1816E76F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D51 token=0x6016D51 RVA=0x16E76F0"); }
    }

    [Token(Token = "0x17003A18")]
    private InventoryController InventoryController
    {
        [Token(Token = "0x6016D52")]
        [Address(RVA = "0x16E7730", Offset = "0x16E6130", VA = "0x1816E7730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D52 token=0x6016D52 RVA=0x16E7730"); }
    }

    [Token(Token = "0x17003A19")]
    private Trader Trader
    {
        [Token(Token = "0x6016D53")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016D53 nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Trader__BackingField;
        }
        [Token(Token = "0x6016D54")]
        [Address(RVA = "0x8095C0", Offset = "0x807FC0", VA = "0x1808095C0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D54 token=0x6016D54 RVA=0x8095C0"); }
    }

    [Token(Token = "0x17003A1A")]
    private IEnumerable<Trader> TradersList
    {
        [Token(Token = "0x6016D55")]
        [Address(RVA = "0x16E7750", Offset = "0x16E6150", VA = "0x1816E7750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D55 token=0x6016D55 RVA=0x16E7750"); }
    }

    [Token(Token = "0x17003A1B")]
    private Profile Profile
    {
        [Token(Token = "0x6016D56")]
        [Address(RVA = "0x16E7780", Offset = "0x16E6180", VA = "0x1816E7780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D56 token=0x6016D56 RVA=0x16E7780"); }
    }

    [Token(Token = "0x17003A1C")]
    private QuestController QuestController
    {
        [Token(Token = "0x6016D57")]
        [Address(RVA = "0x16E77A0", Offset = "0x16E61A0", VA = "0x1816E77A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D57 token=0x6016D57 RVA=0x16E77A0"); }
    }

    [Token(Token = "0x17003A1D")]
    private AchievementsController AchievementsController
    {
        [Token(Token = "0x6016D58")]
        [Address(RVA = "0x16E77D0", Offset = "0x16E61D0", VA = "0x1816E77D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D58 token=0x6016D58 RVA=0x16E77D0"); }
    }

    [Token(Token = "0x17003A1E")]
    private IEftSession Session
    {
        [Token(Token = "0x6016D59")]
        [Address(RVA = "0x16E7800", Offset = "0x16E6200", VA = "0x1816E7800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D59 token=0x6016D59 RVA=0x16E7800"); }
    }

    [Token(Token = "0x17003A1F")]
    private IHealthController HealthController
    {
        [Token(Token = "0x6016D5A")]
        [Address(RVA = "0x16E7830", Offset = "0x16E6230", VA = "0x1816E7830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D5A token=0x6016D5A RVA=0x16E7830"); }
    }

    [Token(Token = "0x6016D5B")]
    [Address(RVA = "0x16E7850", Offset = "0x16E6250", VA = "0x1816E7850")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D5B token=0x6016D5B RVA=0x16E7850");
    }

    [Token(Token = "0x6016D5C")]
    [Address(RVA = "0x16E7BE0", Offset = "0x16E65E0", VA = "0x1816E7BE0")]
    private void StartDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D5C token=0x6016D5C RVA=0x16E7BE0");
    }

    [Token(Token = "0x6016D5D")]
    [Address(RVA = "0x16E8120", Offset = "0x16E6B20", VA = "0x1816E8120", Slot = "25")]
    public override void Show(TraderScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D5D token=0x6016D5D RVA=0x16E8120");
    }

    [Token(Token = "0x6016D5E")]
    [Address(RVA = "0x16E8B90", Offset = "0x16E7590", VA = "0x1816E8B90")]
    private void SetMode(ETraderMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D5E token=0x6016D5E RVA=0x16E8B90");
    }

    [Token(Token = "0x6016D5F")]
    [Address(RVA = "0x16E8C60", Offset = "0x16E7660", VA = "0x1816E8C60")]
    private void SpawnCards()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D5F token=0x6016D5F RVA=0x16E8C60");
    }

    [Token(Token = "0x6016D60")]
    [Address(RVA = "0x16E9200", Offset = "0x16E7C00", VA = "0x1816E9200")]
    private void DisposePreviousTrader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D60 token=0x6016D60 RVA=0x16E9200");
    }

    [Token(Token = "0x6016D61")]
    [Address(RVA = "0x16E9430", Offset = "0x16E7E30", VA = "0x1816E9430")]
    private void SelectTrader(Trader nextSelected, [Optional] [CanBeNull] TaskCompletionSource<IResult> tradingRequestCompletionSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D61 token=0x6016D61 RVA=0x16E9430");
    }

    [Token(Token = "0x6016D62")]
    [Address(RVA = "0x16EA1E0", Offset = "0x16E8BE0", VA = "0x1816EA1E0")]
    private void ConfigureUIContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D62 token=0x6016D62 RVA=0x16EA1E0");
    }

    [Token(Token = "0x6016D63")]
    [Address(RVA = "0x16EA410", Offset = "0x16E8E10", VA = "0x1816EA410")]
    private void OnSessionErrorHandler(EBackendErrorCode errorCode, string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D63 token=0x6016D63 RVA=0x16EA410");
    }

    [Token(Token = "0x6016D64")]
    [Address(RVA = "0x16EA4B0", Offset = "0x16E8EB0", VA = "0x1816EA4B0", Slot = "28")]
    private void EFT_002EIRefreshHandler_002EOnRefreshItem(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D64 token=0x6016D64 RVA=0x16EA4B0");
    }

    [Token(Token = "0x6016D65")]
    [Address(RVA = "0x16EA560", Offset = "0x16E8F60", VA = "0x1816EA560", Slot = "26")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D65 token=0x6016D65 RVA=0x16EA560");
    }

    [Token(Token = "0x6016D66")]
    [Address(RVA = "0x16EA610", Offset = "0x16E9010", VA = "0x1816EA610", Slot = "27")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D66 token=0x6016D66 RVA=0x16EA610");
    }

    [Token(Token = "0x6016D67")]
    [Address(RVA = "0x16EA6C0", Offset = "0x16E90C0", VA = "0x1816EA6C0")]
    private void LoyaltyChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D67 token=0x6016D67 RVA=0x16EA6C0");
    }

    [Token(Token = "0x6016D68")]
    [Address(RVA = "0x16EA7C0", Offset = "0x16E91C0", VA = "0x1816EA7C0")]
    private void TraderStatsChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D68 token=0x6016D68 RVA=0x16EA7C0");
    }

    [Token(Token = "0x6016D69")]
    [Address(RVA = "0x16EA800", Offset = "0x16E9200", VA = "0x1816EA800", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D69 token=0x6016D69 RVA=0x16EA800");
    }

    [Token(Token = "0x6016D6A")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D6A token=0x6016D6A RVA=0x142C8A0");
    }

    [Token(Token = "0x6016D6B")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D6B token=0x6016D6B RVA=0x90B070");
    }

    [Token(Token = "0x6016D6C")]
    [Address(RVA = "0x16EA910", Offset = "0x16E9310", VA = "0x1816EA910", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D6C token=0x6016D6C RVA=0x16EA910");
    }

    [Token(Token = "0x6016D6D")]
    [Address(RVA = "0x16EAA90", Offset = "0x16E9490", VA = "0x1816EAA90", Slot = "24")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D6D token=0x6016D6D RVA=0x16EAA90");
    }

    [Token(Token = "0x6016D6E")]
    [Address(RVA = "0x16EAB10", Offset = "0x16E9510", VA = "0x1816EAB10")]
    public TraderScreensGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D6E token=0x6016D6E RVA=0x16EAB10");
    }

    [Token(Token = "0x6016D6F")]
    [Address(RVA = "0x16EABF0", Offset = "0x16E95F0", VA = "0x1816EABF0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__45_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D6F token=0x6016D6F RVA=0x16EABF0");
    }
}
