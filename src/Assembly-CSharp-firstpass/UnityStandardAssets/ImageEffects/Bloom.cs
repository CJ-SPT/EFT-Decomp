// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200001E")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Bloom and Glow/Bloom")]
public class Bloom : PostEffectsBase
{
    [Token(Token = "0x200001F")]
    public enum LensFlareStyle
    {
        [Token(Token = "0x40000BA")]
        Ghosting,

        [Token(Token = "0x40000BB")]
        Anamorphic,

        [Token(Token = "0x40000BC")]
        Combined,
    }

    [Token(Token = "0x2000020")]
    public enum TweakMode
    {
        [Token(Token = "0x40000BE")]
        Basic,

        [Token(Token = "0x40000BF")]
        Complex,
    }

    [Token(Token = "0x2000021")]
    public enum HDRBloomMode
    {
        [Token(Token = "0x40000C1")]
        Auto,

        [Token(Token = "0x40000C2")]
        On,

        [Token(Token = "0x40000C3")]
        Off,
    }

    [Token(Token = "0x2000022")]
    public enum BloomScreenBlendMode
    {
        [Token(Token = "0x40000C5")]
        Screen,

        [Token(Token = "0x40000C6")]
        Add,
    }

    [Token(Token = "0x2000023")]
    public enum BloomQuality
    {
        [Token(Token = "0x40000C8")]
        Cheap,

        [Token(Token = "0x40000C9")]
        High,
    }

    [Token(Token = "0x400009B")]
    [FieldOffset(Offset = "0x30")]
    public TweakMode tweakMode;

    [Token(Token = "0x400009C")]
    [FieldOffset(Offset = "0x34")]
    public BloomScreenBlendMode screenBlendMode;

    [Token(Token = "0x400009D")]
    [FieldOffset(Offset = "0x38")]
    public HDRBloomMode hdr;

    [Token(Token = "0x400009E")]
    [FieldOffset(Offset = "0x3C")]
    private bool doHdr;

    [Token(Token = "0x400009F")]
    [FieldOffset(Offset = "0x40")]
    public float sepBlurSpread;

    [Token(Token = "0x40000A0")]
    [FieldOffset(Offset = "0x44")]
    public BloomQuality quality;

    [Token(Token = "0x40000A1")]
    [FieldOffset(Offset = "0x48")]
    public float bloomIntensity;

    [Token(Token = "0x40000A2")]
    [FieldOffset(Offset = "0x4C")]
    public float bloomThreshold;

    [Token(Token = "0x40000A3")]
    [FieldOffset(Offset = "0x50")]
    public Color bloomThresholdColor;

    [Token(Token = "0x40000A4")]
    [FieldOffset(Offset = "0x60")]
    public int bloomBlurIterations;

    [Token(Token = "0x40000A5")]
    [FieldOffset(Offset = "0x64")]
    public int hollywoodFlareBlurIterations;

    [Token(Token = "0x40000A6")]
    [FieldOffset(Offset = "0x68")]
    public float flareRotation;

    [Token(Token = "0x40000A7")]
    [FieldOffset(Offset = "0x6C")]
    public LensFlareStyle lensflareMode;

    [Token(Token = "0x40000A8")]
    [FieldOffset(Offset = "0x70")]
    public float hollyStretchWidth;

    [Token(Token = "0x40000A9")]
    [FieldOffset(Offset = "0x74")]
    public float lensflareIntensity;

    [Token(Token = "0x40000AA")]
    [FieldOffset(Offset = "0x78")]
    public float lensflareThreshold;

    [Token(Token = "0x40000AB")]
    [FieldOffset(Offset = "0x7C")]
    public float lensFlareSaturation;

    [Token(Token = "0x40000AC")]
    [FieldOffset(Offset = "0x80")]
    public Color flareColorA;

    [Token(Token = "0x40000AD")]
    [FieldOffset(Offset = "0x90")]
    public Color flareColorB;

    [Token(Token = "0x40000AE")]
    [FieldOffset(Offset = "0xA0")]
    public Color flareColorC;

    [Token(Token = "0x40000AF")]
    [FieldOffset(Offset = "0xB0")]
    public Color flareColorD;

    [Token(Token = "0x40000B0")]
    [FieldOffset(Offset = "0xC0")]
    public Texture2D lensFlareVignetteMask;

    [Token(Token = "0x40000B1")]
    [FieldOffset(Offset = "0xC8")]
    public Shader lensFlareShader;

    [Token(Token = "0x40000B2")]
    [FieldOffset(Offset = "0xD0")]
    private Material lensFlareMaterial;

    [Token(Token = "0x40000B3")]
    [FieldOffset(Offset = "0xD8")]
    public Shader screenBlendShader;

    [Token(Token = "0x40000B4")]
    [FieldOffset(Offset = "0xE0")]
    private Material screenBlend;

    [Token(Token = "0x40000B5")]
    [FieldOffset(Offset = "0xE8")]
    public Shader blurAndFlaresShader;

    [Token(Token = "0x40000B6")]
    [FieldOffset(Offset = "0xF0")]
    private Material blurAndFlaresMaterial;

    [Token(Token = "0x40000B7")]
    [FieldOffset(Offset = "0xF8")]
    public Shader brightPassFilterShader;

    [Token(Token = "0x40000B8")]
    [FieldOffset(Offset = "0x100")]
    private Material brightPassFilterMaterial;

    [Token(Token = "0x600008C")]
    [Address(RVA = "0x6CE6E0", Offset = "0x6CD0E0", VA = "0x1806CE6E0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008C token=0x600008C RVA=0x6CE6E0");
    }

    [Token(Token = "0x600008D")]
    [Address(RVA = "0x6CE8E0", Offset = "0x6CD2E0", VA = "0x1806CE8E0")]
    public void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008D token=0x600008D RVA=0x6CE8E0");
    }

    [Token(Token = "0x600008E")]
    [Address(RVA = "0x6CEAB0", Offset = "0x6CD4B0", VA = "0x1806CEAB0")]
    private void OnRenderImageImpl(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008E token=0x600008E RVA=0x6CEAB0");
    }

    [Token(Token = "0x600008F")]
    [Address(RVA = "0x6D0540", Offset = "0x6CEF40", VA = "0x1806D0540")]
    private void AddTo(float intensity_, RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008F token=0x600008F RVA=0x6D0540");
    }

    [Token(Token = "0x6000090")]
    [Address(RVA = "0x6D0680", Offset = "0x6CF080", VA = "0x1806D0680")]
    private void BlendFlares(RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000090 token=0x6000090 RVA=0x6D0680");
    }

    [Token(Token = "0x6000091")]
    [Address(RVA = "0x6D08E0", Offset = "0x6CF2E0", VA = "0x1806D08E0")]
    private void BrightFilter(float thresh, RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000091 token=0x6000091 RVA=0x6D08E0");
    }

    [Token(Token = "0x6000092")]
    [Address(RVA = "0x6D0990", Offset = "0x6CF390", VA = "0x1806D0990")]
    private void BrightFilter(Color threshColor, RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000092 token=0x6000092 RVA=0x6D0990");
    }

    [Token(Token = "0x6000093")]
    [Address(RVA = "0x6D0A70", Offset = "0x6CF470", VA = "0x1806D0A70")]
    private void Vignette(float amount, RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000093 token=0x6000093 RVA=0x6D0A70");
    }

    [Token(Token = "0x6000094")]
    [Address(RVA = "0x6D0EA0", Offset = "0x6CF8A0", VA = "0x1806D0EA0")]
    public Bloom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000094 token=0x6000094 RVA=0x6D0EA0");
    }
}
