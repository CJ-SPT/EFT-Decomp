// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200372F")]
public class AddOfferButtonAnimation : DefaultUIButtonAnimation
{
    [Token(Token = "0x4011AEE")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private TMP_Text _levelLabel;

    [Token(Token = "0x4011AEF")]
    [FieldOffset(Offset = "0x148")]
    private TweenerCore<Color, Color, ColorOptions> _normalLevelTween;

    [Token(Token = "0x4011AF0")]
    [FieldOffset(Offset = "0x150")]
    private TweenerCore<Color, Color, ColorOptions> _highlightedLevelFadeOutTween;

    [Token(Token = "0x4011AF1")]
    [FieldOffset(Offset = "0x158")]
    private TweenerCore<Color, Color, ColorOptions> _highlightedLevelFadeInTween;

    [Token(Token = "0x6015257")]
    [Address(RVA = "0x147DD10", Offset = "0x147C710", VA = "0x18147DD10", Slot = "14")]
    protected override void InitializeTweens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015257 token=0x6015257 RVA=0x147DD10");
    }

    [Token(Token = "0x6015258")]
    [Address(RVA = "0x147E040", Offset = "0x147CA40", VA = "0x18147E040", Slot = "17")]
    protected override void SetNormalState(bool animated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015258 token=0x6015258 RVA=0x147E040");
    }

    [Token(Token = "0x6015259")]
    [Address(RVA = "0x147E1E0", Offset = "0x147CBE0", VA = "0x18147E1E0", Slot = "18")]
    protected override void SetHighlightedState(bool animated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015259 token=0x6015259 RVA=0x147E1E0");
    }

    [Token(Token = "0x601525A")]
    [Address(RVA = "0x147E210", Offset = "0x147CC10", VA = "0x18147E210")]
    private void HighlightLevelLabel(bool animated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601525A token=0x601525A RVA=0x147E210");
    }

    [Token(Token = "0x601525B")]
    [Address(RVA = "0x147E410", Offset = "0x147CE10", VA = "0x18147E410")]
    private void ShowHighlightedLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601525B token=0x601525B RVA=0x147E410");
    }

    [Token(Token = "0x601525C")]
    [Address(RVA = "0x147E5E0", Offset = "0x147CFE0", VA = "0x18147E5E0")]
    private static void Restart(TweenerCore<Color, Color, ColorOptions> tween, Color startValue, Color endValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601525C token=0x601525C RVA=0x147E5E0");
    }

    [Token(Token = "0x601525D")]
    [Address(RVA = "0x147E700", Offset = "0x147D100", VA = "0x18147E700", Slot = "16")]
    public override void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601525D token=0x601525D RVA=0x147E700");
    }

    [Token(Token = "0x601525E")]
    [Address(RVA = "0x147E8A0", Offset = "0x147D2A0", VA = "0x18147E8A0", Slot = "15")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601525E token=0x601525E RVA=0x147E8A0");
    }

    [Token(Token = "0x601525F")]
    [Address(RVA = "0x147E9E0", Offset = "0x147D3E0", VA = "0x18147E9E0")]
    public AddOfferButtonAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601525F token=0x601525F RVA=0x147E9E0");
    }
}
