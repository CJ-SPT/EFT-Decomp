// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x20001AB")]
public static class SphericalHarmonicsL2JobExtensions
{
    [Token(Token = "0x4000CED")]
    private const int kColorChannelCount = 3;

    [Token(Token = "0x4000CEE")]
    private const int kCoeffCount = 9;

    [Token(Token = "0x4000CEF")]
    private const int kCoeffCountSIMD = 3;

    [Token(Token = "0x4000CF0")]
    private const float kInv2SqrtPI = 0.2820948f;

    [Token(Token = "0x4000CF1")]
    private const float kSqrt3Div2SqrtPI = 0.48860252f;

    [Token(Token = "0x4000CF2")]
    private const float kSqrt15Div2SqrtPI = 1.0925485f;

    [Token(Token = "0x4000CF3")]
    private const float k3Sqrt5Div4SqrtPI = 0.9461747f;

    [Token(Token = "0x4000CF4")]
    private const float kSqrt15Div4SqrtPI = 0.54627424f;

    [Token(Token = "0x4000CF5")]
    private const float kOneThird = 1f / 3f;

    [Token(Token = "0x4000CF6")]
    private const float kNormalization = 2.956793f;

    [Token(Token = "0x4000CF7")]
    private const float fC0 = 0.2820948f;

    [Token(Token = "0x4000CF8")]
    private const float fC1 = 0.325735f;

    [Token(Token = "0x4000CF9")]
    private const float fC2 = 0.27313712f;

    [Token(Token = "0x4000CFA")]
    private const float fC3 = 0.07884789f;

    [Token(Token = "0x4000CFB")]
    private const float fC4 = 0.13656856f;

    [Token(Token = "0x4000CFC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector4 EvaluatedConstant04;

    [Token(Token = "0x4000CFD")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Vector4 EvaluatedConstant48;

    [Token(Token = "0x6000BF6")]
    [Address(RVA = "0xE1EC20", Offset = "0xE1D620", VA = "0x180E1EC20")]
    public static void AddAmbientLightMT(ref SphericalHarmonicsL2 sh, Color ambient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF6 token=0x6000BF6 RVA=0xE1EC20");
    }

    [Token(Token = "0x6000BF7")]
    [Address(RVA = "0xE1ECE0", Offset = "0xE1D6E0", VA = "0x180E1ECE0")]
    private static unsafe void SHEvalDirection9(Vector3 v, Vector4* outsh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF7 token=0x6000BF7 RVA=0xE1ECE0");
    }

    [Token(Token = "0x6000BF8")]
    [Address(RVA = "0x4B18250", Offset = "0x4B16C50", VA = "0x184B18250")]
    public static void AddDirLightMT(ref SphericalHarmonicsL2 sh, Vector3 direction, Color color, float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF8 token=0x6000BF8 RVA=0x4B18250");
    }

    [Token(Token = "0x6000BF9")]
    [Address(RVA = "0xE1F390", Offset = "0xE1DD90", VA = "0x180E1F390")]
    private static unsafe void AddToCoefficients(ref SphericalHarmonicsL2 sh, Vector4* evaluatedDirection, float* rgb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF9 token=0x6000BF9 RVA=0xE1F390");
    }

    [Token(Token = "0x6000BFA")]
    [Address(RVA = "0x4B187B0", Offset = "0x4B171B0", VA = "0x184B187B0")]
    static SphericalHarmonicsL2JobExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BFA token=0x6000BFA RVA=0x4B187B0");
    }
}
