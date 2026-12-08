// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000041")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Color Adjustments/Grayscale")]
public class Grayscale : ImageEffectBase
{
    [Token(Token = "0x40001E3")]
    [FieldOffset(Offset = "0x30")]
    public Texture textureRamp;

    [Token(Token = "0x40001E4")]
    [FieldOffset(Offset = "0x38")]
    public float rampOffset;

    [Token(Token = "0x40001E5")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _rampTex;

    [Token(Token = "0x40001E6")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _rampOffset;

    [Token(Token = "0x60000FD")]
    [Address(RVA = "0x6E5970", Offset = "0x6E4370", VA = "0x1806E5970")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FD token=0x60000FD RVA=0x6E5970");
    }

    [Token(Token = "0x60000FE")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public Grayscale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FE token=0x60000FE RVA=0x6C3700");
    }

    [Token(Token = "0x60000FF")]
    [Address(RVA = "0x6E5A90", Offset = "0x6E4490", VA = "0x1806E5A90")]
    static Grayscale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FF token=0x60000FF RVA=0x6E5A90");
    }
}
