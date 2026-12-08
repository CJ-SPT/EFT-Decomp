// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000038")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Camera/Depth of Field (deprecated)")]
public class DepthOfFieldDeprecated : PostEffectsBase
{
    [Token(Token = "0x2000039")]
    public enum Dof34QualitySetting
    {
        [Token(Token = "0x40001B8")]
        OnlyBackground = 1,

        [Token(Token = "0x40001B9")]
        BackgroundAndForeground,
    }

    [Token(Token = "0x200003A")]
    public enum DofResolution
    {
        [Token(Token = "0x40001BB")]
        High = 2,

        [Token(Token = "0x40001BC")]
        Medium,

        [Token(Token = "0x40001BD")]
        Low,
    }

    [Token(Token = "0x200003B")]
    public enum DofBlurriness
    {
        [Token(Token = "0x40001BF")]
        Low = 1,

        [Token(Token = "0x40001C0")]
        High = 2,

        [Token(Token = "0x40001C1")]
        VeryHigh = 4,
    }

    [Token(Token = "0x200003C")]
    [Flags]
    public enum BokehDestination
    {
        [Token(Token = "0x40001C3")]
        Background = 1,

        [Token(Token = "0x40001C4")]
        Foreground = 2,

        [Token(Token = "0x40001C5")]
        BackgroundAndForeground = Background | Foreground,
    }

    [Token(Token = "0x400018C")]
    [FieldOffset(Offset = "0x0")]
    private static int SMOOTH_DOWNSAMPLE_PASS;

    [Token(Token = "0x400018D")]
    [FieldOffset(Offset = "0x4")]
    private static float BOKEH_EXTRA_BLUR;

    [Token(Token = "0x400018E")]
    [FieldOffset(Offset = "0x30")]
    public Dof34QualitySetting quality;

    [Token(Token = "0x400018F")]
    [FieldOffset(Offset = "0x34")]
    public DofResolution resolution;

    [Token(Token = "0x4000190")]
    [FieldOffset(Offset = "0x38")]
    public bool simpleTweakMode;

    [Token(Token = "0x4000191")]
    [FieldOffset(Offset = "0x3C")]
    public float focalPoint;

    [Token(Token = "0x4000192")]
    [FieldOffset(Offset = "0x40")]
    public float smoothness;

    [Token(Token = "0x4000193")]
    [FieldOffset(Offset = "0x44")]
    public float focalZDistance;

    [Token(Token = "0x4000194")]
    [FieldOffset(Offset = "0x48")]
    public float focalZStartCurve;

    [Token(Token = "0x4000195")]
    [FieldOffset(Offset = "0x4C")]
    public float focalZEndCurve;

    [Token(Token = "0x4000196")]
    [FieldOffset(Offset = "0x50")]
    private float focalStartCurve;

    [Token(Token = "0x4000197")]
    [FieldOffset(Offset = "0x54")]
    private float focalEndCurve;

    [Token(Token = "0x4000198")]
    [FieldOffset(Offset = "0x58")]
    private float focalDistance01;

    [Token(Token = "0x4000199")]
    [FieldOffset(Offset = "0x60")]
    public Transform objectFocus;

    [Token(Token = "0x400019A")]
    [FieldOffset(Offset = "0x68")]
    public float focalSize;

    [Token(Token = "0x400019B")]
    [FieldOffset(Offset = "0x6C")]
    public DofBlurriness bluriness;

    [Token(Token = "0x400019C")]
    [FieldOffset(Offset = "0x70")]
    public float maxBlurSpread;

    [Token(Token = "0x400019D")]
    [FieldOffset(Offset = "0x74")]
    public float foregroundBlurExtrude;

    [Token(Token = "0x400019E")]
    [FieldOffset(Offset = "0x78")]
    public Shader dofBlurShader;

    [Token(Token = "0x400019F")]
    [FieldOffset(Offset = "0x80")]
    private Material dofBlurMaterial;

