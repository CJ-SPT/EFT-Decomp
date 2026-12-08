// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D17")]
public class AreaLightLUT
{
    [Token(Token = "0x2000D18")]
    public enum LUTType
    {
        [Token(Token = "0x4004D4A")]
        TransformInv_DisneyDiffuse,

        [Token(Token = "0x4004D4B")]
        TransformInv_GGX,

        [Token(Token = "0x4004D4C")]
        AmpDiffAmpSpecFresnel,
    }

    [Token(Token = "0x4004D42")]
    [FieldOffset(Offset = "0x0")]
    private static double[,] s_LUTTransformInv_DisneyDiffuse;

    [Token(Token = "0x4004D43")]
    [FieldOffset(Offset = "0x8")]
    private static float[] s_LUTAmplitude_DisneyDiffuse;

    [Token(Token = "0x4004D44")]
    [FieldOffset(Offset = "0x10")]
    private static double[,] s_LUTTransformInv_GGX;

    [Token(Token = "0x4004D45")]
    [FieldOffset(Offset = "0x18")]
    private static float[] s_LUTAmplitude_GGX;

    [Token(Token = "0x4004D46")]
    [FieldOffset(Offset = "0x20")]
    private static float[] s_LUTFresnel_GGX;

    [Token(Token = "0x4004D47")]
    private const int kLUTResolution = 64;

    [Token(Token = "0x4004D48")]
    private const int kLUTMatrixDim = 3;

    [Token(Token = "0x60059B2")]
    [Address(RVA = "0x1F46D40", Offset = "0x1F45740", VA = "0x181F46D40")]
    public static Texture2D LoadLUT(LUTType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B2 token=0x60059B2 RVA=0x1F46D40");
    }

    [Token(Token = "0x60059B3")]
    [Address(RVA = "0x1F46F60", Offset = "0x1F45960", VA = "0x181F46F60")]
    private static Texture2D CreateLUT(TextureFormat format, Color[] pixels)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B3 token=0x60059B3 RVA=0x1F46F60");
    }

    [Token(Token = "0x60059B4")]
    [Address(RVA = "0x1F47070", Offset = "0x1F45A70", VA = "0x181F47070")]
    private static Texture2D LoadLUT(double[,] LUTTransformInv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B4 token=0x60059B4 RVA=0x1F47070");
    }

    [Token(Token = "0x60059B5")]
    [Address(RVA = "0x1F471F0", Offset = "0x1F45BF0", VA = "0x181F471F0")]
    private static Texture2D LoadLUT(float[] LUTScalar0, float[] LUTScalar1, float[] LUTScalar2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B5 token=0x60059B5 RVA=0x1F471F0");
    }

    [Token(Token = "0x60059B6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AreaLightLUT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B6 token=0x60059B6 RVA=0x6C2000");
    }

    [Token(Token = "0x60059B7")]
    [Address(RVA = "0x1F47340", Offset = "0x1F45D40", VA = "0x181F47340")]
    static AreaLightLUT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B7 token=0x60059B7 RVA=0x1F47340");
    }
}
