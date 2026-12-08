// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using DG.Tweening;
using Diz.Binding;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200373A")]
public sealed class ChangeGameModeButtonOld : ButtonFeedback
{
    [Serializable]
    [Token(Token = "0x200373B")]
    private class ButtonData
    {
        [Token(Token = "0x4011B4B")]
        [FieldOffset(Offset = "0x10")]
        [Header("Colors")]
        public Color IdleTextColor;

        [Token(Token = "0x4011B4C")]
        [FieldOffset(Offset = "0x20")]
        public Color HoverTextColor;

        [Token(Token = "0x4011B4D")]
        [FieldOffset(Offset = "0x30")]
        [Header("Sprites")]
        public Sprite BgIdle;

        [Token(Token = "0x4011B4E")]
        [FieldOffset(Offset = "0x38")]
        public Sprite BgHover;

        [Token(Token = "0x60152AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ButtonData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152AE token=0x60152AE RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4011B36")]
    private const string TITLE_TEXT_KEY = "ChangeGameModeButton/ChangeProfile";

    [Token(Token = "0x4011B37")]
    private const string DESCRIPTION_TEXT_KEY = "ChangeGameModeButton/Current{0}";

    [Token(Token = "0x4011B38")]
    [FieldOffset(Offset = "0xA8")]
    [Header("Title")]
    [SerializeField]
    private TextMeshProUGUI _buttonLabel;

    [Token(Token = "0x4011B39")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _buttonLabelCanvasGroup;

    [Token(Token = "0x4011B3A")]
    [FieldOffset(Offset = "0xB8")]
    [Header("Description")]
    [SerializeField]
    private TextMeshProUGUI _buttonDescription;

    [Token(Token = "0x4011B3B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CanvasGroup _buttonDescriptionCanvasGroup;

    [Token(Token = "0x4011B3C")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image _buttonDescriptionIcon;

    [Token(Token = "0x4011B3D")]
    [FieldOffset(Offset = "0xD0")]
    [Header("Backgrounds")]
    [SerializeField]
    private Image _backgroundIdle;

    [Token(Token = "0x4011B3E")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Image _backgroundHovered;

    [Token(Token = "0x4011B3F")]
    [FieldOffset(Offset = "0xE0")]
    [Header("PMC")]
    [SerializeField]
    private SpriteAnimationPlayer _spriteAnimationPlayer;

    [Token(Token = "0x4011B40")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Image _pmcImage;

    [Token(Token = "0x4011B41")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Color _pmcColor;

    [Token(Token = "0x4011B42")]
    [FieldOffset(Offset = "0x100")]
    [Header("State Data")]
    [SerializeField]
    private readonly Dictionary<EGameMode, ButtonData> _stateData;

    [Token(Token = "0x4011B43")]
    [FieldOffset(Offset = "0x108")]
    private Tween _imageTween;

    [Token(Token = "0x4011B44")]
    [FieldOffset(Offset = "0x110")]
    private Tween _labelColorTween;

    [Token(Token = "0x4011B45")]
    [FieldOffset(Offset = "0x118")]
    private Tween _descriptionColorTween;

    [Token(Token = "0x4011B46")]
    [FieldOffset(Offset = "0x120")]
    private Tween _iconColorTween;

    [Token(Token = "0x4011B47")]
    [FieldOffset(Offset = "0x128")]
    private Tween _descriptionFadeTween;

    [Token(Token = "0x4011B48")]
    [FieldOffset(Offset = "0x130")]
    private ButtonData _currentButtonData;

    [Token(Token = "0x4011B49")]
    [FieldOffset(Offset = "0x138")]
    private bool _hasVisualState;

    [Token(Token = "0x4011B4A")]
    [FieldOffset(Offset = "0x140")]
    private readonly BindableEvent _onClick;

    [Token(Token = "0x1700375B")]
    public IBindableEvent OnClick
    {
        [Token(Token = "0x60152A6")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A6 token=0x60152A6 RVA=0x809540"); }
    }

    [Token(Token = "0x60152A7")]
    [Address(RVA = "0x1484930", Offset = "0x1483330", VA = "0x181484930")]
    public void Show(EGameMode currentGameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A7 token=0x60152A7 RVA=0x1484930");
    }

    [Token(Token = "0x60152A8")]
    [Address(RVA = "0x1484990", Offset = "0x1483390", VA = "0x181484990")]
    private void ApplyVisualState(EGameMode currentGameMode, bool hoverState, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A8 token=0x60152A8 RVA=0x1484990");
    }

    [Token(Token = "0x60152A9")]
    [Address(RVA = "0x1484CD0", Offset = "0x14836D0", VA = "0x181484CD0")]
    private void ToggleHover(bool hoverState, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A9 token=0x60152A9 RVA=0x1484CD0");
    }

    [Token(Token = "0x60152AA")]
    [Address(RVA = "0x1485090", Offset = "0x1483A90", VA = "0x181485090", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152AA token=0x60152AA RVA=0x1485090");
    }

    [Token(Token = "0x60152AB")]
    [Address(RVA = "0x14850E0", Offset = "0x1483AE0", VA = "0x1814850E0", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152AB token=0x60152AB RVA=0x14850E0");
    }

    [Token(Token = "0x60152AC")]
    [Address(RVA = "0x1485150", Offset = "0x1483B50", VA = "0x181485150", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152AC token=0x60152AC RVA=0x1485150");
    }

    [Token(Token = "0x60152AD")]
    [Address(RVA = "0x14851D0", Offset = "0x1483BD0", VA = "0x1814851D0")]
    public ChangeGameModeButtonOld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152AD token=0x60152AD RVA=0x14851D0");
    }
}
