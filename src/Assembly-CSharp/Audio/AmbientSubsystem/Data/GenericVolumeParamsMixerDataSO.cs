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
[Token(Token = "0x20012A7")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/GenericVolumeParamsMixerDataSO", fileName = "GenericVolumeParamsMixerData")]
public class GenericVolumeParamsMixerDataSO : ScriptableObject, IEnvironmentMixerParamsHandler
{
    [Token(Token = "0x400714C")]
    [FieldOffset(Offset = "0x18")]
    public MixerEnvironmentParameter[] mixerEnvironmentParameters;

    [Token(Token = "0x60079BB")]
    [Address(RVA = "0x225DB40", Offset = "0x225C540", VA = "0x18225DB40", Slot = "4")]
    public void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079BB token=0x60079BB RVA=0x225DB40");
    }

    [Token(Token = "0x60079BC")]
    [Address(RVA = "0x225DC90", Offset = "0x225C690", VA = "0x18225DC90")]
    public GenericVolumeParamsMixerDataSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079BC token=0x60079BC RVA=0x225DC90");
    }
}
