// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000031")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Color Adjustments/Color Correction (Curves, Saturation)")]
public class ColorCorrectionCurves : PostEffectsBase
{
    [Token(Token = "0x2000032")]
    public enum ColorCorrectionMode
    {
        [Token(Token = "0x4000162")]
        Simple,

        [Token(Token = "0x4000163")]
        Advanced,
    }

    [Token(Token = "0x4000148")]
    [FieldOffset(Offset = "0x30")]
    public AnimationCurve redChannel;

    [Token(Token = "0x4000149")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve greenChannel;

    [Token(Token = "0x400014A")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve blueChannel;

    [Token(Token = "0x400014B")]
    [FieldOffset(Offset = "0x48")]
    public bool useDepthCorrection;

    [Token(Token = "0x400014C")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve zCurve;

    [Token(Token = "0x400014D")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve depthRedChannel;

    [Token(Token = "0x400014E")]
    [FieldOffset(Offset = "0x60")]
    public AnimationCurve depthGreenChannel;

    [Token(Token = "0x400014F")]
    [FieldOffset(Offset = "0x68")]
    public AnimationCurve depthBlueChannel;

    [Token(Token = "0x4000150")]
    [FieldOffset(Offset = "0x70")]
    private Material ccMaterial;

    [Token(Token = "0x4000151")]
    [FieldOffset(Offset = "0x78")]
    private Material ccDepthMaterial;

    [Token(Token = "0x4000152")]
    [FieldOffset(Offset = "0x80")]
    private Material selectiveCcMaterial;

    [Token(Token = "0x4000153")]
    [FieldOffset(Offset = "0x88")]
    private Texture2D rgbChannelTex;

    [Token(Token = "0x4000154")]
    [FieldOffset(Offset = "0x90")]
    private Texture2D rgbDepthChannelTex;

    [Token(Token = "0x4000155")]
    [FieldOffset(Offset = "0x98")]
    private Texture2D zCurveTex;

    [Token(Token = "0x4000156")]
    [FieldOffset(Offset = "0xA0")]
    public float saturation;

    [Token(Token = "0x4000157")]
    [FieldOffset(Offset = "0xA4")]
    public bool selectiveCc;

    [Token(Token = "0x4000158")]
    [FieldOffset(Offset = "0xA8")]
    public Color selectiveFromColor;

    [Token(Token = "0x4000159")]
    [FieldOffset(Offset = "0xB8")]
    public Color selectiveToColor;

    [Token(Token = "0x400015A")]
    [FieldOffset(Offset = "0xC8")]
    public ColorCorrectionMode mode;

    [Token(Token = "0x400015B")]
    [FieldOffset(Offset = "0xCC")]
    public bool updateTextures;

    [Token(Token = "0x400015C")]
    [FieldOffset(Offset = "0xD0")]
    public Shader colorCorrectionCurvesShader;

    [Token(Token = "0x400015D")]
    [FieldOffset(Offset = "0xD8")]
    public Shader simpleColorCorrectionCurvesShader;

    [Token(Token = "0x400015E")]
    [FieldOffset(Offset = "0xE0")]
    public Shader colorCorrectionSelectiveShader;

    [Token(Token = "0x400015F")]
    [FieldOffset(Offset = "0xE8")]
    private bool updateTexturesOnStartup;

    [Token(Token = "0x4000160")]
    [FieldOffset(Offset = "0xF0")]
    private new SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x60000BB")]
    [Address(RVA = "0x6D9A40", Offset = "0x6D8440", VA = "0x1806D9A40")]
    private new void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BB token=0x60000BB RVA=0x6D9A40");
    }

    [Token(Token = "0x60000BC")]
    [Address(RVA = "0x6D9B50", Offset = "0x6D8550", VA = "0x1806D9B50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BC token=0x60000BC RVA=0x6D9B50");
    }

    [Token(Token = "0x60000BD")]
    [Address(RVA = "0x6D9BF0", Offset = "0x6D85F0", VA = "0x1806D9BF0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BD token=0x60000BD RVA=0x6D9BF0");
    }

    [Token(Token = "0x60000BE")]
    [Address(RVA = "0x6DA2F0", Offset = "0x6D8CF0", VA = "0x1806DA2F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BE token=0x60000BE RVA=0x6DA2F0");
    }

    [Token(Token = "0x60000BF")]
    [Address(RVA = "0x6DA610", Offset = "0x6D9010", VA = "0x1806DA610")]
    public void UpdateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BF token=0x60000BF RVA=0x6DA610");
    }

    [Token(Token = "0x60000C0")]
    [Address(RVA = "0x6DAD80", Offset = "0x6D9780", VA = "0x1806DAD80")]
    private void UpdateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C0 token=0x60000C0 RVA=0x6DAD80");
    }

    [Token(Token = "0x60000C1")]
    [Address(RVA = "0x6DAD90", Offset = "0x6D9790", VA = "0x1806DAD90")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C1 token=0x60000C1 RVA=0x6DAD90");
    }

    [Token(Token = "0x60000C2")]
    [Address(RVA = "0x6DB310", Offset = "0x6D9D10", VA = "0x1806DB310")]
    public ColorCorrectionCurves()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C2 token=0x60000C2 RVA=0x6DB310");
    }
}
