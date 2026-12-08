// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem.Data;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Data;

[Serializable]
[Token(Token = "0x20011F1")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/AudioMixerParametersData", fileName = "AudioMixerParametersData")]
public class AudioMixerParametersData : ScriptableObject
{
    [Token(Token = "0x4006E57")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private AudioMixerParametersByType MixerParametersByType;

    [Token(Token = "0x60075F5")]
    [Address(RVA = "0x2226F70", Offset = "0x2225970", VA = "0x182226F70")]
    public bool TryGetParameters(EMixerParameterType parameterType, out AudioMixerParamsContainer mixerParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075F5 token=0x60075F5 RVA=0x2226F70");
    }

    [Token(Token = "0x60075F6")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public AudioMixerParametersData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075F6 token=0x60075F6 RVA=0x9624C0");
    }
}
