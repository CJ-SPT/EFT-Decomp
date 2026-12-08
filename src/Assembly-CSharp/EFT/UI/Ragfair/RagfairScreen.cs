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
using EFT.HandBook;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004073")]
public sealed class RagfairScreen : UIScreen
{
    [Token(Token = "0x2004074")]
    private sealed class RagfairScreenDataLoadManager : IGetOffersDataLoadManager
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004075")]
        [CompilerGenerated]
        private struct _003CGetOffers_003Ed__8 : IAsyncStateMachine
        {
            [Token(Token = "0x4014F91")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4014F92")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Result<OffersData>> _003C_003Et__builder;

            [Token(Token = "0x4014F93")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public RagfairScreenDataLoadManager _003C_003E4__this;

            [Token(Token = "0x4014F94")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public RagFair ragfair;

            [Token(Token = "0x4014F95")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public bool updateCategories;

            [Token(Token = "0x4014F96")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<Result<OffersData>> _003C_003Eu__1;

            [Token(Token = "0x6018995")]
            [Address(RVA = "0x19661E0", Offset = "0x1964BE0", VA = "0x1819661E0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018995 token=0x6018995 RVA=0x19661E0");
            }

            [Token(Token = "0x6018996")]
            [Address(RVA = "0x1966A60", Offset = "0x1965460", VA = "0x181966A60", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018996 token=0x6018996 RVA=0x1966A60");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2004076")]
        [CompilerGenerated]
        private struct _003CLoadAutoExchange_003Ed__9 : IAsyncStateMachine
        {
            [Token(Token = "0x4014F97")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4014F98")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4014F99")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public RagfairScreenDataLoadManager _003C_003E4__this;

            [Token(Token = "0x4014F9A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x6018997")]
            [Address(RVA = "0x1966AD0", Offset = "0x19654D0", VA = "0x181966AD0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018997 token=0x6018997 RVA=0x1966AD0");
            }

            [Token(Token = "0x6018998")]
            [Address(RVA = "0x1966F00", Offset = "0x1965900", VA = "0x181966F00", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018998 token=0x6018998 RVA=0x1966F00");
            }
        }

        [Token(Token = "0x4014F8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly AutoExchange _autoExchange;

        [Token(Token = "0x4014F8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private bool _autoExchangeLoaded;

        [Token(Token = "0x4014F8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x19")]
        private bool _autoExchangeLoading;

        [Token(Token = "0x4014F90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private string HandbookId__BackingField;

        [Token(Token = "0x17003D70")]
        public string HandbookId
        {
            [Token(Token = "0x6018990")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018990 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.HandbookId__BackingField;
            }
            [Token(Token = "0x6018991")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018991 token=0x6018991 RVA=0x710A20"); }
        }

        [Token(Token = "0x6018992")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public RagfairScreenDataLoadManager(AutoExchange autoExchange)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018992 token=0x6018992 RVA=0x700780");
        }

        [Token(Token = "0x6018993")]
        [Address(RVA = "0x1965E30", Offset = "0x1964830", VA = "0x181965E30", Slot = "5")]
        [AsyncStateMachine(typeof(_003CGetOffers_003Ed__8))]
        public Task<Result<OffersData>> GetOffers(RagFair ragfair, bool updateCategories)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018993 token=0x6018993 RVA=0x1965E30");
        }

        [Token(Token = "0x6018994")]
        [Address(RVA = "0x1966030", Offset = "0x1964A30", VA = "0x181966030")]
        [AsyncStateMachine(typeof(_003CLoadAutoExchange_003Ed__9))]
        private Task LoadAutoExchange()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018994 token=0x6018994 RVA=0x1966030");
        }
    }

    [Serializable]
    [Token(Token = "0x2004077")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014F9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014F9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<IExchangeable, int>, bool> _003C_003E9__75_0;

        [Token(Token = "0x4014F9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__79_1;

        [Token(Token = "0x6018999")]
        [Address(RVA = "0x1966F60", Offset = "0x1965960", VA = "0x181966F60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018999 token=0x6018999 RVA=0x1966F60");
        }

        [Token(Token = "0x601899A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601899A token=0x601899A RVA=0x6C2000");
        }

        [Token(Token = "0x601899B")]
        [Address(RVA = "0x1967000", Offset = "0x1965A00", VA = "0x181967000")]
        internal bool _003COfferPurchaseHandler_003Eb__75_0(KeyValuePair<IExchangeable, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601899B token=0x601899B RVA=0x1967000");
        }

        [Token(Token = "0x601899C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003COfferRemovedHandler_003Eb__79_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601899C token=0x601899C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2004078")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x4014F9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IEftSession session;

        [Token(Token = "0x4014F9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Profile profile;

        [Token(Token = "0x4014FA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RagfairScreen _003C_003E4__this;

        [Token(Token = "0x601899D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601899D token=0x601899D RVA=0x6C2000");
        }

        [Token(Token = "0x601899E")]
        [Address(RVA = "0x1967060", Offset = "0x1965A60", VA = "0x181967060")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601899E token=0x601899E RVA=0x1967060");
        }

        [Token(Token = "0x601899F")]
        [Address(RVA = "0x1967140", Offset = "0x1965B40", VA = "0x181967140")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601899F token=0x601899F RVA=0x1967140");
        }
    }

    [Token(Token = "0x2004079")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass74_0
    {
        [Token(Token = "0x4014FA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RagfairScreen _003C_003E4__this;

        [Token(Token = "0x4014FA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Offer offer;

        [Token(Token = "0x4014FA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action callback;

        [Token(Token = "0x60189A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass74_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A0 token=0x60189A0 RVA=0x6C2000");
        }

        [Token(Token = "0x60189A1")]
        [Address(RVA = "0x19671F0", Offset = "0x1965BF0", VA = "0x1819671F0")]
        internal void _003COfferRenewHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A1 token=0x60189A1 RVA=0x19671F0");
        }
    }

    [Token(Token = "0x200407A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass79_0
    {
        [Token(Token = "0x4014FA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RagfairScreen _003C_003E4__this;

        [Token(Token = "0x4014FA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Offer offer;

        [Token(Token = "0x4014FA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action callback;

        [Token(Token = "0x60189A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass79_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A2 token=0x60189A2 RVA=0x6C2000");
        }

        [Token(Token = "0x60189A3")]
        [Address(RVA = "0x1967270", Offset = "0x1965C70", VA = "0x181967270")]
        internal void _003COfferRemovedHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A3 token=0x60189A3 RVA=0x1967270");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200407B")]
    [CompilerGenerated]
    private struct _003CAddOffer_003Ed__59 : IAsyncStateMachine
    {
        [Token(Token = "0x4014FA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014FA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014FA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RagfairScreen _003C_003E4__this;

        [Token(Token = "0x4014FAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60189A4")]
        [Address(RVA = "0x1967410", Offset = "0x1965E10", VA = "0x181967410", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A4 token=0x60189A4 RVA=0x1967410");
        }

        [Token(Token = "0x60189A5")]
        [Address(RVA = "0x1967750", Offset = "0x1966150", VA = "0x181967750", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A5 token=0x60189A5 RVA=0x1967750");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200407C")]
    [CompilerGenerated]
    private struct _003CPerformPurchase_003Ed__76 : IAsyncStateMachine
    {
        [Token(Token = "0x4014FAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014FAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014FAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RagfairScreen _003C_003E4__this;

        [Token(Token = "0x4014FAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CommoditiesToPurchase newPurchases;

        [Token(Token = "0x4014FAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x60189A6")]
        [Address(RVA = "0x19677B0", Offset = "0x19661B0", VA = "0x1819677B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A6 token=0x60189A6 RVA=0x19677B0");
        }

        [Token(Token = "0x60189A7")]
        [Address(RVA = "0x1967DA0", Offset = "0x19667A0", VA = "0x181967DA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A7 token=0x60189A7 RVA=0x1967DA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200407D")]
    [CompilerGenerated]
    private struct _003CWaitForAddOfferEnable_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x4014FB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014FB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014FB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RagfairScreen _003C_003E4__this;

        [Token(Token = "0x4014FB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DateTime availableTime;

        [Token(Token = "0x4014FB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x4014FB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60189A8")]
        [Address(RVA = "0x1967E00", Offset = "0x1966800", VA = "0x181967E00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A8 token=0x60189A8 RVA=0x1967E00");
        }

        [Token(Token = "0x60189A9")]
        [Address(RVA = "0x1968300", Offset = "0x1966D00", VA = "0x181968300", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189A9 token=0x60189A9 RVA=0x1968300");
        }
    }

    [Token(Token = "0x4014F5D")]
    private const string RAGFAIR_REACHED_MAXIMUM_AMOUNT_OF_OFFERS = "ragfair/Reached maximum amount of offers";

    [Token(Token = "0x4014F5E")]
    private const string RAGFAIR_ARE_YOU_SURE_YOU_WANT_TO_REMOVE_YOUR_OFFER = "ragfair/Are you sure you want to remove your offer?";

    [Token(Token = "0x4014F5F")]
    private const string RAGFAIR_CURRENT_PLAYER_LEVEL = "Ragfair/CurrentPlayerLevel{0}";

    [Token(Token = "0x4014F60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private DefaultUIButton _addOfferButton;

    [Token(Token = "0x4014F61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _playerLevelLabel;

    [Token(Token = "0x4014F62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _offerButtonLockIcon;

    [Token(Token = "0x4014F63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _filterButton;

    [Token(Token = "0x4014F64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private RectTransform _requirementsWindowContainer;

    [Token(Token = "0x4014F65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _myRagfairRating;

    [Token(Token = "0x4014F66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _positiveReputation;

    [Token(Token = "0x4014F67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _negativeReputation;

    [Token(Token = "0x4014F68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _myOffersCount;

    [Token(Token = "0x4014F69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI _myOffersCurrentCount;

    [Token(Token = "0x4014F6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI _myOffersMaxCount;

    [Token(Token = "0x4014F6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private OfferViewList _offersListTemplate;

    [Token(Token = "0x4014F6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private RectTransform _offersListContainer;

    [Token(Token = "0x4014F6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private DisplayMoneyPanel _moneyCountPanel;

    [Token(Token = "0x4014F6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private UIAnimatedToggleSpawner _allOffersToggle;

    [Token(Token = "0x4014F6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private UIAnimatedToggleSpawner _wishListToggle;

    [Token(Token = "0x4014F70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private UIAnimatedToggleSpawner _myOffersToggle;

    [Token(Token = "0x4014F71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4014F72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private RenewOfferWindow _renewOfferWindow;

    [Token(Token = "0x4014F73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private HandoverRagfairMoneyWindow _handoverMoneyWindow;

    [Token(Token = "0x4014F74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private RagfairFilterWindow _filterWindow;

    [Token(Token = "0x4014F75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private OfferViewList _allOffersList;

    [Token(Token = "0x4014F76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private OfferViewList _wishList;

    [Token(Token = "0x4014F77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private OfferViewList _myOffersList;

    [Token(Token = "0x4014F78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private HandoverExchangeableItemsWindow _handoverItemsWindow;

    [Token(Token = "0x4014F79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private Profile _profile;

    [Token(Token = "0x4014F7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4014F7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private CompoundItem[] _lootItems;

    [Token(Token = "0x4014F7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Dictionary<MongoID, Profile.TraderInfo> _traders;

    [Token(Token = "0x4014F7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private InsuranceCompany _insuranceCompany;

    [Token(Token = "0x4014F7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private SocialNetwork _social;

    [Token(Token = "0x4014F7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private RagFair _ragfair;

    [Token(Token = "0x4014F80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private Handbook _handbook;

    [Token(Token = "0x4014F81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private RagfairSearch _ragfairSearch;

    [Token(Token = "0x4014F82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private OfferViewList _selectedTab;

    [Token(Token = "0x4014F83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private int _maxCount;

    [Token(Token = "0x4014F84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AC")]
    private bool _returnToBuilds;

    [Token(Token = "0x4014F85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AD")]
    private bool _ragfairAvailability;

    [Token(Token = "0x4014F86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private DialogWindowContext _addOfferContext;

    [Token(Token = "0x4014F87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private DialogWindowContext _purchaseWindowContext;

    [Token(Token = "0x4014F88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private WindowContext _filterWindowContext;

    [Token(Token = "0x4014F89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private CancellationTokenSource _tmpDisableAddOfferTokenSource;

    [Token(Token = "0x4014F8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private bool _isAddOfferButtonTemporaryDisabled;

    [Token(Token = "0x4014F8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private AutoExchange _autoExchange;

    [Token(Token = "0x4014F8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private RagfairScreenDataLoadManager _dataLoadManager;

    [Token(Token = "0x17003D6F")]
    private bool BuildFilterActive
    {
        [Token(Token = "0x6018965")]
        [Address(RVA = "0x195F180", Offset = "0x195DB80", VA = "0x18195F180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018965 token=0x6018965 RVA=0x195F180"); }
    }

    [Token(Token = "0x6018966")]
    [Address(RVA = "0x195F1C0", Offset = "0x195DBC0", VA = "0x18195F1C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018966 token=0x6018966 RVA=0x195F1C0");
    }

    [Token(Token = "0x6018967")]
    [Address(RVA = "0x195F5A0", Offset = "0x195DFA0", VA = "0x18195F5A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018967 token=0x6018967 RVA=0x195F5A0");
    }

    [Token(Token = "0x6018968")]
    [Address(RVA = "0x195F770", Offset = "0x195E170", VA = "0x18195F770")]
    private void ToggleFilterWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018968 token=0x6018968 RVA=0x195F770");
    }

    [Token(Token = "0x6018969")]
    [Address(RVA = "0x195FA40", Offset = "0x195E440", VA = "0x18195FA40")]
    private void FilterWindowClosed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018969 token=0x6018969 RVA=0x195FA40");
    }

    [Token(Token = "0x601896A")]
    [Address(RVA = "0x195FB40", Offset = "0x195E540", VA = "0x18195FB40")]
    public void Show(
        Profile profile,
        InventoryController inventoryController,
        CompoundItem[] lootItems,
        IHealthController healthController,
        IEftSession session,
        RagfairSearch search
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601896A token=0x601896A RVA=0x195FB40");
    }

    [Token(Token = "0x601896B")]
    [Address(RVA = "0x1960CA0", Offset = "0x195F6A0", VA = "0x181960CA0")]
    [AsyncStateMachine(typeof(_003CWaitForAddOfferEnable_003Ed__56))]
    private Task WaitForAddOfferEnable(DateTime availableTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601896B token=0x601896B RVA=0x1960CA0");
    }

    [Token(Token = "0x601896C")]
    [Address(RVA = "0x1960E70", Offset = "0x195F870", VA = "0x181960E70")]
    private void AddToWishlistHandler(MongoID templateId, EWishlistGroup groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601896C token=0x601896C RVA=0x1960E70");
    }

    [Token(Token = "0x601896D")]
    [Address(RVA = "0x1961030", Offset = "0x195FA30", VA = "0x181961030")]
    private void RemoveFromWishlistHandler(MongoID templateId, EWishlistGroup groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601896D token=0x601896D RVA=0x1961030");
    }

    [Token(Token = "0x601896E")]
    [Address(RVA = "0x1961120", Offset = "0x195FB20", VA = "0x181961120")]
    [AsyncStateMachine(typeof(_003CAddOffer_003Ed__59))]
    private Task AddOffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601896E token=0x601896E RVA=0x1961120");
    }

    [Token(Token = "0x601896F")]
    [Address(RVA = "0x19612D0", Offset = "0x195FCD0", VA = "0x1819612D0")]
    private void UpdateAddOfferButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601896F token=0x601896F RVA=0x19612D0");
    }

    [Token(Token = "0x6018970")]
    [Address(RVA = "0x1961430", Offset = "0x195FE30", VA = "0x181961430")]
    private void ToggleOnSilently(UIAnimatedToggleSpawner toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018970 token=0x6018970 RVA=0x1961430");
    }

    [Token(Token = "0x6018971")]
    [Address(RVA = "0x1961720", Offset = "0x1960120", VA = "0x181961720")]
    private void SelectAllOffersTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018971 token=0x6018971 RVA=0x1961720");
    }

    [Token(Token = "0x6018972")]
    [Address(RVA = "0x19617B0", Offset = "0x19601B0", VA = "0x1819617B0")]
    private void UpdateAvailability(RagFair.ERagFairStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018972 token=0x6018972 RVA=0x19617B0");
    }

    [Token(Token = "0x6018973")]
    [Address(RVA = "0x1961A50", Offset = "0x1960450", VA = "0x181961A50")]
    private void OnPerksChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018973 token=0x6018973 RVA=0x1961A50");
    }

    [Token(Token = "0x6018974")]
    [Address(RVA = "0x1961A70", Offset = "0x1960470", VA = "0x181961A70")]
    private bool IsAddOfferBlockedByPerk()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018974 token=0x6018974 RVA=0x1961A70");
    }

    [Token(Token = "0x6018975")]
    [Address(RVA = "0x1961A90", Offset = "0x1960490", VA = "0x181961A90")]
    private void UpdateAddOfferVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018975 token=0x6018975 RVA=0x1961A90");
    }

    [Token(Token = "0x6018976")]
    [Address(RVA = "0x1961B60", Offset = "0x1960560", VA = "0x181961B60")]
    private void RagFairAvailabilityHandler(RagFair.ERagFairStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018976 token=0x6018976 RVA=0x1961B60");
    }

    [Token(Token = "0x6018977")]
    [Address(RVA = "0x1961CF0", Offset = "0x19606F0", VA = "0x181961CF0")]
    private void OnFindByIdHandler(Offer offer, object id, bool reset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018977 token=0x6018977 RVA=0x1961CF0");
    }

    [Token(Token = "0x6018978")]
    [Address(RVA = "0x1961D90", Offset = "0x1960790", VA = "0x181961D90")]
    private void SelectTab(OfferViewList tabToOpen, OffersWithNodes offers, EViewListType type, [Optional] FilterRule? newRule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018978 token=0x6018978 RVA=0x1961D90");
    }

    [Token(Token = "0x6018979")]
    [Address(RVA = "0x1962560", Offset = "0x1960F60", VA = "0x181962560")]
    private void FindById(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018979 token=0x6018979 RVA=0x1962560");
    }

    [Token(Token = "0x601897A")]
    [Address(RVA = "0x1962650", Offset = "0x1961050", VA = "0x181962650")]
    private void UpdateMyOffersCount(EViewListType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601897A token=0x601897A RVA=0x1962650");
    }

    [Token(Token = "0x601897B")]
    [Address(RVA = "0x1962870", Offset = "0x1961270", VA = "0x181962870")]
    private void UpdateMoneyCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601897B token=0x601897B RVA=0x1962870");
    }

    [Token(Token = "0x601897C")]
    [Address(RVA = "0x19628C0", Offset = "0x19612C0", VA = "0x1819628C0")]
    private void UpdateRagfairRating(float rating, bool isRatingGrowing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601897C token=0x601897C RVA=0x19628C0");
    }

    [Token(Token = "0x601897D")]
    [Address(RVA = "0x1962A70", Offset = "0x1961470", VA = "0x181962A70")]
    private void OfferRenewHandler(Offer offer, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601897D token=0x601897D RVA=0x1962A70");
    }

    [Token(Token = "0x601897E")]
    [Address(RVA = "0x1962DA0", Offset = "0x19617A0", VA = "0x181962DA0")]
    private void OfferPurchaseHandler(bool displayInputField, Dictionary<IExchangeable, int> offers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601897E token=0x601897E RVA=0x1962DA0");
    }

    [Token(Token = "0x601897F")]
    [Address(RVA = "0x19631D0", Offset = "0x1961BD0", VA = "0x1819631D0")]
    [AsyncStateMachine(typeof(_003CPerformPurchase_003Ed__76))]
    private Task PerformPurchase(CommoditiesToPurchase newPurchases)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601897F token=0x601897F RVA=0x19631D0");
    }

    [Token(Token = "0x6018980")]
    [Address(RVA = "0x19633D0", Offset = "0x1961DD0", VA = "0x1819633D0")]
    private void SetPurchaseWindowProcessing(bool isProcessing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018980 token=0x6018980 RVA=0x19633D0");
    }

    [Token(Token = "0x6018981")]
    [Address(RVA = "0x19635D0", Offset = "0x1961FD0", VA = "0x1819635D0")]
    private void PerformPurchaseCallback(CommoditiesToPurchase newPurchases)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018981 token=0x6018981 RVA=0x19635D0");
    }

    [Token(Token = "0x6018982")]
    [Address(RVA = "0x19640C0", Offset = "0x1962AC0", VA = "0x1819640C0")]
    private void OfferRemovedHandler(Offer offer, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018982 token=0x6018982 RVA=0x19640C0");
    }

    [Token(Token = "0x6018983")]
    [Address(RVA = "0x1964430", Offset = "0x1962E30", VA = "0x181964430")]
    private void OfferClosedHandler(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018983 token=0x6018983 RVA=0x1964430");
    }

    [Token(Token = "0x6018984")]
    [Address(RVA = "0x19647E0", Offset = "0x19631E0", VA = "0x1819647E0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018984 token=0x6018984 RVA=0x19647E0");
    }

    [Token(Token = "0x6018985")]
    [Address(RVA = "0x1964BB0", Offset = "0x19635B0", VA = "0x181964BB0")]
    private void OnFilterRuleChangedHandler(RagFair.ESetFilterSource source, bool clear, bool updateCategories)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018985 token=0x6018985 RVA=0x1964BB0");
    }

    [Token(Token = "0x6018986")]
    [Address(RVA = "0x1964E10", Offset = "0x1963810", VA = "0x181964E10")]
    private void CancellableFilterAddedHandler(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018986 token=0x6018986 RVA=0x1964E10");
    }

    [Token(Token = "0x6018987")]
    [Address(RVA = "0x1965050", Offset = "0x1963A50", VA = "0x181965050")]
    private void CancellableFilterRemovedHandler(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018987 token=0x6018987 RVA=0x1965050");
    }

    [Token(Token = "0x6018988")]
    [Address(RVA = "0x1965150", Offset = "0x1963B50", VA = "0x181965150", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018988 token=0x6018988 RVA=0x1965150");
    }

    [Token(Token = "0x6018989")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public RagfairScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018989 token=0x6018989 RVA=0xDC8C00");
    }

    [Token(Token = "0x601898A")]
    [Address(RVA = "0x19659A0", Offset = "0x19643A0", VA = "0x1819659A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__51_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601898A token=0x601898A RVA=0x19659A0");
    }

    [Token(Token = "0x601898B")]
    [Address(RVA = "0x1965BE0", Offset = "0x19645E0", VA = "0x181965BE0")]
    [CompilerGenerated]
    private void _003CAwake_003Eg__ClearIdFilter_007C51_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601898B token=0x601898B RVA=0x1965BE0");
    }

    [Token(Token = "0x601898C")]
    [Address(RVA = "0x1965C30", Offset = "0x1964630", VA = "0x181965C30")]
    [CompilerGenerated]
    private void _003CStart_003Eb__52_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601898C token=0x601898C RVA=0x1965C30");
    }

    [Token(Token = "0x601898D")]
    [Address(RVA = "0x1965C40", Offset = "0x1964640", VA = "0x181965C40")]
    [CompilerGenerated]
    private void _003CStart_003Eb__52_1(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601898D token=0x601898D RVA=0x1965C40");
    }

    [Token(Token = "0x601898E")]
    [Address(RVA = "0x1965CC0", Offset = "0x19646C0", VA = "0x181965CC0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__52_2(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601898E token=0x601898E RVA=0x1965CC0");
    }

    [Token(Token = "0x601898F")]
    [Address(RVA = "0x1965D70", Offset = "0x1964770", VA = "0x181965D70")]
    [CompilerGenerated]
    private void _003COfferPurchaseHandler_003Eg__PerformPurchaseSync_007C75_1(CommoditiesToPurchase commodities)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601898F token=0x601898F RVA=0x1965D70");
    }
}
