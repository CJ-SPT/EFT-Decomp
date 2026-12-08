// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.ConfiguredAudioPlayer;

[Token(Token = "0x2001201")]
public sealed class CrossfadeUnityAudioPlayer : IConfiguredAudioPlayer, IAudioEngineResetListener
{
    [Token(Token = "0x2001202")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x4006E9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int op;

        [Token(Token = "0x4006E9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CrossfadeUnityAudioPlayer _003C_003E4__this;

        [Token(Token = "0x4006E9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action onStopped;

        [Token(Token = "0x6007635")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007635 token=0x6007635 RVA=0x6C2000");
        }

        [Token(Token = "0x6007636")]
        [Address(RVA = "0x222B7B0", Offset = "0x222A1B0", VA = "0x18222B7B0")]
        internal void _003CStop_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007636 token=0x6007636 RVA=0x222B7B0");
        }
    }

    [Token(Token = "0x2001203")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4006E9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CrossfadeUnityAudioPlayer _003C_003E4__this;

        [Token(Token = "0x4006E9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action onReleased;

        [Token(Token = "0x6007637")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007637 token=0x6007637 RVA=0x6C2000");
        }

        [Token(Token = "0x6007638")]
        [Address(RVA = "0x222B7F0", Offset = "0x222A1F0", VA = "0x18222B7F0")]
        internal void _003CRelease_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007638 token=0x6007638 RVA=0x222B7F0");
        }
    }

    [Token(Token = "0x2001204")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4006EA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int op;

        [Token(Token = "0x4006EA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CrossfadeUnityAudioPlayer _003C_003E4__this;

        [Token(Token = "0x4006EA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioClipConfig oldConfig;

        [Token(Token = "0x6007639")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007639 token=0x6007639 RVA=0x6C2000");
        }

        [Token(Token = "0x600763A")]
        [Address(RVA = "0x222B920", Offset = "0x222A320", VA = "0x18222B920")]
        internal void _003CStartTransition_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600763A token=0x600763A RVA=0x222B920");
        }
    }

    [Token(Token = "0x2001205")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x4006EA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CrossfadeUnityAudioPlayer _003C_003E4__this;

        [Token(Token = "0x4006EA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AudioClipConfig config;

        [Token(Token = "0x4006EA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioSource source;

        [Token(Token = "0x600763B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600763B token=0x600763B RVA=0x6C2000");
        }

        [Token(Token = "0x600763C")]
        [Address(RVA = "0x222BBD0", Offset = "0x222A5D0", VA = "0x18222BBD0")]
        internal void _003CWatchForClipEnd_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600763C token=0x600763C RVA=0x222BBD0");
        }
    }

    [Token(Token = "0x4006E8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Transform _parent;

    [Token(Token = "0x4006E8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly AudioSource _sourceA;

    [Token(Token = "0x4006E90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly AudioSource _sourceB;

    [Token(Token = "0x4006E91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private AudioSource _currentSource;

    [Token(Token = "0x4006E92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private AudioSource _nextSource;

    [Token(Token = "0x4006E93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private EPlayerState _state;

    [Token(Token = "0x4006E94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private AudioClipConfig _prevClipConfig;

    [Token(Token = "0x4006E95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private AudioClipConfig _pendingConfig;

    [Token(Token = "0x4006E96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Sequence _transitionSequence;

    [Token(Token = "0x4006E97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Tween _clipEndTween;

    [Token(Token = "0x4006E98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private bool _isReleasing;

    [Token(Token = "0x4006E99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x61")]
    private bool _isStopping;

    [Token(Token = "0x4006E9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private int _operationId;

    [Token(Token = "0x6007627")]
    [Address(RVA = "0x2229CB0", Offset = "0x22286B0", VA = "0x182229CB0")]
    public CrossfadeUnityAudioPlayer(Transform parent, AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007627 token=0x6007627 RVA=0x2229CB0");
    }

    [Token(Token = "0x6007628")]
    [Address(RVA = "0x2229E90", Offset = "0x2228890", VA = "0x182229E90")]
    private AudioSource CreateAudioSource(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007628 token=0x6007628 RVA=0x2229E90");
    }

    [Token(Token = "0x6007629")]
    [Address(RVA = "0x2229F40", Offset = "0x2228940", VA = "0x182229F40")]
    public void SetMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007629 token=0x6007629 RVA=0x2229F40");
    }

    [Token(Token = "0x600762A")]
    [Address(RVA = "0x2229F90", Offset = "0x2228990", VA = "0x182229F90")]
    public void SetEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600762A token=0x600762A RVA=0x2229F90");
    }

    [Token(Token = "0x600762B")]
    [Address(RVA = "0x2229FE0", Offset = "0x22289E0", VA = "0x182229FE0", Slot = "4")]
    public void Play(AudioClipConfig config, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600762B token=0x600762B RVA=0x2229FE0");
    }

    [Token(Token = "0x600762C")]
    [Address(RVA = "0x222A270", Offset = "0x2228C70", VA = "0x18222A270", Slot = "5")]
    public void Stop([Optional] [DefaultParameterValue(false)] bool allowFadeout, [Optional] Action onStopped)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600762C token=0x600762C RVA=0x222A270");
    }

    [Token(Token = "0x600762D")]
    [Address(RVA = "0x222A620", Offset = "0x2229020", VA = "0x18222A620", Slot = "7")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600762D token=0x600762D RVA=0x222A620");
    }

    [Token(Token = "0x600762E")]
    [Address(RVA = "0x222A690", Offset = "0x2229090", VA = "0x18222A690", Slot = "6")]
    public void Release([Optional] [DefaultParameterValue(false)] bool allowFadeout, [Optional] Action onReleased)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600762E token=0x600762E RVA=0x222A690");
    }

    [Token(Token = "0x600762F")]
    [Address(RVA = "0x222A870", Offset = "0x2229270", VA = "0x18222A870")]
    private void StartTransition(AudioClipConfig newConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600762F token=0x600762F RVA=0x222A870");
    }

    [Token(Token = "0x6007630")]
    [Address(RVA = "0x222AE30", Offset = "0x2229830", VA = "0x18222AE30")]
    private void EndTransition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007630 token=0x6007630 RVA=0x222AE30");
    }

    [Token(Token = "0x6007631")]
    [Address(RVA = "0x222AFC0", Offset = "0x22299C0", VA = "0x18222AFC0")]
    private void WatchForClipEnd(AudioClipConfig config, AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007631 token=0x6007631 RVA=0x222AFC0");
    }

    [Token(Token = "0x6007632")]
    [Address(RVA = "0x222B3B0", Offset = "0x2229DB0", VA = "0x18222B3B0")]
    private void OnStopComplete([Optional] Action onStopped)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007632 token=0x6007632 RVA=0x222B3B0");
    }

    [Token(Token = "0x6007633")]
    [Address(RVA = "0x222B5C0", Offset = "0x2229FC0", VA = "0x18222B5C0")]
    private void StopSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007633 token=0x6007633 RVA=0x222B5C0");
    }

    [Token(Token = "0x6007634")]
    [Address(RVA = "0x222B730", Offset = "0x222A130", VA = "0x18222B730")]
    private void ConfigureSource(AudioSource source, AudioClipConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007634 token=0x6007634 RVA=0x222B730");
    }
}
