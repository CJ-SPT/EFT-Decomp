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

[Token(Token = "0x200374E")]
public abstract class HeroActionButton<TStateKey> : ButtonFeedback
{
    [Token(Token = "0x200374F")]
    public enum EHeroButtonAvailableState
    {
        // error: enumerator has no value
        [Token(Token = "0x4011BCE")]
        [MetadataOffset(Offset = "0x110B15")]
        Available,

        // error: enumerator has no value
        [Token(Token = "0x4011BCF")]
        [MetadataOffset(Offset = "0x110B16")]
        Unavailable,
    }

    [Serializable]
    [Token(Token = "0x2003750")]
    protected class HeroActionButtonData
    {
        [Token(Token = "0x4011BD0")]
        [FieldOffset(Offset = "0x0")]
        [Header("Colors")]
        public Color IdleTextColor;

        [Token(Token = "0x4011BD1")]
        [FieldOffset(Offset = "0x0")]
        public Color HoverTextColor;

        [Token(Token = "0x4011BD2")]
        [FieldOffset(Offset = "0x0")]
        public Color IdleDescriptionTextColor;

        [Token(Token = "0x4011BD3")]
        [FieldOffset(Offset = "0x0")]
        public Color HoverDescriptionTextColor;

        [Token(Token = "0x4011BD4")]
        [FieldOffset(Offset = "0x0")]
        public Color PmcColor;

        [Token(Token = "0x4011BD5")]
        [FieldOffset(Offset = "0x0")]
        public Color HoverUnavailableColor;

        [Token(Token = "0x4011BD6")]
        [FieldOffset(Offset = "0x0")]
        [Header("Localization Keys")]
        public string MainTextAvailableKey;

        [Token(Token = "0x4011BD7")]
        [FieldOffset(Offset = "0x0")]
        public string MainTextUnavailableKey;

        [Token(Token = "0x4011BD8")]
        [FieldOffset(Offset = "0x0")]
        public string DescriptionAvailableKey;

        [Token(Token = "0x4011BD9")]
        [FieldOffset(Offset = "0x0")]
        public string DescriptionUnavailableKey;

        [Token(Token = "0x4011BDA")]
        [FieldOffset(Offset = "0x0")]
        public Sprite DescriptionIconAvailable;

        [Token(Token = "0x4011BDB")]
        [FieldOffset(Offset = "0x0")]
        public Color DescriptionIconAvailableColor;

        [Token(Token = "0x4011BDC")]
        [FieldOffset(Offset = "0x0")]
        public Sprite DescriptionIconUnavailable;

        [Token(Token = "0x4011BDD")]
        [FieldOffset(Offset = "0x0")]
        public Color DescriptionIconUnavailableColor;

        [Token(Token = "0x4011BDE")]
        [FieldOffset(Offset = "0x0")]
        public Sprite BgIdleAvailable;

        [Token(Token = "0x4011BDF")]
        [FieldOffset(Offset = "0x0")]
        public Color BgIdleAvailableColor;

        [Token(Token = "0x4011BE0")]
        [FieldOffset(Offset = "0x0")]
        public Sprite BgIdleUnavailable;

        [Token(Token = "0x4011BE1")]
        [FieldOffset(Offset = "0x0")]
        public Color BgIdleUnavailableColor;

        [Token(Token = "0x4011BE2")]
        [FieldOffset(Offset = "0x0")]
        public Sprite BgHoverAvailable;

        [Token(Token = "0x4011BE3")]
        [FieldOffset(Offset = "0x0")]
        public Color BgHoverAvailableColor;

        [Token(Token = "0x4011BE4")]
        [FieldOffset(Offset = "0x0")]
        public Sprite BgHoverUnavailable;

        [Token(Token = "0x4011BE5")]
        [FieldOffset(Offset = "0x0")]
        public Color BgHoverUnavailableColor;

        [Token(Token = "0x4011BE6")]
        [FieldOffset(Offset = "0x0")]
        public Sprite PmcIdleSprite;

        [Token(Token = "0x4011BE7")]
        [FieldOffset(Offset = "0x0")]
        public Sprite PmcHoverSprite;

        [Token(Token = "0x4011BE8")]
        [FieldOffset(Offset = "0x0")]
        public Sprite[] PmcHoverAnimationSprites;

