// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200002D")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Blur/Blur (Optimized)")]
public class BlurOptimized : PostEffectsBase
{
    [Token(Token = "0x200002E")]
    public enum BlurType
    {
        [Token(Token = "0x4000122")]
        StandardGauss,

        [Token(Token = "0x4000123")]
        SgxGauss,
    }

    [Token(Token = "0x400011A")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 2f)]
    public int downsample;

    [Token(Token = "0x400011B")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 10f)]
    public float blurSize;

    [Token(Token = "0x400011C")]
    [FieldOffset(Offset = "0x38")]
    [Range(1f, 4f)]
    public int blurIterations;

    [Token(Token = "0x400011D")]
    [FieldOffset(Offset = "0x3C")]
    public BlurType blurType;

    [Token(Token = "0x400011E")]
    [FieldOffset(Offset = "0x40")]
    public Shader blurShader;

    [Token(Token = "0x400011F")]
    [FieldOffset(Offset = "0x48")]
    private Material blurMaterial;

    [Token(Token = "0x4000120")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _parameter;

    [Token(Token = "0x60000A8")]
    [Address(RVA = "0x6D4CC0", Offset = "0x6D36C0", VA = "0x1806D4CC0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A8 token=0x60000A8 RVA=0x6D4CC0");
    }

    [Token(Token = "0x60000A9")]
    [Address(RVA = "0x6D4D50", Offset = "0x6D3750", VA = "0x1806D4D50")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A9 token=0x60000A9 RVA=0x6D4D50");
    }

    [Token(Token = "0x60000AA")]
    [Address(RVA = "0x6D4E80", Offset = "0x6D3880", VA = "0x1806D4E80")]
    public void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AA token=0x60000AA RVA=0x6D4E80");
    }

    [Token(Token = "0x60000AB")]
    [Address(RVA = "0x6D5650", Offset = "0x6D4050", VA = "0x1806D5650")]
    public void Modify(ref RenderTexture source, ref RenderTexture myTex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AB token=0x60000AB RVA=0x6D5650");
    }

    [Token(Token = "0x60000AC")]
    [Address(RVA = "0x6D5E50", Offset = "0x6D4850", VA = "0x1806D5E50")]
    public Material GetBlurMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AC token=0x60000AC RVA=0x6D5E50");
    }

    [Token(Token = "0x60000AD")]
    [Address(RVA = "0x6D5F40", Offset = "0x6D4940", VA = "0x1806D5F40")]
    public BlurOptimized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AD token=0x60000AD RVA=0x6D5F40");
    }

    [Token(Token = "0x60000AE")]
    [Address(RVA = "0x6D5FB0", Offset = "0x6D49B0", VA = "0x1806D5FB0")]
    static BlurOptimized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AE token=0x60000AE RVA=0x6D5FB0");
    }
}
