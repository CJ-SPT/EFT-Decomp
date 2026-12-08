// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using DG.Tweening;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003757")]
public sealed class MarathonButton : ButtonFeedback
{
    [Serializable]
    [Token(Token = "0x2003758")]
    private class HoverColor
    {
        [Token(Token = "0x4011C0E")]
        [FieldOffset(Offset = "0x10")]
        public Color Idle;

        [Token(Token = "0x4011C0F")]
        [FieldOffset(Offset = "0x20")]
        public Color Hover;

        [Token(Token = "0x601536F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HoverColor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601536F token=0x601536F RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2003759")]
    private class ButtonState
    {
        [Token(Token = "0x4011C10")]
        [FieldOffset(Offset = "0x10")]
        public Sprite icon;

        [Token(Token = "0x4011C11")]
        [FieldOffset(Offset = "0x18")]
        public Sprite backgroundIcon;

        [Token(Token = "0x4011C12")]
        [FieldOffset(Offset = "0x20")]
        public Sprite hoverIcon;

        [Token(Token = "0x4011C13")]
        [FieldOffset(Offset = "0x28")]
        public string labelText;

        [Token(Token = "0x4011C14")]
        [FieldOffset(Offset = "0x30")]
        public string descriptionText;

        [Token(Token = "0x4011C15")]
        [FieldOffset(Offset = "0x38")]
        public HoverColor textColor;

        [Token(Token = "0x4011C16")]
        [FieldOffset(Offset = "0x40")]
        public HoverColor iconColor;

        [Token(Token = "0x6015370")]
        [Address(RVA = "0x1490CD0", Offset = "0x148F6D0", VA = "0x181490CD0")]
        public void Apply(ButtonContext context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015370 token=0x6015370 RVA=0x1490CD0");
        }

        [Token(Token = "0x6015371")]
        [Address(RVA = "0x1490E60", Offset = "0x148F860", VA = "0x181490E60")]
        public void Hover(ButtonContext context, bool hovered)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015371 token=0x6015371 RVA=0x1490E60");
        }

        [Token(Token = "0x6015372")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ButtonState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015372 token=0x6015372 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200375A")]
    private class ButtonContext
    {
        [Token(Token = "0x4011C17")]
        [FieldOffset(Offset = "0x10")]
        public Image icon;

        [Token(Token = "0x4011C18")]
        [FieldOffset(Offset = "0x18")]
        public TextMeshProUGUI label;

        [Token(Token = "0x4011C19")]
        [FieldOffset(Offset = "0x20")]
        public TextMeshProUGUI description;

        [Token(Token = "0x4011C1A")]
        [FieldOffset(Offset = "0x28")]
        public Image background;

        [Token(Token = "0x4011C1B")]
        [FieldOffset(Offset = "0x30")]
        public Image hover;

        [Token(Token = "0x6015373")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ButtonContext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015373 token=0x6015373 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4011C06")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ButtonContext _button;

    [Token(Token = "0x4011C07")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _buttonDescriptionCanvasGroup;

    [Token(Token = "0x4011C08")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private readonly Dictionary<bool, ButtonState> _stateData;

    [Token(Token = "0x4011C09")]
    [FieldOffset(Offset = "0xC0")]
    private Tween _imageTween;

    [Token(Token = "0x4011C0A")]
    [FieldOffset(Offset = "0xC8")]
    private Tween _textTween;

    [Token(Token = "0x4011C0B")]
    [FieldOffset(Offset = "0xD0")]
    private bool _pointerOnButton;

    [Token(Token = "0x4011C0C")]
    [FieldOffset(Offset = "0xD8")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x4011C0D")]
    [FieldOffset(Offset = "0xE0")]
    private Action<RaidSettings> _toggleMarathon;

    [Token(Token = "0x6015369")]
    [Address(RVA = "0x14903F0", Offset = "0x148EDF0", VA = "0x1814903F0")]
    public void Show(RaidSettings raidSettings, ESideType side, Action<RaidSettings> toggleMarathon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015369 token=0x6015369 RVA=0x14903F0");
    }

    [Token(Token = "0x601536A")]
    [Address(RVA = "0x14907A0", Offset = "0x148F1A0", VA = "0x1814907A0")]
    private void ToggleHover(bool state, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601536A token=0x601536A RVA=0x14907A0");
    }

    [Token(Token = "0x601536B")]
    [Address(RVA = "0x1490A90", Offset = "0x148F490", VA = "0x181490A90", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601536B token=0x601536B RVA=0x1490A90");
    }

    [Token(Token = "0x601536C")]
    [Address(RVA = "0x1490AC0", Offset = "0x148F4C0", VA = "0x181490AC0", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601536C token=0x601536C RVA=0x1490AC0");
    }

    [Token(Token = "0x601536D")]
    [Address(RVA = "0x1490B10", Offset = "0x148F510", VA = "0x181490B10", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601536D token=0x601536D RVA=0x1490B10");
    }

    [Token(Token = "0x601536E")]
    [Address(RVA = "0x1490BE0", Offset = "0x148F5E0", VA = "0x181490BE0")]
    public MarathonButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601536E token=0x601536E RVA=0x1490BE0");
    }
}
