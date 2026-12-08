// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BF3")]
public class TradeItemType : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x40135D6")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x40135D7")]
    [FieldOffset(Offset = "0x78")]
    private readonly Color _red;

    [Token(Token = "0x40135D8")]
    [FieldOffset(Offset = "0x88")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x40135D9")]
    [FieldOffset(Offset = "0x90")]
    private EItemType _itemType;

    [Token(Token = "0x6016CEA")]
    [Address(RVA = "0x16DD780", Offset = "0x16DC180", VA = "0x1816DD780")]
    public void Show(EItemType itemType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CEA token=0x6016CEA RVA=0x16DD780");
    }

    [Token(Token = "0x6016CEB")]
    [Address(RVA = "0x16DD980", Offset = "0x16DC380", VA = "0x1816DD980", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CEB token=0x6016CEB RVA=0x16DD980");
    }

    [Token(Token = "0x6016CEC")]
    [Address(RVA = "0xDBDF30", Offset = "0xDBC930", VA = "0x180DBDF30", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CEC token=0x6016CEC RVA=0xDBDF30");
    }

    [Token(Token = "0x6016CED")]
    [Address(RVA = "0x16DDAA0", Offset = "0x16DC4A0", VA = "0x1816DDAA0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CED token=0x6016CED RVA=0x16DDAA0");
    }

    [Token(Token = "0x6016CEE")]
    [Address(RVA = "0x16DDBB0", Offset = "0x16DC5B0", VA = "0x1816DDBB0")]
    public TradeItemType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CEE token=0x6016CEE RVA=0x16DDBB0");
    }
}
