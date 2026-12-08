// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F15")]
public sealed class TradingPlayerItemView : TradingItemView
{
    [Token(Token = "0x40146A7")]
    private const int MAX_ITEMS_IN_TOOLTIP = 10;

    [Token(Token = "0x17003C89")]
    protected override Trader.ItemPrice? ItemPrice
    {
        [Token(Token = "0x6018114")]
        [Address(RVA = "0x187F640", Offset = "0x187E040", VA = "0x18187F640", Slot = "72")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018114 token=0x6018114 RVA=0x187F640"); }
    }

    [Token(Token = "0x6018113")]
    [Address(RVA = "0x187F4B0", Offset = "0x187DEB0", VA = "0x18187F4B0")]
    public static new TradingPlayerItemView Create(
        Item item,
        TradingItemContext sourceContext,
        ItemRotation rotation,
        Trader trader,
        ItemController inventoryController,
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018113 token=0x6018113 RVA=0x187F4B0");
    }

    [Token(Token = "0x6018115")]
    [Address(RVA = "0x187F6A0", Offset = "0x187E0A0", VA = "0x18187F6A0", Slot = "43")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018115 token=0x6018115 RVA=0x187F6A0");
    }

    [Token(Token = "0x6018116")]
    [Address(RVA = "0x187F720", Offset = "0x187E120", VA = "0x18187F720", Slot = "73")]
    protected override void UpdateScheme()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018116 token=0x6018116 RVA=0x187F720");
    }

    [Token(Token = "0x6018117")]
    [Address(RVA = "0x187F800", Offset = "0x187E200", VA = "0x18187F800", Slot = "33")]
    protected override void RegisterItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018117 token=0x6018117 RVA=0x187F800");
    }

    [Token(Token = "0x6018118")]
    [Address(RVA = "0x187FB70", Offset = "0x187E570", VA = "0x18187FB70")]
    private void OnItemAddedHandler(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018118 token=0x6018118 RVA=0x187FB70");
    }

    [Token(Token = "0x6018119")]
    [Address(RVA = "0x187FB70", Offset = "0x187E570", VA = "0x18187FB70")]
    private void OnItemRemovedHandler(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018119 token=0x6018119 RVA=0x187FB70");
    }

    [Token(Token = "0x601811A")]
    [Address(RVA = "0x187FBA0", Offset = "0x187E5A0", VA = "0x18187FBA0")]
    private void OnItemRefreshedHandler(RefreshItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601811A token=0x601811A RVA=0x187FBA0");
    }

    [Token(Token = "0x601811B")]
    [Address(RVA = "0x187FBC0", Offset = "0x187E5C0", VA = "0x18187FBC0")]
    private void OnItemChangedHandler(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601811B token=0x601811B RVA=0x187FBC0");
    }

    [Token(Token = "0x601811C")]
    [Address(RVA = "0x187FD70", Offset = "0x187E770", VA = "0x18187FD70", Slot = "67")]
    protected override void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601811C token=0x601811C RVA=0x187FD70");
    }

    [Token(Token = "0x601811D")]
    [Address(RVA = "0x1880070", Offset = "0x187EA70", VA = "0x181880070")]
    private bool HasAnyArmor(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601811D token=0x601811D RVA=0x1880070");
    }

    [Token(Token = "0x601811E")]
    [Address(RVA = "0x1880300", Offset = "0x187ED00", VA = "0x181880300")]
    private SingleLineInfo[] CantBeBoughtInfos(Item rootItem, IEnumerable<Item> unsellableParts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601811E token=0x601811E RVA=0x1880300");
    }

    [Token(Token = "0x601811F")]
    [Address(RVA = "0x1880890", Offset = "0x187F290", VA = "0x181880890", Slot = "68")]
    protected override void HideTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601811F token=0x601811F RVA=0x1880890");
    }

    [Token(Token = "0x6018120")]
    [Address(RVA = "0x1880930", Offset = "0x187F330", VA = "0x181880930")]
    public TradingPlayerItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018120 token=0x6018120 RVA=0x1880930");
    }

    [Token(Token = "0x6018121")]
    [Address(RVA = "0x1880940", Offset = "0x187F340", VA = "0x181880940")]
    [CompilerGenerated]
    private void _003CRegisterItemView_003Eb__6_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018121 token=0x6018121 RVA=0x1880940");
    }
}