    [Token(Token = "0x40001A0")]
    [FieldOffset(Offset = "0x88")]
    public Shader dofShader;

    [Token(Token = "0x40001A1")]
    [FieldOffset(Offset = "0x90")]
    private Material dofMaterial;

    [Token(Token = "0x40001A2")]
    [FieldOffset(Offset = "0x98")]
    public bool visualize;

    [Token(Token = "0x40001A3")]
    [FieldOffset(Offset = "0x9C")]
    public BokehDestination bokehDestination;

    [Token(Token = "0x40001A4")]
    [FieldOffset(Offset = "0xA0")]
    private float widthOverHeight;

    [Token(Token = "0x40001A5")]
    [FieldOffset(Offset = "0xA4")]
    private float oneOverBaseSize;

    [Token(Token = "0x40001A6")]
    [FieldOffset(Offset = "0xA8")]
    public bool bokeh;

    [Token(Token = "0x40001A7")]
    [FieldOffset(Offset = "0xA9")]
    public bool bokehSupport;

    [Token(Token = "0x40001A8")]
    [FieldOffset(Offset = "0xB0")]
    public Shader bokehShader;

    [Token(Token = "0x40001A9")]
    [FieldOffset(Offset = "0xB8")]
    public Texture2D bokehTexture;

    [Token(Token = "0x40001AA")]
    [FieldOffset(Offset = "0xC0")]
    public float bokehScale;

    [Token(Token = "0x40001AB")]
    [FieldOffset(Offset = "0xC4")]
    public float bokehIntensity;

    [Token(Token = "0x40001AC")]
    [FieldOffset(Offset = "0xC8")]
    public float bokehThresholdContrast;

    [Token(Token = "0x40001AD")]
    [FieldOffset(Offset = "0xCC")]
    public float bokehThresholdLuminance;

    [Token(Token = "0x40001AE")]
    [FieldOffset(Offset = "0xD0")]
    public int bokehDownsample;

    [Token(Token = "0x40001AF")]
    [FieldOffset(Offset = "0xD8")]
    private Material bokehMaterial;

    [Token(Token = "0x40001B0")]
    [FieldOffset(Offset = "0xE0")]
    private Camera _camera;

    [Token(Token = "0x40001B1")]
    [FieldOffset(Offset = "0xE8")]
    private RenderTexture foregroundTexture;

    [Token(Token = "0x40001B2")]
    [FieldOffset(Offset = "0xF0")]
    private RenderTexture mediumRezWorkTexture;

    [Token(Token = "0x40001B3")]
    [FieldOffset(Offset = "0xF8")]
    private RenderTexture finalDefocus;

    [Token(Token = "0x40001B4")]
    [FieldOffset(Offset = "0x100")]
    private RenderTexture lowRezWorkTexture;

    [Token(Token = "0x40001B5")]
    [FieldOffset(Offset = "0x108")]
    private RenderTexture bokehSource;

    [Token(Token = "0x40001B6")]
    [FieldOffset(Offset = "0x110")]
    private RenderTexture bokehSource2;

