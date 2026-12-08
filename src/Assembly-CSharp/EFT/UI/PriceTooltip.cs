// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A11")]
public sealed class PriceTooltip : SimpleTooltip
{
    [Token(Token = "0x4012BD3")]
    private const string TRADER_BUY_ERROR = "Trader can't buy this item";

    [Token(Token = "0x4012BD4")]
    private const string ITEM_ALREADY_SOLD_ERROR = "The item has been sold";

    [Token(Token = "0x4012BD5")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _currencyIcon;

    [Token(Token = "0x4012BD6")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _price;

    [Token(Token = "0x4012BD7")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Color _priceColor;

    [Token(Token = "0x4012BD8")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _unbuyableColor;

    [Token(Token = "0x6016354")]
    [Address(RVA = "0x1604B80", Offset = "0x1603580", VA = "0x181604B80")]
    public void Show(EOwnerType ownerType, string text, int price, MongoID? currencyTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016354 token=0x6016354 RVA=0x1604B80");
    }

    [Token(Token = "0x6016355")]
    [Address(RVA = "0x159AF20", Offset = "0x1599920", VA = "0x18159AF20")]
    public PriceTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016355 token=0x6016355 RVA=0x159AF20");
    }
}
