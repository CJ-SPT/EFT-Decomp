// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Effects;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x200113C")]
public class AudioGroupOcclusionSettings : ISettingsFromJson
{
    [Token(Token = "0x400698F")]
    [FieldOffset(Offset = "0x10")]
    public bool occlusionEnabled;

    [Token(Token = "0x4006990")]
    [FieldOffset(Offset = "0x14")]
    [Range(0f, 1f)]
    public float occlusionIntensity;

    [Token(Token = "0x4006991")]
    [FieldOffset(Offset = "0x18")]
    [Range(0f, 1f)]
    public float maxQualityFactor;

    [Token(Token = "0x4006992")]
    [FieldOffset(Offset = "0x1C")]
    public bool useQualityCompression;

    [Token(Token = "0x4006993")]
    [FieldOffset(Offset = "0x1D")]
    public bool obstructionInSameIndoorRoom;

    [Token(Token = "0x4006994")]
    [FieldOffset(Offset = "0x20")]
    [Range(0.1f, 2f)]
    public float indoorToOutdoorFactor;

    [Token(Token = "0x4006995")]
    [FieldOffset(Offset = "0x24")]
    [Range(0.1f, 2f)]
    public float outdoorToIndoorFactor;

    [Token(Token = "0x4006996")]
    [FieldOffset(Offset = "0x28")]
    [Range(0.1f, 1f)]
    public float rolloffScale;

    [Token(Token = "0x4006997")]
    [FieldOffset(Offset = "0x30")]
    public AudioOcclusionEQPreset obstructionEQPreset;

    [Token(Token = "0x4006998")]
    [FieldOffset(Offset = "0x38")]
    public AudioOcclusionEQPreset propagationEQPreset;

    [Token(Token = "0x4006999")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve stairsHeightCurve;

    [Token(Token = "0x6007182")]
    [Address(RVA = "0xA7C750", Offset = "0xA7B150", VA = "0x180A7C750", Slot = "4")]
    public void ApplyFromJson(string json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007182 token=0x6007182 RVA=0xA7C750");
    }

    [Token(Token = "0x6007183")]
    [Address(RVA = "0x21D2DB0", Offset = "0x21D17B0", VA = "0x1821D2DB0")]
    public AudioGroupOcclusionSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007183 token=0x6007183 RVA=0x21D2DB0");
    }
}