    [Token(Token = "0x60000DF")]
    [Address(RVA = "0x6DF620", Offset = "0x6DE020", VA = "0x1806DF620")]
    private void CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DF token=0x60000DF RVA=0x6DF620");
    }

    [Token(Token = "0x60000E0")]
    [Address(RVA = "0x6DF850", Offset = "0x6DE250", VA = "0x1806DF850", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E0 token=0x60000E0 RVA=0x6DF850");
    }

    [Token(Token = "0x60000E1")]
    [Address(RVA = "0x6DFA90", Offset = "0x6DE490", VA = "0x1806DFA90")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E1 token=0x60000E1 RVA=0x6DFA90");
    }

    [Token(Token = "0x60000E2")]
    [Address(RVA = "0x6DFAA0", Offset = "0x6DE4A0", VA = "0x1806DFAA0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E2 token=0x60000E2 RVA=0x6DFAA0");
    }

    [Token(Token = "0x60000E3")]
    [Address(RVA = "0x6DFBE0", Offset = "0x6DE5E0", VA = "0x1806DFBE0")]
    private float FocalDistance01(float worldDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E3 token=0x60000E3 RVA=0x6DFBE0");
    }

    [Token(Token = "0x60000E4")]
    [Address(RVA = "0x6DFFD0", Offset = "0x6DE9D0", VA = "0x1806DFFD0")]
    private int GetDividerBasedOnQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E4 token=0x60000E4 RVA=0x6DFFD0");
    }

    [Token(Token = "0x60000E5")]
    [Address(RVA = "0x6DFFF0", Offset = "0x6DE9F0", VA = "0x1806DFFF0")]
    private int GetLowResolutionDividerBasedOnQuality(int baseDivider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E5 token=0x60000E5 RVA=0x6DFFF0");
    }

    [Token(Token = "0x60000E6")]
    [Address(RVA = "0x6E0010", Offset = "0x6DEA10", VA = "0x1806E0010")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E6 token=0x60000E6 RVA=0x6E0010");
    }

    [Token(Token = "0x60000E7")]
    [Address(RVA = "0x6E0D30", Offset = "0x6DF730", VA = "0x1806E0D30")]
    private void Blur(RenderTexture from, RenderTexture to, DofBlurriness iterations, int blurPass, float spread)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E7 token=0x60000E7 RVA=0x6E0D30");
    }

    [Token(Token = "0x60000E8")]
    [Address(RVA = "0x6E0FE0", Offset = "0x6DF9E0", VA = "0x1806E0FE0")]
    private void BlurFg(RenderTexture from, RenderTexture to, DofBlurriness iterations, int blurPass, float spread)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E8 token=0x60000E8 RVA=0x6E0FE0");
    }

    [Token(Token = "0x60000E9")]
    [Address(RVA = "0x6E12C0", Offset = "0x6DFCC0", VA = "0x1806E12C0")]
    private void BlurHex(RenderTexture from, RenderTexture to, int blurPass, float spread, RenderTexture tmp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E9 token=0x60000E9 RVA=0x6E12C0");
    }

    [Token(Token = "0x60000EA")]
    [Address(RVA = "0x6E14E0", Offset = "0x6DFEE0", VA = "0x1806E14E0")]
    private void Downsample(RenderTexture from, RenderTexture to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EA token=0x60000EA RVA=0x6E14E0");
    }

    [Token(Token = "0x60000EB")]
    [Address(RVA = "0x6E1640", Offset = "0x6E0040", VA = "0x1806E1640")]
    private void AddBokeh(RenderTexture bokehInfo, RenderTexture tempTex, RenderTexture finalTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EB token=0x60000EB RVA=0x6E1640");
    }

    [Token(Token = "0x60000EC")]
    [Address(RVA = "0x6E1DD0", Offset = "0x6E07D0", VA = "0x1806E1DD0")]
    private void ReleaseTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EC token=0x60000EC RVA=0x6E1DD0");
    }

    [Token(Token = "0x60000ED")]
    [Address(RVA = "0x6E24D0", Offset = "0x6E0ED0", VA = "0x1806E24D0")]
    private void AllocateTextures(bool blurForeground, RenderTexture source, int divider, int lowTexDivider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000ED token=0x60000ED RVA=0x6E24D0");
    }

    [Token(Token = "0x60000EE")]
    [Address(RVA = "0x6E2F00", Offset = "0x6E1900", VA = "0x1806E2F00")]
    public DepthOfFieldDeprecated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EE token=0x60000EE RVA=0x6E2F00");
    }

    [Token(Token = "0x60000EF")]
    [Address(RVA = "0x6E3000", Offset = "0x6E1A00", VA = "0x1806E3000")]
    static DepthOfFieldDeprecated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EF token=0x60000EF RVA=0x6E3000");
    }
}
