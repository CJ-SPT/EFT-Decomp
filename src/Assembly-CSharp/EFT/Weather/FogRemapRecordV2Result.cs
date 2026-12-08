// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x2002755")]
public struct FogRemapRecordV2Result
{
    [Token(Token = "0x400DC11")]
    [FieldOffset(Offset = "0x0")]
    public float Hour;

    [Token(Token = "0x400DC12")]
    [FieldOffset(Offset = "0x4")]
    public float OriginalFogValue;

    [Token(Token = "0x400DC13")]
    [FieldOffset(Offset = "0x8")]
    public float NewFogValue;

    [Token(Token = "0x400DC14")]
    [FieldOffset(Offset = "0xC")]
    public float MBOITFogHeighFalloffFactor;

    [Token(Token = "0x400DC15")]
    [FieldOffset(Offset = "0x10")]
    public Color ColorMultiplier;

    [Token(Token = "0x400DC16")]
    [FieldOffset(Offset = "0x20")]
    public float DensityMultiplier;

    [Token(Token = "0x400DC17")]
    [FieldOffset(Offset = "0x24")]
    public float DensityPower;

    [Token(Token = "0x400DC18")]
    [FieldOffset(Offset = "0x28")]
    public float DensityBias;

    [Token(Token = "0x400DC19")]
    [FieldOffset(Offset = "0x2C")]
    public float GreyscaleLerpFactor;

    [Token(Token = "0x400DC1A")]
    [FieldOffset(Offset = "0x30")]
    public float SlicesDistribution;

    [Token(Token = "0x400DC1B")]
    [FieldOffset(Offset = "0x34")]
    public float FogSoftParticleScale;
}
