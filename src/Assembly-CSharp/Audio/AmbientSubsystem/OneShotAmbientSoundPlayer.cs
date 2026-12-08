// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200124B")]
public class OneShotAmbientSoundPlayer : BaseAmbientSoundPlayer
{
    [Token(Token = "0x4006F99")]
    private const float CLIP_END_BUFFER_SEC = 0.1f;

    [Token(Token = "0x4006F9A")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private SoundBank _soundBank;

    [Token(Token = "0x4006F9B")]
    [FieldOffset(Offset = "0xF8")]
    private double _playbackEndTimeDsp;

    [Token(Token = "0x4006F9C")]
    [FieldOffset(Offset = "0x100")]
    private bool _hasStartedPlayingLogic;

    [Token(Token = "0x60077EE")]
    [Address(RVA = "0x2240440", Offset = "0x223EE40", VA = "0x182240440", Slot = "24")]
    public override void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077EE token=0x60077EE RVA=0x2240440");
    }

    [Token(Token = "0x60077EF")]
    [Address(RVA = "0x2240590", Offset = "0x223EF90", VA = "0x182240590", Slot = "26")]
    protected override void UpdateTimers(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077EF token=0x60077EF RVA=0x2240590");
    }

    [Token(Token = "0x60077F0")]
    [Address(RVA = "0x22405B0", Offset = "0x223EFB0", VA = "0x1822405B0", Slot = "28")]
    public override void UpdateVirtualTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F0 token=0x60077F0 RVA=0x22405B0");
    }

    [Token(Token = "0x60077F1")]
    [Address(RVA = "0x22405D0", Offset = "0x223EFD0", VA = "0x1822405D0")]
    private void ProcessOneShotPlaybackLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F1 token=0x60077F1 RVA=0x22405D0");
    }

    [Token(Token = "0x60077F2")]
    [Address(RVA = "0x2240890", Offset = "0x223F290", VA = "0x182240890", Slot = "25")]
    protected override void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F2 token=0x60077F2 RVA=0x2240890");
    }

    [Token(Token = "0x60077F3")]
    [Address(RVA = "0x22408B0", Offset = "0x223F2B0", VA = "0x1822408B0", Slot = "23")]
    protected override void RestorePlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F3 token=0x60077F3 RVA=0x22408B0");
    }

    [Token(Token = "0x60077F4")]
    [Address(RVA = "0x2240AC0", Offset = "0x223F4C0", VA = "0x182240AC0", Slot = "21")]
    protected override AudioClip GetClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F4 token=0x60077F4 RVA=0x2240AC0");
    }

    [Token(Token = "0x60077F5")]
    [Address(RVA = "0x223CA10", Offset = "0x223B410", VA = "0x18223CA10", Slot = "29")]
    protected override bool CanPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F5 token=0x60077F5 RVA=0x223CA10");
    }

    [Token(Token = "0x60077F6")]
    [Address(RVA = "0x223CB20", Offset = "0x223B520", VA = "0x18223CB20")]
    public OneShotAmbientSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F6 token=0x60077F6 RVA=0x223CB20");
    }
}
