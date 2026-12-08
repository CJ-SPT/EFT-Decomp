// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B24")]
public class SkillBuffIcon : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x401313E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x401313F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Sprite _buffSprite;

    [Token(Token = "0x4013140")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite _debuffSprite;

    [Token(Token = "0x4013141")]
    [FieldOffset(Offset = "0x88")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4013142")]
    [FieldOffset(Offset = "0x90")]
    private IStimulatorBuff _buff;

    [Token(Token = "0x6016840")]
    [Address(RVA = "0x1676960", Offset = "0x1675360", VA = "0x181676960")]
    public void Show(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016840 token=0x6016840 RVA=0x1676960");
    }

    [Token(Token = "0x6016841")]
    [Address(RVA = "0x1676B10", Offset = "0x1675510", VA = "0x181676B10", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016841 token=0x6016841 RVA=0x1676B10");
    }

    [Token(Token = "0x6016842")]
    [Address(RVA = "0x1676C70", Offset = "0x1675670", VA = "0x181676C70", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016842 token=0x6016842 RVA=0x1676C70");
    }

    [Token(Token = "0x6016843")]
    [Address(RVA = "0x1676D60", Offset = "0x1675760", VA = "0x181676D60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016843 token=0x6016843 RVA=0x1676D60");
    }

    [Token(Token = "0x6016844")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SkillBuffIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016844 token=0x6016844 RVA=0xBD6320");
    }
}
