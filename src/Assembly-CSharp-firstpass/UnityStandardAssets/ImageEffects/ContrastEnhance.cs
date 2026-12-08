// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000035")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Color Adjustments/Contrast Enhance (Unsharp Mask)")]
internal class ContrastEnhance : PostEffectsBase
{
    [Token(Token = "0x400016C")]
    [FieldOffset(Offset = "0x30")]
    public float intensity;

    [Token(Token = "0x400016D")]
    [FieldOffset(Offset = "0x34")]
    public float threshold;

    [Token(Token = "0x400016E")]
    [FieldOffset(Offset = "0x38")]
    private Material separableBlurMaterial;

    [Token(Token = "0x400016F")]
    [FieldOffset(Offset = "0x40")]
    private Material contrastCompositeMaterial;

    [Token(Token = "0x4000170")]
    [FieldOffset(Offset = "0x48")]
    public float blurSpread;

    [Token(Token = "0x4000171")]
    [FieldOffset(Offset = "0x50")]
    public Shader separableBlurShader;

    [Token(Token = "0x4000172")]
    [FieldOffset(Offset = "0x58")]
    public Shader contrastCompositeShader;

    [Token(Token = "0x60000CE")]
    [Address(RVA = "0x6DCDC0", Offset = "0x6DB7C0", VA = "0x1806DCDC0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CE token=0x60000CE RVA=0x6DCDC0");
    }

    [Token(Token = "0x60000CF")]
    [Address(RVA = "0x6DCED0", Offset = "0x6DB8D0", VA = "0x1806DCED0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CF token=0x60000CF RVA=0x6DCED0");
    }

    [Token(Token = "0x60000D0")]
    [Address(RVA = "0x6DD490", Offset = "0x6DBE90", VA = "0x1806DD490")]
    public ContrastEnhance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D0 token=0x60000D0 RVA=0x6DD490");
    }
}
