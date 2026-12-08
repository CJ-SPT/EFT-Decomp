// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F13")]
public class TradingItemView : GridItemView
{
    [Serializable]
    [Token(Token = "0x2003F14")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40146A2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40146A3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<float, bool, bool, bool, bool, float> _003C_003E9__26_0;

        [Token(Token = "0x40146A4")]
        [FieldOffset(Offset = "0x10")]
        public static Func<bool, bool, bool, bool, bool, bool, bool, bool> _003C_003E9__27_0;

        [Token(Token = "0x40146A5")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Grid, IEnumerable<KeyValuePair<Item, LocationInGrid>>> _003C_003E9__39_0;

        [Token(Token = "0x40146A6")]
        [FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<Item, LocationInGrid>, bool> _003C_003E9__39_1;

        [Token(Token = "0x601810D")]
        [Address(RVA = "0x187F370", Offset = "0x187DD70", VA = "0x18187F370")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601810D token=0x601810D RVA=0x187F370");
        }

        [Token(Token = "0x601810E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601810E token=0x601810E RVA=0x6C2000");
        }

        [Token(Token = "0x601810F")]
        [Address(RVA = "0x187F410", Offset = "0x187DE10", VA = "0x18187F410")]
        internal float _003Cget_Transparency_003Eb__26_0(
            float baseTransparent,
            bool isBeingSold,
            bool hasNoScheme,
            bool outOfStock,
            bool priceToLow
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601810F token=0x601810F RVA=0x187F410");
        }

        [Token(Token = "0x6018110")]
        [Address(RVA = "0x1871710", Offset = "0x1870110", VA = "0x181871710")]
        internal bool _003CInitInteractiveBinding_003Eb__27_0(
            bool filtered,
            bool dragged,
            bool added,
            bool drained,
            bool removed,
            bool searched,
            bool sold
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018110 token=0x6018110 RVA=0x1871710");
        }

        [Token(Token = "0x6018111")]
        [Address(RVA = "0x187F440", Offset = "0x187DE40", VA = "0x18187F440")]
        internal IEnumerable<KeyValuePair<Item, LocationInGrid>> _003CSetContainerCanvasGroup_003Eb__39_0(Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018111 token=0x6018111 RVA=0x187F440");
        }

        [Token(Token = "0x6018112")]
        [Address(RVA = "0x187F470", Offset = "0x187DE70", VA = "0x18187F470")]
        internal bool _003CSetContainerCanvasGroup_003Eb__39_1(KeyValuePair<Item, LocationInGrid> containedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018112 token=0x6018112 RVA=0x187F470");
        }
    }

    [Token(Token = "0x401468D")]
    [FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    private Image _schemeIcon;

    [Token(Token = "0x401468E")]
    [FieldOffset(Offset = "0x2E8")]
    [SerializeField]
    private TextMeshProUGUI _currency;

    [Token(Token = "0x401468F")]
    [FieldOffset(Offset = "0x2F0")]
    [SerializeField]
    private TextMeshProUGUI _price;

    [Token(Token = "0x4014690")]
    [FieldOffset(Offset = "0x2F8")]
    [SerializeField]
    private GameObject _selectedBorder;

    [Token(Token = "0x4014691")]
    [FieldOffset(Offset = "0x300")]
    [SerializeField]
    private GameObject _selectedCorner;

    [Token(Token = "0x4014692")]
    [FieldOffset(Offset = "0x308")]
    [SerializeField]
    private GameObject _prepareBorder;

    [Token(Token = "0x4014693")]
    [FieldOffset(Offset = "0x310")]
    [SerializeField]
    private GameObject _barterIcon;

    [Token(Token = "0x4014694")]
    [FieldOffset(Offset = "0x318")]
    [SerializeField]
    private GameObject _outOfStockPanel;

    [Token(Token = "0x4014695")]
    [FieldOffset(Offset = "0x320")]
    [SerializeField]
    private TextMeshProUGUI _outOfStockText;

    [Token(Token = "0x4014696")]
    [FieldOffset(Offset = "0x328")]
    protected bool ModSlotView;

    [Token(Token = "0x4014697")]
    [FieldOffset(Offset = "0x330")]
    protected Trader Trader;

    [Token(Token = "0x4014698")]
    [FieldOffset(Offset = "0x338")]
    private Assortment _traderAssortment;

    [Token(Token = "0x4014699")]
    [FieldOffset(Offset = "0x340")]
    private bool _canSelect;

    [Token(Token = "0x401469A")]
    [FieldOffset(Offset = "0x341")]
    private bool _canDrag;

    [Token(Token = "0x401469B")]
    [FieldOffset(Offset = "0x348")]
    private TradingItemContext _sourceContext;

    [Token(Token = "0x401469C")]
    [FieldOffset(Offset = "0x350")]
    private ETradingItemViewType _itemViewType;

    [Token(Token = "0x401469D")]
    [FieldOffset(Offset = "0x354")]
    private EOwnerType _ownerType;

    [Token(Token = "0x401469E")]
    [FieldOffset(Offset = "0x358")]
    private readonly BindableState<bool> _isBeingSold;

    [Token(Token = "0x401469F")]
    [FieldOffset(Offset = "0x360")]
    private readonly BindableState<bool> _hasNoScheme;

    [Token(Token = "0x40146A0")]
    [FieldOffset(Offset = "0x368")]
    private readonly BindableState<bool> _outOfStock;

    [Token(Token = "0x40146A1")]
    [FieldOffset(Offset = "0x370")]
    private readonly BindableState<bool> _priceTooLow;

    [Token(Token = "0x17003C86")]
    protected virtual Trader.ItemPrice? ItemPrice
    {
        [Token(Token = "0x60180F3")]
        [Address(RVA = "0x187C6D0", Offset = "0x187B0D0", VA = "0x18187C6D0", Slot = "72")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F3 token=0x60180F3 RVA=0x187C6D0"); }
    }

    [Token(Token = "0x17003C87")]
    private bool IsTransparent
    {
        [Token(Token = "0x60180F4")]
        [Address(RVA = "0x187C7C0", Offset = "0x187B1C0", VA = "0x18187C7C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F4 token=0x60180F4 RVA=0x187C7C0"); }
    }

    [Token(Token = "0x17003C88")]
    protected override IBindable<float> Transparency
    {
        [Token(Token = "0x60180F5")]
        [Address(RVA = "0x187C840", Offset = "0x187B240", VA = "0x18187C840", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F5 token=0x60180F5 RVA=0x187C840"); }
    }

    [Token(Token = "0x60180F6")]
    [Address(RVA = "0x187CAE0", Offset = "0x187B4E0", VA = "0x18187CAE0", Slot = "29")]
    protected override void InitInteractiveBinding()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F6 token=0x60180F6 RVA=0x187CAE0");
    }

    [Token(Token = "0x60180F7")]
    [Address(RVA = "0x187CD30", Offset = "0x187B730", VA = "0x18187CD30")]
    public static TradingItemView Create(
        Item item,
        TradingItemContext sourceContext,
        ItemRotation rotation,
        Trader trader,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ETradeMode tradeMode,
        bool canSelect,
        bool canDrag,
        ETradingItemViewType itemViewType,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        WishlistManager wishlistStorage,
        bool modSlotView
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F7 token=0x60180F7 RVA=0x187CD30");
    }

    [Token(Token = "0x60180F8")]
    [Address(RVA = "0x187CEC0", Offset = "0x187B8C0", VA = "0x18187CEC0")]
    protected TradingItemView NewTradingItemView(
        Item item,
        TradingItemContext sourceContext,
        ItemRotation rotation,
        Trader trader,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ETradeMode tradeMode,
        bool canSelect,
        bool canDrag,
        ETradingItemViewType itemViewType,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        WishlistManager wishlistStorage,
        bool modSlotView
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F8 token=0x60180F8 RVA=0x187CEC0");
    }

    [Token(Token = "0x60180F9")]
    [Address(RVA = "0x187D400", Offset = "0x187BE00", VA = "0x18187D400", Slot = "31")]
    public override void UpdateRemoveError(bool ignoreMalfunctions = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180F9 token=0x60180F9 RVA=0x187D400");
    }

    [Token(Token = "0x60180FA")]
    [Address(RVA = "0x187D450", Offset = "0x187BE50", VA = "0x18187D450")]
    public void SetPrepareBorder(bool set)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180FA token=0x60180FA RVA=0x187D450");
    }

    [Token(Token = "0x60180FB")]
    [Address(RVA = "0x187D550", Offset = "0x187BF50", VA = "0x18187D550")]
    private void TradingItemSelectedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180FB token=0x60180FB RVA=0x187D550");
    }

    [Token(Token = "0x60180FC")]
    [Address(RVA = "0x187D5F0", Offset = "0x187BFF0", VA = "0x18187D5F0")]
    private void AssortmentUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180FC token=0x60180FC RVA=0x187D5F0");
    }

    [Token(Token = "0x60180FD")]
    [Address(RVA = "0x187D610", Offset = "0x187C010", VA = "0x18187D610", Slot = "73")]
    protected virtual void UpdateScheme()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180FD token=0x60180FD RVA=0x187D610");
    }

    [Token(Token = "0x60180FE")]
    [Address(RVA = "0x187D670", Offset = "0x187C070", VA = "0x18187D670")]
    protected void SetPrice(Trader.ItemPrice? price)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180FE token=0x60180FE RVA=0x187D670");
    }

