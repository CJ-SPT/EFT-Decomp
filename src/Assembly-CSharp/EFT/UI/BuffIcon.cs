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

[Token(Token = "0x2003AC7")]
public sealed class BuffIcon : BuffThumb, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4012F63")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4012F64")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4012F65")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _normalBackgroundSprite;

    [Token(Token = "0x4012F66")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Sprite _eliteBackgroundSprite;

    [Token(Token = "0x4012F67")]
    [FieldOffset(Offset = "0xA0")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x60166C6")]
    [Address(RVA = "0x16542A0", Offset = "0x1652CA0", VA = "0x1816542A0")]
    [CanBeNull]
    private static Sprite LoadBuffIcon(SkillManager.Buff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C6 token=0x60166C6 RVA=0x16542A0");
    }

    [Token(Token = "0x60166C7")]
    [Address(RVA = "0x1654350", Offset = "0x1652D50", VA = "0x181654350")]
    public static string GetBuffDescription(SkillManager.Buff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C7 token=0x60166C7 RVA=0x1654350");
    }

    [Token(Token = "0x60166C8")]
    [Address(RVA = "0x1654510", Offset = "0x1652F10", VA = "0x181654510")]
    public void Show(SkillManager.Buff buff, Skill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C8 token=0x60166C8 RVA=0x1654510");
    }

    [Token(Token = "0x60166C9")]
    [Address(RVA = "0x1654730", Offset = "0x1653130", VA = "0x181654730")]
    public void UpdateBuff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166C9 token=0x60166C9 RVA=0x1654730");
    }

    [Token(Token = "0x60166CA")]
    [Address(RVA = "0x16547C0", Offset = "0x16531C0", VA = "0x1816547C0", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166CA token=0x60166CA RVA=0x16547C0");
    }

    [Token(Token = "0x60166CB")]
    [Address(RVA = "0x16548E0", Offset = "0x16532E0", VA = "0x1816548E0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166CB token=0x60166CB RVA=0x16548E0");
    }

    [Token(Token = "0x60166CC")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BuffIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166CC token=0x60166CC RVA=0xBD6320");
    }
}
