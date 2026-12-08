// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B1C")]
public sealed class SpatialAudioSequencePlayer
{
    [Token(Token = "0x2000B1D")]
    public struct Config
    {
        [Token(Token = "0x40042ED")]
        [FieldOffset(Offset = "0x0")]
        public BetterAudio.AudioSourceGroupType groupType;

        [Token(Token = "0x40042EE")]
        [FieldOffset(Offset = "0x4")]
        public EAudioCullingMode cullingMode;

        [Token(Token = "0x40042EF")]
        [FieldOffset(Offset = "0x8")]
        public EOcclusionTest occlusionTest;

        [Token(Token = "0x40042F0")]
        [FieldOffset(Offset = "0x10")]
        public AudioClip startClip;

        [Token(Token = "0x40042F1")]
        [FieldOffset(Offset = "0x18")]
        public AudioClip loopClip;

        [Token(Token = "0x40042F2")]
        [FieldOffset(Offset = "0x20")]
        public AudioClip endClip;

        [Token(Token = "0x40042F3")]
        [FieldOffset(Offset = "0x28")]
        public float volume;

        [Token(Token = "0x40042F4")]
        [FieldOffset(Offset = "0x2C")]
        public float rolloff;

        [Token(Token = "0x40042F5")]
        [FieldOffset(Offset = "0x30")]
        public AnimationCurve spreadCurve;

        [Token(Token = "0x40042F6")]
        [FieldOffset(Offset = "0x38")]
        public float startFadeOutSec;

        [Token(Token = "0x40042F7")]
        [FieldOffset(Offset = "0x3C")]
        public float loopFadeOutSec;

        [Token(Token = "0x40042F8")]
        [FieldOffset(Offset = "0x40")]
        public bool spatialize;

        [Token(Token = "0x40042F9")]
        [FieldOffset(Offset = "0x44")]
        public Vector3 occlusionOffset;
    }

    [Token(Token = "0x40042E6")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _follow;

    [Token(Token = "0x40042E7")]
    [FieldOffset(Offset = "0x18")]
    private readonly Config _config;

    [Token(Token = "0x40042E8")]
    [FieldOffset(Offset = "0x68")]
    private BetterSource _startSource;

    [Token(Token = "0x40042E9")]
    [FieldOffset(Offset = "0x70")]
    private BetterSource _loopSource;

    [Token(Token = "0x40042EA")]
    [FieldOffset(Offset = "0x78")]
    private BetterSource _endSource;

    [Token(Token = "0x40042EB")]
    [FieldOffset(Offset = "0x80")]
    private double _loopScheduledStart;

    [Token(Token = "0x40042EC")]
    [FieldOffset(Offset = "0x88")]
    private bool _stopping;

    [Token(Token = "0x6004E83")]
    [Address(RVA = "0x1E4D350", Offset = "0x1E4BD50", VA = "0x181E4D350")]
    public SpatialAudioSequencePlayer(Transform follow, Config config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E83 token=0x6004E83 RVA=0x1E4D350");
    }

    [Token(Token = "0x6004E84")]
    [Address(RVA = "0x1E4D430", Offset = "0x1E4BE30", VA = "0x181E4D430")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E84 token=0x6004E84 RVA=0x1E4D430");
    }

    [Token(Token = "0x6004E85")]
    [Address(RVA = "0x1E4D770", Offset = "0x1E4C170", VA = "0x181E4D770")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E85 token=0x6004E85 RVA=0x1E4D770");
    }

    [Token(Token = "0x6004E86")]
    [Address(RVA = "0x1E4DA70", Offset = "0x1E4C470", VA = "0x181E4DA70")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E86 token=0x6004E86 RVA=0x1E4DA70");
    }

    [Token(Token = "0x6004E87")]
    [Address(RVA = "0x1E4DAA0", Offset = "0x1E4C4A0", VA = "0x181E4DAA0")]
    private void ScheduleStartAndLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E87 token=0x6004E87 RVA=0x1E4DAA0");
    }

    [Token(Token = "0x6004E88")]
    [Address(RVA = "0x1E4DE10", Offset = "0x1E4C810", VA = "0x181E4DE10")]
    private void ScheduleEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E88 token=0x6004E88 RVA=0x1E4DE10");
    }

    [Token(Token = "0x6004E89")]
    [Address(RVA = "0x1E4E0B0", Offset = "0x1E4CAB0", VA = "0x181E4E0B0")]
    private BetterSource AcquireSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E89 token=0x6004E89 RVA=0x1E4E0B0");
    }

    [Token(Token = "0x6004E8A")]
    [Address(RVA = "0x1E4E330", Offset = "0x1E4CD30", VA = "0x181E4E330")]
    private void ReleaseStartSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E8A token=0x6004E8A RVA=0x1E4E330");
    }

    [Token(Token = "0x6004E8B")]
    [Address(RVA = "0x1E4E340", Offset = "0x1E4CD40", VA = "0x181E4E340")]
    private void ReleaseLoopSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E8B token=0x6004E8B RVA=0x1E4E340");
    }

    [Token(Token = "0x6004E8C")]
    [Address(RVA = "0x1E4E350", Offset = "0x1E4CD50", VA = "0x181E4E350")]
    private void ReleaseEndSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E8C token=0x6004E8C RVA=0x1E4E350");
    }

    [Token(Token = "0x6004E8D")]
    [Address(RVA = "0x1E4E360", Offset = "0x1E4CD60", VA = "0x181E4E360")]
    private static void ReleaseSource(BetterSource src)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E8D token=0x6004E8D RVA=0x1E4E360");
    }

    [Token(Token = "0x6004E8E")]
    [Address(RVA = "0x1E4E490", Offset = "0x1E4CE90", VA = "0x181E4E490")]
    private void OnSourceReleased(BetterSource src)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E8E token=0x6004E8E RVA=0x1E4E490");
    }
}