    [Token(Token = "0x60180FF")]
    [Address(RVA = "0x187DC30", Offset = "0x187C630", VA = "0x18187DC30", Slot = "35")]
    protected override void UpdateStaticInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180FF token=0x60180FF RVA=0x187DC30");
    }

    [Token(Token = "0x6018100")]
    [Address(RVA = "0x187DC80", Offset = "0x187C680", VA = "0x18187DC80", Slot = "37")]
    public override void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018100 token=0x6018100 RVA=0x187DC80");
    }

    [Token(Token = "0x6018101")]
    [Address(RVA = "0x187DF80", Offset = "0x187C980", VA = "0x18187DF80", Slot = "69")]
    protected override void SetCountValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018101 token=0x6018101 RVA=0x187DF80");
    }

    [Token(Token = "0x6018102")]
    [Address(RVA = "0x187E260", Offset = "0x187CC60", VA = "0x18187E260")]
    private void SetContainerCanvasGroup(CompoundItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018102 token=0x6018102 RVA=0x187E260");
    }

    [Token(Token = "0x6018103")]
    [Address(RVA = "0x187E6B0", Offset = "0x187D0B0", VA = "0x18187E6B0", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018103 token=0x6018103 RVA=0x187E6B0");
    }

    [Token(Token = "0x6018104")]
    [Address(RVA = "0x187EAF0", Offset = "0x187D4F0", VA = "0x18187EAF0", Slot = "39")]
    public override void OnBeginDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018104 token=0x6018104 RVA=0x187EAF0");
    }

    [Token(Token = "0x6018105")]
    [Address(RVA = "0x187EB10", Offset = "0x187D510", VA = "0x18187EB10", Slot = "40")]
    public override void OnDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018105 token=0x6018105 RVA=0x187EB10");
    }

    [Token(Token = "0x6018106")]
    [Address(RVA = "0x187EB30", Offset = "0x187D530", VA = "0x18187EB30", Slot = "41")]
    public override void OnEndDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018106 token=0x6018106 RVA=0x187EB30");
    }

    [Token(Token = "0x6018107")]
    [Address(RVA = "0x187EB50", Offset = "0x187D550", VA = "0x18187EB50", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018107 token=0x6018107 RVA=0x187EB50");
    }

    [Token(Token = "0x6018108")]
    [Address(RVA = "0x187EBC0", Offset = "0x187D5C0", VA = "0x18187EBC0", Slot = "67")]
    protected override void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018108 token=0x6018108 RVA=0x187EBC0");
    }

    [Token(Token = "0x6018109")]
    [Address(RVA = "0x187EFD0", Offset = "0x187D9D0", VA = "0x18187EFD0", Slot = "68")]
    protected override void HideTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018109 token=0x6018109 RVA=0x187EFD0");
    }

    [Token(Token = "0x601810A")]
    [Address(RVA = "0x187F040", Offset = "0x187DA40", VA = "0x18187F040")]
    public TradingItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601810A token=0x601810A RVA=0x187F040");
    }

    [Token(Token = "0x601810B")]
    [Address(RVA = "0x187F2E0", Offset = "0x187DCE0", VA = "0x18187F2E0")]
    [CompilerGenerated]
    private void _003CNewTradingItemView_003Eb__29_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601810B token=0x601810B RVA=0x187F2E0");
    }

    [Token(Token = "0x601810C")]
    [Address(RVA = "0x187F340", Offset = "0x187DD40", VA = "0x18187F340")]
    [CompilerGenerated]
    private void _003CNewTradingItemView_003Eb__29_1(bool x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601810C token=0x601810C RVA=0x187F340");
    }
}
