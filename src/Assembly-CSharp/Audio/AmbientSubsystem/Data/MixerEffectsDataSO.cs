// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012A9")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/MixerEffectsDataSO", fileName = "MixerEffectsData")]
public class MixerEffectsDataSO : ScriptableObject
{
    [Token(Token = "0x400714D")]
    [FieldOffset(Offset = "0x18")]
    public ReverbMixerDataSO reverbMixerData;

    [Token(Token = "0x400714E")]
    [FieldOffset(Offset = "0x20")]
    public DelayMixerDataSO delayMixerData;

    [Token(Token = "0x400714F")]
    [FieldOffset(Offset = "0x28")]
    public GenericVolumeParamsMixerDataSO effectsSendsMixerData;

    [Token(Token = "0x4007150")]
    [FieldOffset(Offset = "0x30")]
    public GenericVolumeParamsMixerDataSO effectsVolumesMixerData;

    [Token(Token = "0x60079BE")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public MixerEffectsDataSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079BE token=0x60079BE RVA=0x9624C0");
    }
}
