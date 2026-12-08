// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Trading;

[Token(Token = "0x200244A")]
public static class PriceCalculator
{
    [Token(Token = "0x200244B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400CDC6")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x400CDC7")]
        [FieldOffset(Offset = "0x18")]
        public int itemsCount;

        [Token(Token = "0x400CDC8")]
        [FieldOffset(Offset = "0x20")]
        public IBasePriceSource basePriceSource;

        [Token(Token = "0x600E52A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E52A token=0x600E52A RVA=0x6C2000");
        }

        [Token(Token = "0x600E52B")]
        [Address(RVA = "0xCBD060", Offset = "0xCBBA60", VA = "0x180CBD060")]
        internal double _003CCalculateBaseTaxesAllItems_003Eb__0(Item subItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E52B token=0x600E52B RVA=0xCBD060");
        }
    }

    [Token(Token = "0x200244C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x400CDC9")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x600E52C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E52C token=0x600E52C RVA=0x6C2000");
        }

        [Token(Token = "0x600E52D")]
        [Address(RVA = "0xCBD0E0", Offset = "0xCBBAE0", VA = "0x180CBD0E0")]
        internal bool _003CCalculateBasePriceForAllItems_003Eb__0(Item subItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E52D token=0x600E52D RVA=0xCBD0E0");
        }
    }

    [Token(Token = "0x400CDBF")]
    private const double LOG_POW_BASE = 4.0;

    [Token(Token = "0x400CDC0")]
    private const double PRICE_MODIFIER = 1.08;

    [Token(Token = "0x400CDC1")]
    private const double RESOURCE_ITEM_TAX_FIRST_COEFFICIENT = 0.1;

    [Token(Token = "0x400CDC2")]
    private const double RESOURCE_ITEM_TAX_SECOND_COEFFICIENT = 0.9;

    [Token(Token = "0x400CDC3")]
    private const double ZERO_DURABILITY_COEFFICIENT = 0.01;

    [Token(Token = "0x400CDC4")]
    private const double TEAMMATE_DOGTAG_PRICE = 1.0;

    [Token(Token = "0x400CDC5")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<Item> _tempItemsList;

    [Token(Token = "0x600E523")]
    [Address(RVA = "0xCBB0F0", Offset = "0xCB9AF0", VA = "0x180CBB0F0")]
    public static double CalculateTaxPrice(Item item, int offerItemCount, double requirementsPrice, bool sellInOnePiece)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E523 token=0x600E523 RVA=0xCBB0F0");
    }

    [Token(Token = "0x600E524")]
    [Address(RVA = "0xCBB810", Offset = "0xCBA210", VA = "0x180CBB810")]
    public static double CalculateBaseTaxesAllItems(Item item, int itemsCount, IBasePriceSource basePriceSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E524 token=0x600E524 RVA=0xCBB810");
    }

    [Token(Token = "0x600E525")]
    [Address(RVA = "0xCBB9C0", Offset = "0xCBA3C0", VA = "0x180CBB9C0")]
    public static double CalculateBasePriceForAllItems(Item item, int itemsCount, IBasePriceSource basePriceSource, bool isFence)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E525 token=0x600E525 RVA=0xCBB9C0");
    }

    [Token(Token = "0x600E526")]
    [Address(RVA = "0xCBBEC0", Offset = "0xCBA8C0", VA = "0x180CBBEC0")]
    public static double CalculateBuyoutBasePriceForSingleItem(Item item, int itemsCount, IBasePriceSource basePriceSource, bool isFence)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E526 token=0x600E526 RVA=0xCBBEC0");
    }

    [Token(Token = "0x600E527")]
    [Address(RVA = "0xCBC2D0", Offset = "0xCBACD0", VA = "0x180CBC2D0")]
    private static double CalculateBasePriceForSingleItem(Item item, int itemsCount, IBasePriceSource basePriceSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E527 token=0x600E527 RVA=0xCBC2D0");
    }

    [Token(Token = "0x600E528")]
    [Address(RVA = "0xCBCE40", Offset = "0xCBB840", VA = "0x180CBCE40")]
    public static double ApplyCustomPriceIfNeeded(Item item, double currentPrice)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E528 token=0x600E528 RVA=0xCBCE40");
    }

    [Token(Token = "0x600E529")]
    [Address(RVA = "0xCBCF20", Offset = "0xCBB920", VA = "0x180CBCF20")]
    static PriceCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E529 token=0x600E529 RVA=0xCBCF20");
    }
}
