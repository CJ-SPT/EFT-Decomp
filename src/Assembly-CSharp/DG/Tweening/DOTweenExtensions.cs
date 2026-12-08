// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening;

[Token(Token = "0x2000FB9")]
public static class DOTweenExtensions
{
    [Token(Token = "0x2000FBA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0
    {
        [Token(Token = "0x4006242")]
        [FieldOffset(Offset = "0x10")]
        public Light target;

        [Token(Token = "0x6006A3B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A3B token=0x6006A3B RVA=0x6C2000");
        }

        [Token(Token = "0x6006A3C")]
        [Address(RVA = "0x2134BF0", Offset = "0x21335F0", VA = "0x182134BF0")]
        internal float _003CDORange_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A3C token=0x6006A3C RVA=0x2134BF0");
        }

        [Token(Token = "0x6006A3D")]
        [Address(RVA = "0x2134C90", Offset = "0x2133690", VA = "0x182134C90")]
        internal void _003CDORange_003Eb__1(float x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A3D token=0x6006A3D RVA=0x2134C90");
        }
    }

    [Token(Token = "0x6006A36")]
    [Address(RVA = "0x2133D20", Offset = "0x2132720", VA = "0x182133D20")]
    public static TweenerCore<float, float, FloatOptions> DORange(this Light target, float endValue, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A36 token=0x6006A36 RVA=0x2133D20");
    }

    [Token(Token = "0x6006A37")]
    [Address(RVA = "0x2133F40", Offset = "0x2132940", VA = "0x182133F40")]
    public static Tween FadeSwitchImages(
        Tween target,
        Image currentImage,
        Image newImage,
        float duration = 0.5f,
        float startAlpha = 0f,
        float endAlpha = 1f,
        bool forced = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A37 token=0x6006A37 RVA=0x2133F40");
    }

    [Token(Token = "0x6006A38")]
    [Address(RVA = "0x2134170", Offset = "0x2132B70", VA = "0x182134170")]
    public static Tween PlayColorTween(Tween tween, Graphic graphic, Color targetColor, bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A38 token=0x6006A38 RVA=0x2134170");
    }

    [Token(Token = "0x6006A39")]
    [Address(RVA = "0x21342B0", Offset = "0x2132CB0", VA = "0x1821342B0")]
    public static Tween CrossFadeHoverGraphic(
        Tween tween,
        Graphic idleGraphic,
        Graphic hoverGraphic,
        bool hoverState,
        bool forced,
        float duration = 0.5f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A39 token=0x6006A39 RVA=0x21342B0");
    }

    [Token(Token = "0x6006A3A")]
    [Address(RVA = "0x2134800", Offset = "0x2133200", VA = "0x182134800")]
    public static Tween CrossFadeHoverCanvas(
        Tween tween,
        CanvasGroup idleCanvasGroup,
        CanvasGroup hoverCanvasGroup,
        bool hoverState,
        bool forced,
        float duration = 0.5f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A3A token=0x6006A3A RVA=0x2134800");
    }
}
