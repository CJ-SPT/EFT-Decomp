// NATIVE-BACKED GAME SOURCE. Digital Glitch; prior reviewed leaf bodies retained.
// Evidence: evidence/renderstack-digital-glitch-recovery.json; evidence/renderstack-digital-glitch-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DigitalGlitchStructure;

[Token(Token = "0x200009A")]
public class DigitalGlitchIds
{
    [Token(Token = "0x4000496")]
    [FieldOffset(Offset = "0x0")]
    public static readonly int BlurIntensityId = Shader.PropertyToID("_BlurIntensity");

    [Token(Token = "0x4000497")]
    [FieldOffset(Offset = "0x4")]
    public static readonly int BlurProgressId = Shader.PropertyToID("_BlurProgress");

    [Token(Token = "0x4000498")]
    [FieldOffset(Offset = "0x8")]
    public static readonly int BlurStrengthId = Shader.PropertyToID("_BlurStrength");

    [Token(Token = "0x4000499")]
    [FieldOffset(Offset = "0xC")]
    public static readonly int BlurQualityId = Shader.PropertyToID("_BlurQuality");

    [Token(Token = "0x400049A")]
    [FieldOffset(Offset = "0x10")]
    public static readonly int PixelationIntensityId = Shader.PropertyToID("_PixelationIntensity");

    [Token(Token = "0x400049B")]
    [FieldOffset(Offset = "0x14")]
    public static readonly int PixelationProgressId = Shader.PropertyToID("_PixelationProgress");

    [Token(Token = "0x400049C")]
    [FieldOffset(Offset = "0x18")]
    public static readonly int PixelationStrengthId = Shader.PropertyToID("_PixelationStrength");

    [Token(Token = "0x400049D")]
    [FieldOffset(Offset = "0x1C")]
    public static readonly int OverlayIntensityId = Shader.PropertyToID("_OverlayIntensity");

    [Token(Token = "0x400049E")]
    [FieldOffset(Offset = "0x20")]
    public static readonly int OverlayAlphaId = Shader.PropertyToID("_OverlayAlpha");

    [Token(Token = "0x400049F")]
    [FieldOffset(Offset = "0x24")]
    public static readonly int OverlayBackgroundColorId = Shader.PropertyToID("_OverlayBackgroundColor");

    [Token(Token = "0x40004A0")]
    [FieldOffset(Offset = "0x28")]
    public static readonly int OverlayStrengthId = Shader.PropertyToID("_OverlayStrength");

    [Token(Token = "0x40004A1")]
    [FieldOffset(Offset = "0x2C")]
    public static readonly int OverlayProgressId = Shader.PropertyToID("_OverlayProgress");

    [Token(Token = "0x40004A2")]
    [FieldOffset(Offset = "0x30")]
    public static readonly int OverlayAtlasId = Shader.PropertyToID("_OverlayAtlas");

    [Token(Token = "0x40004A3")]
    [FieldOffset(Offset = "0x34")]
    public static readonly int OverlayAtlasEnabledId = Shader.PropertyToID("_OverlayAtlasEnabled");

    [Token(Token = "0x40004A4")]
    [FieldOffset(Offset = "0x38")]
    public static readonly int OverlayAtlasContrastId = Shader.PropertyToID("_OverlayAtlasContrast");

    [Token(Token = "0x40004A5")]
    [FieldOffset(Offset = "0x3C")]
    public static readonly int OverlayAtlasFrameId = Shader.PropertyToID("_OverlayAtlasFrame");

    [Token(Token = "0x40004A6")]
    [FieldOffset(Offset = "0x40")]
    public static readonly int BlurTexId = Shader.PropertyToID("_BlurTex");

    [Token(Token = "0x40004A7")]
    [FieldOffset(Offset = "0x44")]
    public static readonly int SkipBlurId = Shader.PropertyToID("_SkipBlur");

    [Token(Token = "0x40004A8")]
    public const string BLUR_QUALITY_1_KEYWORD = "_BLUR_Q1";

    [Token(Token = "0x40004A9")]
    public const string BLUR_QUALITY_2_KEYWORD = "_BLUR_Q2";

    [Token(Token = "0x40004AA")]
    public const string BLUR_QUALITY_3_KEYWORD = "_BLUR_Q3";

    [Token(Token = "0x40004AB")]
    public const string BLUR_QUALITY_4_KEYWORD = "_BLUR_Q4";

    [Token(Token = "0x40004AC")]
    public const int OVERLAY_ATLAS_COLUMNS = 4;

    [Token(Token = "0x40004AD")]
    public const int OVERLAY_ATLAS_ROWS = 4;

    [Token(Token = "0x40004AE")]
    public const int OVERLAY_ATLAS_FRAME_COUNT = 16;

    [Token(Token = "0x40004AF")]
    public const int PASS_DOWNSAMPLE_4 = 0;

    [Token(Token = "0x40004B0")]
    public const int PASS_QUARTER_KAWASE = 1;

    [Token(Token = "0x40004B1")]
    public const int PASS_COMPOSITE = 2;

    [Token(Token = "0x40004B2")]
    public const int BLUR_DOWNSAMPLE = 4;

    [Token(Token = "0x40004B3")]
    public const float SKIP_BLUR_PIXELATION_BLEND_THRESHOLD = 0.95f;

    [Token(Token = "0x600041F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DigitalGlitchIds()
    {
        // Reimplemented token=0x0600041F; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
    }

    // Original initializer token=0x06000420 nativeRVA=0x4A974A0; field initializers preserve BeforeFieldInit.
}
