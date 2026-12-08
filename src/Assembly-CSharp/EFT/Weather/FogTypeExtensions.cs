// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Weather;

[Token(Token = "0x2002744")]
public static class FogTypeExtensions
{
    [Token(Token = "0x400DB96")]
    private const float NO_FOG_VALUE = 0.004f;

    [Token(Token = "0x400DB97")]
    private const float FAINT_VALUE = 0.015f;

    [Token(Token = "0x400DB98")]
    private const float FOG_VALUE = 0.035f;

    [Token(Token = "0x400DB99")]
    private const float HEAVY_VALUE = 0.075f;

    [Token(Token = "0x400DB9A")]
    private const float CONTINUOUS_VALUE = 0.01f;

    [Token(Token = "0x600F507")]
    [Address(RVA = "0xE14200", Offset = "0xE12C00", VA = "0x180E14200")]
    public static float ToValue(this EFogType currentEnum)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F507 token=0x600F507 RVA=0xE14200");
    }

    [Token(Token = "0x600F508")]
    [Address(RVA = "0xE14250", Offset = "0xE12C50", VA = "0x180E14250")]
    public static float NormalizeFogValueToActualMinMax(float curveParameterFog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F508 token=0x600F508 RVA=0xE14250");
    }

    [Token(Token = "0x600F509")]
    [Address(RVA = "0xE14280", Offset = "0xE12C80", VA = "0x180E14280")]
    public static float CalcFogNormalizedIntensity(float currentHeight, float distance, float fogDensityRaw)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F509 token=0x600F509 RVA=0xE14280");
    }
}
