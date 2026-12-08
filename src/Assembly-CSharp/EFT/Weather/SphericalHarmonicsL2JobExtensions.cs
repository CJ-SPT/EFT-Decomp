// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Weather;

[Token(Token = "0x2002759")]
public static class SphericalHarmonicsL2JobExtensions
{
    [Token(Token = "0x400DC35")]
    private const int kColorChannelCount = 3;

    [Token(Token = "0x400DC36")]
    private const int kCoeffCount = 9;

    [Token(Token = "0x400DC37")]
    private const int kFloatCount = 27;

    [Token(Token = "0x400DC38")]
    private const int kVec4Count = 7;

    [Token(Token = "0x400DC39")]
    private const int kCoeffCountSIMD = 3;

    [Token(Token = "0x400DC3A")]
    private const float kPI = (float)Math.PI;

    [Token(Token = "0x400DC3B")]
    private const float kInv2SqrtPI = 0.2820948f;

    [Token(Token = "0x400DC3C")]
    private const float kSqrt3Div2SqrtPI = 0.48860252f;

    [Token(Token = "0x400DC3D")]
    private const float kSqrt15Div2SqrtPI = 1.0925485f;

    [Token(Token = "0x400DC3E")]
    private const float k3Sqrt5Div4SqrtPI = 0.9461747f;

    [Token(Token = "0x400DC3F")]
    private const float kSqrt15Div4SqrtPI = 0.54627424f;

    [Token(Token = "0x400DC40")]
    private const float kOneThird = 1f / 3f;

    [Token(Token = "0x400DC41")]
    private const float kNormalization = 2.956793f;

    [Token(Token = "0x400DC42")]
    [FieldOffset(Offset = "0x0")]
    private static readonly float sqrtPI;

    [Token(Token = "0x400DC43")]
    [FieldOffset(Offset = "0x4")]
    private static readonly float fC0;

    [Token(Token = "0x400DC44")]
    [FieldOffset(Offset = "0x8")]
    private static readonly float fC1;

    [Token(Token = "0x400DC45")]
    [FieldOffset(Offset = "0xC")]
    private static readonly float fC2;

    [Token(Token = "0x400DC46")]
    [FieldOffset(Offset = "0x10")]
    private static readonly float fC3;

    [Token(Token = "0x400DC47")]
    [FieldOffset(Offset = "0x14")]
    private static readonly float fC4;

    [Token(Token = "0x400DC48")]
    [FieldOffset(Offset = "0x18")]
    private static readonly float[] kNormalizationConstants;

    [Token(Token = "0x400DC49")]
    [FieldOffset(Offset = "0x20")]
    private static readonly Vector4 EvaluatedConstant04;

    [Token(Token = "0x400DC4A")]
    [FieldOffset(Offset = "0x30")]
    private static readonly Vector4 EvaluatedConstant48;

    [Token(Token = "0x400DC4B")]
    [FieldOffset(Offset = "0x40")]
    private static readonly float kNormalizationAmbientLight;

    [Token(Token = "0x600F5C1")]
    [Address(RVA = "0xE1EC20", Offset = "0xE1D620", VA = "0x180E1EC20")]
    public static void AddAmbientLightMT(ref SphericalHarmonicsL2 sh, Color ambient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5C1 token=0x600F5C1 RVA=0xE1EC20");
    }

    [Token(Token = "0x600F5C2")]
    [Address(RVA = "0xE1ECE0", Offset = "0xE1D6E0", VA = "0x180E1ECE0")]
    private static unsafe void SHEvalDirection9(Vector3 v, Vector4* outsh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5C2 token=0x600F5C2 RVA=0xE1ECE0");
    }

    [Token(Token = "0x600F5C3")]
    [Address(RVA = "0xE1EE10", Offset = "0xE1D810", VA = "0x180E1EE10")]
    public static void AddDirLightMT(ref SphericalHarmonicsL2 sh, Vector3 direction, Color color, float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5C3 token=0x600F5C3 RVA=0xE1EE10");
    }

    [Token(Token = "0x600F5C4")]
    [Address(RVA = "0xE1F390", Offset = "0xE1DD90", VA = "0x180E1F390")]
    private static unsafe void AddToCoefficients(ref SphericalHarmonicsL2 sh, Vector4* evaluatedDirection, float* rgb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5C4 token=0x600F5C4 RVA=0xE1F390");
    }

    [Token(Token = "0x600F5C5")]
    [Address(RVA = "0xE1F580", Offset = "0xE1DF80", VA = "0x180E1F580")]
    static SphericalHarmonicsL2JobExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5C5 token=0x600F5C5 RVA=0xE1F580");
    }
}
