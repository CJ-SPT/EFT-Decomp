// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Serializable]
[Token(Token = "0x200275A")]
public struct SphericalHarmonicsSettings
{
    [Token(Token = "0x400DC4C")]
    [FieldOffset(Offset = "0x0")]
    public AnimationCurve TopHarmonicIntensity;

    [Token(Token = "0x400DC4D")]
    [FieldOffset(Offset = "0x8")]
    public AnimationCurve HorizonHarmonicIntensity;

    [Token(Token = "0x400DC4E")]
    [FieldOffset(Offset = "0x10")]
    public AnimationCurve BounceHarmonicIntensity;

    [Token(Token = "0x400DC4F")]
    [FieldOffset(Offset = "0x18")]
    public AnimationCurve ForwardHarmonicIntensity;

    [Token(Token = "0x400DC50")]
    [FieldOffset(Offset = "0x20")]
    [Space(16f)]
    public Gradient ForwardHarmonicMultiplier;

    [Token(Token = "0x400DC51")]
    [FieldOffset(Offset = "0x28")]
    public Gradient BackwardHarmonicMultiplier;

    [Token(Token = "0x400DC52")]
    [FieldOffset(Offset = "0x30")]
    [Space(16f)]
    public Gradient AddTopAmbient;

    [Token(Token = "0x400DC53")]
    [FieldOffset(Offset = "0x38")]
    public Gradient AddAmbient;

    [Token(Token = "0x400DC54")]
    [FieldOffset(Offset = "0x40")]
    [Space(16f)]
    public AnimationCurve AmbientBrightness;

    [Token(Token = "0x400DC55")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve AmbientSaturation;

    [Token(Token = "0x400DC56")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve AmbientContrast;

    [Token(Token = "0x400DC57")]
    [FieldOffset(Offset = "0x58")]
    public Color CloudinessLightColor;

    [Token(Token = "0x600F5C6")]
    [Address(RVA = "0xE1FA70", Offset = "0xE1E470", VA = "0x180E1FA70")]
    public SHDataInput Evaluate(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5C6 token=0x600F5C6 RVA=0xE1FA70");
    }

    [Token(Token = "0x600F5C7")]
    [Address(RVA = "0xE20060", Offset = "0xE1EA60", VA = "0x180E20060")]
    public int GetBakingHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5C7 token=0x600F5C7 RVA=0xE20060");
    }
}
