// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000B8")]
public class TOD_AtmosphereParameters
{
    [Token(Token = "0x40003B0")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Intensity of the atmospheric Rayleigh scattering.")]
    [TOD_Min(0f)]
    public float RayleighMultiplier;

    [Token(Token = "0x40003B1")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Intensity of the atmospheric Mie scattering.")]
    [TOD_Min(0f)]
    public float MieMultiplier;

    [Token(Token = "0x40003B2")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Overall brightness of the atmosphere.")]
    [TOD_Min(0f)]
    public float Brightness;

    [Token(Token = "0x40003B3")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Scattering brightness of the atmosphere.")]
    [TOD_Min(0f)]
    public float ScatteringBrightness;

    [Token(Token = "0x40003B4")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Overall contrast of the atmosphere.")]
    [TOD_Min(0f)]
    public float Contrast;

    [Token(Token = "0x40003B5")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Directionality factor that determines the size of the glow around the sun.")]
    [TOD_Range(0f, 1f)]
    public float Directionality;

    [Token(Token = "0x40003B6")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Density of the fog covering the sky.")]
    [TOD_Range(0f, 1f)]
    public float Fogginess;

    [Token(Token = "0x600043C")]
    [Address(RVA = "0x726790", Offset = "0x725190", VA = "0x180726790")]
    public TOD_AtmosphereParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043C token=0x600043C RVA=0x726790");
    }
}
