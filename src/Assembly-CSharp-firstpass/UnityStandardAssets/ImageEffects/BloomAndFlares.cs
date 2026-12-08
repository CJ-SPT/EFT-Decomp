// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000028")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Bloom and Glow/BloomAndFlares (3.5, Deprecated)")]
public class BloomAndFlares : PostEffectsBase
{
    [Token(Token = "0x40000D8")]
    [FieldOffset(Offset = "0x30")]
    public TweakMode34 tweakMode;

    [Token(Token = "0x40000D9")]
    [FieldOffset(Offset = "0x34")]
    public BloomScreenBlendMode screenBlendMode;

    [Token(Token = "0x40000DA")]
    [FieldOffset(Offset = "0x38")]
    public HDRBloomMode hdr;

    [Token(Token = "0x40000DB")]
    [FieldOffset(Offset = "0x3C")]
    private bool doHdr;

    [Token(Token = "0x40000DC")]
    [FieldOffset(Offset = "0x40")]
    public float sepBlurSpread;

    [Token(Token = "0x40000DD")]
    [FieldOffset(Offset = "0x44")]
    public float useSrcAlphaAsMask;

    [Token(Token = "0x40000DE")]
    [FieldOffset(Offset = "0x48")]
    public float bloomIntensity;

    [Token(Token = "0x40000DF")]
    [FieldOffset(Offset = "0x4C")]
    public float bloomThreshold;

    [Token(Token = "0x40000E0")]
    [FieldOffset(Offset = "0x50")]
    public int bloomBlurIterations;

    [Token(Token = "0x40000E1")]
    [FieldOffset(Offset = "0x54")]
    public bool lensflares;

    [Token(Token = "0x40000E2")]
    [FieldOffset(Offset = "0x58")]
    public int hollywoodFlareBlurIterations;

    [Token(Token = "0x40000E3")]
    [FieldOffset(Offset = "0x5C")]
    public LensflareStyle34 lensflareMode;

    [Token(Token = "0x40000E4")]
    [FieldOffset(Offset = "0x60")]
    public float hollyStretchWidth;

    [Token(Token = "0x40000E5")]
    [FieldOffset(Offset = "0x64")]
    public float lensflareIntensity;

    [Token(Token = "0x40000E6")]
    [FieldOffset(Offset = "0x68")]
    public float lensflareThreshold;

    [Token(Token = "0x40000E7")]
    [FieldOffset(Offset = "0x6C")]
    public Color flareColorA;

    [Token(Token = "0x40000E8")]
    [FieldOffset(Offset = "0x7C")]
    public Color flareColorB;

    [Token(Token = "0x40000E9")]
    [FieldOffset(Offset = "0x8C")]
    public Color flareColorC;

    [Token(Token = "0x40000EA")]
    [FieldOffset(Offset = "0x9C")]
    public Color flareColorD;

    [Token(Token = "0x40000EB")]
    [FieldOffset(Offset = "0xB0")]
    public Texture2D lensFlareVignetteMask;

    [Token(Token = "0x40000EC")]
    [FieldOffset(Offset = "0xB8")]
    public Shader lensFlareShader;

    [Token(Token = "0x40000ED")]
    [FieldOffset(Offset = "0xC0")]
    private Material lensFlareMaterial;

    [Token(Token = "0x40000EE")]
    [FieldOffset(Offset = "0xC8")]
    public Shader vignetteShader;

    [Token(Token = "0x40000EF")]
    [FieldOffset(Offset = "0xD0")]
    private Material vignetteMaterial;

    [Token(Token = "0x40000F0")]
    [FieldOffset(Offset = "0xD8")]
    public Shader separableBlurShader;

    [Token(Token = "0x40000F1")]
    [FieldOffset(Offset = "0xE0")]
    private Material separableBlurMaterial;

    [Token(Token = "0x40000F2")]
    [FieldOffset(Offset = "0xE8")]
    public Shader addBrightStuffOneOneShader;

    [Token(Token = "0x40000F3")]
    [FieldOffset(Offset = "0xF0")]
    private Material addBrightStuffBlendOneOneMaterial;

    [Token(Token = "0x40000F4")]
    [FieldOffset(Offset = "0xF8")]
    public Shader screenBlendShader;

    [Token(Token = "0x40000F5")]
    [FieldOffset(Offset = "0x100")]
    private Material screenBlend;

    [Token(Token = "0x40000F6")]
    [FieldOffset(Offset = "0x108")]
    public Shader hollywoodFlaresShader;

    [Token(Token = "0x40000F7")]
    [FieldOffset(Offset = "0x110")]
    private Material hollywoodFlaresMaterial;

    [Token(Token = "0x40000F8")]
    [FieldOffset(Offset = "0x118")]
    public Shader brightPassFilterShader;

    [Token(Token = "0x40000F9")]
    [FieldOffset(Offset = "0x120")]
    private Material brightPassFilterMaterial;

    [Token(Token = "0x40000FA")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _offsets;

    [Token(Token = "0x40000FB")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _threshold;

    [Token(Token = "0x40000FC")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _tintColor;

    [Token(Token = "0x40000FD")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _stretchWidth;

    [Token(Token = "0x40000FE")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _intensity;

    [Token(Token = "0x40000FF")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _colorBuffer;

    [Token(Token = "0x4000100")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _colorA;

    [Token(Token = "0x4000101")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _colorB;

    [Token(Token = "0x4000102")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _colorC;

    [Token(Token = "0x4000103")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _colorD;

    [Token(Token = "0x4000104")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _threshold1;

    [Token(Token = "0x4000105")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _useSrcAlphaAsMask;

    [Token(Token = "0x4000106")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _vignetteIntensity;

    [Token(Token = "0x6000095")]
    [Address(RVA = "0x6D0F90", Offset = "0x6CF990", VA = "0x1806D0F90", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000095 token=0x6000095 RVA=0x6D0F90");
    }

    [Token(Token = "0x6000096")]
    [Address(RVA = "0x6D12E0", Offset = "0x6CFCE0", VA = "0x1806D12E0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000096 token=0x6000096 RVA=0x6D12E0");
    }

    [Token(Token = "0x6000097")]
    [Address(RVA = "0x6D2E30", Offset = "0x6D1830", VA = "0x1806D2E30")]
    private void AddTo(float intensity_, RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000097 token=0x6000097 RVA=0x6D2E30");
    }

    [Token(Token = "0x6000098")]
    [Address(RVA = "0x6D2F20", Offset = "0x6D1920", VA = "0x1806D2F20")]
    private void BlendFlares(RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000098 token=0x6000098 RVA=0x6D2F20");
    }

    [Token(Token = "0x6000099")]
    [Address(RVA = "0x6D3100", Offset = "0x6D1B00", VA = "0x1806D3100")]
    private void BrightFilter(float thresh, float useAlphaAsMask, RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000099 token=0x6000099 RVA=0x6D3100");
    }

    [Token(Token = "0x600009A")]
    [Address(RVA = "0x6D32A0", Offset = "0x6D1CA0", VA = "0x1806D32A0")]
    private void Vignette(float amount, RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009A token=0x600009A RVA=0x6D32A0");
    }

    [Token(Token = "0x600009B")]
    [Address(RVA = "0x6D34B0", Offset = "0x6D1EB0", VA = "0x1806D34B0")]
    public BloomAndFlares()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009B token=0x600009B RVA=0x6D34B0");
    }

    [Token(Token = "0x600009C")]
    [Address(RVA = "0x6D3580", Offset = "0x6D1F80", VA = "0x1806D3580")]
    static BloomAndFlares()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009C token=0x600009C RVA=0x6D3580");
    }
}
