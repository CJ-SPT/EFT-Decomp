// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Trading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200407E")]
public sealed class HandoverRequirementBarterIcon : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4014FB6")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _barterIcon;

    [Token(Token = "0x4014FB7")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Color _unavailableColor;

    [Token(Token = "0x4014FB8")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x4014FB9")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _selectedColor;

    [Token(Token = "0x4014FBA")]
    [FieldOffset(Offset = "0xA8")]
    private string _itemName;

    [Token(Token = "0x4014FBB")]
    [FieldOffset(Offset = "0xB0")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4014FBC")]
    [FieldOffset(Offset = "0xB8")]
    private Requisite _requisite;

    [Token(Token = "0x60189AA")]
    [Address(RVA = "0x1968360", Offset = "0x1966D60", VA = "0x181968360")]
    public void Show(Requisite requisite, SimpleTooltip tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189AA token=0x60189AA RVA=0x1968360");
    }

    [Token(Token = "0x60189AB")]
    [Address(RVA = "0x1968800", Offset = "0x1967200", VA = "0x181968800")]
    public void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189AB token=0x60189AB RVA=0x1968800");
    }

    [Token(Token = "0x60189AC")]
    [Address(RVA = "0x19688A0", Offset = "0x19672A0", VA = "0x1819688A0", Slot = "19")]
    public void OnPointerEnter([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189AC token=0x60189AC RVA=0x19688A0");
    }

    [Token(Token = "0x60189AD")]
    [Address(RVA = "0xD418D0", Offset = "0xD402D0", VA = "0x180D418D0", Slot = "20")]
    public void OnPointerExit([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189AD token=0x60189AD RVA=0xD418D0");
    }

    [Token(Token = "0x60189AE")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public HandoverRequirementBarterIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189AE token=0x60189AE RVA=0xBD6320");
    }
}
