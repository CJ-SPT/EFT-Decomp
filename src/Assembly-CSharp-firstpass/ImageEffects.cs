// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000D")]
[AddComponentMenu("")]
public class ImageEffects
{
    [Token(Token = "0x400002C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _rotationMatrix;

    [Token(Token = "0x400002D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _centerRadius;

    [Token(Token = "0x400002E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _angle;

    [Token(Token = "0x6000045")]
    [Address(RVA = "0x6C3D30", Offset = "0x6C2730", VA = "0x1806C3D30")]
    public static void RenderDistortion(
        Material material,
        RenderTexture source,
        RenderTexture destination,
        float angle,
        Vector2 center,
        Vector2 radius
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x6C3D30");
    }

    [Token(Token = "0x6000046")]
    [Address(RVA = "0x6C4080", Offset = "0x6C2A80", VA = "0x1806C4080")]
    [Obsolete("Use Graphics.Blit(source,dest) instead")]
    public static void Blit(RenderTexture source, RenderTexture dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x6C4080");
    }

    [Token(Token = "0x6000047")]
    [Address(RVA = "0x6C40E0", Offset = "0x6C2AE0", VA = "0x1806C40E0")]
    [Obsolete("Use Graphics.Blit(source, destination, material) instead")]
    public static void BlitWithMaterial(Material material, RenderTexture source, RenderTexture dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=0x6C40E0");
    }

    [Token(Token = "0x6000048")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ImageEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=0x6C2000");
    }

    [Token(Token = "0x6000049")]
    [Address(RVA = "0x6C4150", Offset = "0x6C2B50", VA = "0x1806C4150")]
    static ImageEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=0x6C4150");
    }
}
