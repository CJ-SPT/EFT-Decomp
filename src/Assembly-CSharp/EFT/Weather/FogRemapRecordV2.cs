// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Serializable]
[Token(Token = "0x2002754")]
public struct FogRemapRecordV2
{
    [Token(Token = "0x400DC03")]
    [FieldOffset(Offset = "0x0")]
    public float Hour;

    [Token(Token = "0x400DC04")]
    [FieldOffset(Offset = "0x4")]
    public float OriginalFogValue;

    [Token(Token = "0x400DC05")]
    [FieldOffset(Offset = "0x8")]
    public AnimationCurve NewFogValue;

    [Token(Token = "0x400DC06")]
    [FieldOffset(Offset = "0x10")]
    public Gradient ColorMultiplier;

    [Token(Token = "0x400DC07")]
    [FieldOffset(Offset = "0x18")]
    public AnimationCurve DensityMultiplier;

    [Token(Token = "0x400DC08")]
    [FieldOffset(Offset = "0x20")]
    public AnimationCurve DensityPower;

    [Token(Token = "0x400DC09")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve DensityBias;

    [Token(Token = "0x400DC0A")]
    [FieldOffset(Offset = "0x30")]
    public AnimationCurve GreyscaleLerpFactor;

    [Token(Token = "0x400DC0B")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve SlicesDistribution;

    [Token(Token = "0x400DC0C")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve FogSoftParticleScale;

    [Token(Token = "0x400DC0D")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve DensityMultiplierFromTime;

    [Token(Token = "0x400DC0E")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve DensityPowerFromTime;

    [Token(Token = "0x400DC0F")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve DensityBiasFromTime;

    [Token(Token = "0x400DC10")]
    [FieldOffset(Offset = "0x60")]
    public AnimationCurve MBOITFogHeighFalloffFactor;
}
