// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem.Data;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Serializable]
[Token(Token = "0x200125B")]
public class RoomAmbientData
{
    [Token(Token = "0x4006FC7")]
    [FieldOffset(Offset = "0x10")]
    [Header("Room Tone Settings")]
    public float FadeInSeconds;

    [Token(Token = "0x4006FC8")]
    [FieldOffset(Offset = "0x14")]
    public float FadeOutSeconds;

    [Token(Token = "0x4006FC9")]
    [FieldOffset(Offset = "0x18")]
    [Range(0f, 1f)]
    public float RoomToneVolume;

    [Token(Token = "0x4006FCA")]
    [FieldOffset(Offset = "0x20")]
    public AudioClip RoomTone;

    [Token(Token = "0x4006FCB")]
    [FieldOffset(Offset = "0x28")]
    [Header("Room Outdoor Settings")]
    [Range(0f, 1f)]
    public float OutdoorAmbientVolume;

    [Token(Token = "0x4006FCC")]
    [FieldOffset(Offset = "0x2C")]
    [Range(20f, 22000f)]
    public float OutdoorAmbientLowpassFreq;

    [Token(Token = "0x4006FCD")]
    [FieldOffset(Offset = "0x30")]
    [Header("Precipitation Settings")]
    public SeasonClipsContentPreset SeasonSoundPreset;

    [Token(Token = "0x4006FCE")]
    [FieldOffset(Offset = "0x38")]
    public bool UseVolumeRange;

    [Token(Token = "0x4006FCF")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 1f)]
    public float PrecipitationVolume;

    [Token(Token = "0x4006FD0")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("From Floor To Ceiling (RANGE 0-1)")]
    public Vector2 PrecipitationVolumeRange;

    [Token(Token = "0x4006FD1")]
    [FieldOffset(Offset = "0x48")]
    [Header("Reverb Settings")]
    [ReverbPreset]
    public string ReverbPreset;

    [Token(Token = "0x4006FD2")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 1f)]
    public float ReverbSendVolume;

    [Token(Token = "0x1700123A")]
    public int RoomToneClipHash
    {
        [Token(Token = "0x6007845")]
        [Address(RVA = "0x22441D0", Offset = "0x2242BD0", VA = "0x1822441D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007845 token=0x6007845 RVA=0x22441D0"); }
    }

    [Token(Token = "0x6007846")]
    [Address(RVA = "0x22442D0", Offset = "0x2242CD0", VA = "0x1822442D0")]
    public int GetPrecipitationClip(ESeasonStatus season, ERainIntensity rainIntensity, out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007846 token=0x6007846 RVA=0x22442D0");
    }

    [Token(Token = "0x6007847")]
    [Address(RVA = "0x22444C0", Offset = "0x2242EC0", VA = "0x1822444C0")]
    public RoomAmbientData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007847 token=0x6007847 RVA=0x22444C0");
    }
}
