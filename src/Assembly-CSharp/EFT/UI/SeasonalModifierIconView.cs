// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003A2C")]
public sealed class SeasonalModifierIconView : UIElement
{
    [Token(Token = "0x4012C61")]
    private const int MAX_TOOLTIP_WIDTH = 400;

    [Token(Token = "0x4012C62")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Color PositiveHeaderColor;

    [Token(Token = "0x4012C63")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Color NegativeHeaderColor;

    [Token(Token = "0x4012C64")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private NetworkImageView _icon;

    [Token(Token = "0x4012C65")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private HoverTrigger _hoverTrigger;

    [Token(Token = "0x4012C66")]
    [FieldOffset(Offset = "0xA0")]
    private readonly List<CompoundTooltipTextBlockInfo> _tooltipTextBlocks;

    [Token(Token = "0x4012C67")]
    [FieldOffset(Offset = "0xA8")]
    private CompoundTooltip _compoundTooltip;

    [Token(Token = "0x60163FE")]
    [Address(RVA = "0x1610D00", Offset = "0x160F700", VA = "0x181610D00")]
    public void Show(ISeasonalPerk perk, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163FE token=0x60163FE RVA=0x1610D00");
    }

    [Token(Token = "0x60163FF")]
    [Address(RVA = "0x1611280", Offset = "0x160FC80", VA = "0x181611280", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163FF token=0x60163FF RVA=0x1611280");
    }

    [Token(Token = "0x6016400")]
    [Address(RVA = "0x1611320", Offset = "0x160FD20", VA = "0x181611320")]
    private void OnHoverStart(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016400 token=0x6016400 RVA=0x1611320");
    }

    [Token(Token = "0x6016401")]
    [Address(RVA = "0x1611460", Offset = "0x160FE60", VA = "0x181611460")]
    private void OnHoverEnd(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016401 token=0x6016401 RVA=0x1611460");
    }

    [Token(Token = "0x6016402")]
    [Address(RVA = "0x1611490", Offset = "0x160FE90", VA = "0x181611490")]
    private Color? GetHeaderColor(ISeasonalPerk perk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016402 token=0x6016402 RVA=0x1611490");
    }

    [Token(Token = "0x6016403")]
    [Address(RVA = "0x1611560", Offset = "0x160FF60", VA = "0x181611560")]
    public SeasonalModifierIconView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016403 token=0x6016403 RVA=0x1611560");
    }

    [Token(Token = "0x6016404")]
    [Address(RVA = "0x1611690", Offset = "0x1610090", VA = "0x181611690")]
    [CompilerGenerated]
    private void _003CShow_003Eb__7_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016404 token=0x6016404 RVA=0x1611690");
    }
}
