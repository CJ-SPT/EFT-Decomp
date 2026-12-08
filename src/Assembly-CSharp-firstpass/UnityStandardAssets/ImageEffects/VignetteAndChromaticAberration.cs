// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200005B")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Camera/Vignette and Chromatic Aberration")]
public class VignetteAndChromaticAberration : PostEffectsBase
{
    [Token(Token = "0x200005C")]
    public enum AberrationMode
    {
        [Token(Token = "0x40002BB")]
        Simple,

        [Token(Token = "0x40002BC")]
        Advanced,
    }

    [Token(Token = "0x40002AC")]
    [FieldOffset(Offset = "0x30")]
    public AberrationMode mode;

    [Token(Token = "0x40002AD")]
    [FieldOffset(Offset = "0x34")]
    public float intensity;

    [Token(Token = "0x40002AE")]
    [FieldOffset(Offset = "0x38")]
    public float chromaticAberration;

    [Token(Token = "0x40002AF")]
    [FieldOffset(Offset = "0x3C")]
    public float axialAberration;

    [Token(Token = "0x40002B0")]
    [FieldOffset(Offset = "0x40")]
    public float blur;

    [Token(Token = "0x40002B1")]
    [FieldOffset(Offset = "0x44")]
    public float blurSpread;

    [Token(Token = "0x40002B2")]
    [FieldOffset(Offset = "0x48")]
    public float luminanceDependency;

    [Token(Token = "0x40002B3")]
    [FieldOffset(Offset = "0x4C")]
    public float blurDistance;

    [Token(Token = "0x40002B4")]
    [FieldOffset(Offset = "0x50")]
    public Shader vignetteShader;

    [Token(Token = "0x40002B5")]
    [FieldOffset(Offset = "0x58")]
    public Shader separableBlurShader;

    [Token(Token = "0x40002B6")]
    [FieldOffset(Offset = "0x60")]
    public Shader chromAberrationShader;

    [Token(Token = "0x40002B7")]
    [FieldOffset(Offset = "0x68")]
    private Material m_VignetteMaterial;

    [Token(Token = "0x40002B8")]
    [FieldOffset(Offset = "0x70")]
    private Material m_SeparableBlurMaterial;

    [Token(Token = "0x40002B9")]
    [FieldOffset(Offset = "0x78")]
    private Material m_ChromAberrationMaterial;

    [Token(Token = "0x6000159")]
    [Address(RVA = "0x6F2440", Offset = "0x6F0E40", VA = "0x1806F2440", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000159 token=0x6000159 RVA=0x6F2440");
    }

    [Token(Token = "0x600015A")]
    [Address(RVA = "0x6F25B0", Offset = "0x6F0FB0", VA = "0x1806F25B0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015A token=0x600015A RVA=0x6F25B0");
    }

    [Token(Token = "0x600015B")]
    [Address(RVA = "0x6F2E70", Offset = "0x6F1870", VA = "0x1806F2E70")]
    public VignetteAndChromaticAberration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015B token=0x600015B RVA=0x6F2E70");
    }
}
