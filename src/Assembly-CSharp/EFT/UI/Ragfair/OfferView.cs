// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004063")]
public sealed class OfferView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Serializable]
    [Token(Token = "0x2004064")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014EF0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014EF1")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__101_4;

        [Token(Token = "0x4014EF2")]
        [FieldOffset(Offset = "0x10")]
        public static Func<string, UpdatableChatMember> _003C_003E9__101_5;

        [Token(Token = "0x601890A")]
        [Address(RVA = "0x1955750", Offset = "0x1954150", VA = "0x181955750")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601890A token=0x601890A RVA=0x1955750");
        }

        [Token(Token = "0x601890B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601890B token=0x601890B RVA=0x6C2000");
        }

        [Token(Token = "0x601890C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CAwake_003Eb__101_4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601890C token=0x601890C RVA=0x6C2000");
        }

        [Token(Token = "0x601890D")]
        [Address(RVA = "0x19557F0", Offset = "0x19541F0", VA = "0x1819557F0")]
        internal UpdatableChatMember _003CAwake_003Eb__101_5(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601890D token=0x601890D RVA=0x19557F0");
        }
    }

    [Token(Token = "0x2004065")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass114_0
    {
        [Token(Token = "0x4014EF3")]
        [FieldOffset(Offset = "0x10")]
        public int unlockLevel;

        [Token(Token = "0x601890E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass114_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601890E token=0x601890E RVA=0x6C2000");
        }

        [Token(Token = "0x601890F")]
        [Address(RVA = "0x1955850", Offset = "0x1954250", VA = "0x181955850")]
        internal string _003CAvailableOfferStatus_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601890F token=0x601890F RVA=0x1955850");
        }
    }

    [Token(Token = "0x4014EB1")]
    private const int HOVER_ALPHA = 85;

    [Token(Token = "0x4014EB2")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _checkboxPanel;

    [Token(Token = "0x4014EB3")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _selectedMark;

    [Token(Token = "0x4014EB4")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _minimizeButton;

    [Token(Token = "0x4014EB5")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Sprite _minimizedSprite;

    [Token(Token = "0x4014EB6")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _expandedSprite;

    [Token(Token = "0x4014EB7")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _buttonsContainer;

    [Token(Token = "0x4014EB8")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _purchaseButton;

    [Token(Token = "0x4014EB9")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _removeButton;

    [Token(Token = "0x4014EBA")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _offerId;

    [Token(Token = "0x4014EBB")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _exchangeOffer;

    [Token(Token = "0x4014EBC")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private MerchantInfoView _merchantInfoView;

    [Token(Token = "0x4014EBD")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CanvasGroup _merchantCanvasGroup;

    [Token(Token = "0x4014EBE")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private OfferItemDescription _descriptionShrunk;

    [Token(Token = "0x4014EBF")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private OfferItemDescription _descriptionExpanded;

    [Token(Token = "0x4014EC0")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private OfferItemPrice _priceShrunk;

    [Token(Token = "0x4014EC1")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private OfferItemPrice _priceExpanded;

    [Token(Token = "0x4014EC2")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _lockedButton;

    [Token(Token = "0x4014EC3")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4014EC4")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private HoverTooltipAreaClick _hoverTooltipArea;

    [Token(Token = "0x4014EC5")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Button _renewButton;

    [Token(Token = "0x4014EC6")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Image _disabledPanel;

    [Token(Token = "0x4014EC7")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Image _selectedBackground;

    [Token(Token = "0x4014EC8")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private GameObject _notAvailableButton;

    [Token(Token = "0x4014EC9")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private GameObject _outOfStockButton;

    [Token(Token = "0x4014ECA")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private GameObject _expirationTimePanel;

    [Token(Token = "0x4014ECB")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private TextMeshProUGUI _expirationLabel;

    [Token(Token = "0x4014ECC")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private TextMeshProUGUI _createdTimeLabel;

    [Token(Token = "0x4014ECD")]
    [FieldOffset(Offset = "0x148")]
    [SerializeField]
    private GameObject _availableTimePanel;

    [Token(Token = "0x4014ECE")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    private TextMeshProUGUI _availableTimeLabel;

    [Token(Token = "0x4014ECF")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4014ED0")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    private Image[] _backgroundImages;

    [Token(Token = "0x4014ED1")]
    [FieldOffset(Offset = "0x168")]
    [SerializeField]
    private Image _timeLeftImage;

    [Token(Token = "0x4014ED2")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private Image _borderImage;

    [Token(Token = "0x4014ED3")]
    [FieldOffset(Offset = "0x178")]
    [SerializeField]
    private Image _backgroundIdImage;

    [Token(Token = "0x4014ED4")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    private Sprite _myIdSprite;

    [Token(Token = "0x4014ED5")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    private Sprite _traderIdSprite;

    [Token(Token = "0x4014ED6")]
    [FieldOffset(Offset = "0x190")]
    private readonly Dictionary<Image, Color32> _defaultBackgroundColors;

    [Token(Token = "0x4014ED7")]
    [FieldOffset(Offset = "0x198")]
    private readonly Dictionary<Image, Color32> _hoverBackgroundColors;

    [Token(Token = "0x4014ED8")]
    [FieldOffset(Offset = "0x1A0")]
    private int _delaySinceOfferAdd;

    [Token(Token = "0x4014ED9")]
    [FieldOffset(Offset = "0x1A4")]
    private EViewListType _viewType;

    [Token(Token = "0x4014EDA")]
    [FieldOffset(Offset = "0x1A8")]
    private Handbook _handbook;

    [Token(Token = "0x4014EDB")]
    [FieldOffset(Offset = "0x1B0")]
    private string _profileId;

    [Token(Token = "0x4014EDC")]
    [FieldOffset(Offset = "0x1B8")]
    private Profile.TraderInfo _trader;

    [Token(Token = "0x4014EDD")]
    [FieldOffset(Offset = "0x1C0")]
    private RagFair _ragfair;

    [Token(Token = "0x4014EDE")]
    [FieldOffset(Offset = "0x1C8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4014EDF")]
    [FieldOffset(Offset = "0x1D0")]
    private InsuranceCompany _insuranceCompany;

    [Token(Token = "0x4014EE0")]
    [FieldOffset(Offset = "0x1D8")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4014EE1")]
    [FieldOffset(Offset = "0x1E0")]
    private SocialNetwork _social;

    [Token(Token = "0x4014EE2")]
    [FieldOffset(Offset = "0x1E8")]
    private Action<Offer, Action> _onRenew;

    [Token(Token = "0x4014EE3")]
    [FieldOffset(Offset = "0x1F0")]
    private Action<bool, Dictionary<IExchangeable, int>> _onPurchase;

    [Token(Token = "0x4014EE4")]
    [FieldOffset(Offset = "0x1F8")]
    private Action<Offer> _onExpired;

    [Token(Token = "0x4014EE5")]
    [FieldOffset(Offset = "0x200")]
    private Action<Offer, Action> _onRemove;

    [Token(Token = "0x4014EE6")]
    [FieldOffset(Offset = "0x208")]
    private Color32 _defaultColor;

    [Token(Token = "0x4014EE7")]
    [FieldOffset(Offset = "0x20C")]
    private Color32 _defaultHoverColor;

    [Token(Token = "0x4014EE8")]
    [FieldOffset(Offset = "0x210")]
    private DateTime _lastUpdateStamp;

    [Token(Token = "0x4014EE9")]
    [FieldOffset(Offset = "0x218")]
    private double _updateTime;

    [Token(Token = "0x4014EEA")]
    [FieldOffset(Offset = "0x220")]
    private bool _expiredSoon;

    [Token(Token = "0x4014EEB")]
    [FieldOffset(Offset = "0x221")]
    private bool _hovered;

    [Token(Token = "0x4014EEC")]
    [FieldOffset(Offset = "0x222")]
    private bool? _expanded;

    [Token(Token = "0x4014EED")]
    [FieldOffset(Offset = "0x224")]
    private int _amountNeeded;

    [Token(Token = "0x4014EEE")]
    [FieldOffset(Offset = "0x228")]
    [CompilerGenerated]
    private Offer Offer__BackingField;

    [Token(Token = "0x4014EEF")]
    [FieldOffset(Offset = "0x230")]
    [CompilerGenerated]
    private OfferData OfferData__BackingField;

    [Token(Token = "0x17003D5A")]
    private static Color32 DefaultPanelColor
    {
        [Token(Token = "0x60188D9")]
        [Address(RVA = "0x1950880", Offset = "0x194F280", VA = "0x181950880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D9 token=0x60188D9 RVA=0x1950880"); }
    }

    [Token(Token = "0x17003D5B")]
    private static Color32 MyOfferPanelColor
    {
        [Token(Token = "0x60188DA")]
        [Address(RVA = "0x1950890", Offset = "0x194F290", VA = "0x181950890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188DA token=0x60188DA RVA=0x1950890"); }
    }

    [Token(Token = "0x17003D5C")]
    private static Color32 MyOfferBorderColor
    {
        [Token(Token = "0x60188DB")]
        [Address(RVA = "0x19508A0", Offset = "0x194F2A0", VA = "0x1819508A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188DB token=0x60188DB RVA=0x19508A0"); }
    }

    [Token(Token = "0x17003D5D")]
    private static Color32 DefaultTextColor
    {
        [Token(Token = "0x60188DC")]
        [Address(RVA = "0x19508B0", Offset = "0x194F2B0", VA = "0x1819508B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188DC token=0x60188DC RVA=0x19508B0"); }
    }

    [Token(Token = "0x17003D5E")]
    private static Color32 BackgroundExpiredSoonColor
    {
        [Token(Token = "0x60188DD")]
        [Address(RVA = "0x19508C0", Offset = "0x194F2C0", VA = "0x1819508C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188DD token=0x60188DD RVA=0x19508C0"); }
    }

    [Token(Token = "0x17003D5F")]
    private static Color32 HoveredBackgroundExpiredSoonColor
    {
        [Token(Token = "0x60188DE")]
        [Address(RVA = "0x19508D0", Offset = "0x194F2D0", VA = "0x1819508D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188DE token=0x60188DE RVA=0x19508D0"); }
    }

    [Token(Token = "0x17003D60")]
    private static Color32 ExpiredSoonTextColor
    {
        [Token(Token = "0x60188DF")]
        [Address(RVA = "0x19508E0", Offset = "0x194F2E0", VA = "0x1819508E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188DF token=0x60188DF RVA=0x19508E0"); }
    }

    [Token(Token = "0x17003D61")]
    private static Color32 OutOfStockColor
    {
        [Token(Token = "0x60188E0")]
        [Address(RVA = "0x19508D0", Offset = "0x194F2D0", VA = "0x1819508D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188E0 token=0x60188E0 RVA=0x19508D0"); }
    }

    [Token(Token = "0x17003D62")]
    private static Color32 NotAvailableColor
    {
        [Token(Token = "0x60188E1")]
        [Address(RVA = "0x19508F0", Offset = "0x194F2F0", VA = "0x1819508F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188E1 token=0x60188E1 RVA=0x19508F0"); }
    }

    [Token(Token = "0x17003D63")]
    private TimeSpan TimeLeft
    {
        [Token(Token = "0x60188E2")]
        [Address(RVA = "0x1950900", Offset = "0x194F300", VA = "0x181950900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188E2 token=0x60188E2 RVA=0x1950900"); }
    }

    [Token(Token = "0x17003D64")]
    private TimeSpan CreationTime
    {
        [Token(Token = "0x60188E3")]
        [Address(RVA = "0x19509B0", Offset = "0x194F3B0", VA = "0x1819509B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188E3 token=0x60188E3 RVA=0x19509B0"); }
    }

    [Token(Token = "0x17003D65")]
    private bool IsTraderOffer
    {
        [Token(Token = "0x60188E4")]
        [Address(RVA = "0x1950A60", Offset = "0x194F460", VA = "0x181950A60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188E4 token=0x60188E4 RVA=0x1950A60"); }
    }

    [Token(Token = "0x17003D66")]
    private Offer Offer
    {
        [Token(Token = "0x60188E5")]
        [Address(RVA = "0x80A0E0", Offset = "0x808AE0", VA = "0x18080A0E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060188E5 nativeRVA=0x80A0E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Offer__BackingField;
        }
        [Token(Token = "0x60188E6")]
        [Address(RVA = "0x80A0F0", Offset = "0x808AF0", VA = "0x18080A0F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188E6 token=0x60188E6 RVA=0x80A0F0"); }
    }

    [Token(Token = "0x17003D67")]
    private OfferData OfferData
    {
        [Token(Token = "0x60188E7")]
        [Address(RVA = "0x80A150", Offset = "0x808B50", VA = "0x18080A150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060188E7 nativeRVA=0x80A150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OfferData__BackingField;
        }
        [Token(Token = "0x60188E8")]
        [Address(RVA = "0x80A160", Offset = "0x808B60", VA = "0x18080A160")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188E8 token=0x60188E8 RVA=0x80A160"); }
    }

    [Token(Token = "0x17003D68")]
    private bool IsOutOfStock
    {
        [Token(Token = "0x60188E9")]
        [Address(RVA = "0x1950AA0", Offset = "0x194F4A0", VA = "0x181950AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188E9 token=0x60188E9 RVA=0x1950AA0"); }
    }

    [Token(Token = "0x17003D69")]
    private bool IsWeaponBuildOffer
    {
        [Token(Token = "0x60188EA")]
        [Address(RVA = "0x1950AD0", Offset = "0x194F4D0", VA = "0x181950AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188EA token=0x60188EA RVA=0x1950AD0"); }
    }

    [Token(Token = "0x17003D6A")]
    private bool OfferNotAvailable
    {
        [Token(Token = "0x60188EB")]
        [Address(RVA = "0x1950AE0", Offset = "0x194F4E0", VA = "0x181950AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188EB token=0x60188EB RVA=0x1950AE0"); }
    }

    [Token(Token = "0x17003D6B")]
    private bool IsMyOffer
    {
        [Token(Token = "0x60188EC")]
        [Address(RVA = "0x1950B50", Offset = "0x194F550", VA = "0x181950B50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188EC token=0x60188EC RVA=0x1950B50"); }
    }

    [Token(Token = "0x60188ED")]
    [Address(RVA = "0x1950C70", Offset = "0x194F670", VA = "0x181950C70")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188ED token=0x60188ED RVA=0x1950C70");
    }

    [Token(Token = "0x60188EE")]
    [Address(RVA = "0x1950FA0", Offset = "0x194F9A0", VA = "0x181950FA0")]
    public void Show(EViewListType viewType, OfferData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188EE token=0x60188EE RVA=0x1950FA0");
    }

    [Token(Token = "0x60188EF")]
    [Address(RVA = "0x1951650", Offset = "0x1950050", VA = "0x181951650")]
    private void ShowAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188EF token=0x60188EF RVA=0x1951650");
    }

    [Token(Token = "0x60188F0")]
    [Address(RVA = "0x1951FE0", Offset = "0x19509E0", VA = "0x181951FE0")]
    private void PurchaseButtonPressedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F0 token=0x60188F0 RVA=0x1951FE0");
    }

    [Token(Token = "0x60188F1")]
    [Address(RVA = "0x1952100", Offset = "0x1950B00", VA = "0x181952100")]
    private void UpdateAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F1 token=0x60188F1 RVA=0x1952100");
    }

    [Token(Token = "0x60188F2")]
    [Address(RVA = "0x19522B0", Offset = "0x1950CB0", VA = "0x1819522B0")]
    private void OnOfferSelectedToPurchase(Offer offer, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F2 token=0x60188F2 RVA=0x19522B0");
    }

    [Token(Token = "0x60188F3")]
    [Address(RVA = "0x1952320", Offset = "0x1950D20", VA = "0x181952320")]
    private void OfferSoldHandler(Offer offer, int count, string handbookId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F3 token=0x60188F3 RVA=0x1952320");
    }

    [Token(Token = "0x60188F4")]
    [Address(RVA = "0x1952550", Offset = "0x1950F50", VA = "0x181952550")]
    private void OnOfferProcessingHandler(IEnumerable<string> offerIds, bool finished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F4 token=0x60188F4 RVA=0x1952550");
    }

    [Token(Token = "0x60188F5")]
    [Address(RVA = "0x1952740", Offset = "0x1951140", VA = "0x181952740")]
    private void SetBackgroundColors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F5 token=0x60188F5 RVA=0x1952740");
    }

    [Token(Token = "0x60188F6")]
    [Address(RVA = "0x1952C00", Offset = "0x1951600", VA = "0x181952C00")]
    private void SetUpdateTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F6 token=0x60188F6 RVA=0x1952C00");
    }

    [Token(Token = "0x60188F7")]
    [Address(RVA = "0x1952D70", Offset = "0x1951770", VA = "0x181952D70")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F7 token=0x60188F7 RVA=0x1952D70");
    }

    [Token(Token = "0x60188F8")]
    [Address(RVA = "0x1952EB0", Offset = "0x19518B0", VA = "0x181952EB0")]
    private void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F8 token=0x60188F8 RVA=0x1952EB0");
    }

    [Token(Token = "0x60188F9")]
    [Address(RVA = "0x19532F0", Offset = "0x1951CF0", VA = "0x1819532F0")]
    private void UpdateRenewButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188F9 token=0x60188F9 RVA=0x19532F0");
    }

    [Token(Token = "0x60188FA")]
    [Address(RVA = "0x19535C0", Offset = "0x1951FC0", VA = "0x1819535C0")]
    private bool AvailableOfferStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188FA token=0x60188FA RVA=0x19535C0");
    }

    [Token(Token = "0x60188FB")]
    [Address(RVA = "0x1954010", Offset = "0x1952A10", VA = "0x181954010")]
    private void SetExpandedStatus(bool expanded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188FB token=0x60188FB RVA=0x1954010");
    }

    [Token(Token = "0x60188FC")]
    [Address(RVA = "0x1954320", Offset = "0x1952D20", VA = "0x181954320")]
    private void ItemStackCountUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188FC token=0x60188FC RVA=0x1954320");
    }

    [Token(Token = "0x60188FD")]
    [Address(RVA = "0x1954450", Offset = "0x1952E50", VA = "0x181954450", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188FD token=0x60188FD RVA=0x1954450");
    }

    [Token(Token = "0x60188FE")]
    [Address(RVA = "0x19544E0", Offset = "0x1952EE0", VA = "0x1819544E0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188FE token=0x60188FE RVA=0x19544E0");
    }

    [Token(Token = "0x60188FF")]
    [Address(RVA = "0x1954520", Offset = "0x1952F20", VA = "0x181954520")]
    private void SetColorScheme(bool hovered, bool bordered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188FF token=0x60188FF RVA=0x1954520");
    }

    [Token(Token = "0x6018900")]
    [Address(RVA = "0x19545E0", Offset = "0x1952FE0", VA = "0x1819545E0")]
    private void SetBackgroundColor(Image image, bool hovered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018900 token=0x6018900 RVA=0x19545E0");
    }

    [Token(Token = "0x6018901")]
    [Address(RVA = "0x1954770", Offset = "0x1953170", VA = "0x181954770", Slot = "21")]
    public void OnPointerClick([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018901 token=0x6018901 RVA=0x1954770");
    }

    [Token(Token = "0x6018902")]
    [Address(RVA = "0x19548B0", Offset = "0x19532B0", VA = "0x1819548B0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018902 token=0x6018902 RVA=0x19548B0");
    }

    [Token(Token = "0x6018903")]
    [Address(RVA = "0x1954D40", Offset = "0x1953740", VA = "0x181954D40")]
    public OfferView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018903 token=0x6018903 RVA=0x1954D40");
    }

    [Token(Token = "0x6018904")]
    [Address(RVA = "0x1954EA0", Offset = "0x19538A0", VA = "0x181954EA0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__101_0(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018904 token=0x6018904 RVA=0x1954EA0");
    }

    [Token(Token = "0x6018905")]
    [Address(RVA = "0x19550B0", Offset = "0x1953AB0", VA = "0x1819550B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__101_1(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018905 token=0x6018905 RVA=0x19550B0");
    }

    [Token(Token = "0x6018906")]
    [Address(RVA = "0x19555D0", Offset = "0x1953FD0", VA = "0x1819555D0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__101_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018906 token=0x6018906 RVA=0x19555D0");
    }

    [Token(Token = "0x6018907")]
    [Address(RVA = "0x1955680", Offset = "0x1954080", VA = "0x181955680")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__101_6()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018907 token=0x6018907 RVA=0x1955680");
    }

    [Token(Token = "0x6018908")]
    [Address(RVA = "0x19556A0", Offset = "0x19540A0", VA = "0x1819556A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__101_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018908 token=0x6018908 RVA=0x19556A0");
    }

    [Token(Token = "0x6018909")]
    [Address(RVA = "0x1955680", Offset = "0x1954080", VA = "0x181955680")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__101_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018909 token=0x6018909 RVA=0x1955680");
    }
}
