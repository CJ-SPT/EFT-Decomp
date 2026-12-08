// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003730")]
public class DefaultUIButtonAnimation : SerializedMonoBehaviour, IButtonAnimation, ITweenAnimation<EButtonAnimationState>
{
    [Token(Token = "0x4011AF2")]
    protected const float NORMAL_DURATION = 0.15f;

    [Token(Token = "0x4011AF3")]
    protected const float HIGHLIGHTED_DURATION = 0.3f;

    [Token(Token = "0x4011AF4")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    public RectTransform Background;

    [Token(Token = "0x4011AF5")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    public Image Image;

    [Token(Token = "0x4011AF6")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    public Image Icon;

    [Token(Token = "0x4011AF7")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    public TMP_Text Label;

    [Token(Token = "0x4011AF8")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Dictionary<EButtonAnimationState, GameObject> _stateAttachments;

    [Token(Token = "0x4011AF9")]
    [FieldOffset(Offset = "0x88")]
    private TweenerCore<Vector2, Vector2, VectorOptions> _normalBackgroundTween;

    [Token(Token = "0x4011AFA")]
    [FieldOffset(Offset = "0x90")]
    private TweenerCore<Color, Color, ColorOptions> _normalLabelTween;

    [Token(Token = "0x4011AFB")]
    [FieldOffset(Offset = "0x98")]
    private TweenerCore<Color, Color, ColorOptions> _normalImageTween;

    [Token(Token = "0x4011AFC")]
    [FieldOffset(Offset = "0xA0")]
    private TweenerCore<Color, Color, ColorOptions> _normalIconTween;

    [Token(Token = "0x4011AFD")]
    [FieldOffset(Offset = "0xA8")]
    private TweenerCore<Vector2, Vector2, VectorOptions> _highlightedBackgroundTween;

    [Token(Token = "0x4011AFE")]
    [FieldOffset(Offset = "0xB0")]
    private TweenerCore<Color, Color, ColorOptions> _highlightedImageTween;

    [Token(Token = "0x4011AFF")]
    [FieldOffset(Offset = "0xB8")]
    private TweenerCore<Color, Color, ColorOptions> _highlightedLabelFadeOutTween;

    [Token(Token = "0x4011B00")]
    [FieldOffset(Offset = "0xC0")]
    private TweenerCore<Color, Color, ColorOptions> _highlightedLabelFadeInTween;

    [Token(Token = "0x4011B01")]
    [FieldOffset(Offset = "0xC8")]
    private TweenerCore<Color, Color, ColorOptions> _highlightedIconFadeOutTween;

    [Token(Token = "0x4011B02")]
    [FieldOffset(Offset = "0xD0")]
    private TweenerCore<Color, Color, ColorOptions> _highlightedIconFadeInTween;

    [Token(Token = "0x4011B03")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private bool _changeColors;

    [Token(Token = "0x4011B04")]
    [FieldOffset(Offset = "0xDC")]
    [SerializeField]
    protected Color _normalLabelColor;

    [Token(Token = "0x4011B05")]
    [FieldOffset(Offset = "0xEC")]
    [SerializeField]
    protected Color _highlightedLabelColor;

    [Token(Token = "0x4011B06")]
    [FieldOffset(Offset = "0xFC")]
    [SerializeField]
    [Range(0f, 1f)]
    protected float _backgorundNormalStateAplha;

    [Token(Token = "0x4011B07")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    protected Color _normalImageColor;

    [Token(Token = "0x4011B08")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    protected Color _highlightedImageColor;

    [Token(Token = "0x4011B09")]
    [FieldOffset(Offset = "0x120")]
    protected Color _normalIconColor;

    [Token(Token = "0x4011B0A")]
    [FieldOffset(Offset = "0x130")]
    protected Color _highlightedIconColor;

    [Token(Token = "0x6015260")]
    [Address(RVA = "0x147E9F0", Offset = "0x147D3F0", VA = "0x18147E9F0", Slot = "13")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015260 token=0x6015260 RVA=0x147E9F0");
    }

    [Token(Token = "0x6015261")]
    [Address(RVA = "0x147EA10", Offset = "0x147D410", VA = "0x18147EA10", Slot = "14")]
    protected virtual void InitializeTweens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015261 token=0x6015261 RVA=0x147EA10");
    }

    [Token(Token = "0x6015262")]
    [Address(RVA = "0x147F320", Offset = "0x147DD20", VA = "0x18147F320", Slot = "15")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015262 token=0x6015262 RVA=0x147F320");
    }

    [Token(Token = "0x6015263")]
    [Address(RVA = "0x147F410", Offset = "0x147DE10", VA = "0x18147F410", Slot = "10")]
    public void TransitionToState(EButtonAnimationState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015263 token=0x6015263 RVA=0x147F410");
    }

    [Token(Token = "0x6015264")]
    [Address(RVA = "0x147F450", Offset = "0x147DE50", VA = "0x18147F450", Slot = "11")]
    public void SetState(EButtonAnimationState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015264 token=0x6015264 RVA=0x147F450");
    }

    [Token(Token = "0x6015265")]
    [Address(RVA = "0x147F510", Offset = "0x147DF10", VA = "0x18147F510")]
    private void ChangeState(EButtonAnimationState state, bool animated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015265 token=0x6015265 RVA=0x147F510");
    }

    [Token(Token = "0x6015266")]
    [Address(RVA = "0x147FAE0", Offset = "0x147E4E0", VA = "0x18147FAE0", Slot = "16")]
    public virtual void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015266 token=0x6015266 RVA=0x147FAE0");
    }

    [Token(Token = "0x6015267")]
    [Address(RVA = "0x147FC20", Offset = "0x147E620", VA = "0x18147FC20", Slot = "17")]
    protected virtual void SetNormalState(bool animated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015267 token=0x6015267 RVA=0x147FC20");
    }

    [Token(Token = "0x6015268")]
    [Address(RVA = "0x1480280", Offset = "0x147EC80", VA = "0x181480280", Slot = "18")]
    protected virtual void SetHighlightedState(bool animated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015268 token=0x6015268 RVA=0x1480280");
    }

    [Token(Token = "0x6015269")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SetPressedState(bool animated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015269 token=0x6015269 RVA=0x6C2000");
    }

    [Token(Token = "0x601526A")]
    [Address(RVA = "0x1480940", Offset = "0x147F340", VA = "0x181480940", Slot = "19")]
    protected virtual void SetDisabledState(bool animated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601526A token=0x601526A RVA=0x1480940");
    }

    [Token(Token = "0x601526B")]
    [Address(RVA = "0x1480960", Offset = "0x147F360", VA = "0x181480960")]
    private void ShowHighlightedLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601526B token=0x601526B RVA=0x1480960");
    }

    [Token(Token = "0x601526C")]
    [Address(RVA = "0x1480B30", Offset = "0x147F530", VA = "0x181480B30")]
    private void ShowHighlightedIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601526C token=0x601526C RVA=0x1480B30");
    }

    [Token(Token = "0x601526D")]
    [Address(RVA = "0x1480D00", Offset = "0x147F700", VA = "0x181480D00")]
    private static void Restart(TweenerCore<Color, Color, ColorOptions> tween, Color startValue, Color endValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601526D token=0x601526D RVA=0x1480D00");
    }

    [Token(Token = "0x601526E")]
    [Address(RVA = "0x1480E20", Offset = "0x147F820", VA = "0x181480E20")]
    private static void Restart(TweenerCore<Vector2, Vector2, VectorOptions> tween, Vector2 startValue, Vector2 endValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601526E token=0x601526E RVA=0x1480E20");
    }

    [Token(Token = "0x601526F")]
    [Address(RVA = "0x147FAE0", Offset = "0x147E4E0", VA = "0x18147FAE0")]
    private void PauseTweens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601526F token=0x601526F RVA=0x147FAE0");
    }

    [Token(Token = "0x6015270")]
    [Address(RVA = "0x147F320", Offset = "0x147DD20", VA = "0x18147F320")]
    private void KillTweens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015270 token=0x6015270 RVA=0x147F320");
    }

    [Token(Token = "0x6015271")]
    [Address(RVA = "0x1480FD0", Offset = "0x147F9D0", VA = "0x181480FD0")]
    public DefaultUIButtonAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015271 token=0x6015271 RVA=0x1480FD0");
    }
}
