// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000AC0")]
public struct NonspatialAudioBuilder
{
    [Token(Token = "0x40040C6")]
    [FieldOffset(Offset = "0x0")]
    private readonly BetterAudio _audioSystem;

    [Token(Token = "0x40040C7")]
    [FieldOffset(Offset = "0x8")]
    private readonly AudioClip _clip;

    [Token(Token = "0x40040C8")]
    [FieldOffset(Offset = "0x10")]
    private BetterAudio.AudioSourceGroupType _groupType;

    [Token(Token = "0x40040C9")]
    [FieldOffset(Offset = "0x14")]
    private float _volume;

    [Token(Token = "0x40040CA")]
    [FieldOffset(Offset = "0x18")]
    private float _panStereo;

    [Token(Token = "0x40040CB")]
    [FieldOffset(Offset = "0x1C")]
    private bool _reverbEnabled;

    [Token(Token = "0x40040CC")]
    [FieldOffset(Offset = "0x1D")]
    private bool _isLooped;

    [Token(Token = "0x40040CD")]
    [FieldOffset(Offset = "0x20")]
    private AudioMixerGroup _mixerGroup;

    [Token(Token = "0x6004B74")]
    [Address(RVA = "0x1E19610", Offset = "0x1E18010", VA = "0x181E19610")]
    internal NonspatialAudioBuilder(BetterAudio audioSystem, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B74 token=0x6004B74 RVA=0x1E19610");
    }

    [Token(Token = "0x6004B75")]
    [Address(RVA = "0x1E19730", Offset = "0x1E18130", VA = "0x181E19730")]
    public NonspatialAudioBuilder InGroup(BetterAudio.AudioSourceGroupType groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B75 token=0x6004B75 RVA=0x1E19730");
    }

    [Token(Token = "0x6004B76")]
    [Address(RVA = "0x1E19750", Offset = "0x1E18150", VA = "0x181E19750")]
    public NonspatialAudioBuilder WithVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B76 token=0x6004B76 RVA=0x1E19750");
    }

    [Token(Token = "0x6004B77")]
    [Address(RVA = "0x1E19780", Offset = "0x1E18180", VA = "0x181E19780")]
    public NonspatialAudioBuilder WithPan(float panStereo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B77 token=0x6004B77 RVA=0x1E19780");
    }

    [Token(Token = "0x6004B78")]
    [Address(RVA = "0x1E197B0", Offset = "0x1E181B0", VA = "0x181E197B0")]
    public NonspatialAudioBuilder WithReverb(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B78 token=0x6004B78 RVA=0x1E197B0");
    }

    [Token(Token = "0x6004B79")]
    [Address(RVA = "0x1E197D0", Offset = "0x1E181D0", VA = "0x181E197D0")]
    public NonspatialAudioBuilder WithMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B79 token=0x6004B79 RVA=0x1E197D0");
    }

    [Token(Token = "0x6004B7A")]
    [Address(RVA = "0x1E19850", Offset = "0x1E18250", VA = "0x181E19850")]
    public NonspatialAudioBuilder AsLooped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B7A token=0x6004B7A RVA=0x1E19850");
    }

    [Token(Token = "0x6004B7B")]
    [Address(RVA = "0x1E19870", Offset = "0x1E18270", VA = "0x181E19870")]
    public AudioHandle Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B7B token=0x6004B7B RVA=0x1E19870");
    }
}
