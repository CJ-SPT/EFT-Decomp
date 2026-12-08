// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000050")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Rendering/Sun Shafts")]
public class SunShafts : PostEffectsBase
{
    [Token(Token = "0x2000051")]
    public enum SunShaftsResolution
    {
        [Token(Token = "0x400026D")]
        Low,

        [Token(Token = "0x400026E")]
        Normal,

        [Token(Token = "0x400026F")]
        High,
    }

    [Token(Token = "0x2000052")]
    public enum ShaftsScreenBlendMode
    {
        [Token(Token = "0x4000271")]
        Screen,

        [Token(Token = "0x4000272")]
        Add,
    }

    [Token(Token = "0x4000258")]
    [FieldOffset(Offset = "0x30")]
    public SunShaftsResolution resolution;

    [Token(Token = "0x4000259")]
    [FieldOffset(Offset = "0x34")]
    public ShaftsScreenBlendMode screenBlendMode;

    [Token(Token = "0x400025A")]
    [FieldOffset(Offset = "0x38")]
    public Transform sunTransform;

    [Token(Token = "0x400025B")]
    [FieldOffset(Offset = "0x40")]
    public int radialBlurIterations;

    [Token(Token = "0x400025C")]
    [FieldOffset(Offset = "0x44")]
    public Color sunColor;

    [Token(Token = "0x400025D")]
    [FieldOffset(Offset = "0x54")]
    public Color sunThreshold;

    [Token(Token = "0x400025E")]
    [FieldOffset(Offset = "0x64")]
    public float sunShaftBlurRadius;

    [Token(Token = "0x400025F")]
    [FieldOffset(Offset = "0x68")]
    public float sunShaftIntensity;

    [Token(Token = "0x4000260")]
    [FieldOffset(Offset = "0x6C")]
    public float maxRadius;

    [Token(Token = "0x4000261")]
    [FieldOffset(Offset = "0x70")]
    public bool useDepthTexture;

    [Token(Token = "0x4000262")]
    [FieldOffset(Offset = "0x78")]
    public Shader sunShaftsShader;

    [Token(Token = "0x4000263")]
    [FieldOffset(Offset = "0x80")]
    private Material sunShaftsMaterial;

    [Token(Token = "0x4000264")]
    [FieldOffset(Offset = "0x88")]
    public Shader simpleClearShader;

    [Token(Token = "0x4000265")]
    [FieldOffset(Offset = "0x90")]
    private Material simpleClearMaterial;

    [Token(Token = "0x4000266")]
    [FieldOffset(Offset = "0x98")]
    public Vector3 SunDirection;

    [Token(Token = "0x4000267")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _blurRadius4;

    [Token(Token = "0x4000268")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _sunPosition;

    [Token(Token = "0x4000269")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _sunThreshold;

    [Token(Token = "0x400026A")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _sunColor;

    [Token(Token = "0x400026B")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _colorBuffer;

    [Token(Token = "0x6000143")]
    [Address(RVA = "0x6EE350", Offset = "0x6ECD50", VA = "0x1806EE350", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000143 token=0x6000143 RVA=0x6EE350");
    }

    [Token(Token = "0x6000144")]
    [Address(RVA = "0x6EE470", Offset = "0x6ECE70", VA = "0x1806EE470")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000144 token=0x6000144 RVA=0x6EE470");
    }

    [Token(Token = "0x6000145")]
    [Address(RVA = "0x6EF400", Offset = "0x6EDE00", VA = "0x1806EF400")]
    public SunShafts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000145 token=0x6000145 RVA=0x6EF400");
    }

    [Token(Token = "0x6000146")]
    [Address(RVA = "0x6EF490", Offset = "0x6EDE90", VA = "0x1806EF490")]
    static SunShafts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000146 token=0x6000146 RVA=0x6EF490");
    }
}
