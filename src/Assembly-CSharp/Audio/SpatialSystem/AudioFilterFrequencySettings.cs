// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x200113B")]
public class AudioFilterFrequencySettings
{
    [Token(Token = "0x4006988")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    [Range(100f, 22000f)]
    private float _defaultIndoorOcclusionFrequency;

    [Token(Token = "0x4006989")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    [Range(100f, 22000f)]
    private float _defaultOutdoorOcclusionFrequency;

    [Token(Token = "0x400698A")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [Range(100f, 22000f)]
    private float _lowerOcclusionFrequency;

    [Token(Token = "0x400698B")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    [Range(100f, 22000f)]
    private float _upperOcclusionFrequency;

    [Token(Token = "0x400698C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Range(100f, 22000f)]
    private float _wallOcclusionFrequency;

    [Token(Token = "0x400698D")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Range(100f, 22000f)]
    private float _fullOcclusionFrequency;

    [Token(Token = "0x400698E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(100f, 22000f)]
    private float _differentEnvironmentsFrequency;

    [Token(Token = "0x6007180")]
    [Address(RVA = "0x21D2AC0", Offset = "0x21D14C0", VA = "0x1821D2AC0")]
    public float GetLowerFrequency(
        ISpatialAudioRoom sourceRoom,
        Vector3 soundPosition,
        Vector3 listenerPosition,
        float obstruction,
        float propagation,
        bool isolated = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007180 token=0x6007180 RVA=0x21D2AC0");
    }

    [Token(Token = "0x6007181")]
    [Address(RVA = "0x21D2D70", Offset = "0x21D1770", VA = "0x1821D2D70")]
    public AudioFilterFrequencySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007181 token=0x6007181 RVA=0x21D2D70");
    }
}
