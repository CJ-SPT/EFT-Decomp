// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20021DD")]
public sealed class ItemRequirementsPanel : UIElement
{
    [Token(Token = "0x20021DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x400C326")]
        [FieldOffset(Offset = "0x10")]
        public Stash stashGrid;

        [Token(Token = "0x400C327")]
        [FieldOffset(Offset = "0x18")]
        public ItemRequirementsPanel _003C_003E4__this;

        [Token(Token = "0x400C328")]
        [FieldOffset(Offset = "0x20")]
        public Color goodColor;

        [Token(Token = "0x400C329")]
        [FieldOffset(Offset = "0x30")]
        public Color badColor;

        [Token(Token = "0x400C32A")]
        [FieldOffset(Offset = "0x40")]
        public Action<bool> onAvailableChanged;

        [Token(Token = "0x600DA9D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA9D token=0x600DA9D RVA=0x6C2000");
        }

        [Token(Token = "0x600DA9E")]
        [Address(RVA = "0xBD5010", Offset = "0xBD3A10", VA = "0x180BD5010")]
        internal void _003CCreateItemsViews_003Eb__0(ItemRequirements item, RequiredItem view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA9E token=0x600DA9E RVA=0xBD5010");
        }
    }

    [Token(Token = "0x20021DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_1
    {
        [Token(Token = "0x400C32B")]
        [FieldOffset(Offset = "0x10")]
        public ItemRequirements item;

        [Token(Token = "0x400C32C")]
        [FieldOffset(Offset = "0x18")]
        public ECurrencyType moneyType;

        [Token(Token = "0x400C32D")]
        [FieldOffset(Offset = "0x20")]
        public RequiredItem view;

        [Token(Token = "0x400C32E")]
        [FieldOffset(Offset = "0x28")]
        public _003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600DA9F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA9F token=0x600DA9F RVA=0x6C2000");
        }

        [Token(Token = "0x600DAA0")]
        [Address(RVA = "0xBD5950", Offset = "0xBD4350", VA = "0x180BD5950")]
        internal bool _003CCreateItemsViews_003Eg__Available_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA0 token=0x600DAA0 RVA=0xBD5950");
        }

        [Token(Token = "0x600DAA1")]
        [Address(RVA = "0xBD5A20", Offset = "0xBD4420", VA = "0x180BD5A20")]
        internal bool _003CCreateItemsViews_003Eg__Available_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA1 token=0x600DAA1 RVA=0xBD5A20");
        }

        [Token(Token = "0x600DAA2")]
        [Address(RVA = "0xBD5AF0", Offset = "0xBD44F0", VA = "0x180BD5AF0")]
        internal bool _003CCreateItemsViews_003Eb__4(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA2 token=0x600DAA2 RVA=0xBD5AF0");
        }
    }

    [Token(Token = "0x20021E0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_2
    {
        [Token(Token = "0x400C32F")]
        [FieldOffset(Offset = "0x10")]
        public ItemIcon itemIcon;

        [Token(Token = "0x400C330")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass12_1 CS_0024_003C_003E8__locals2;

        [Token(Token = "0x600DAA3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA3 token=0x600DAA3 RVA=0x6C2000");
        }

        [Token(Token = "0x600DAA4")]
        [Address(RVA = "0xBD5C20", Offset = "0xBD4620", VA = "0x180BD5C20")]
        internal void _003CCreateItemsViews_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA4 token=0x600DAA4 RVA=0xBD5C20");
        }
    }

    [Token(Token = "0x400C31C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RequiredItem _template;

    [Token(Token = "0x400C31D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Sprite _rubSprite;

    [Token(Token = "0x400C31E")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite _euroSprite;

    [Token(Token = "0x400C31F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Sprite _dollarSprite;

    [Token(Token = "0x400C320")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _gpSprite;

    [Token(Token = "0x400C321")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private HoverTooltipArea _tooltipArea;

    [Token(Token = "0x400C322")]
    [FieldOffset(Offset = "0xA0")]
    private bool _allAvailable;

    [Token(Token = "0x400C323")]
    [FieldOffset(Offset = "0xA8")]
    private ViewList<ItemRequirements, RequiredItem> _views;

    [Token(Token = "0x400C324")]
    [FieldOffset(Offset = "0xB0")]
    private readonly Dictionary<string, Sprite> _cachedItemSprites;

    [Token(Token = "0x400C325")]
    [FieldOffset(Offset = "0xB8")]
    private readonly Dictionary<string, Item> _cachedItems;

    [Token(Token = "0x600DA98")]
    [Address(RVA = "0xBD4890", Offset = "0xBD3290", VA = "0x180BD4890")]
    public void Show(Stash stashGrid, ItemRequirements[] requirements, Color goodColor, Color badColor, Action<bool> onAvailableChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA98 token=0x600DA98 RVA=0xBD4890");
    }

    [Token(Token = "0x600DA99")]
    [Address(RVA = "0xBD4940", Offset = "0xBD3340", VA = "0x180BD4940")]
    public void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA99 token=0x600DA99 RVA=0xBD4940");
    }

    [Token(Token = "0x600DA9A")]
    [Address(RVA = "0xBD4B30", Offset = "0xBD3530", VA = "0x180BD4B30")]
    public void CreateItemsViews(
        Stash stashGrid,
        [CanBeNull] ItemRequirements[] requirements,
        Color goodColor,
        Color badColor,
        [CanBeNull] Action<bool> onAvailableChanged
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA9A token=0x600DA9A RVA=0xBD4B30");
    }

    [Token(Token = "0x600DA9B")]
    [Address(RVA = "0xBD4E50", Offset = "0xBD3850", VA = "0x180BD4E50")]
    private Sprite GetCurrencySprite(ECurrencyType currencyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA9B token=0x600DA9B RVA=0xBD4E50");
    }

    [Token(Token = "0x600DA9C")]
    [Address(RVA = "0xBD4E90", Offset = "0xBD3890", VA = "0x180BD4E90")]
    public ItemRequirementsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA9C token=0x600DA9C RVA=0xBD4E90");
    }
}
