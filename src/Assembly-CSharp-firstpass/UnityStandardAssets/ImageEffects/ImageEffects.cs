// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000043")]
[AddComponentMenu("")]
public class ImageEffects
{
    [Token(Token = "0x40001E9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _rotationMatrix;

    [Token(Token = "0x40001EA")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _centerRadius;

    [Token(Token = "0x40001EB")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _angle;

    [Token(Token = "0x6000104")]
    [Address(RVA = "0x6E5ED0", Offset = "0x6E48D0", VA = "0x1806E5ED0")]
    public static void RenderDistortion(
        Material material,
        RenderTexture source,
        RenderTexture destination,
        float angle,
        Vector2 center,
        Vector2 radius
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000104 token=0x6000104 RVA=0x6E5ED0");
    }

    [Token(Token = "0x6000105")]
    [Address(RVA = "0x6E6220", Offset = "0x6E4C20", VA = "0x1806E6220")]
    [Obsolete("Use Graphics.Blit(source,dest) instead")]
    public static void Blit(RenderTexture source, RenderTexture dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000105 token=0x6000105 RVA=0x6E6220");
    }

    [Token(Token = "0x6000106")]
    [Address(RVA = "0x6E6280", Offset = "0x6E4C80", VA = "0x1806E6280")]
    [Obsolete("Use Graphics.Blit(source, destination, material) instead")]
    public static void BlitWithMaterial(Material material, RenderTexture source, RenderTexture dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000106 token=0x6000106 RVA=0x6E6280");
    }

    [Token(Token = "0x6000107")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ImageEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000107 token=0x6000107 RVA=0x6C2000");
    }

    [Token(Token = "0x6000108")]
    [Address(RVA = "0x6E62F0", Offset = "0x6E4CF0", VA = "0x1806E62F0")]
    static ImageEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000108 token=0x6000108 RVA=0x6E62F0");
    }
}
