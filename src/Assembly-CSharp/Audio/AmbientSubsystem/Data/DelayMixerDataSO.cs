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
[Token(Token = "0x20012A3")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/DelayMixerDataSO", fileName = "DelayMixerData")]
public class DelayMixerDataSO : ScriptableObject, IEnvironmentMixerParamsHandler
{
    [Token(Token = "0x4007138")]
    [FieldOffset(Offset = "0x18")]
    public MixerEnvironmentParameter delayVolume;

    [Token(Token = "0x4007139")]
    [FieldOffset(Offset = "0x20")]
    public MixerEnvironmentParameter delay;

    [Token(Token = "0x400713A")]
    [FieldOffset(Offset = "0x28")]
    public MixerEnvironmentParameter decayTime;

    [Token(Token = "0x400713B")]
    [FieldOffset(Offset = "0x30")]
    public MixerEnvironmentParameter wetMix;

    [Token(Token = "0x400713C")]
    [FieldOffset(Offset = "0x38")]
    public MixerEnvironmentParameter lowpassFilterFreq;

    [Token(Token = "0x60079B6")]
    [Address(RVA = "0x225D980", Offset = "0x225C380", VA = "0x18225D980", Slot = "4")]
    public void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079B6 token=0x60079B6 RVA=0x225D980");
    }

    [Token(Token = "0x60079B7")]
    [Address(RVA = "0x225DA30", Offset = "0x225C430", VA = "0x18225DA30")]
    private void ApplyInternal(MixerEnvironmentParameter parameter, AudioMixer mixer, EAudioRoomTypeMask roomType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079B7 token=0x60079B7 RVA=0x225DA30");
    }

    [Token(Token = "0x60079B8")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public DelayMixerDataSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079B8 token=0x60079B8 RVA=0x9624C0");
    }
}
