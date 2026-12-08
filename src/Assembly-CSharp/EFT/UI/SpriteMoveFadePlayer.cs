// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003779")]
public sealed class SpriteMoveFadePlayer : SpriteAnimationPlayer, SpriteMoveFadePlayer.ITweenController
{
    [Token(Token = "0x200377A")]
    public interface ITweenController
    {
        [Token(Token = "0x6015443")]
        void Run(Tween tween);

        [Token(Token = "0x6015444")]
        void Stop();
    }

    [Token(Token = "0x4011CE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x4011CE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Vector2 _positionA;

    [Token(Token = "0x4011CEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Vector2 _positionB;

    [Token(Token = "0x4011CEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _startAlpha;

    [Token(Token = "0x4011CEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _endAlpha;

    [Token(Token = "0x4011CED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private float _returnDuration;

    [Token(Token = "0x4011CEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private float _fadeInDuration;

    [Token(Token = "0x4011CEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Ease _moveToPositionBEase;

    [Token(Token = "0x4011CF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    [SerializeField]
    private Ease _fadeInEase;

    [Token(Token = "0x4011CF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private bool _smoothReturnOnMouseExit;

    [Token(Token = "0x4011CF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    [SerializeField]
    private bool _completeAnimationOnMouseExit;

    [Token(Token = "0x4011CF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAA")]
    [SerializeField]
    private bool _loop;

    [Token(Token = "0x4011CF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Sequence _sequence;

    [Token(Token = "0x4011CF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private bool _isHovered;

    [Token(Token = "0x4011CF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB9")]
    private bool _stopAfterCurrentCycle;

    [Token(Token = "0x4011CF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private ITweenController _activeTweenController;

    [Token(Token = "0x17003781")]
    private RectTransform ImageTransform
    {
        [Token(Token = "0x601542E")]
        [Address(RVA = "0x14A2020", Offset = "0x14A0A20", VA = "0x1814A2020")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601542E token=0x601542E RVA=0x14A2020"); }
    }

    [Token(Token = "0x601542F")]
    [Address(RVA = "0x14A2110", Offset = "0x14A0B10", VA = "0x1814A2110")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601542F token=0x601542F RVA=0x14A2110");
    }

    [Token(Token = "0x6015430")]
    [Address(RVA = "0x14A2120", Offset = "0x14A0B20", VA = "0x1814A2120")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015430 token=0x6015430 RVA=0x14A2120");
    }

    [Token(Token = "0x6015431")]
    [Address(RVA = "0x14A2150", Offset = "0x14A0B50", VA = "0x1814A2150", Slot = "19")]
    public override void SetSprites(Sprite idleSprite, Sprite hoverSprite, [Optional] Sprite[] hoverAnimationSprites)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015431 token=0x6015431 RVA=0x14A2150");
    }

    [Token(Token = "0x6015432")]
    [Address(RVA = "0x14A23B0", Offset = "0x14A0DB0", VA = "0x1814A23B0", Slot = "20")]
    public override void OnMouseOver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015432 token=0x6015432 RVA=0x14A23B0");
    }

    [Token(Token = "0x6015433")]
    [Address(RVA = "0x14A2620", Offset = "0x14A1020", VA = "0x1814A2620", Slot = "21")]
    public override void OnMouseExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015433 token=0x6015433 RVA=0x14A2620");
    }

    [Token(Token = "0x6015434")]
    [Address(RVA = "0x14A27F0", Offset = "0x14A11F0", VA = "0x1814A27F0")]
    public void StartPreview(ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015434 token=0x6015434 RVA=0x14A27F0");
    }

    [Token(Token = "0x6015435")]
    [Address(RVA = "0x14A2950", Offset = "0x14A1350", VA = "0x1814A2950")]
    public void StopPreview(ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015435 token=0x6015435 RVA=0x14A2950");
    }

    [Token(Token = "0x6015436")]
    [Address(RVA = "0x14A2A90", Offset = "0x14A1490", VA = "0x1814A2A90")]
    public void ResetPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015436 token=0x6015436 RVA=0x14A2A90");
    }

    [Token(Token = "0x6015437")]
    [Address(RVA = "0x14A2B40", Offset = "0x14A1540", VA = "0x1814A2B40")]
    private void PlayAnimation(ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015437 token=0x6015437 RVA=0x14A2B40");
    }

    [Token(Token = "0x6015438")]
    [Address(RVA = "0x14A3180", Offset = "0x14A1B80", VA = "0x1814A3180")]
    private void AnimateToIdleState(ITweenController tweenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015438 token=0x6015438 RVA=0x14A3180");
    }

    [Token(Token = "0x6015439")]
    [Address(RVA = "0x14A35C0", Offset = "0x14A1FC0", VA = "0x1814A35C0")]
    private void ApplyIdleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015439 token=0x6015439 RVA=0x14A35C0");
    }

    [Token(Token = "0x601543A")]
    [Address(RVA = "0x14A36D0", Offset = "0x14A20D0", VA = "0x1814A36D0")]
    private void ApplyHoverPreviewState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601543A token=0x601543A RVA=0x14A36D0");
    }

    [Token(Token = "0x601543B")]
    [Address(RVA = "0x14A37E0", Offset = "0x14A21E0", VA = "0x1814A37E0")]
    private void SetImageAlpha(float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601543B token=0x601543B RVA=0x14A37E0");
    }

    [Token(Token = "0x601543C")]
    [Address(RVA = "0x14A3880", Offset = "0x14A2280", VA = "0x1814A3880")]
    private void StopAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601543C token=0x601543C RVA=0x14A3880");
    }

    [Token(Token = "0x601543D")]
    [Address(RVA = "0x14A3980", Offset = "0x14A2380", VA = "0x1814A3980")]
    private void OnCycleCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601543D token=0x601543D RVA=0x14A3980");
    }

    [Token(Token = "0x601543E")]
    [Address(RVA = "0x14A3A00", Offset = "0x14A2400", VA = "0x1814A3A00")]
    private void OnAnimationCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601543E token=0x601543E RVA=0x14A3A00");
    }

    [Token(Token = "0x601543F")]
    [Address(RVA = "0x14A3B20", Offset = "0x14A2520", VA = "0x1814A3B20", Slot = "22")]
    private void EFT_002EUI_002ESpriteMoveFadePlayer_002EITweenController_002ERun(Tween tween)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601543F token=0x601543F RVA=0x14A3B20");
    }

    [Token(Token = "0x6015440")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    private void EFT_002EUI_002ESpriteMoveFadePlayer_002EITweenController_002EStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015440 token=0x6015440 RVA=0x6C2000");
    }

    [Token(Token = "0x6015441")]
    [Address(RVA = "0x14A3B60", Offset = "0x14A2560", VA = "0x1814A3B60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015441 token=0x6015441 RVA=0x14A3B60");
    }

    [Token(Token = "0x6015442")]
    [Address(RVA = "0x14A3BC0", Offset = "0x14A25C0", VA = "0x1814A3BC0")]
    public SpriteMoveFadePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015442 token=0x6015442 RVA=0x14A3BC0");
    }
}
