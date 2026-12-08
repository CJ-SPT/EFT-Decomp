// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EFB")]
public sealed class MailTransferItemsGridItemView : GridItemView
{
    [Token(Token = "0x4014631")]
    [FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    private GameObject _expiredTimeBackground;

    [Token(Token = "0x4014632")]
    [FieldOffset(Offset = "0x2E8")]
    [SerializeField]
    private TMP_Text _timeLeftText;

    [Token(Token = "0x4014633")]
    [FieldOffset(Offset = "0x2F0")]
    private TimeSpan? _timeLeft;

    [Token(Token = "0x601804C")]
    [Address(RVA = "0x18720D0", Offset = "0x1870AD0", VA = "0x1818720D0")]
    public static MailTransferItemsGridItemView Create(
        Item item,
        MailTransferItemsItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        WishlistManager wishlistManager
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601804C token=0x601804C RVA=0x18720D0");
    }

    [Token(Token = "0x601804D")]
    [Address(RVA = "0x1872350", Offset = "0x1870D50", VA = "0x181872350")]
    private MailTransferItemsGridItemView NewMailTransferItemsGridItemView(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance,
        TimeSpan? timeLeft,
        WishlistManager wishlistManager
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601804D token=0x601804D RVA=0x1872350");
    }

    [Token(Token = "0x601804E")]
    [Address(RVA = "0x1872450", Offset = "0x1870E50", VA = "0x181872450")]
    private void EnableExpirationView(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601804E token=0x601804E RVA=0x1872450");
    }

    [Token(Token = "0x601804F")]
    [Address(RVA = "0x1872610", Offset = "0x1871010", VA = "0x181872610", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601804F token=0x601804F RVA=0x1872610");
    }

    [Token(Token = "0x6018050")]
    [Address(RVA = "0x1872640", Offset = "0x1871040", VA = "0x181872640", Slot = "44")]
    public override void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018050 token=0x6018050 RVA=0x1872640");
    }

    [Token(Token = "0x6018051")]
    [Address(RVA = "0x18726A0", Offset = "0x18710A0", VA = "0x1818726A0")]
    public MailTransferItemsGridItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018051 token=0x6018051 RVA=0x18726A0");
    }
}
