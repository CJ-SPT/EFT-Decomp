// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.WeaponModding;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004050")]
public sealed class AddOfferWindow : Window<DialogWindowContext>, IAddHandler, IItemRelatedView, IRemoveHandler
{
    [Token(Token = "0x2004051")]
    private enum EAddOfferWarning
    {
        [Token(Token = "0x4014E56")]
        TooLittle,

        [Token(Token = "0x4014E57")]
        TooMuch,

        [Token(Token = "0x4014E58")]
        Pack,

        [Token(Token = "0x4014E59")]
        None,
    }

    [Serializable]
    [Token(Token = "0x2004052")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014E5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014E5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__72_0;

        [Token(Token = "0x4014E5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string, string> _003C_003E9__73_0;

        [Token(Token = "0x4014E5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<RequirementView, bool> _003C_003E9__73_1;

        [Token(Token = "0x6018886")]
        [Address(RVA = "0x1949D90", Offset = "0x1948790", VA = "0x181949D90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018886 token=0x6018886 RVA=0x1949D90");
        }

        [Token(Token = "0x6018887")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018887 token=0x6018887 RVA=0x6C2000");
        }

        [Token(Token = "0x6018888")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CEnsureTaxCorrect_003Eb__72_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018888 token=0x6018888 RVA=0x6C2000");
        }

        [Token(Token = "0x6018889")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003CSetPrices_003Eb__73_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018889 token=0x6018889 RVA=0x1455930");
        }

        [Token(Token = "0x601888A")]
        [Address(RVA = "0x1949E30", Offset = "0x1948830", VA = "0x181949E30")]
        internal bool _003CSetPrices_003Eb__73_1(RequirementView x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601888A token=0x601888A RVA=0x1949E30");
        }
    }

    [Token(Token = "0x2004053")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass64_0
    {
        [Token(Token = "0x4014E5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RequirementView requirementView;

        [Token(Token = "0x4014E5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AddOfferWindow _003C_003E4__this;

        [Token(Token = "0x601888B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass64_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601888B token=0x601888B RVA=0x6C2000");
        }

        [Token(Token = "0x601888C")]
        [Address(RVA = "0x1949E60", Offset = "0x1948860", VA = "0x181949E60")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601888C token=0x601888C RVA=0x1949E60");
        }
    }

    [Token(Token = "0x2004054")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass69_0
    {
        [Token(Token = "0x4014E60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Dictionary<Item, ItemAddress> offerItemDict;

        [Token(Token = "0x4014E61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AddOfferWindow _003C_003E4__this;

        [Token(Token = "0x601888D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass69_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601888D token=0x601888D RVA=0x6C2000");
        }

        [Token(Token = "0x601888E")]
        [Address(RVA = "0x1949FC0", Offset = "0x19489C0", VA = "0x181949FC0")]
        internal void _003CAddOffer_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601888E token=0x601888E RVA=0x1949FC0");
        }
    }

    [Token(Token = "0x2004055")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass70_0
    {
        [Token(Token = "0x4014E62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemTemplate template;

        [Token(Token = "0x4014E63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<RagfairItemRestrictions, bool> _003C_003E9__0;

        [Token(Token = "0x601888F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass70_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601888F token=0x601888F RVA=0x6C2000");
        }

        [Token(Token = "0x6018890")]
        [Address(RVA = "0x194A310", Offset = "0x1948D10", VA = "0x18194A310")]
        internal bool _003CCheckRestrictions_003Eb__0(RagfairItemRestrictions x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018890 token=0x6018890 RVA=0x194A310");
        }
    }

    [Token(Token = "0x4014E23")]
    private const int TIMER_VISUAL_OFFSET = 1;

    [Token(Token = "0x4014E24")]
    private const int REFRESH_COOLDOWN = 3;

    [Token(Token = "0x4014E25")]
    private const float TOO_LOW_PRICE_WARNING = 2f;

    [Token(Token = "0x4014E26")]
    private const float TOO_HIGH_PRICE_WARNING = 4f;

    [Token(Token = "0x4014E27")]
    private const string NO_SELECTED_ITEMS = "Ragfair/No selected item";

    [Token(Token = "0x4014E28")]
    private const string NO_AVAILABLE_ITEMS = "No available item";

    [Token(Token = "0x4014E29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _autoButton;

    [Token(Token = "0x4014E2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ItemInfoWindowLabels _labels;

    [Token(Token = "0x4014E2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Button _refreshButton;

    [Token(Token = "0x4014E2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TweenAnimatedButton _TweenAnimatedRefreshButton;

    [Token(Token = "0x4014E2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CameraImage _cameraImage;

    [Token(Token = "0x4014E2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private DefaultUIButton _addOfferButton;

    [Token(Token = "0x4014E2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TextMeshProUGUI _selectedCountLabel;

    [Token(Token = "0x4014E30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TextMeshProUGUI _categoryLabel;

    [Token(Token = "0x4014E31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TextMeshProUGUI _myOffersCount;

    [Token(Token = "0x4014E32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private TextMeshProUGUI _durationLabel;

    [Token(Token = "0x4014E33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private GridView _gridView;

    [Token(Token = "0x4014E34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private ItemMarketPricesPanel _pricesPanel;

    [Token(Token = "0x4014E35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private TextMeshProUGUI _estimatedRequirementsPrice;

    [Token(Token = "0x4014E36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private TextMeshProUGUI _taxPrice;

    [Token(Token = "0x4014E37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private TextMeshProUGUI _perItemLabel;

    [Token(Token = "0x4014E38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private UpdatableToggle _autoSelectSimilar;

    [Token(Token = "0x4014E39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private UpdatableToggle _sellInOnePieceToggle;

    [Token(Token = "0x4014E3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private CanvasGroup _sellInOnePieceGroup;

    [Token(Token = "0x4014E3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4014E3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [SerializeField]
    private GameObject _selectedItemPanel;

    [Token(Token = "0x4014E3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    private GameObject _noOfferPanel;

    [Token(Token = "0x4014E3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [SerializeField]
    private TextMeshProUGUI _noItemsText;

    [Token(Token = "0x4014E3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [SerializeField]
    private RequirementView[] _requirementViews;

    [Token(Token = "0x4014E40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [SerializeField]
    private DisplayMoneyPanel _moneyPanel;

    [Token(Token = "0x4014E41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [SerializeField]
    private RagfairReputationPanel _reputationPanel;

    [Token(Token = "0x4014E42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [SerializeField]
    private GridSortPanel _sortPanel;

    [Token(Token = "0x4014E43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [SerializeField]
    private TextMeshProUGUI _updatePricesTimerText;

    [Token(Token = "0x4014E44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private readonly List<RequirementView> _dynamicRequirementViews;

    [Token(Token = "0x4014E45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private RequirementView _rubRequirementView;

    [Token(Token = "0x4014E46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private readonly List<EAddOfferWarning> _passedWarnings;

    [Token(Token = "0x4014E47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4014E48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4014E49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private Handbook _handbook;

    [Token(Token = "0x4014E4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private RagFair _ragfair;

    [Token(Token = "0x4014E4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private Item _selectedItem;

    [Token(Token = "0x4014E4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private bool _sellInOnePiece;

    [Token(Token = "0x4014E4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D9")]
    private bool _canRefresh;

    [Token(Token = "0x4014E4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1DC")]
    private float _timer;

    [Token(Token = "0x4014E4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private double _requirementsCost;

    [Token(Token = "0x4014E50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private List<Slot> _cachedSlots;

    [Token(Token = "0x4014E51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private WeaponPreviewPool _weaponPreviewPool;

    [Token(Token = "0x4014E52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private WeaponPreview _weaponPreview;

    [Token(Token = "0x4014E53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private NewOfferItemContext _itemContext;

    [Token(Token = "0x4014E54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    private RagfairNewOfferContext _offerContext;

    [Token(Token = "0x17003D4D")]
    protected override bool ShowOnTop
    {
        [Token(Token = "0x601885F")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "35")]
        get
        {
            // Reimplemented token=0x0601885F nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003D4E")]
    protected override RectTransform RectTransform
    {
        [Token(Token = "0x6018860")]
        [Address(RVA = "0x1943740", Offset = "0x1942140", VA = "0x181943740", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018860 token=0x6018860 RVA=0x1943740"); }
    }

    [Token(Token = "0x17003D4F")]
    private int OfferItemCount
    {
        [Token(Token = "0x6018861")]
        [Address(RVA = "0x1943790", Offset = "0x1942190", VA = "0x181943790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018861 token=0x6018861 RVA=0x1943790"); }
    }

    [Token(Token = "0x17003D50")]
    private TimeSpan Duration
    {
        [Token(Token = "0x6018862")]
        [Address(RVA = "0x19437C0", Offset = "0x19421C0", VA = "0x1819437C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018862 token=0x6018862 RVA=0x19437C0"); }
    }

    [Token(Token = "0x17003D51")]
    private BarterTemplate[] Requirements
    {
        [Token(Token = "0x6018863")]
        [Address(RVA = "0x19438D0", Offset = "0x19422D0", VA = "0x1819438D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018863 token=0x6018863 RVA=0x19438D0"); }
    }

    [Token(Token = "0x17003D52")]
    private double DependentRequirementsCost
    {
        [Token(Token = "0x6018864")]
        [Address(RVA = "0x1943B50", Offset = "0x1942550", VA = "0x181943B50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018864 token=0x6018864 RVA=0x1943B50"); }
    }

    [Token(Token = "0x6018865")]
    [Address(RVA = "0x1943BA0", Offset = "0x19425A0", VA = "0x181943BA0", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018865 token=0x6018865 RVA=0x1943BA0");
    }

    [Token(Token = "0x6018866")]
    [Address(RVA = "0x1943E00", Offset = "0x1942800", VA = "0x181943E00")]
    public DialogWindowContext Show(
        InventoryController inventoryController,
        CompoundItem[] lootItems,
        RagFair ragfair,
        Handbook handbook,
        ItemUiContext itemUiContext,
        WeaponPreviewPool weaponPreviewPool,
        [Optional] Item itemToSelect
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018866 token=0x6018866 RVA=0x1943E00");
    }

    [Token(Token = "0x6018867")]
    [Address(RVA = "0x1945380", Offset = "0x1943D80", VA = "0x181945380")]
    private void PricesPanelOnOnPriceClick(float priceFloat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018867 token=0x6018867 RVA=0x1945380");
    }

    [Token(Token = "0x6018868")]
    [Address(RVA = "0x1945450", Offset = "0x1943E50", VA = "0x181945450")]
    public void UpdateRagfairRating(float rating, bool isRatingGrowing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018868 token=0x6018868 RVA=0x1945450");
    }

    [Token(Token = "0x6018869")]
    [Address(RVA = "0x1945490", Offset = "0x1943E90", VA = "0x181945490")]
    private void UpdateMoneyCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018869 token=0x6018869 RVA=0x1945490");
    }

    [Token(Token = "0x601886A")]
    [Address(RVA = "0x19454E0", Offset = "0x1943EE0", VA = "0x1819454E0")]
    private EAddOfferWarning CalculateCurrentWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601886A token=0x601886A RVA=0x19454E0");
    }

    [Token(Token = "0x601886B")]
    [Address(RVA = "0x1945740", Offset = "0x1944140", VA = "0x181945740")]
    private void AddOffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601886B token=0x601886B RVA=0x1945740");
    }

    [Token(Token = "0x601886C")]
    [Address(RVA = "0x1945FD0", Offset = "0x19449D0", VA = "0x181945FD0")]
    private IResult CheckRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601886C token=0x601886C RVA=0x1945FD0");
    }

    [Token(Token = "0x601886D")]
    [Address(RVA = "0x1946240", Offset = "0x1944C40", VA = "0x181946240")]
    private IResult CheckTemplateRestrictions(MongoID templateId, RagfairItemRestrictions restriction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601886D token=0x601886D RVA=0x1946240");
    }

    [Token(Token = "0x601886E")]
    [Address(RVA = "0x1946770", Offset = "0x1945170", VA = "0x181946770")]
    private static void EnsureTaxCorrect(InventoryController inventoryController, int taxPrice, int rubAmountBefore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601886E token=0x601886E RVA=0x1946770");
    }

    [Token(Token = "0x601886F")]
    [Address(RVA = "0x1946BA0", Offset = "0x19455A0", VA = "0x181946BA0")]
    private void SetPrices()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601886F token=0x601886F RVA=0x1946BA0");
    }

    [Token(Token = "0x6018870")]
    [Address(RVA = "0x1947910", Offset = "0x1946310", VA = "0x181947910")]
    private void SetSellInOnePiece(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018870 token=0x6018870 RVA=0x1947910");
    }

    [Token(Token = "0x6018871")]
    [Address(RVA = "0x1947A10", Offset = "0x1946410", VA = "0x181947A10", Slot = "41")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018871 token=0x6018871 RVA=0x1947A10");
    }

    [Token(Token = "0x6018872")]
    [Address(RVA = "0x1947B90", Offset = "0x1946590", VA = "0x181947B90", Slot = "42")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018872 token=0x6018872 RVA=0x1947B90");
    }

    [Token(Token = "0x6018873")]
    [Address(RVA = "0x1947D10", Offset = "0x1946710", VA = "0x181947D10")]
    private void SelectFirstAvailableItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018873 token=0x6018873 RVA=0x1947D10");
    }

    [Token(Token = "0x6018874")]
    [Address(RVA = "0x1947DB0", Offset = "0x19467B0", VA = "0x181947DB0")]
    private void SetNoAvailableItemsBanner(bool hasItemForRagfairSale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018874 token=0x6018874 RVA=0x1947DB0");
    }

    [Token(Token = "0x6018875")]
    [Address(RVA = "0x1947E00", Offset = "0x1946800", VA = "0x181947E00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018875 token=0x6018875 RVA=0x1947E00");
    }

    [Token(Token = "0x6018876")]
    [Address(RVA = "0x1948050", Offset = "0x1946A50", VA = "0x181948050")]
    private void RefreshButtonPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018876 token=0x6018876 RVA=0x1948050");
    }

    [Token(Token = "0x6018877")]
    [Address(RVA = "0x19481F0", Offset = "0x1946BF0", VA = "0x1819481F0")]
    private void AutoSelectSimilarChanged(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018877 token=0x6018877 RVA=0x19481F0");
    }

    [Token(Token = "0x6018878")]
    [Address(RVA = "0x1948210", Offset = "0x1946C10", VA = "0x181948210")]
    private void ItemChangedHandler(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018878 token=0x6018878 RVA=0x1948210");
    }

    [Token(Token = "0x6018879")]
    [Address(RVA = "0x19482C0", Offset = "0x1946CC0", VA = "0x1819482C0")]
    private void ItemSelectionChanged(Item item, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018879 token=0x6018879 RVA=0x19482C0");
    }

    [Token(Token = "0x601887A")]
    [Address(RVA = "0x1948B70", Offset = "0x1947570", VA = "0x181948B70")]
    private void SetupWeapon(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601887A token=0x601887A RVA=0x1948B70");
    }

    [Token(Token = "0x601887B")]
    [Address(RVA = "0x1948CD0", Offset = "0x19476D0", VA = "0x181948CD0")]
    private void OnNodePriceUpdatedHandler(Dictionary<string, float> dictionary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601887B token=0x601887B RVA=0x1948CD0");
    }

    [Token(Token = "0x601887C")]
    [Address(RVA = "0x1948E00", Offset = "0x1947800", VA = "0x181948E00", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601887C token=0x601887C RVA=0x1948E00");
    }

    [Token(Token = "0x601887D")]
    [Address(RVA = "0x1949760", Offset = "0x1948160", VA = "0x181949760")]
    public AddOfferWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601887D token=0x601887D RVA=0x1949760");
    }

    [Token(Token = "0x601887E")]
    [Address(RVA = "0x19499E0", Offset = "0x19483E0", VA = "0x1819499E0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__63_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601887E token=0x601887E RVA=0x19499E0");
    }

    [Token(Token = "0x601887F")]
    [Address(RVA = "0x1949AF0", Offset = "0x19484F0", VA = "0x181949AF0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__64_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601887F token=0x601887F RVA=0x1949AF0");
    }

    [Token(Token = "0x6018880")]
    [Address(RVA = "0x1949C70", Offset = "0x1948670", VA = "0x181949C70")]
    [CompilerGenerated]
    private void _003CAddOffer_003Eb__69_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018880 token=0x6018880 RVA=0x1949C70");
    }

    [Token(Token = "0x6018881")]
    [Address(RVA = "0x1949C70", Offset = "0x1948670", VA = "0x181949C70")]
    [CompilerGenerated]
    private void _003CAddOffer_003Eb__69_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018881 token=0x6018881 RVA=0x1949C70");
    }

    [Token(Token = "0x6018882")]
    [Address(RVA = "0x1949CA0", Offset = "0x19486A0", VA = "0x181949CA0")]
    [CompilerGenerated]
    private void _003CAddOffer_003Eb__69_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018882 token=0x6018882 RVA=0x1949CA0");
    }

    [Token(Token = "0x6018883")]
    [Address(RVA = "0x1949CF0", Offset = "0x19486F0", VA = "0x181949CF0")]
    [CompilerGenerated]
    private void _003CSetupWeapon_003Eb__84_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018883 token=0x6018883 RVA=0x1949CF0");
    }

    [Token(Token = "0x6018884")]
    [Address(RVA = "0x1949D20", Offset = "0x1948720", VA = "0x181949D20")]
    [CompilerGenerated]
    private void _003CSetupWeapon_003Eb__84_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018884 token=0x6018884 RVA=0x1949D20");
    }

    [Token(Token = "0x6018885")]
    [Address(RVA = "0x1949D50", Offset = "0x1948750", VA = "0x181949D50")]
    [CompilerGenerated]
    private void _003CSetupWeapon_003Eb__84_2(IResult arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018885 token=0x6018885 RVA=0x1949D50");
    }
}
