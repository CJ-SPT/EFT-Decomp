// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Serializable]
[Token(Token = "0x2000198")]
public struct HarmonicsParameters
{
    [Token(Token = "0x2000199")]
    public struct Sampled
    {
        [Token(Token = "0x4000C5E")]
        [FieldOffset(Offset = "0x0")]
        public Color ForwardHarmonicMultiplier;

        [Token(Token = "0x4000C5F")]
        [FieldOffset(Offset = "0x10")]
        public Color BackwardHarmonicMultiplier;

        [Token(Token = "0x4000C60")]
        [FieldOffset(Offset = "0x20")]
        public Color AddTopAmbient;

        [Token(Token = "0x4000C61")]
        [FieldOffset(Offset = "0x30")]
        public Color AddAmbient;

        [Token(Token = "0x4000C62")]
        [FieldOffset(Offset = "0x40")]
        public Color CloudnessLightColor;

        [Token(Token = "0x4000C63")]
        [FieldOffset(Offset = "0x50")]
        public Color EnvironmentColor;

        [Token(Token = "0x4000C64")]
        [FieldOffset(Offset = "0x60")]
        public float TopHarmonicIntensity;

        [Token(Token = "0x4000C65")]
        [FieldOffset(Offset = "0x64")]
        public float HorizontHarmonicIntensity;

        [Token(Token = "0x4000C66")]
        [FieldOffset(Offset = "0x68")]
        public float BounceHarmonicIntensity;

        [Token(Token = "0x4000C67")]
        [FieldOffset(Offset = "0x6C")]
        public float ForwardHarmonicIntensity;

        [Token(Token = "0x4000C68")]
        [FieldOffset(Offset = "0x70")]
        public float AmbientBrightness;

        [Token(Token = "0x4000C69")]
        [FieldOffset(Offset = "0x74")]
        public float AmbientSaturation;

        [Token(Token = "0x4000C6A")]
        [FieldOffset(Offset = "0x78")]
        public float AmbientContrast;

        [Token(Token = "0x4000C6B")]
        [FieldOffset(Offset = "0x7C")]
        public float HarmonicsDaylight;
    }

    [Token(Token = "0x4000C41")]
    [FieldOffset(Offset = "0x0")]
    [Header("midnight(-1) sunrize/sunset(0) midday(1)")]
    public Vector2 RayleighMultiplierMinMax;

    [Token(Token = "0x4000C42")]
    [FieldOffset(Offset = "0x8")]
    public AnimationCurve RayleighMultiplier;

    [Token(Token = "0x4000C43")]
    [FieldOffset(Offset = "0x10")]
    public Vector2 MieMultiplierMinMax;

    [Token(Token = "0x4000C44")]
    [FieldOffset(Offset = "0x18")]
    public AnimationCurve MieMultiplier;

    [Token(Token = "0x4000C45")]
    [FieldOffset(Offset = "0x20")]
    [Header("1 - DirectionalityMult * Directionality")]
    public float DirectionalityMult;

    [Token(Token = "0x4000C46")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve Directionality;

    [Token(Token = "0x4000C47")]
    [FieldOffset(Offset = "0x30")]
    public Vector2 BrightnessMinMax;

    [Token(Token = "0x4000C48")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve Brightness;

    [Token(Token = "0x4000C49")]
    [FieldOffset(Offset = "0x40")]
    public float ScatteringBrightnessMultiplier;

    [Token(Token = "0x4000C4A")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve ScatteringBrightness;

    [Token(Token = "0x4000C4B")]
    [FieldOffset(Offset = "0x50")]
    public float BrightnessOvercast;

    [Token(Token = "0x4000C4C")]
    [FieldOffset(Offset = "0x54")]
    public Vector2 ContrastMinMax;

    [Token(Token = "0x4000C4D")]
    [FieldOffset(Offset = "0x60")]
    public AnimationCurve Contrast;

    [Token(Token = "0x4000C4E")]
    [FieldOffset(Offset = "0x68")]
    [Space(16f)]
    public Vector2 MoonLightMinMax;

    [Token(Token = "0x4000C4F")]
    [FieldOffset(Offset = "0x70")]
    [Space(16f)]
    public Gradient LightColor;

    [Token(Token = "0x4000C50")]
    [FieldOffset(Offset = "0x78")]
    [Space(16f)]
    public AnimationCurve TopHarmonicIntensity;

    [Token(Token = "0x4000C51")]
    [FieldOffset(Offset = "0x80")]
    public AnimationCurve HorizontHarmonicIntensity;

    [Token(Token = "0x4000C52")]
    [FieldOffset(Offset = "0x88")]
    public AnimationCurve BounceHarmonicIntensity;

    [Token(Token = "0x4000C53")]
    [FieldOffset(Offset = "0x90")]
    public AnimationCurve ForwarHarmonicIntensity;

    [Token(Token = "0x4000C54")]
    [FieldOffset(Offset = "0x98")]
    [Space(16f)]
    public Gradient ForwarHarmonicMultiplyer;

    [Token(Token = "0x4000C55")]
    [FieldOffset(Offset = "0xA0")]
    public Gradient BackwardHarmonicMultiplyer;

    [Token(Token = "0x4000C56")]
    [FieldOffset(Offset = "0xA8")]
    [Space(16f)]
    public Gradient AddTopAmbient;

    [Token(Token = "0x4000C57")]
    [FieldOffset(Offset = "0xB0")]
    public Gradient AddAmbient;

    [Token(Token = "0x4000C58")]
    [FieldOffset(Offset = "0xB8")]
    [Space(16f)]
    public AnimationCurve AmbientBrightness;

    [Token(Token = "0x4000C59")]
    [FieldOffset(Offset = "0xC0")]
    public AnimationCurve AmbientSaturation;

    [Token(Token = "0x4000C5A")]
    [FieldOffset(Offset = "0xC8")]
    public AnimationCurve AmbientContrast;

    [Token(Token = "0x4000C5B")]
    [FieldOffset(Offset = "0xD0")]
    public Color CloudnessLightColor;

    [Token(Token = "0x4000C5C")]
    [FieldOffset(Offset = "0xE0")]
    public Color EnvironmentColor;

    [Token(Token = "0x4000C5D")]
    [FieldOffset(Offset = "0xF0")]
    public float HarmonicsDaylight;

    [Token(Token = "0x6000B22")]
    [Address(RVA = "0x4B0A600", Offset = "0x4B09000", VA = "0x184B0A600")]
    public Sampled Sample(float t, float t01)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B22 token=0x6000B22 RVA=0x4B0A600");
    }
}