        [Token(Token = "0x6015343")]
        public HeroActionButtonData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015343 token=0x6015343 RVA=unavailable");
        }
    }

    [Token(Token = "0x4011BB6")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected SpriteAnimationPlayer _spriteAnimationPlayer;

    [Token(Token = "0x4011BB7")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TextMeshProUGUI _buttonLabel;

    [Token(Token = "0x4011BB8")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TextMeshProUGUI _buttonLabelHover;

    [Token(Token = "0x4011BB9")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CanvasGroup _buttonLabelCanvasGroup;

    [Token(Token = "0x4011BBA")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CanvasGroup _buttonLabelHoverCanvasGroup;

    [Token(Token = "0x4011BBB")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TextMeshProUGUI _buttonDescription;

    [Token(Token = "0x4011BBC")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CanvasGroup _buttonDescriptionCanvasGroup;

    [Token(Token = "0x4011BBD")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _buttonDescriptionIcon;

    [Token(Token = "0x4011BBE")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _backgroundHovered;

    [Token(Token = "0x4011BBF")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _backgroundIdle;

    [Token(Token = "0x4011BC0")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected Image _pmcImage;

    [Token(Token = "0x4011BC1")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected float _descriptionMinAlpha;

    [Token(Token = "0x4011BC2")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected float _descriptionMaxAlpha;

    [Token(Token = "0x4011BC3")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected float _descriptionFadeDuration;

    [Token(Token = "0x4011BC4")]
    [FieldOffset(Offset = "0x0")]
    private Tween _imageTween;

    [Token(Token = "0x4011BC5")]
    [FieldOffset(Offset = "0x0")]
    private Tween _labelCrossFadeTween;

    [Token(Token = "0x4011BC6")]
    [FieldOffset(Offset = "0x0")]
    private Tween _descriptionColorTween;

    [Token(Token = "0x4011BC7")]
    [FieldOffset(Offset = "0x0")]
    private Tween _iconColorTween;

    [Token(Token = "0x4011BC8")]
    [FieldOffset(Offset = "0x0")]
    private Tween _descriptionFadeTween;

    [Token(Token = "0x4011BC9")]
    [FieldOffset(Offset = "0x0")]
    protected EHeroButtonAvailableState _currentAvailabilityState;

    [Token(Token = "0x4011BCA")]
    [FieldOffset(Offset = "0x0")]
    protected HeroActionButtonData _currentButtonData;

    [Token(Token = "0x4011BCB")]
    [FieldOffset(Offset = "0x0")]
    private Color _currentDescriptionIconColor;

    [Token(Token = "0x4011BCC")]
    [FieldOffset(Offset = "0x0")]
    private readonly BindableEvent<EHeroButtonAvailableState> _onClick;

    [Token(Token = "0x1700376E")]
    protected abstract Dictionary<TStateKey, HeroActionButtonData> StateData
    {
        [Token(Token = "0x6015339")]
        get;
    }

    [Token(Token = "0x1700376F")]
    public IBindableEvent<EHeroButtonAvailableState> OnClick
    {
        [Token(Token = "0x601533A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601533A token=0x601533A RVA=unavailable"); }
    }

    [Token(Token = "0x601533B")]
    protected void ApplyVisualState(TStateKey stateKey, EHeroButtonAvailableState availabilityState, bool hoverState, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601533B token=0x601533B RVA=unavailable");
    }

    [Token(Token = "0x601533C")]
    private static void ApplySprite(Image image, Sprite sprite, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601533C token=0x601533C RVA=unavailable");
    }

    [Token(Token = "0x601533D")]
    protected virtual string GetDescriptionText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601533D token=0x601533D RVA=unavailable");
    }

    [Token(Token = "0x601533E")]
    private void ToggleHover(bool hoverState, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601533E token=0x601533E RVA=unavailable");
    }

    [Token(Token = "0x601533F")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601533F token=0x601533F RVA=unavailable");
    }

    [Token(Token = "0x6015340")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015340 token=0x6015340 RVA=unavailable");
    }

    [Token(Token = "0x6015341")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015341 token=0x6015341 RVA=unavailable");
    }

    [Token(Token = "0x6015342")]
    protected HeroActionButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015342 token=0x6015342 RVA=unavailable");
    }
}
