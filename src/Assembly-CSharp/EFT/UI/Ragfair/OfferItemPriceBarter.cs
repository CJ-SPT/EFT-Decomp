// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200407F")]
public sealed class OfferItemPriceBarter : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Token(Token = "0x4014FBD")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _separator;

    [Token(Token = "0x4014FBE")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _barterIcon;

    [Token(Token = "0x4014FBF")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _requirementName;

    [Token(Token = "0x4014FC0")]
    [FieldOffset(Offset = "0x88")]
    private IExchangeRequirement _requirement;

    [Token(Token = "0x4014FC1")]
    [FieldOffset(Offset = "0x90")]
    private ItemTooltip _tooltip;

    [Token(Token = "0x4014FC2")]
    [FieldOffset(Offset = "0x98")]
    private Offer _offer;

    [Token(Token = "0x4014FC3")]
    [FieldOffset(Offset = "0xA0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4014FC4")]
    [FieldOffset(Offset = "0xA8")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4014FC5")]
    [FieldOffset(Offset = "0xB0")]
    private InsuranceCompany _insuranceCompany;

    [Token(Token = "0x4014FC6")]
    [FieldOffset(Offset = "0xB8")]
    private bool _expanded;

    [Token(Token = "0x60189AF")]
    [Address(RVA = "0x1968B60", Offset = "0x1967560", VA = "0x181968B60")]
    public void Show(
        IExchangeRequirement requirement,
        ItemTooltip tooltip,
        Offer offer,
        InventoryController inventoryController,
        ItemUiContext itemUiContext,
        InsuranceCompany insuranceCompany,
        int index,
        bool expanded
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189AF token=0x60189AF RVA=0x1968B60");
    }

    [Token(Token = "0x60189B0")]
    [Address(RVA = "0x1969050", Offset = "0x1967A50", VA = "0x181969050", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189B0 token=0x60189B0 RVA=0x1969050");
    }

    [Token(Token = "0x60189B1")]
    [Address(RVA = "0x15FF510", Offset = "0x15FDF10", VA = "0x1815FF510", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189B1 token=0x60189B1 RVA=0x15FF510");
    }

    [Token(Token = "0x60189B2")]
    [Address(RVA = "0x19696B0", Offset = "0x19680B0", VA = "0x1819696B0", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189B2 token=0x60189B2 RVA=0x19696B0");
    }

    [Token(Token = "0x60189B3")]
    [Address(RVA = "0x1969860", Offset = "0x1968260", VA = "0x181969860", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189B3 token=0x60189B3 RVA=0x1969860");
    }

    [Token(Token = "0x60189B4")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public OfferItemPriceBarter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189B4 token=0x60189B4 RVA=0xBD6320");
    }
}
