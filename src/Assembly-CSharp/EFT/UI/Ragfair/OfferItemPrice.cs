// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004062")]
public sealed class OfferItemPrice : UIElement
{
    [Token(Token = "0x4014EA7")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private OfferItemPriceBarter _barterRequirementView;

    [Token(Token = "0x4014EA8")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _barterRequirementsContainer;

    [Token(Token = "0x4014EA9")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _priceLabel;

    [Token(Token = "0x4014EAA")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _priceIcon;

    [Token(Token = "0x4014EAB")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _estimatedPriceObject;

    [Token(Token = "0x4014EAC")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _estimatedPriceLabel;

    [Token(Token = "0x4014EAD")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _packLabel;

    [Token(Token = "0x4014EAE")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GridLayoutGroup _gridLayout;

    [Token(Token = "0x4014EAF")]
    [FieldOffset(Offset = "0xB0")]
    private readonly List<OfferItemPriceBarter> _barterViews;

    [Token(Token = "0x4014EB0")]
    [FieldOffset(Offset = "0xB8")]
    private UiElementPool<OfferItemPriceBarter> _barterViewPool;

    [Token(Token = "0x60188D5")]
    [Address(RVA = "0x194FBA0", Offset = "0x194E5A0", VA = "0x18194FBA0")]
    public void Show(
        Offer offer,
        ItemTooltip tooltip,
        InventoryController inventoryController,
        ItemUiContext itemUiContext,
        InsuranceCompany insuranceCompany,
        bool expanded
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D5 token=0x60188D5 RVA=0x194FBA0");
    }

    [Token(Token = "0x60188D6")]
    [Address(RVA = "0x19505C0", Offset = "0x194EFC0", VA = "0x1819505C0")]
    private void ReleaseBarterViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D6 token=0x60188D6 RVA=0x19505C0");
    }

    [Token(Token = "0x60188D7")]
    [Address(RVA = "0x1950700", Offset = "0x194F100", VA = "0x181950700", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D7 token=0x60188D7 RVA=0x1950700");
    }

    [Token(Token = "0x60188D8")]
    [Address(RVA = "0x1950750", Offset = "0x194F150", VA = "0x181950750")]
    public OfferItemPrice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188D8 token=0x60188D8 RVA=0x1950750");
    }
}
