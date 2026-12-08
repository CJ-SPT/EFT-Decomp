// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004020")]
public sealed class HandoverRagfairMoneyWindow : BaseMessageWindow
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004021")]
    [CompilerGenerated]
    private struct _003C_003CValidateAcceptButton_003Eg__WaitForAutoExchange_007C31_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4014D1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014D1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014D1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HandoverRagfairMoneyWindow _003C_003E4__this;

        [Token(Token = "0x4014D20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x6018761")]
        [Address(RVA = "0x1931A60", Offset = "0x1930460", VA = "0x181931A60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018761 token=0x6018761 RVA=0x1931A60");
        }

        [Token(Token = "0x6018762")]
        [Address(RVA = "0x1931ED0", Offset = "0x19308D0", VA = "0x181931ED0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018762 token=0x6018762 RVA=0x1931ED0");
        }
    }

    [Serializable]
    [Token(Token = "0x2004022")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014D21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014D22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<IExchangeable, int>, int> _003C_003E9__29_2;

        [Token(Token = "0x4014D23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<IExchangeable, int>, IExchangeable> _003C_003E9__29_3;

        [Token(Token = "0x4014D24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<IExchangeable, int>, bool> _003C_003E9__30_0;

        [Token(Token = "0x4014D25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<IExchangeable, int>, DateTime> _003C_003E9__30_1;

        [Token(Token = "0x4014D26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<KeyValuePair<IExchangeable, int>, int> _003C_003E9__30_2;

        [Token(Token = "0x4014D27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<KeyValuePair<IExchangeable, int>, IExchangeable> _003C_003E9__30_4;

        [Token(Token = "0x4014D28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<KeyValuePair<IExchangeable, int>, bool> _003C_003E9__30_3;

        [Token(Token = "0x4014D29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<ItemReference, int> _003C_003E9__32_1;

        [Token(Token = "0x4014D2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<ItemReference, int> _003C_003E9__32_2;

        [Token(Token = "0x4014D2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<ItemReference, int> _003C_003E9__32_4;

        [Token(Token = "0x4014D2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<Money, bool> _003C_003E9__34_1;

        [Token(Token = "0x4014D2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<Money, int> _003C_003E9__34_2;

        [Token(Token = "0x4014D2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<KeyValuePair<ECurrencyType, int>, bool> _003C_003E9__35_1;

        [Token(Token = "0x4014D2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Func<CommodityToPurchase, int> _003C_003E9__35_0;

        [Token(Token = "0x6018763")]
        [Address(RVA = "0x1931F30", Offset = "0x1930930", VA = "0x181931F30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018763 token=0x6018763 RVA=0x1931F30");
        }

        [Token(Token = "0x6018764")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018764 token=0x6018764 RVA=0x6C2000");
        }

        [Token(Token = "0x6018765")]
        [Address(RVA = "0x1931FD0", Offset = "0x19309D0", VA = "0x181931FD0")]
        internal int _003CAwake_003Eb__29_2(KeyValuePair<IExchangeable, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018765 token=0x6018765 RVA=0x1931FD0");
        }

        [Token(Token = "0x6018766")]
        [Address(RVA = "0x1932030", Offset = "0x1930A30", VA = "0x181932030")]
        internal IExchangeable _003CAwake_003Eb__29_3(KeyValuePair<IExchangeable, int> offer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018766 token=0x6018766 RVA=0x1932030");
        }

        [Token(Token = "0x6018767")]
        [Address(RVA = "0x1932070", Offset = "0x1930A70", VA = "0x181932070")]
        internal bool _003CShow_003Eb__30_0(KeyValuePair<IExchangeable, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018767 token=0x6018767 RVA=0x1932070");
        }

        [Token(Token = "0x6018768")]
        [Address(RVA = "0x19320E0", Offset = "0x1930AE0", VA = "0x1819320E0")]
        internal DateTime _003CShow_003Eb__30_1(KeyValuePair<IExchangeable, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018768 token=0x6018768 RVA=0x19320E0");
        }

        [Token(Token = "0x6018769")]
        [Address(RVA = "0x1932140", Offset = "0x1930B40", VA = "0x181932140")]
        internal int _003CShow_003Eb__30_2(KeyValuePair<IExchangeable, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018769 token=0x6018769 RVA=0x1932140");
        }

        [Token(Token = "0x601876A")]
        [Address(RVA = "0x19321A0", Offset = "0x1930BA0", VA = "0x1819321A0")]
        internal IExchangeable _003CShow_003Eb__30_4(KeyValuePair<IExchangeable, int> offer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601876A token=0x601876A RVA=0x19321A0");
        }

        [Token(Token = "0x601876B")]
        [Address(RVA = "0x19321E0", Offset = "0x1930BE0", VA = "0x1819321E0")]
        internal bool _003CShow_003Eb__30_3(KeyValuePair<IExchangeable, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601876B token=0x601876B RVA=0x19321E0");
        }

        [Token(Token = "0x601876C")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CRecalculateReferences_003Eb__32_1(ItemReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601876C token=0x601876C RVA=0x768970");
        }

        [Token(Token = "0x601876D")]
        [Address(RVA = "0x1932240", Offset = "0x1930C40", VA = "0x181932240")]
        internal int _003CRecalculateReferences_003Eb__32_2(ItemReference y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601876D token=0x601876D RVA=0x1932240");
        }

        [Token(Token = "0x601876E")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CRecalculateReferences_003Eb__32_4(ItemReference y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601876E token=0x601876E RVA=0x768970");
        }

        [Token(Token = "0x601876F")]
        [Address(RVA = "0x1161370", Offset = "0x115FD70", VA = "0x181161370")]
        internal bool _003CUpdateItemsData_003Eb__34_1(Money item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601876F token=0x601876F RVA=0x1161370");
        }

        [Token(Token = "0x6018770")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CUpdateItemsData_003Eb__34_2(Money x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018770 token=0x6018770 RVA=0x768970");
        }

        [Token(Token = "0x6018771")]
        [Address(RVA = "0x1932260", Offset = "0x1930C60", VA = "0x181932260")]
        internal bool _003CUpdateWindowDescription_003Eb__35_1(KeyValuePair<ECurrencyType, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018771 token=0x6018771 RVA=0x1932260");
        }

        [Token(Token = "0x6018772")]
        [Address(RVA = "0x9381C0", Offset = "0x936BC0", VA = "0x1809381C0")]
        internal int _003CUpdateWindowDescription_003Eb__35_0(CommodityToPurchase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018772 token=0x6018772 RVA=0x9381C0");
        }
    }

    [Token(Token = "0x2004023")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x4014D30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int newCount;

        [Token(Token = "0x6018773")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018773 token=0x6018773 RVA=0x6C2000");
        }

        [Token(Token = "0x6018774")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        internal int _003CAwake_003Eb__4(KeyValuePair<IExchangeable, int> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018774 token=0x6018774 RVA=0x804E20");
        }
    }

    [Token(Token = "0x2004024")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4014D31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int selectedCount;

        [Token(Token = "0x6018775")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018775 token=0x6018775 RVA=0x6C2000");
        }

        [Token(Token = "0x6018776")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        internal int _003CShow_003Eb__5(KeyValuePair<IExchangeable, int> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018776 token=0x6018776 RVA=0x804E20");
        }
    }

    [Token(Token = "0x2004025")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x4014D32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ECurrencyType moneyType;

        [Token(Token = "0x6018777")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018777 token=0x6018777 RVA=0x6C2000");
        }

        [Token(Token = "0x6018778")]
        [Address(RVA = "0x19322A0", Offset = "0x1930CA0", VA = "0x1819322A0")]
        internal bool _003CRecalculateReferences_003Eb__0(ItemReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018778 token=0x6018778 RVA=0x19322A0");
        }
    }

    [Token(Token = "0x2004026")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_1
    {
        [Token(Token = "0x4014D33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x6018779")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018779 token=0x6018779 RVA=0x6C2000");
        }

        [Token(Token = "0x601877A")]
        [Address(RVA = "0x1932380", Offset = "0x1930D80", VA = "0x181932380")]
        internal bool _003CRecalculateReferences_003Eb__3(ItemReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601877A token=0x601877A RVA=0x1932380");
        }
    }

    [Token(Token = "0x2004027")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x4014D34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CurrencyUtil.CurrencyData currencyData;

        [Token(Token = "0x601877B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601877B token=0x601877B RVA=0x6C2000");
        }

        [Token(Token = "0x601877C")]
        [Address(RVA = "0x19324B0", Offset = "0x1930EB0", VA = "0x1819324B0")]
        internal bool _003CUpdateItemsData_003Eb__0(Money item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601877C token=0x601877C RVA=0x19324B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004028")]
    [CompilerGenerated]
    private struct _003CResultAction_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x4014D35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014D36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014D37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HandoverRagfairMoneyWindow _003C_003E4__this;

        [Token(Token = "0x4014D38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private bool _003CmoneyCheck_003E5__2;

        [Token(Token = "0x4014D39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private AutoExchange.AutoExchangeData _003CexchangeData_003E5__3;

        [Token(Token = "0x4014D3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x601877D")]
        [Address(RVA = "0x19325D0", Offset = "0x1930FD0", VA = "0x1819325D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601877D token=0x601877D RVA=0x19325D0");
        }

        [Token(Token = "0x601877E")]
        [Address(RVA = "0x1933220", Offset = "0x1931C20", VA = "0x181933220", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601877E token=0x601877E RVA=0x1933220");
        }
    }

    [Token(Token = "0x4014D04")]
    private const string NOT_ENOUGH_MONEY_MESSAGE = "ragfair/You don't have enough money for the transaction";

    [Token(Token = "0x4014D05")]
    private const string PURCHASE_CONFIRMATION_ONE_ITEM = "ragfair/Are you sure you want to buy {0} ({1}) for {2}?";

    [Token(Token = "0x4014D06")]
    private const string PURCHASE_CONFIRMATION_MULTIPLE_ITEMS = "Are you sure you want to buy selected items for {0}?";

    [Token(Token = "0x4014D07")]
    private const string ITEM_PURCHASE = "ragfair/Item purchase";

    [Token(Token = "0x4014D08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _countPanel;

    [Token(Token = "0x4014D09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TMP_InputField _inputField;

    [Token(Token = "0x4014D0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private CustomTextMeshProUGUI _maxCountLabel;

    [Token(Token = "0x4014D0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Button _allItemsButton;

    [Token(Token = "0x4014D0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private GameObject _loadingSpinner;

    [NonSerialized]
    [Token(Token = "0x4014D0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public Dictionary<IExchangeable, int> Goods;

    [Token(Token = "0x4014D0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private CommoditiesToPurchase _items;

    [Token(Token = "0x4014D0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Item[] _playerItems;

    [Token(Token = "0x4014D10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Action<CommoditiesToPurchase> _accept;

    [Token(Token = "0x4014D11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private DateTime _endTime;

    [Token(Token = "0x4014D12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private EMemberCategory _type;

    [Token(Token = "0x4014D13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private IEnumerator _timerWorker;

    [Token(Token = "0x4014D14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private bool _canShowCloseButton;

    [Token(Token = "0x4014D15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private AutoExchange _autoExchange;

    [Token(Token = "0x4014D16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private Inventory _inventory;

    [Token(Token = "0x4014D17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Dictionary<ECurrencyType, int> _neededAmount;

    [Token(Token = "0x4014D18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Dictionary<ECurrencyType, int> _existingAmount;

    [Token(Token = "0x4014D19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private bool _purchaseProcessing;

    [Token(Token = "0x4014D1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x181")]
    private bool _acceptWasAvailable;

    [Token(Token = "0x4014D1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private DialogWindowContext _dialogContext;

    [Token(Token = "0x4014D1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private TaskCompletionSource _exchangeLoadingEnableTaskCompletionSource;

    [Token(Token = "0x17003D1D")]
    private TimeSpan TimeLeft
    {
        [Token(Token = "0x601874C")]
        [Address(RVA = "0x192D6C0", Offset = "0x192C0C0", VA = "0x18192D6C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601874C token=0x601874C RVA=0x192D6C0"); }
    }

    [Token(Token = "0x17003D1E")]
    protected override bool CloseOnAccept
    {
        [Token(Token = "0x601874D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "41")]
        get
        {
            // Reimplemented token=0x0601874D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x601874E")]
    [Address(RVA = "0x192D760", Offset = "0x192C160", VA = "0x18192D760", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601874E token=0x601874E RVA=0x192D760");
    }

    [Token(Token = "0x601874F")]
    [Address(RVA = "0x192D8B0", Offset = "0x192C2B0", VA = "0x18192D8B0")]
    public DialogWindowContext Show(
        Inventory inventory,
        bool displayInputField,
        Dictionary<IExchangeable, int> goods,
        Action<CommoditiesToPurchase> acceptAction,
        bool canShowCloseButton,
        AutoExchange autoExchange
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601874F token=0x601874F RVA=0x192D8B0");
    }

    [Token(Token = "0x6018750")]
    [Address(RVA = "0x192E620", Offset = "0x192D020", VA = "0x18192E620")]
    private void ValidateAcceptButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018750 token=0x6018750 RVA=0x192E620");
    }

    [Token(Token = "0x6018751")]
    [Address(RVA = "0x192EA00", Offset = "0x192D400", VA = "0x18192EA00")]
    private void RecalculateReferences(Item[] playerItems, out Dictionary<ECurrencyType, int> neededAmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018751 token=0x6018751 RVA=0x192EA00");
    }

    [Token(Token = "0x6018752")]
    [Address(RVA = "0x192F970", Offset = "0x192E370", VA = "0x18192F970")]
    private void RefreshWindowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018752 token=0x6018752 RVA=0x192F970");
    }

    [Token(Token = "0x6018753")]
    [Address(RVA = "0x192F9A0", Offset = "0x192E3A0", VA = "0x18192F9A0")]
    private void UpdateItemsData(Item[] playerItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018753 token=0x6018753 RVA=0x192F9A0");
    }

    [Token(Token = "0x6018754")]
    [Address(RVA = "0x1930170", Offset = "0x192EB70", VA = "0x181930170")]
    private void UpdateWindowDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018754 token=0x6018754 RVA=0x1930170");
    }

    [Token(Token = "0x6018755")]
    [Address(RVA = "0x1930870", Offset = "0x192F270", VA = "0x181930870")]
    private void AcceptHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018755 token=0x6018755 RVA=0x1930870");
    }

    [Token(Token = "0x6018756")]
    [Address(RVA = "0x1930870", Offset = "0x192F270", VA = "0x181930870")]
    [AsyncStateMachine(typeof(_003CResultAction_003Ed__37))]
    private Task ResultAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018756 token=0x6018756 RVA=0x1930870");
    }

    [Token(Token = "0x6018757")]
    [Address(RVA = "0x1930A30", Offset = "0x192F430", VA = "0x181930A30")]
    private void CloseHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018757 token=0x6018757 RVA=0x1930A30");
    }

    [Token(Token = "0x6018758")]
    [Address(RVA = "0x1930B90", Offset = "0x192F590", VA = "0x181930B90")]
    private static string GetSpriteAlias(ECurrencyType moneyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018758 token=0x6018758 RVA=0x1930B90");
    }

    [Token(Token = "0x6018759")]
    [Address(RVA = "0x1930C50", Offset = "0x192F650", VA = "0x181930C50")]
    private void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018759 token=0x6018759 RVA=0x1930C50");
    }

    [Token(Token = "0x601875A")]
    [Address(RVA = "0x1930D60", Offset = "0x192F760", VA = "0x181930D60")]
    public void SetPurchaseProcessing(bool isProcessing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601875A token=0x601875A RVA=0x1930D60");
    }

    [Token(Token = "0x601875B")]
    [Address(RVA = "0x1931120", Offset = "0x192FB20", VA = "0x181931120", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601875B token=0x601875B RVA=0x1931120");
    }

    [Token(Token = "0x601875C")]
    [Address(RVA = "0x1931140", Offset = "0x192FB40", VA = "0x181931140", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601875C token=0x601875C RVA=0x1931140");
    }

    [Token(Token = "0x601875D")]
    [Address(RVA = "0x1931220", Offset = "0x192FC20", VA = "0x181931220")]
    public HandoverRagfairMoneyWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601875D token=0x601875D RVA=0x1931220");
    }

    [Token(Token = "0x601875E")]
    [Address(RVA = "0x1931340", Offset = "0x192FD40", VA = "0x181931340")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__29_0(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601875E token=0x601875E RVA=0x1931340");
    }

    [Token(Token = "0x601875F")]
    [Address(RVA = "0x19314D0", Offset = "0x192FED0", VA = "0x1819314D0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__29_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601875F token=0x601875F RVA=0x19314D0");
    }

    [Token(Token = "0x6018760")]
    [Address(RVA = "0x19318B0", Offset = "0x19302B0", VA = "0x1819318B0")]
    [AsyncStateMachine(typeof(_003C_003CValidateAcceptButton_003Eg__WaitForAutoExchange_007C31_0_003Ed))]
    [CompilerGenerated]
    private Task _003CValidateAcceptButton_003Eg__WaitForAutoExchange_007C31_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018760 token=0x6018760 RVA=0x19318B0");
    }
}
