// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000056")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Color Adjustments/Tonemapping")]
public class Tonemapping : PostEffectsBase
{
    [Token(Token = "0x2000057")]
    public enum TonemapperType
    {
        [Token(Token = "0x4000298")]
        SimpleReinhard,

        [Token(Token = "0x4000299")]
        UserCurve,

        [Token(Token = "0x400029A")]
        Hable,

        [Token(Token = "0x400029B")]
        Photographic,

        [Token(Token = "0x400029C")]
        OptimizedHejiDawson,

        [Token(Token = "0x400029D")]
        AdaptiveReinhard,

        [Token(Token = "0x400029E")]
        AdaptiveReinhardAutoWhite,
    }

    [Token(Token = "0x2000058")]
    public enum AdaptiveTexSize
    {
        [Token(Token = "0x40002A0")]
        Square16 = 0x10,

        [Token(Token = "0x40002A1")]
        Square32 = 0x20,

        [Token(Token = "0x40002A2")]
        Square64 = 0x40,

        [Token(Token = "0x40002A3")]
        Square128 = 0x80,

        [Token(Token = "0x40002A4")]
        Square256 = 0x100,

        [Token(Token = "0x40002A5")]
        Square512 = 0x200,

        [Token(Token = "0x40002A6")]
        Square1024 = 0x400,
    }

    [Token(Token = "0x4000284")]
    [FieldOffset(Offset = "0x30")]
    public TonemapperType type;

    [Token(Token = "0x4000285")]
    [FieldOffset(Offset = "0x34")]
    public AdaptiveTexSize adaptiveTextureSize;

    [Token(Token = "0x4000286")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve remapCurve;

    [Token(Token = "0x4000287")]
    [FieldOffset(Offset = "0x40")]
    private Texture2D curveTex;

    [Token(Token = "0x4000288")]
    [FieldOffset(Offset = "0x48")]
    public float exposureAdjustment;

    [Token(Token = "0x4000289")]
    [FieldOffset(Offset = "0x4C")]
    public float middleGrey;

    [Token(Token = "0x400028A")]
    [FieldOffset(Offset = "0x50")]
    public float white;

    [Token(Token = "0x400028B")]
    [FieldOffset(Offset = "0x54")]
    public float adaptionSpeed;

    [Token(Token = "0x400028C")]
    [FieldOffset(Offset = "0x58")]
    public Shader tonemapper;

    [Token(Token = "0x400028D")]
    [FieldOffset(Offset = "0x60")]
    public bool validRenderTextureFormat;

    [Token(Token = "0x400028E")]
    [FieldOffset(Offset = "0x68")]
    private Material tonemapMaterial;

    [Token(Token = "0x400028F")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture rt;

    [Token(Token = "0x4000290")]
    [FieldOffset(Offset = "0x78")]
    private RenderTextureFormat rtFormat;

    [Token(Token = "0x4000291")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _rangeScale;

    [Token(Token = "0x4000292")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _curve;

    [Token(Token = "0x4000293")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _exposureAdjustment;

    [Token(Token = "0x4000294")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _adaptionSpeed;

    [Token(Token = "0x4000295")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _hdrParams;

    [Token(Token = "0x4000296")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _smallTex;

    [Token(Token = "0x600014B")]
    [Address(RVA = "0x6EFB40", Offset = "0x6EE540", VA = "0x1806EFB40", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014B token=0x600014B RVA=0x6EFB40");
    }

    [Token(Token = "0x600014C")]
    [Address(RVA = "0x6EFE20", Offset = "0x6EE820", VA = "0x1806EFE20")]
    public float UpdateCurve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014C token=0x600014C RVA=0x6EFE20");
    }

    [Token(Token = "0x600014D")]
    [Address(RVA = "0x6F0270", Offset = "0x6EEC70", VA = "0x1806F0270")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014D token=0x600014D RVA=0x6F0270");
    }

    [Token(Token = "0x600014E")]
    [Address(RVA = "0x6F0730", Offset = "0x6EF130", VA = "0x1806F0730")]
    private bool CreateInternalRenderTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014E token=0x600014E RVA=0x6F0730");
    }

    [Token(Token = "0x600014F")]
    [Address(RVA = "0x6F0930", Offset = "0x6EF330", VA = "0x1806F0930")]
    [ImageEffectTransformsToLDR]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014F token=0x600014F RVA=0x6F0930");
    }

    [Token(Token = "0x6000150")]
    [Address(RVA = "0x6F1470", Offset = "0x6EFE70", VA = "0x1806F1470")]
    public Tonemapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000150 token=0x6000150 RVA=0x6F1470");
    }

    [Token(Token = "0x6000151")]
    [Address(RVA = "0x6F1540", Offset = "0x6EFF40", VA = "0x1806F1540")]
    static Tonemapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000151 token=0x6000151 RVA=0x6F1540");
    }
}
