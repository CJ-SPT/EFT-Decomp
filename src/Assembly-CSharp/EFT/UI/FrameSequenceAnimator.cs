// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200374A")]
public sealed class FrameSequenceAnimator : UIElement
{
    [Token(Token = "0x200374B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4011BAB")]
        [FieldOffset(Offset = "0x10")]
        public FrameSequenceAnimator _003C_003E4__this;

        [Token(Token = "0x4011BAC")]
        [FieldOffset(Offset = "0x18")]
        public int nextFrameIndex;

        [Token(Token = "0x6015323")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015323 token=0x6015323 RVA=0x6C2000");
        }

        [Token(Token = "0x6015324")]
        [Address(RVA = "0x148CC50", Offset = "0x148B650", VA = "0x18148CC50")]
        internal void _003CPlayNextTransition_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015324 token=0x6015324 RVA=0x148CC50");
        }
    }

    [Token(Token = "0x4011BA1")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image[] _frames;

    [Token(Token = "0x4011BA2")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _frameDuration;

    [Token(Token = "0x4011BA3")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private float _crossFadeDuration;

    [Token(Token = "0x4011BA4")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Ease _crossFadeEase;

    [Token(Token = "0x4011BA5")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private bool _playOnDisplay;

    [Token(Token = "0x4011BA6")]
    [FieldOffset(Offset = "0x85")]
    [SerializeField]
    private bool _playOnAwake;

    [Token(Token = "0x4011BA7")]
    [FieldOffset(Offset = "0x86")]
    [SerializeField]
    private bool _useUnscaledTime;

    [Token(Token = "0x4011BA8")]
    [FieldOffset(Offset = "0x88")]
    private Sequence _sequence;

    [Token(Token = "0x4011BA9")]
    [FieldOffset(Offset = "0x90")]
    private int _currentFrameIndex;

    [Token(Token = "0x4011BAA")]
    [FieldOffset(Offset = "0x94")]
    private bool _isPlaying;

    [Token(Token = "0x601531B")]
    [Address(RVA = "0x148C2F0", Offset = "0x148ACF0", VA = "0x18148C2F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601531B token=0x601531B RVA=0x148C2F0");
    }

    [Token(Token = "0x601531C")]
    [Address(RVA = "0x148C350", Offset = "0x148AD50", VA = "0x18148C350")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601531C token=0x601531C RVA=0x148C350");
    }

    [Token(Token = "0x601531D")]
    [Address(RVA = "0x148C3E0", Offset = "0x148ADE0", VA = "0x18148C3E0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601531D token=0x601531D RVA=0x148C3E0");
    }

    [Token(Token = "0x601531E")]
    [Address(RVA = "0x148C4B0", Offset = "0x148AEB0", VA = "0x18148C4B0")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601531E token=0x601531E RVA=0x148C4B0");
    }

    [Token(Token = "0x601531F")]
    [Address(RVA = "0x148C510", Offset = "0x148AF10", VA = "0x18148C510")]
    public void Stop(bool reset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601531F token=0x601531F RVA=0x148C510");
    }

    [Token(Token = "0x6015320")]
    [Address(RVA = "0x148C5B0", Offset = "0x148AFB0", VA = "0x18148C5B0")]
    private void PlayNextTransition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015320 token=0x6015320 RVA=0x148C5B0");
    }

    [Token(Token = "0x6015321")]
    [Address(RVA = "0x148C9A0", Offset = "0x148B3A0", VA = "0x18148C9A0")]
    private void ResetFrames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015321 token=0x6015321 RVA=0x148C9A0");
    }

    [Token(Token = "0x6015322")]
    [Address(RVA = "0x148CB60", Offset = "0x148B560", VA = "0x18148CB60")]
    public FrameSequenceAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015322 token=0x6015322 RVA=0x148CB60");
    }
}
