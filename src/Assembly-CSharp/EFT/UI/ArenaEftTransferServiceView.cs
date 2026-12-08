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
using EFT.Achievements;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x20036C4")]
public sealed class ArenaEftTransferServiceView : ServiceView, SelectableItemContext.ISelectionContext
{
    [Serializable]
    [Token(Token = "0x20036C5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011895")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011896")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, int> _003C_003E9__23_1;

        [Token(Token = "0x4011897")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, ArenaEftTransferItem> _003C_003E9__97_0;

        [Token(Token = "0x6014FAD")]
        [Address(RVA = "0x14526F0", Offset = "0x14510F0", VA = "0x1814526F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FAD token=0x6014FAD RVA=0x14526F0");
        }

        [Token(Token = "0x6014FAE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FAE token=0x6014FAE RVA=0x6C2000");
        }

        [Token(Token = "0x6014FAF")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003Cget_RubLeftInStash_003Eb__23_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FAF token=0x6014FAF RVA=0x768970");
        }

        [Token(Token = "0x6014FB0")]
        [Address(RVA = "0x1452790", Offset = "0x1451190", VA = "0x181452790")]
        internal ArenaEftTransferItem _003CTransferItemsToArena_003Eb__97_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FB0 token=0x6014FB0 RVA=0x1452790");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20036C6")]
    [CompilerGenerated]
    private struct _003CTransferItemsToArena_003Ed__97 : IAsyncStateMachine
    {
        [Token(Token = "0x4011898")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011899")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x401189A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArenaEftTransferServiceView _003C_003E4__this;

        [Token(Token = "0x401189B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6014FB1")]
        [Address(RVA = "0x1452960", Offset = "0x1451360", VA = "0x181452960", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FB1 token=0x6014FB1 RVA=0x1452960");
        }

        [Token(Token = "0x6014FB2")]
        [Address(RVA = "0x1453140", Offset = "0x1451B40", VA = "0x181453140", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FB2 token=0x6014FB2 RVA=0x1453140");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20036C7")]
    [CompilerGenerated]
    private struct _003CUpdateNoArenaSyncTimer_003Ed__107 : IAsyncStateMachine
    {
        [Token(Token = "0x401189C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401189D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401189E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArenaEftTransferServiceView _003C_003E4__this;

        [Token(Token = "0x401189F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x40118A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6014FB3")]
        [Address(RVA = "0x14531B0", Offset = "0x1451BB0", VA = "0x1814531B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FB3 token=0x6014FB3 RVA=0x14531B0");
        }

        [Token(Token = "0x6014FB4")]
        [Address(RVA = "0x14535F0", Offset = "0x1451FF0", VA = "0x1814535F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FB4 token=0x6014FB4 RVA=0x14535F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20036C8")]
    [CompilerGenerated]
    private struct _003CUpdateTimer_003Ed__100 : IAsyncStateMachine
    {
        [Token(Token = "0x40118A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40118A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40118A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArenaEftTransferServiceView _003C_003E4__this;

        [Token(Token = "0x40118A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x40118A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6014FB5")]
        [Address(RVA = "0x1453650", Offset = "0x1452050", VA = "0x181453650", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FB5 token=0x6014FB5 RVA=0x1453650");
        }

        [Token(Token = "0x6014FB6")]
        [Address(RVA = "0x1453A90", Offset = "0x1452490", VA = "0x181453A90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FB6 token=0x6014FB6 RVA=0x1453A90");
        }
    }

    [Token(Token = "0x4011864")]
    private const int MEANING_DIGITS = 5;

    [Token(Token = "0x4011865")]
    public const string TAX_TOOLTIP_HEADER_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/Header";

    [Token(Token = "0x4011866")]
    public const string MONEY_TRANSFER_TOOLTIP_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/MoneyTransfer";

    [Token(Token = "0x4011867")]
    public const string CHARISMA_BONUS_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/CharismaBonus";

    [Token(Token = "0x4011868")]
    public const string STANDING_BONUS_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/StandingBonus";

    [Token(Token = "0x4011869")]
    public const string ITEM_TRANSFER_TOOLTIP_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/ItemTransfer";

    [Token(Token = "0x401186A")]
    public const string TRANSFER_UNAVAILABLE_HEADER_LOCALIZATION_KEY =
        "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/ServiceUnavaliable";

    [Token(Token = "0x401186B")]
    public const string NOT_ENOUGH_MONEY_FOR_TAX_TOOLTIP_LOCALIZATION_KEY =
        "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/NotEnoughMoneyForTax";

    [Token(Token = "0x401186C")]
    public const string LIMIT_EXHAUSTED_TOOLTIP_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/LimitExhausted";

    [Token(Token = "0x401186D")]
    public const string ARENA_NOT_PURCHASED_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/ArenaNotPurchased";

    [Token(Token = "0x401186E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x401186F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m__onInteractionLock;

    [Token(Token = "0x4011870")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GridView _stashView;

    [Token(Token = "0x4011871")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ArenaEftItemTransferGridView _transferView;

    [Token(Token = "0x4011872")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private DefaultUIButton _dealButton;

    [Token(Token = "0x4011873")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private DefaultUIButton _cancelButton;

    [Token(Token = "0x4011874")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TMP_Text[] _itemsSendTimerTexts;

    [Token(Token = "0x4011875")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TMP_Text[] _transferTaxTexts;

    [Token(Token = "0x4011876")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _dealButtonDisabledText;

    [Token(Token = "0x4011877")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _updateTimer;

    [Token(Token = "0x4011878")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Color _defaultTransferedColor;

    [Token(Token = "0x4011879")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Color _overflowTransferedColor;

    [Token(Token = "0x401187A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI _transferredToArenaMaxValue;

    [Token(Token = "0x401187B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _commissionTooltipRublesColor;

    [Token(Token = "0x401187C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _taxTooltipTriggerZone;

    [Token(Token = "0x401187D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private ReferenceGrid _transferGrid;

    [Token(Token = "0x401187E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private ItemController _fakeController;

    [Token(Token = "0x401187F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Trader _trader;

    [Token(Token = "0x4011880")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Profile _profile;

    [Token(Token = "0x4011881")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Stash _stash;

    [Token(Token = "0x4011882")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private IEftSession _session;

    [Token(Token = "0x4011883")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private bool _isArenaPurchased;

    [Token(Token = "0x4011884")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x131")]
    private bool _isGameSynced;

    [Token(Token = "0x4011885")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x132")]
    private bool _interactionLock;

    [Token(Token = "0x4011886")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private List<CompoundTooltipTextBlockInfo> _taxTooltipTextData;

    [Token(Token = "0x4011887")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private CompoundTooltip _taxTooltip;

    [Token(Token = "0x4011888")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private int _rubblesReadyToTransfer;

    [Token(Token = "0x4011889")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    private bool _isLimitOverflowed;

    [Token(Token = "0x401188A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14D")]
    private bool _isNeedToRestartTimer;

    [Token(Token = "0x401188B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private DateTime _resetDateTime;

    [Token(Token = "0x401188C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private CancellationTokenSource _timerCancellation;

    [Token(Token = "0x401188D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private bool _isNoArenaSyncTimerActive;

    [Token(Token = "0x401188E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private CancellationTokenSource _noArenaSyncTimerCancellation;

    [Token(Token = "0x401188F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private DateTime _noArenaSyncResetDateTime;

    [Token(Token = "0x4011890")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private int _noArenaSyncTimerTimesLaunched;

    [Token(Token = "0x4011891")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private HashSet<Item> _selectedItems;

    [Token(Token = "0x4011892")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private Dictionary<Item, int> _itemTaxDictionary;

    [Token(Token = "0x4011893")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private DateTime _countdownEndTime;

    [Token(Token = "0x4011894")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private bool _isCountdownStarted;

    [Token(Token = "0x170036EA")]
    private Profile.MoneyTransferLimitData TransferLimitsData
    {
        [Token(Token = "0x6014F6D")]
        [Address(RVA = "0x144B940", Offset = "0x144A340", VA = "0x18144B940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F6D token=0x6014F6D RVA=0x144B940"); }
    }

    [Token(Token = "0x170036EB")]
    private int CharismaLevel
    {
        [Token(Token = "0x6014F6E")]
        [Address(RVA = "0x144B970", Offset = "0x144A370", VA = "0x18144B970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F6E token=0x6014F6E RVA=0x144B970"); }
    }

    [Token(Token = "0x170036EC")]
    private ArenaEftTransferGlobalSettings GlobalTransferSettings
    {
        [Token(Token = "0x6014F6F")]
        [Address(RVA = "0x144B9D0", Offset = "0x144A3D0", VA = "0x18144B9D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F6F token=0x6014F6F RVA=0x144B9D0"); }
    }

    [Token(Token = "0x170036ED")]
    private decimal CharismaAndTradingRepTaxComponent
    {
        [Token(Token = "0x6014F70")]
        [Address(RVA = "0x144BA40", Offset = "0x144A440", VA = "0x18144BA40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F70 token=0x6014F70 RVA=0x144BA40"); }
    }

    [Token(Token = "0x170036EE")]
    private decimal CharismaTaxDecreaseCoefficient
    {
        [Token(Token = "0x6014F71")]
        [Address(RVA = "0x144BBE0", Offset = "0x144A5E0", VA = "0x18144BBE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F71 token=0x6014F71 RVA=0x144BBE0"); }
    }

    [Token(Token = "0x170036EF")]
    private decimal StandingTaxDecreaseCoefficient
    {
        [Token(Token = "0x6014F72")]
        [Address(RVA = "0x144BD80", Offset = "0x144A780", VA = "0x18144BD80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F72 token=0x6014F72 RVA=0x144BD80"); }
    }

    [Token(Token = "0x170036F0")]
    private int RubLeftInStash
    {
        [Token(Token = "0x6014F73")]
        [Address(RVA = "0x144BF90", Offset = "0x144A990", VA = "0x18144BF90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F73 token=0x6014F73 RVA=0x144BF90"); }
    }

    [Token(Token = "0x170036F1")]
    private int TransferCountdownTimeSeconds
    {
        [Token(Token = "0x6014F74")]
        [Address(RVA = "0x144C1A0", Offset = "0x144ABA0", VA = "0x18144C1A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F74 token=0x6014F74 RVA=0x144C1A0"); }
    }

    [Token(Token = "0x170036F2")]
    private bool InteractionLock
    {
        [Token(Token = "0x6014F79")]
        [Address(RVA = "0x144C5C0", Offset = "0x144AFC0", VA = "0x18144C5C0")]
        get
        {
            // Reimplemented token=0x06014F79 nativeRVA=0x144C5C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactionLock;
        }
        [Token(Token = "0x6014F7A")]
        [Address(RVA = "0x144C5D0", Offset = "0x144AFD0", VA = "0x18144C5D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F7A token=0x6014F7A RVA=0x144C5D0"); }
    }

    [Token(Token = "0x170036F3")]
    private bool IsCountdownStarted
    {
        [Token(Token = "0x6014F7B")]
        [Address(RVA = "0x144C5F0", Offset = "0x144AFF0", VA = "0x18144C5F0")]
        get
        {
            // Reimplemented token=0x06014F7B nativeRVA=0x144C5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isCountdownStarted;
        }
        [Token(Token = "0x6014F7C")]
        [Address(RVA = "0x144C600", Offset = "0x144B000", VA = "0x18144C600")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F7C token=0x6014F7C RVA=0x144C600"); }
    }

    [Token(Token = "0x14000425")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x6014F75")]
        [Address(RVA = "0x144C1C0", Offset = "0x144ABC0", VA = "0x18144C1C0", Slot = "21")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F75 token=0x6014F75 RVA=0x144C1C0"); }
        [Token(Token = "0x6014F76")]
        [Address(RVA = "0x144C2D0", Offset = "0x144ACD0", VA = "0x18144C2D0", Slot = "22")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F76 token=0x6014F76 RVA=0x144C2D0"); }
    }

    [Token(Token = "0x14000426")]
    private event Action _onInteractionLock
    {
        [Token(Token = "0x6014F77")]
        [Address(RVA = "0x144C3E0", Offset = "0x144ADE0", VA = "0x18144C3E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F77 token=0x6014F77 RVA=0x144C3E0"); }
        [Token(Token = "0x6014F78")]
        [Address(RVA = "0x144C4D0", Offset = "0x144AED0", VA = "0x18144C4D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F78 token=0x6014F78 RVA=0x144C4D0"); }
    }

    [Token(Token = "0x6014F7D")]
    [Address(RVA = "0x144C6F0", Offset = "0x144B0F0", VA = "0x18144C6F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F7D token=0x6014F7D RVA=0x144C6F0");
    }

    [Token(Token = "0x6014F7E")]
    [Address(RVA = "0x144C960", Offset = "0x144B360", VA = "0x18144C960")]
    private void SelectItemHandler(Item item, ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F7E token=0x6014F7E RVA=0x144C960");
    }

    [Token(Token = "0x6014F7F")]
    [Address(RVA = "0x144C9C0", Offset = "0x144B3C0", VA = "0x18144C9C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F7F token=0x6014F7F RVA=0x144C9C0");
    }

    [Token(Token = "0x6014F80")]
    [Address(RVA = "0x144CBD0", Offset = "0x144B5D0", VA = "0x18144CBD0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F80 token=0x6014F80 RVA=0x144CBD0");
    }

    [Token(Token = "0x6014F81")]
    [Address(RVA = "0x144CF30", Offset = "0x144B930", VA = "0x18144CF30", Slot = "20")]
    public override void Show(
        Trader trader,
        Profile profile,
        InventoryController controller,
        OfflineHealthController healthController,
        QuestBook quests,
        AchievementsBook achievements,
        ItemUiContext context,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F81 token=0x6014F81 RVA=0x144CF30");
    }

    [Token(Token = "0x6014F82")]
    [Address(RVA = "0x144DC30", Offset = "0x144C630", VA = "0x18144DC30")]
    private void SelectItem(Item item, [Optional] ItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F82 token=0x6014F82 RVA=0x144DC30");
    }

    [Token(Token = "0x6014F83")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "19")]
    public override bool CheckAvailable(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F83 token=0x6014F83 RVA=0x746A10");
    }

    [Token(Token = "0x6014F84")]
    [Address(RVA = "0x144DF40", Offset = "0x144C940", VA = "0x18144DF40", Slot = "23")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
        ItemContext context,
        out string tooltip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F84 token=0x6014F84 RVA=0x144DF40");
    }

    [Token(Token = "0x6014F85")]
    [Address(RVA = "0x144E120", Offset = "0x144CB20", VA = "0x18144E120", Slot = "24")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F85 token=0x6014F85 RVA=0x144E120");
    }

    [Token(Token = "0x6014F86")]
    [Address(RVA = "0x144E180", Offset = "0x144CB80", VA = "0x18144E180")]
    private void OnCancelButtonClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F86 token=0x6014F86 RVA=0x144E180");
    }

    [Token(Token = "0x6014F87")]
    [Address(RVA = "0x144E290", Offset = "0x144CC90", VA = "0x18144E290")]
    private void OnDealButtonClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F87 token=0x6014F87 RVA=0x144E290");
    }

    [Token(Token = "0x6014F88")]
    [Address(RVA = "0x144E120", Offset = "0x144CB20", VA = "0x18144E120")]
    private bool IsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F88 token=0x6014F88 RVA=0x144E120");
    }

    [Token(Token = "0x6014F89")]
    [Address(RVA = "0x144E380", Offset = "0x144CD80", VA = "0x18144E380")]
    private decimal RoundTaxMultiplier(float multiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F89 token=0x6014F89 RVA=0x144E380");
    }

    [Token(Token = "0x6014F8A")]
    [Address(RVA = "0x144E5B0", Offset = "0x144CFB0", VA = "0x18144E5B0")]
    private int CalculateTransferTaxForSingleItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F8A token=0x6014F8A RVA=0x144E5B0");
    }

    [Token(Token = "0x6014F8B")]
    [Address(RVA = "0x144E960", Offset = "0x144D360", VA = "0x18144E960")]
    private int CalculateTotalTransferTax()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F8B token=0x6014F8B RVA=0x144E960");
    }

    [Token(Token = "0x6014F8C")]
    [Address(RVA = "0x144EB40", Offset = "0x144D540", VA = "0x18144EB40", Slot = "25")]
    private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F8C token=0x6014F8C RVA=0x144EB40");
    }

    [Token(Token = "0x6014F8D")]
    [Address(RVA = "0x144F130", Offset = "0x144DB30", VA = "0x18144F130")]
    private bool IsRubles(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F8D token=0x6014F8D RVA=0x144F130");
    }

    [Token(Token = "0x6014F8E")]
    [Address(RVA = "0x144F260", Offset = "0x144DC60", VA = "0x18144F260")]
    private void UpdateTransferLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F8E token=0x6014F8E RVA=0x144F260");
    }

    [Token(Token = "0x6014F8F")]
    [Address(RVA = "0x144F440", Offset = "0x144DE40", VA = "0x18144F440")]
    private void UpdateTransferLimitLabel(int moneyToTransfer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F8F token=0x6014F8F RVA=0x144F440");
    }

    [Token(Token = "0x6014F90")]
    [Address(RVA = "0x144F5E0", Offset = "0x144DFE0", VA = "0x18144F5E0")]
    private void UpdateDealButtonPrice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F90 token=0x6014F90 RVA=0x144F5E0");
    }

    [Token(Token = "0x6014F91")]
    [Address(RVA = "0x144F920", Offset = "0x144E320", VA = "0x18144F920")]
    private void UpdateDealButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F91 token=0x6014F91 RVA=0x144F920");
    }

    [Token(Token = "0x6014F92")]
    [Address(RVA = "0x14500A0", Offset = "0x144EAA0", VA = "0x1814500A0")]
    private void ClearAllSelectedItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F92 token=0x6014F92 RVA=0x14500A0");
    }

    [Token(Token = "0x6014F93")]
    [Address(RVA = "0x14503C0", Offset = "0x144EDC0", VA = "0x1814503C0")]
    [AsyncStateMachine(typeof(_003CTransferItemsToArena_003Ed__97))]
    private Task<IResult> TransferItemsToArena()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F93 token=0x6014F93 RVA=0x14503C0");
    }

    [Token(Token = "0x6014F94")]
    [Address(RVA = "0x1450540", Offset = "0x144EF40", VA = "0x181450540")]
    private void UpdateResetDateTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F94 token=0x6014F94 RVA=0x1450540");
    }

    [Token(Token = "0x6014F95")]
    [Address(RVA = "0x14505D0", Offset = "0x144EFD0", VA = "0x1814505D0")]
    private void PrepareTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F95 token=0x6014F95 RVA=0x14505D0");
    }

    [Token(Token = "0x6014F96")]
    [Address(RVA = "0x1450730", Offset = "0x144F130", VA = "0x181450730")]
    [AsyncStateMachine(typeof(_003CUpdateTimer_003Ed__100))]
    private Task UpdateTimer(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F96 token=0x6014F96 RVA=0x1450730");
    }

    [Token(Token = "0x6014F97")]
    [Address(RVA = "0x1450930", Offset = "0x144F330", VA = "0x181450930")]
    private void UpdateTimer(TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F97 token=0x6014F97 RVA=0x1450930");
    }

    [Token(Token = "0x6014F98")]
    [Address(RVA = "0x14509D0", Offset = "0x144F3D0", VA = "0x1814509D0")]
    private void StopTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F98 token=0x6014F98 RVA=0x14509D0");
    }

    [Token(Token = "0x6014F99")]
    [Address(RVA = "0x1450A70", Offset = "0x144F470", VA = "0x181450A70")]
    private void TrickLimitsUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F99 token=0x6014F99 RVA=0x1450A70");
    }

    [Token(Token = "0x6014F9A")]
    [Address(RVA = "0x1450AF0", Offset = "0x144F4F0", VA = "0x181450AF0")]
    private DateTime AddTimeToNoArenaSyncTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F9A token=0x6014F9A RVA=0x1450AF0");
    }

    [Token(Token = "0x6014F9B")]
    [Address(RVA = "0x1450C90", Offset = "0x144F690", VA = "0x181450C90")]
    private void StopNoArenaSyncTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F9B token=0x6014F9B RVA=0x1450C90");
    }

    [Token(Token = "0x6014F9C")]
    [Address(RVA = "0x1450D30", Offset = "0x144F730", VA = "0x181450D30")]
    private void ActivateNoArenaSyncTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F9C token=0x6014F9C RVA=0x1450D30");
    }

    [Token(Token = "0x6014F9D")]
    [Address(RVA = "0x1450EA0", Offset = "0x144F8A0", VA = "0x181450EA0")]
    [AsyncStateMachine(typeof(_003CUpdateNoArenaSyncTimer_003Ed__107))]
    private Task UpdateNoArenaSyncTimer(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F9D token=0x6014F9D RVA=0x1450EA0");
    }

    [Token(Token = "0x6014F9E")]
    [Address(RVA = "0x14510A0", Offset = "0x144FAA0", VA = "0x1814510A0")]
    private int CalculateTransferTaxForEnumerable(IEnumerable<Item> itemsCollection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F9E token=0x6014F9E RVA=0x14510A0");
    }

    [Token(Token = "0x6014F9F")]
    [Address(RVA = "0x14512A0", Offset = "0x144FCA0", VA = "0x1814512A0")]
    private int CalculateRawRubleTransferTax()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F9F token=0x6014F9F RVA=0x14512A0");
    }

    [Token(Token = "0x6014FA0")]
    [Address(RVA = "0x1451350", Offset = "0x144FD50", VA = "0x181451350")]
    private int CalculateRawItemsTransferTax()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA0 token=0x6014FA0 RVA=0x1451350");
    }

    [Token(Token = "0x6014FA1")]
    [Address(RVA = "0x1451400", Offset = "0x144FE00", VA = "0x181451400")]
    private string GenerateCommissionTooltipString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA1 token=0x6014FA1 RVA=0x1451400");
    }

    [Token(Token = "0x6014FA2")]
    [Address(RVA = "0x1451DC0", Offset = "0x14507C0", VA = "0x181451DC0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA2 token=0x6014FA2 RVA=0x1451DC0");
    }

    [Token(Token = "0x6014FA3")]
    [Address(RVA = "0x1452020", Offset = "0x1450A20", VA = "0x181452020")]
    public ArenaEftTransferServiceView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA3 token=0x6014FA3 RVA=0x1452020");
    }

    [Token(Token = "0x6014FA4")]
    [Address(RVA = "0x1452190", Offset = "0x1450B90", VA = "0x181452190")]
    [CompilerGenerated]
    private bool _003Cget_RubLeftInStash_003Eb__23_0(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA4 token=0x6014FA4 RVA=0x1452190");
    }

    [Token(Token = "0x6014FA5")]
    [Address(RVA = "0x1452300", Offset = "0x1450D00", VA = "0x181452300")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__75_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA5 token=0x6014FA5 RVA=0x1452300");
    }

    [Token(Token = "0x6014FA6")]
    [Address(RVA = "0x14523B0", Offset = "0x1450DB0", VA = "0x1814523B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__75_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA6 token=0x6014FA6 RVA=0x14523B0");
    }

    [Token(Token = "0x6014FA7")]
    [Address(RVA = "0x14524B0", Offset = "0x1450EB0", VA = "0x1814524B0")]
    [CompilerGenerated]
    private bool _003CLateUpdate_003Eb__78_0(Task<IResult> _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA7 token=0x6014FA7 RVA=0x14524B0");
    }

    [Token(Token = "0x6014FA8")]
    [Address(RVA = "0x14524E0", Offset = "0x1450EE0", VA = "0x1814524E0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__79_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA8 token=0x6014FA8 RVA=0x14524E0");
    }

    [Token(Token = "0x6014FA9")]
    [Address(RVA = "0x1452580", Offset = "0x1450F80", VA = "0x181452580")]
    [CompilerGenerated]
    private void _003CShow_003Eb__79_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FA9 token=0x6014FA9 RVA=0x1452580");
    }

    [Token(Token = "0x6014FAA")]
    [Address(RVA = "0x14526C0", Offset = "0x14510C0", VA = "0x1814526C0")]
    [CompilerGenerated]
    private bool _003CCalculateRawRubleTransferTax_003Eb__109_0(Item x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FAA token=0x6014FAA RVA=0x14526C0");
    }

    [Token(Token = "0x6014FAB")]
    [Address(RVA = "0x14526D0", Offset = "0x14510D0", VA = "0x1814526D0")]
    [CompilerGenerated]
    private bool _003CCalculateRawItemsTransferTax_003Eb__110_0(Item x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FAB token=0x6014FAB RVA=0x14526D0");
    }

    [Token(Token = "0x6014FAC")]
    [Address(RVA = "0x14524B0", Offset = "0x1450EB0", VA = "0x1814524B0")]
    [CompilerGenerated]
    private bool _003CClose_003Eb__112_0(Task<IResult> _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FAC token=0x6014FAC RVA=0x14524B0");
    }
}
