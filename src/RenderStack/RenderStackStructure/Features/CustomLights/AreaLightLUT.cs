// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000333")]
public class AreaLightLUT
{
    [Token(Token = "0x2000334")]
    public enum LUTType
    {
        [Token(Token = "0x400158E")]
        TransformInv_DisneyDiffuse,

        [Token(Token = "0x400158F")]
        TransformInv_GGX,

        [Token(Token = "0x4001590")]
        AmpDiffAmpSpecFresnel,
    }

    [Token(Token = "0x4001586")]
    [FieldOffset(Offset = "0x0")]
    private static double[,] s_LUTTransformInv_DisneyDiffuse;

    [Token(Token = "0x4001587")]
    [FieldOffset(Offset = "0x8")]
    private static float[] s_LUTAmplitude_DisneyDiffuse;

    [Token(Token = "0x4001588")]
    [FieldOffset(Offset = "0x10")]
    private static double[,] s_LUTTransformInv_GGX;

    [Token(Token = "0x4001589")]
    [FieldOffset(Offset = "0x18")]
    private static float[] s_LUTAmplitude_GGX;

    [Token(Token = "0x400158A")]
    [FieldOffset(Offset = "0x20")]
    private static float[] s_LUTFresnel_GGX;

    [Token(Token = "0x400158B")]
    private const int kLUTResolution = 64;

    [Token(Token = "0x400158C")]
    private const int kLUTMatrixDim = 3;

    [Token(Token = "0x600157A")]
    [Address(RVA = "0x4A3E700", Offset = "0x4A3D100", VA = "0x184A3E700")]
    public static Texture2D LoadLUT(LUTType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157A token=0x600157A RVA=0x4A3E700");
    }

    [Token(Token = "0x600157B")]
    [Address(RVA = "0x4A3E920", Offset = "0x4A3D320", VA = "0x184A3E920")]
    private static Texture2D CreateLUT(TextureFormat format, Color[] pixels)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157B token=0x600157B RVA=0x4A3E920");
    }

    [Token(Token = "0x600157C")]
    [Address(RVA = "0x4A3EA30", Offset = "0x4A3D430", VA = "0x184A3EA30")]
    private static Texture2D LoadLUT(double[,] LUTTransformInv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157C token=0x600157C RVA=0x4A3EA30");
    }

    [Token(Token = "0x600157D")]
    [Address(RVA = "0x4A3EBB0", Offset = "0x4A3D5B0", VA = "0x184A3EBB0")]
    private static Texture2D LoadLUT(float[] LUTScalar0, float[] LUTScalar1, float[] LUTScalar2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157D token=0x600157D RVA=0x4A3EBB0");
    }

    [Token(Token = "0x600157E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AreaLightLUT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157E token=0x600157E RVA=0x6C2000");
    }

    [Token(Token = "0x600157F")]
    [Address(RVA = "0x4A3ED00", Offset = "0x4A3D700", VA = "0x184A3ED00")]
    static AreaLightLUT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157F token=0x600157F RVA=0x4A3ED00");
    }
}
