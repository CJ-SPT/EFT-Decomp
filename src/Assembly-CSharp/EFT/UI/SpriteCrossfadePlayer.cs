// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003778")]
public sealed class SpriteCrossfadePlayer : SpriteAnimationPlayer
{
    [Token(Token = "0x4011CE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x4011CE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite _idleSprite;

    [Token(Token = "0x4011CE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Sprite _hoverSprite;

    [Token(Token = "0x4011CE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Sprite _runtimeIdleSprite;

    [Token(Token = "0x4011CE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Sprite _runtimeHoverSprite;

    [Token(Token = "0x4011CE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private float _defaultAlpha;

    [Token(Token = "0x4011CE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private float _progress;

    [Token(Token = "0x4011CE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Tween _progressTween;

    [Token(Token = "0x1700377F")]
    private Sprite IdleSprite
    {
        [Token(Token = "0x6015420")]
        [Address(RVA = "0x14A1340", Offset = "0x149FD40", VA = "0x1814A1340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015420 token=0x6015420 RVA=0x14A1340"); }
    }

    [Token(Token = "0x17003780")]
    private Sprite HoverSprite
    {
        [Token(Token = "0x6015421")]
        [Address(RVA = "0x14A1360", Offset = "0x149FD60", VA = "0x1814A1360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015421 token=0x6015421 RVA=0x14A1360"); }
    }

    [Token(Token = "0x6015422")]
    [Address(RVA = "0x14A1380", Offset = "0x149FD80", VA = "0x1814A1380")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015422 token=0x6015422 RVA=0x14A1380");
    }

    [Token(Token = "0x6015423")]
    [Address(RVA = "0x14A14B0", Offset = "0x149FEB0", VA = "0x1814A14B0", Slot = "19")]
    public override void SetSprites(Sprite idleSprite, Sprite hoverSprite, [Optional] Sprite[] hoverAnimationSprites)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015423 token=0x6015423 RVA=0x14A14B0");
    }

    [Token(Token = "0x6015424")]
    [Address(RVA = "0x14A1630", Offset = "0x14A0030", VA = "0x1814A1630", Slot = "20")]
    public override void OnMouseOver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015424 token=0x6015424 RVA=0x14A1630");
    }

    [Token(Token = "0x6015425")]
    [Address(RVA = "0x14A1640", Offset = "0x14A0040", VA = "0x1814A1640", Slot = "21")]
    public override void OnMouseExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015425 token=0x6015425 RVA=0x14A1640");
    }

    [Token(Token = "0x6015426")]
    [Address(RVA = "0x14A1650", Offset = "0x14A0050", VA = "0x1814A1650")]
    private void ApplySprites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015426 token=0x6015426 RVA=0x14A1650");
    }

    [Token(Token = "0x6015427")]
    [Address(RVA = "0x14A17F0", Offset = "0x14A01F0", VA = "0x1814A17F0")]
    private void AnimateProgress(float targetProgress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015427 token=0x6015427 RVA=0x14A17F0");
    }

    [Token(Token = "0x6015428")]
    [Address(RVA = "0x14A1BF0", Offset = "0x14A05F0", VA = "0x1814A1BF0")]
    private void ApplyProgress(float progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015428 token=0x6015428 RVA=0x14A1BF0");
    }

    [Token(Token = "0x6015429")]
    [Address(RVA = "0x14A1E70", Offset = "0x14A0870", VA = "0x1814A1E70")]
    private static void SetImageAlpha(Image image, float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015429 token=0x6015429 RVA=0x14A1E70");
    }

    [Token(Token = "0x601542A")]
    [Address(RVA = "0x14A1F10", Offset = "0x14A0910", VA = "0x1814A1F10", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601542A token=0x601542A RVA=0x14A1F10");
    }

    [Token(Token = "0x601542B")]
    [Address(RVA = "0x14A1330", Offset = "0x149FD30", VA = "0x1814A1330")]
    public SpriteCrossfadePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601542B token=0x601542B RVA=0x14A1330");
    }

    [Token(Token = "0x601542C")]
    [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
    [CompilerGenerated]
    private float _003CAnimateProgress_003Eb__17_0()
    {
        // Reimplemented token=0x0601542C nativeRVA=0x87D260.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._progress;
    }

    [Token(Token = "0x601542D")]
    [Address(RVA = "0x14A1FC0", Offset = "0x14A09C0", VA = "0x1814A1FC0")]
    [CompilerGenerated]
    private void _003CAnimateProgress_003Eb__17_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601542D token=0x601542D RVA=0x14A1FC0");
    }
}
