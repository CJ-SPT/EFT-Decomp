// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012B0")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/ReverbMixerDataSO", fileName = "ReverbMixerData")]
public class ReverbMixerDataSO : ScriptableObject, IEnvironmentMixerParamsHandler
{
    [Token(Token = "0x4007155")]
    [FieldOffset(Offset = "0x18")]
    public MixerEnvironmentParameter reverbVolume;

    [Token(Token = "0x4007156")]
    [FieldOffset(Offset = "0x20")]
    public MixerEnvironmentParameter reverbDryLevel;

    [Token(Token = "0x4007157")]
    [FieldOffset(Offset = "0x28")]
    public MixerEnvironmentParameter mix;

    [Token(Token = "0x4007158")]
    [FieldOffset(Offset = "0x30")]
    public MixerEnvironmentParameter reverbDelay;

    [Token(Token = "0x4007159")]
    [FieldOffset(Offset = "0x38")]
    public MixerEnvironmentParameter reflectDelay;

    [Token(Token = "0x400715A")]
    [FieldOffset(Offset = "0x40")]
    public MixerEnvironmentParameter reflectMix;

    [Token(Token = "0x400715B")]
    [FieldOffset(Offset = "0x48")]
    public MixerEnvironmentParameter roomSize;

    [Token(Token = "0x400715C")]
    [FieldOffset(Offset = "0x50")]
    public MixerEnvironmentParameter decayTime;

    [Token(Token = "0x400715D")]
    [FieldOffset(Offset = "0x58")]
    public MixerEnvironmentParameter decayHFRatio;

    [Token(Token = "0x400715E")]
    [FieldOffset(Offset = "0x60")]
    public MixerEnvironmentParameter roomLowFrequencyGain;

    [Token(Token = "0x400715F")]
    [FieldOffset(Offset = "0x68")]
    public MixerEnvironmentParameter lowFrequencyReference;

    [Token(Token = "0x4007160")]
    [FieldOffset(Offset = "0x70")]
    public MixerEnvironmentParameter roomHighFrequencyGain;

    [Token(Token = "0x4007161")]
    [FieldOffset(Offset = "0x78")]
    public MixerEnvironmentParameter highFrequencyReference;

    [Token(Token = "0x60079C8")]
    [Address(RVA = "0x225E6D0", Offset = "0x225D0D0", VA = "0x18225E6D0", Slot = "4")]
    public void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079C8 token=0x60079C8 RVA=0x225E6D0");
    }

    [Token(Token = "0x60079C9")]
    [Address(RVA = "0x225E830", Offset = "0x225D230", VA = "0x18225E830")]
    private void ApplyInternal(MixerEnvironmentParameter parameter, AudioMixer mixer, EAudioRoomTypeMask roomType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079C9 token=0x60079C9 RVA=0x225E830");
    }

    [Token(Token = "0x60079CA")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public ReverbMixerDataSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079CA token=0x60079CA RVA=0x9624C0");
    }
}
