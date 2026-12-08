// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000045")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Noise/Noise And Grain (Filmic)")]
public class NoiseAndGrain : PostEffectsBase
{
    [Token(Token = "0x40001F2")]
    [FieldOffset(Offset = "0x30")]
    public float intensityMultiplier;

    [Token(Token = "0x40001F3")]
    [FieldOffset(Offset = "0x34")]
    public float generalIntensity;

    [Token(Token = "0x40001F4")]
    [FieldOffset(Offset = "0x38")]
    public float blackIntensity;

    [Token(Token = "0x40001F5")]
    [FieldOffset(Offset = "0x3C")]
    public float whiteIntensity;

    [Token(Token = "0x40001F6")]
    [FieldOffset(Offset = "0x40")]
    public float midGrey;

    [Token(Token = "0x40001F7")]
    [FieldOffset(Offset = "0x44")]
    public bool dx11Grain;

    [Token(Token = "0x40001F8")]
    [FieldOffset(Offset = "0x48")]
    public float softness;

    [Token(Token = "0x40001F9")]
    [FieldOffset(Offset = "0x4C")]
    public bool monochrome;

    [Token(Token = "0x40001FA")]
    [FieldOffset(Offset = "0x50")]
    public Vector3 intensities;

    [Token(Token = "0x40001FB")]
    [FieldOffset(Offset = "0x5C")]
    public Vector3 tiling;

    [Token(Token = "0x40001FC")]
    [FieldOffset(Offset = "0x68")]
    public float monochromeTiling;

    [Token(Token = "0x40001FD")]
    [FieldOffset(Offset = "0x6C")]
    public FilterMode filterMode;

    [Token(Token = "0x40001FE")]
    [FieldOffset(Offset = "0x70")]
    public Texture2D noiseTexture;

    [Token(Token = "0x40001FF")]
    [FieldOffset(Offset = "0x78")]
    public Shader noiseShader;

    [Token(Token = "0x4000200")]
    [FieldOffset(Offset = "0x80")]
    private Material noiseMaterial;

    [Token(Token = "0x4000201")]
    [FieldOffset(Offset = "0x88")]
    public Shader dx11NoiseShader;

    [Token(Token = "0x4000202")]
    [FieldOffset(Offset = "0x90")]
    private Material dx11NoiseMaterial;

    [Token(Token = "0x4000203")]
    [FieldOffset(Offset = "0x0")]
    private static float TILE_AMOUNT;

    [Token(Token = "0x4000204")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _dx11NoiseTime;

    [Token(Token = "0x4000205")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _noiseTex;

    [Token(Token = "0x4000206")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _noisePerChannel;

    [Token(Token = "0x4000207")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _midGrey;

    [Token(Token = "0x4000208")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _noiseAmount;

    [Token(Token = "0x4000209")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _noiseTilingPerChannel;

    [Token(Token = "0x400020A")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _mainTex;

    [Token(Token = "0x600010E")]
    [Address(RVA = "0x6E6E40", Offset = "0x6E5840", VA = "0x1806E6E40", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010E token=0x600010E RVA=0x6E6E40");
    }

    [Token(Token = "0x600010F")]
    [Address(RVA = "0x6E6F70", Offset = "0x6E5970", VA = "0x1806E6F70")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010F token=0x600010F RVA=0x6E6F70");
    }

    [Token(Token = "0x6000110")]
    [Address(RVA = "0x6E7A30", Offset = "0x6E6430", VA = "0x1806E7A30")]
    private static void DrawNoiseQuadGrid(RenderTexture source, RenderTexture dest, Material fxMaterial, Texture2D noise, int passNr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000110 token=0x6000110 RVA=0x6E7A30");
    }

    [Token(Token = "0x6000111")]
    [Address(RVA = "0x6E7FF0", Offset = "0x6E69F0", VA = "0x1806E7FF0")]
    public NoiseAndGrain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000111 token=0x6000111 RVA=0x6E7FF0");
    }

    [Token(Token = "0x6000112")]
    [Address(RVA = "0x6E80A0", Offset = "0x6E6AA0", VA = "0x1806E80A0")]
    static NoiseAndGrain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000112 token=0x6000112 RVA=0x6E80A0");
    }
}
