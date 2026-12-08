// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000029")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Bloom and Glow/Bloom (Optimized)")]
public class BloomOptimized : PostEffectsBase
{
    [Token(Token = "0x200002A")]
    public enum Resolution
    {
        [Token(Token = "0x4000111")]
        Low,

        [Token(Token = "0x4000112")]
        High,
    }

    [Token(Token = "0x200002B")]
    public enum BlurType
    {
        [Token(Token = "0x4000114")]
        Standard,

        [Token(Token = "0x4000115")]
        Sgx,
    }

    [Token(Token = "0x4000107")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 1.5f)]
    public float threshold;

    [Token(Token = "0x4000108")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 2.5f)]
    public float intensity;

    [Token(Token = "0x4000109")]
    [FieldOffset(Offset = "0x38")]
    [Range(0.25f, 5.5f)]
    public float blurSize;

    [Token(Token = "0x400010A")]
    [FieldOffset(Offset = "0x3C")]
    private Resolution resolution;

    [Token(Token = "0x400010B")]
    [FieldOffset(Offset = "0x40")]
    [Range(1f, 4f)]
    public int blurIterations;

    [Token(Token = "0x400010C")]
    [FieldOffset(Offset = "0x44")]
    public BlurType blurType;

    [Token(Token = "0x400010D")]
    [FieldOffset(Offset = "0x48")]
    public Shader fastBloomShader;

    [Token(Token = "0x400010E")]
    [FieldOffset(Offset = "0x50")]
    private Material fastBloomMaterial;

    [Token(Token = "0x400010F")]
    [FieldOffset(Offset = "0x58")]
    private bool isSupport;

    [Token(Token = "0x600009D")]
    [Address(RVA = "0x6D3820", Offset = "0x6D2220", VA = "0x1806D3820")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009D token=0x600009D RVA=0x6D3820");
    }

    [Token(Token = "0x600009E")]
    [Address(RVA = "0x6D38C0", Offset = "0x6D22C0", VA = "0x1806D38C0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009E token=0x600009E RVA=0x6D38C0");
    }

    [Token(Token = "0x600009F")]
    [Address(RVA = "0x6D38F0", Offset = "0x6D22F0", VA = "0x1806D38F0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009F token=0x600009F RVA=0x6D38F0");
    }

    [Token(Token = "0x60000A0")]
    [Address(RVA = "0x6D4070", Offset = "0x6D2A70", VA = "0x1806D4070")]
    public BloomOptimized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A0 token=0x60000A0 RVA=0x6D4070");
    }
}
