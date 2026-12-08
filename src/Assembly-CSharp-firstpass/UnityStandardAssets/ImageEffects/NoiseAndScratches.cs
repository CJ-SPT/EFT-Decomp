// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000046")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Noise/Noise and Scratches")]
public class NoiseAndScratches : MonoBehaviour
{
    [Token(Token = "0x400020B")]
    [FieldOffset(Offset = "0x20")]
    public bool monochrome;

    [Token(Token = "0x400020C")]
    [FieldOffset(Offset = "0x21")]
    private bool rgbFallback;

    [Token(Token = "0x400020D")]
    [FieldOffset(Offset = "0x24")]
    public float grainIntensityMin;

    [Token(Token = "0x400020E")]
    [FieldOffset(Offset = "0x28")]
    public float grainIntensityMax;

    [Token(Token = "0x400020F")]
    [FieldOffset(Offset = "0x2C")]
    public float grainSize;

    [Token(Token = "0x4000210")]
    [FieldOffset(Offset = "0x30")]
    public float scratchIntensityMin;

    [Token(Token = "0x4000211")]
    [FieldOffset(Offset = "0x34")]
    public float scratchIntensityMax;

    [Token(Token = "0x4000212")]
    [FieldOffset(Offset = "0x38")]
    public float scratchFPS;

    [Token(Token = "0x4000213")]
    [FieldOffset(Offset = "0x3C")]
    public float scratchJitter;

    [Token(Token = "0x4000214")]
    [FieldOffset(Offset = "0x40")]
    public Texture grainTexture;

    [Token(Token = "0x4000215")]
    [FieldOffset(Offset = "0x48")]
    public Texture scratchTexture;

    [Token(Token = "0x4000216")]
    [FieldOffset(Offset = "0x50")]
    public Shader shaderRGB;

    [Token(Token = "0x4000217")]
    [FieldOffset(Offset = "0x58")]
    public Shader shaderYUV;

    [Token(Token = "0x4000218")]
    [FieldOffset(Offset = "0x60")]
    private Material m_MaterialRGB;

    [Token(Token = "0x4000219")]
    [FieldOffset(Offset = "0x68")]
    private Material m_MaterialYUV;

    [Token(Token = "0x400021A")]
    [FieldOffset(Offset = "0x70")]
    private float scratchTimeLeft;

    [Token(Token = "0x400021B")]
    [FieldOffset(Offset = "0x74")]
    private float scratchX;

    [Token(Token = "0x400021C")]
    [FieldOffset(Offset = "0x78")]
    private float scratchY;

    [Token(Token = "0x400021D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _grainTex;

    [Token(Token = "0x400021E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _scratchTex;

    [Token(Token = "0x400021F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _grainOffsetScale;

    [Token(Token = "0x4000220")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _scratchOffsetScale;

    [Token(Token = "0x4000221")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _intensity;

    [Token(Token = "0x1700000D")]
    protected Material material
    {
        [Token(Token = "0x6000114")]
        [Address(RVA = "0x6E8440", Offset = "0x6E6E40", VA = "0x1806E8440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000114 token=0x6000114 RVA=0x6E8440"); }
    }

    [Token(Token = "0x6000113")]
    [Address(RVA = "0x6E8240", Offset = "0x6E6C40", VA = "0x1806E8240")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000113 token=0x6000113 RVA=0x6E8240");
    }

    [Token(Token = "0x6000115")]
    [Address(RVA = "0x6E8710", Offset = "0x6E7110", VA = "0x1806E8710")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000115 token=0x6000115 RVA=0x6E8710");
    }

    [Token(Token = "0x6000116")]
    [Address(RVA = "0x6E8930", Offset = "0x6E7330", VA = "0x1806E8930")]
    private void SanitizeParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000116 token=0x6000116 RVA=0x6E8930");
    }

    [Token(Token = "0x6000117")]
    [Address(RVA = "0x6E8A10", Offset = "0x6E7410", VA = "0x1806E8A10")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000117 token=0x6000117 RVA=0x6E8A10");
    }

    [Token(Token = "0x6000118")]
    [Address(RVA = "0x6E91D0", Offset = "0x6E7BD0", VA = "0x1806E91D0")]
    public NoiseAndScratches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000118 token=0x6000118 RVA=0x6E91D0");
    }

    [Token(Token = "0x6000119")]
    [Address(RVA = "0x6E9250", Offset = "0x6E7C50", VA = "0x1806E9250")]
    static NoiseAndScratches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000119 token=0x6000119 RVA=0x6E9250");
    }
}
