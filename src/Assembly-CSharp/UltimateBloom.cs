// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BSG.CameraEffects;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000A85")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class UltimateBloom : MonoBehaviour
{
    [Token(Token = "0x2000A86")]
    public enum BloomQualityPreset
    {
        [Token(Token = "0x4003FB4")]
        Optimized,

        [Token(Token = "0x4003FB5")]
        Standard,

        [Token(Token = "0x4003FB6")]
        HighVisuals,

        [Token(Token = "0x4003FB7")]
        Custom,
    }

    [Token(Token = "0x2000A87")]
    public enum BloomSamplingQuality
    {
        [Token(Token = "0x4003FB9")]
        VerySmallKernel,

        [Token(Token = "0x4003FBA")]
        SmallKernel,

        [Token(Token = "0x4003FBB")]
        MediumKernel,

        [Token(Token = "0x4003FBC")]
        LargeKernel,

        [Token(Token = "0x4003FBD")]
        LargerKernel,

        [Token(Token = "0x4003FBE")]
        VeryLargeKernel,
    }

    [Token(Token = "0x2000A88")]
    public enum BloomScreenBlendMode
    {
        [Token(Token = "0x4003FC0")]
        Screen,

        [Token(Token = "0x4003FC1")]
        Add,
    }

    [Token(Token = "0x2000A89")]
    public enum HDRBloomMode
    {
        [Token(Token = "0x4003FC3")]
        Auto,

        [Token(Token = "0x4003FC4")]
        On,

        [Token(Token = "0x4003FC5")]
        Off,
    }

    [Token(Token = "0x2000A8A")]
    public enum BlurSampleCount
    {
        [Token(Token = "0x4003FC7")]
        Nine,

        [Token(Token = "0x4003FC8")]
        Seventeen,

        [Token(Token = "0x4003FC9")]
        Thirteen,

        [Token(Token = "0x4003FCA")]
        TwentyThree,

        [Token(Token = "0x4003FCB")]
        TwentySeven,

        [Token(Token = "0x4003FCC")]
        ThrirtyOne,

        [Token(Token = "0x4003FCD")]
        NineCurve,

        [Token(Token = "0x4003FCE")]
        FourSimple,
    }

    [Token(Token = "0x2000A8B")]
    public enum FlareRendering
    {
        [Token(Token = "0x4003FD0")]
        Sharp,

        [Token(Token = "0x4003FD1")]
        Blurred,

        [Token(Token = "0x4003FD2")]
        MoreBlurred,
    }

    [Token(Token = "0x2000A8C")]
    public enum SimpleSampleCount
    {
        [Token(Token = "0x4003FD4")]
        Four,

        [Token(Token = "0x4003FD5")]
        Nine,

        [Token(Token = "0x4003FD6")]
        FourCurve,

        [Token(Token = "0x4003FD7")]
        ThirteenTemporal,

        [Token(Token = "0x4003FD8")]
        ThirteenTemporalCurve,
    }

    [Token(Token = "0x2000A8D")]
    public enum FlareType
    {
        [Token(Token = "0x4003FDA")]
        Single,

        [Token(Token = "0x4003FDB")]
        Double,
    }

    [Token(Token = "0x2000A8E")]
    public enum BloomIntensityManagement
    {
        [Token(Token = "0x4003FDD")]
        FilmicCurve,

        [Token(Token = "0x4003FDE")]
        Threshold,
    }

    [Token(Token = "0x2000A8F")]
    private enum FlareStripeType
    {
        [Token(Token = "0x4003FE0")]
        Anamorphic,

        [Token(Token = "0x4003FE1")]
        Star,

        [Token(Token = "0x4003FE2")]
        DiagonalUpright,

        [Token(Token = "0x4003FE3")]
        DiagonalUpleft,
    }

    [Token(Token = "0x2000A90")]
    public enum AnamorphicDirection
    {
        [Token(Token = "0x4003FE5")]
        Horizontal,

        [Token(Token = "0x4003FE6")]
        Vertical,
    }

    [Token(Token = "0x2000A91")]
    public enum BokehFlareQuality
    {
        [Token(Token = "0x4003FE8")]
        Low,

        [Token(Token = "0x4003FE9")]
        Medium,

        [Token(Token = "0x4003FEA")]
        High,

        [Token(Token = "0x4003FEB")]
        VeryHigh,
    }

    [Token(Token = "0x2000A92")]
    public enum BlendMode
    {
        [Token(Token = "0x4003FED")]
        ADD,

        [Token(Token = "0x4003FEE")]
        SCREEN,
    }

    [Token(Token = "0x2000A93")]
    public enum SamplingMode
    {
        [Token(Token = "0x4003FF0")]
        Fixed,

        [Token(Token = "0x4003FF1")]
        HeightRelative,
    }

    [Token(Token = "0x2000A94")]
    public enum FlareBlurQuality
    {
        [Token(Token = "0x4003FF3")]
        Fast,

        [Token(Token = "0x4003FF4")]
        Normal,

        [Token(Token = "0x4003FF5")]
        High,
    }

    [Token(Token = "0x2000A95")]
    public enum FlarePresets
    {
        [Token(Token = "0x4003FF7")]
        ChoosePreset,

        [Token(Token = "0x4003FF8")]
        GhostFast,

        [Token(Token = "0x4003FF9")]
        Ghost1,

        [Token(Token = "0x4003FFA")]
        Ghost2,

        [Token(Token = "0x4003FFB")]
        Ghost3,

        [Token(Token = "0x4003FFC")]
        Bokeh1,

        [Token(Token = "0x4003FFD")]
        Bokeh2,

        [Token(Token = "0x4003FFE")]
        Bokeh3,
    }

    [Token(Token = "0x2000A96")]
    private delegate void BlurFunction(
        RenderTexture source,
        RenderTexture destination,
        float horizontalBlur,
        float verticalBlur,
        RenderTexture additiveTexture,
        BlurSampleCount sampleCount,
        Color tint,
        float intensity
    );

    [Token(Token = "0x4003F20")]
    [FieldOffset(Offset = "0x20")]
    public float m_SamplingMinHeight;

    [Token(Token = "0x4003F21")]
    [FieldOffset(Offset = "0x28")]
    public float[] m_ResSamplingPixelCount;

    [Token(Token = "0x4003F22")]
    [FieldOffset(Offset = "0x30")]
    public SamplingMode m_SamplingMode;

    [Token(Token = "0x4003F23")]
    [FieldOffset(Offset = "0x34")]
    public BlendMode m_BlendMode;

    [Token(Token = "0x4003F24")]
    [FieldOffset(Offset = "0x38")]
    public float m_ScreenMaxIntensity;

    [Token(Token = "0x4003F25")]
    [FieldOffset(Offset = "0x3C")]
    public BloomQualityPreset m_QualityPreset;

    [Token(Token = "0x4003F26")]
    [FieldOffset(Offset = "0x40")]
    public HDRBloomMode m_HDR;

    [Token(Token = "0x4003F27")]
    [FieldOffset(Offset = "0x44")]
    public BloomScreenBlendMode m_ScreenBlendMode;

    [Token(Token = "0x4003F28")]
    [FieldOffset(Offset = "0x48")]
    public float m_BloomIntensity;

    [Token(Token = "0x4003F29")]
    [FieldOffset(Offset = "0x4C")]
    public float m_BloomThreshhold;

    [Token(Token = "0x4003F2A")]
    [FieldOffset(Offset = "0x50")]
    public Color m_BloomThreshholdColor;

    [Token(Token = "0x4003F2B")]
    [FieldOffset(Offset = "0x60")]
    public int m_DownscaleCount;

    [Token(Token = "0x4003F2C")]
    [FieldOffset(Offset = "0x64")]
    public BloomIntensityManagement m_IntensityManagement;

    [Token(Token = "0x4003F2D")]
    [FieldOffset(Offset = "0x68")]
    public float[] m_BloomIntensities;

    [Token(Token = "0x4003F2E")]
    [FieldOffset(Offset = "0x70")]
    public Color[] m_BloomColors;

    [Token(Token = "0x4003F2F")]
    [FieldOffset(Offset = "0x78")]
    public bool[] m_BloomUsages;

    [Token(Token = "0x4003F30")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    public DeluxeFilmicCurve m_BloomCurve;

    [Token(Token = "0x4003F31")]
    [FieldOffset(Offset = "0x88")]
    private int m_LastDownscaleCount;

    [Token(Token = "0x4003F32")]
    [FieldOffset(Offset = "0x8C")]
    public bool useTriangleBlit;

    [Token(Token = "0x4003F33")]
    [FieldOffset(Offset = "0x90")]
    private CommandBuffer _cmdBuf;

    [Token(Token = "0x4003F34")]
    [FieldOffset(Offset = "0x98")]
    private List<RenderTexture> _tempTextures;

    [Token(Token = "0x4003F35")]
    [FieldOffset(Offset = "0xA0")]
    private List<MaterialPropertyBlock> _samplingProps;

    [Token(Token = "0x4003F36")]
    [FieldOffset(Offset = "0xA8")]
    private int _currentSamplingProp;

    [Token(Token = "0x4003F37")]
    [FieldOffset(Offset = "0xB0")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4003F38")]
    [FieldOffset(Offset = "0xB8")]
    public bool m_UseLensFlare;

    [Token(Token = "0x4003F39")]
    [FieldOffset(Offset = "0xBC")]
    public float m_FlareTreshold;

    [Token(Token = "0x4003F3A")]
    [FieldOffset(Offset = "0xC0")]
    public float m_FlareIntensity;

    [Token(Token = "0x4003F3B")]
    [FieldOffset(Offset = "0xC4")]
    public Color m_FlareTint0;

    [Token(Token = "0x4003F3C")]
    [FieldOffset(Offset = "0xD4")]
    public Color m_FlareTint1;

    [Token(Token = "0x4003F3D")]
    [FieldOffset(Offset = "0xE4")]
    public Color m_FlareTint2;

    [Token(Token = "0x4003F3E")]
    [FieldOffset(Offset = "0xF4")]
    public Color m_FlareTint3;

    [Token(Token = "0x4003F3F")]
    [FieldOffset(Offset = "0x104")]
    public Color m_FlareTint4;

    [Token(Token = "0x4003F40")]
    [FieldOffset(Offset = "0x114")]
    public Color m_FlareTint5;

    [Token(Token = "0x4003F41")]
    [FieldOffset(Offset = "0x124")]
    public Color m_FlareTint6;

    [Token(Token = "0x4003F42")]
    [FieldOffset(Offset = "0x134")]
    public Color m_FlareTint7;

    [Token(Token = "0x4003F43")]
    [FieldOffset(Offset = "0x144")]
    public float m_FlareGlobalScale;

    [Token(Token = "0x4003F44")]
    [FieldOffset(Offset = "0x148")]
    public Vector4 m_FlareScales;

    [Token(Token = "0x4003F45")]
    [FieldOffset(Offset = "0x158")]
    public Vector4 m_FlareScalesNear;

    [Token(Token = "0x4003F46")]
    [FieldOffset(Offset = "0x168")]
    public Texture2D m_FlareMask;

    [Token(Token = "0x4003F47")]
    [FieldOffset(Offset = "0x170")]
    public FlareRendering m_FlareRendering;

    [Token(Token = "0x4003F48")]
    [FieldOffset(Offset = "0x174")]
    public FlareType m_FlareType;

    [Token(Token = "0x4003F49")]
    [FieldOffset(Offset = "0x178")]
    public Texture2D m_FlareShape;

    [Token(Token = "0x4003F4A")]
    [FieldOffset(Offset = "0x180")]
    public FlareBlurQuality m_FlareBlurQuality;

    [Token(Token = "0x4003F4B")]
    [FieldOffset(Offset = "0x188")]
    private BokehRenderer m_FlareSpriteRenderer;

    [Token(Token = "0x4003F4C")]
    [FieldOffset(Offset = "0x190")]
    private Mesh[] m_BokehMeshes;

    [Token(Token = "0x4003F4D")]
    [FieldOffset(Offset = "0x198")]
    public bool m_UseBokehFlare;

    [Token(Token = "0x4003F4E")]
    [FieldOffset(Offset = "0x19C")]
    public float m_BokehScale;

    [Token(Token = "0x4003F4F")]
    [FieldOffset(Offset = "0x1A0")]
    public BokehFlareQuality m_BokehFlareQuality;

    [Token(Token = "0x4003F50")]
    [FieldOffset(Offset = "0x1A4")]
    public bool m_UseAnamorphicFlare;

    [Token(Token = "0x4003F51")]
    [FieldOffset(Offset = "0x1A8")]
    public float m_AnamorphicFlareTreshold;

    [Token(Token = "0x4003F52")]
    [FieldOffset(Offset = "0x1AC")]
    public float m_AnamorphicFlareIntensity;

    [Token(Token = "0x4003F53")]
    [FieldOffset(Offset = "0x1B0")]
    public int m_AnamorphicDownscaleCount;

    [Token(Token = "0x4003F54")]
    [FieldOffset(Offset = "0x1B4")]
    public int m_AnamorphicBlurPass;

    [Token(Token = "0x4003F55")]
    [FieldOffset(Offset = "0x1B8")]
    private int m_LastAnamorphicDownscaleCount;

    [Token(Token = "0x4003F56")]
    [FieldOffset(Offset = "0x1C0")]
    private RenderTexture[] m_AnamorphicUpscales;

    [Token(Token = "0x4003F57")]
    [FieldOffset(Offset = "0x1C8")]
    public float[] m_AnamorphicBloomIntensities;

    [Token(Token = "0x4003F58")]
    [FieldOffset(Offset = "0x1D0")]
    public Color[] m_AnamorphicBloomColors;

    [Token(Token = "0x4003F59")]
    [FieldOffset(Offset = "0x1D8")]
    public bool[] m_AnamorphicBloomUsages;

    [Token(Token = "0x4003F5A")]
    [FieldOffset(Offset = "0x1E0")]
    public bool m_AnamorphicSmallVerticalBlur;

    [Token(Token = "0x4003F5B")]
    [FieldOffset(Offset = "0x1E4")]
    public AnamorphicDirection m_AnamorphicDirection;

    [Token(Token = "0x4003F5C")]
    [FieldOffset(Offset = "0x1E8")]
    public float m_AnamorphicScale;

    [Token(Token = "0x4003F5D")]
    [FieldOffset(Offset = "0x1EC")]
    public bool m_UseStarFlare;

    [Token(Token = "0x4003F5E")]
    [FieldOffset(Offset = "0x1F0")]
    public float m_StarFlareTreshol;

    [Token(Token = "0x4003F5F")]
    [FieldOffset(Offset = "0x1F4")]
    public float m_StarFlareIntensity;

    [Token(Token = "0x4003F60")]
    [FieldOffset(Offset = "0x1F8")]
    public float m_StarScale;

    [Token(Token = "0x4003F61")]
    [FieldOffset(Offset = "0x1FC")]
    public int m_StarDownscaleCount;

    [Token(Token = "0x4003F62")]
    [FieldOffset(Offset = "0x200")]
    public int m_StarBlurPass;

    [Token(Token = "0x4003F63")]
    [FieldOffset(Offset = "0x204")]
    private int m_LastStarDownscaleCount;

    [Token(Token = "0x4003F64")]
    [FieldOffset(Offset = "0x208")]
    private RenderTexture[] m_StarUpscales;

    [Token(Token = "0x4003F65")]
    [FieldOffset(Offset = "0x210")]
    public float[] m_StarBloomIntensities;

    [Token(Token = "0x4003F66")]
    [FieldOffset(Offset = "0x218")]
    public Color[] m_StarBloomColors;

    [Token(Token = "0x4003F67")]
    [FieldOffset(Offset = "0x220")]
    public bool[] m_StarBloomUsages;

    [Token(Token = "0x4003F68")]
    [FieldOffset(Offset = "0x228")]
    public bool m_UseLensDust;

    [Token(Token = "0x4003F69")]
    [FieldOffset(Offset = "0x22C")]
    public float m_DustIntensity;

    [Token(Token = "0x4003F6A")]
    [FieldOffset(Offset = "0x230")]
    public Texture2D m_DustTexture;

    [Token(Token = "0x4003F6B")]
    [FieldOffset(Offset = "0x238")]
    public float m_DirtLightIntensity;

    [Token(Token = "0x4003F6C")]
    [FieldOffset(Offset = "0x23C")]
    public BloomSamplingQuality m_DownsamplingQuality;

    [Token(Token = "0x4003F6D")]
    [FieldOffset(Offset = "0x240")]
    public BloomSamplingQuality m_UpsamplingQuality;

    [Token(Token = "0x4003F6E")]
    [FieldOffset(Offset = "0x244")]
    public bool m_TemporalStableDownsampling;

    [Token(Token = "0x4003F6F")]
    [FieldOffset(Offset = "0x245")]
    public bool m_InvertImage;

    [Token(Token = "0x4003F70")]
    [FieldOffset(Offset = "0x248")]
    private Material m_FlareMaterial;

    [Token(Token = "0x4003F71")]
    [FieldOffset(Offset = "0x250")]
    private Shader m_FlareShader;

    [Token(Token = "0x4003F72")]
    [FieldOffset(Offset = "0x258")]
    private Material m_SamplingMaterial;

    [Token(Token = "0x4003F73")]
    [FieldOffset(Offset = "0x260")]
    private Shader m_SamplingShader;

    [Token(Token = "0x4003F74")]
    [FieldOffset(Offset = "0x268")]
    private Material m_CombineMaterial;

    [Token(Token = "0x4003F75")]
    [FieldOffset(Offset = "0x270")]
    private Shader m_CombineShader;

    [Token(Token = "0x4003F76")]
    [FieldOffset(Offset = "0x278")]
    private Material m_BrightpassMaterial;

    [Token(Token = "0x4003F77")]
    [FieldOffset(Offset = "0x280")]
    private Material m_BrightpassWithMaskMaterial;

    [Token(Token = "0x4003F78")]
    [FieldOffset(Offset = "0x288")]
    private Shader m_BrightpassShader;

    [Token(Token = "0x4003F79")]
    [FieldOffset(Offset = "0x290")]
    private Shader m_BrightpassWithMaskShader;

    [Token(Token = "0x4003F7A")]
    [FieldOffset(Offset = "0x298")]
    private Material m_FlareMaskMaterial;

    [Token(Token = "0x4003F7B")]
    [FieldOffset(Offset = "0x2A0")]
    private Shader m_FlareMaskShader;

    [Token(Token = "0x4003F7C")]
    [FieldOffset(Offset = "0x2A8")]
    private Material m_MixerMaterial;

    [Token(Token = "0x4003F7D")]
    [FieldOffset(Offset = "0x2B0")]
    private Shader m_MixerShader;

    [Token(Token = "0x4003F7E")]
    [FieldOffset(Offset = "0x2B8")]
    private Material m_FlareBokehMaterial;

    [Token(Token = "0x4003F7F")]
    [FieldOffset(Offset = "0x2C0")]
    private Shader m_FlareBokehShader;

    [Token(Token = "0x4003F80")]
    [FieldOffset(Offset = "0x2C8")]
    public bool m_DirectDownSample;

    [Token(Token = "0x4003F81")]
    [FieldOffset(Offset = "0x2C9")]
    public bool m_DirectUpsample;

    [Token(Token = "0x4003F82")]
    [FieldOffset(Offset = "0x2CA")]
    public bool m_UiShowBloomScales;

    [Token(Token = "0x4003F83")]
    [FieldOffset(Offset = "0x2CB")]
    public bool m_UiShowAnamorphicBloomScales;

    [Token(Token = "0x4003F84")]
    [FieldOffset(Offset = "0x2CC")]
    public bool m_UiShowStarBloomScales;

    [Token(Token = "0x4003F85")]
    [FieldOffset(Offset = "0x2CD")]
    public bool m_UiShowHeightSampling;

    [Token(Token = "0x4003F86")]
    [FieldOffset(Offset = "0x2CE")]
    public bool m_UiShowBloomSettings;

    [Token(Token = "0x4003F87")]
    [FieldOffset(Offset = "0x2CF")]
    public bool m_UiShowSampling;

    [Token(Token = "0x4003F88")]
    [FieldOffset(Offset = "0x2D0")]
    public bool m_UiShowIntensity;

    [Token(Token = "0x4003F89")]
    [FieldOffset(Offset = "0x2D1")]
    public bool m_UiShowOptimizations;

    [Token(Token = "0x4003F8A")]
    [FieldOffset(Offset = "0x2D2")]
    public bool m_UiShowLensDirt;

    [Token(Token = "0x4003F8B")]
    [FieldOffset(Offset = "0x2D3")]
    public bool m_UiShowLensFlare;

    [Token(Token = "0x4003F8C")]
    [FieldOffset(Offset = "0x2D4")]
    public bool m_UiShowAnamorphic;

    [Token(Token = "0x4003F8D")]
    [FieldOffset(Offset = "0x2D5")]
    public bool m_UiShowStar;

    [Token(Token = "0x4003F8E")]
    [FieldOffset(Offset = "0x2D8")]
    private NightVision _nightVision;

    [Token(Token = "0x4003F8F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _maskTex;

    [Token(Token = "0x4003F90")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _intensity;

    [Token(Token = "0x4003F91")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _flareIntensity;

    [Token(Token = "0x4003F92")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _colorBuffer;

    [Token(Token = "0x4003F93")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _flareTexture;

    [Token(Token = "0x4003F94")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _additiveTexture;

    [Token(Token = "0x4003F95")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _brightTexture;

    [Token(Token = "0x4003F96")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _dirtIntensity;

    [Token(Token = "0x4003F97")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _dirtLightIntensity;

    [Token(Token = "0x4003F98")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _screenMaxIntensity;

    [Token(Token = "0x4003F99")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _flareScales;

    [Token(Token = "0x4003F9A")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _flareScalesNear;

    [Token(Token = "0x4003F9B")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _flareTint0;

    [Token(Token = "0x4003F9C")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _flareTint1;

    [Token(Token = "0x4003F9D")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _flareTint2;

    [Token(Token = "0x4003F9E")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int _flareTint3;

    [Token(Token = "0x4003F9F")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int _flareTint4;

    [Token(Token = "0x4003FA0")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int _flareTint5;

    [Token(Token = "0x4003FA1")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int _flareTint6;

    [Token(Token = "0x4003FA2")]
    [FieldOffset(Offset = "0x4C")]
    private static readonly int _flareTint7;

    [Token(Token = "0x4003FA3")]
    [FieldOffset(Offset = "0x50")]
    private static readonly int _curveExposure;

    [Token(Token = "0x4003FA4")]
    [FieldOffset(Offset = "0x54")]
    private static readonly int _k;

    [Token(Token = "0x4003FA5")]
    [FieldOffset(Offset = "0x58")]
    private static readonly int _crossover;

    [Token(Token = "0x4003FA6")]
    [FieldOffset(Offset = "0x5C")]
    private static readonly int _toe;

    [Token(Token = "0x4003FA7")]
    [FieldOffset(Offset = "0x60")]
    private static readonly int _shoulder;

    [Token(Token = "0x4003FA8")]
    [FieldOffset(Offset = "0x64")]
    private static readonly int _maxValue;

    [Token(Token = "0x4003FA9")]
    [FieldOffset(Offset = "0x68")]
    private static readonly int _threshhold;

    [Token(Token = "0x4003FAA")]
    [FieldOffset(Offset = "0x6C")]
    private static readonly int _offsetInfos;

    [Token(Token = "0x4003FAB")]
    [FieldOffset(Offset = "0x70")]
    private static readonly int _tint;

    [Token(Token = "0x4003FAC")]
    [FieldOffset(Offset = "0x74")]
    private static readonly int _intensity0;

    [Token(Token = "0x4003FAD")]
    [FieldOffset(Offset = "0x78")]
    private static readonly int _intensity1;

    [Token(Token = "0x4003FAE")]
    [FieldOffset(Offset = "0x2E0")]
    private RenderTexture[] m_DownSamples;

    [Token(Token = "0x4003FAF")]
    [FieldOffset(Offset = "0x2E8")]
    private RenderTexture[] m_UpSamples;

    [Token(Token = "0x4003FB0")]
    [FieldOffset(Offset = "0x2F0")]
    private RenderTextureFormat m_Format;

    [Token(Token = "0x4003FB1")]
    [FieldOffset(Offset = "0x2F8")]
    private bool[] m_BufferUsage;

    [Token(Token = "0x4003FB2")]
    [FieldOffset(Offset = "0x300")]
    private RenderTexture m_LastBloomUpsample;

    [Token(Token = "0x17000BC2")]
    private bool IsNightVisionOn
    {
        [Token(Token = "0x6004AB8")]
        [Address(RVA = "0x1DFC180", Offset = "0x1DFAB80", VA = "0x181DFC180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AB8 token=0x6004AB8 RVA=0x1DFC180"); }
    }

    [Token(Token = "0x6004AB6")]
    [Address(RVA = "0x1DFBFC0", Offset = "0x1DFA9C0", VA = "0x181DFBFC0")]
    private MaterialPropertyBlock GetSamplingProp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AB6 token=0x6004AB6 RVA=0x1DFBFC0");
    }

    [Token(Token = "0x6004AB7")]
    [Address(RVA = "0x1DFC170", Offset = "0x1DFAB70", VA = "0x181DFC170")]
    private void ResetSamplingPropsPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AB7 token=0x6004AB7 RVA=0x1DFC170");
    }

    [Token(Token = "0x6004AB9")]
    [Address(RVA = "0x1DFC280", Offset = "0x1DFAC80", VA = "0x181DFC280")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AB9 token=0x6004AB9 RVA=0x1DFC280");
    }

    [Token(Token = "0x6004ABA")]
    [Address(RVA = "0x1DFC330", Offset = "0x1DFAD30", VA = "0x181DFC330")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ABA token=0x6004ABA RVA=0x1DFC330");
    }

    [Token(Token = "0x6004ABB")]
    [Address(RVA = "0x1DFC3D0", Offset = "0x1DFADD0", VA = "0x181DFC3D0")]
    private void DestroyMaterial(Material mat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ABB token=0x6004ABB RVA=0x1DFC3D0");
    }

    [Token(Token = "0x6004ABC")]
    [Address(RVA = "0x1DFC4F0", Offset = "0x1DFAEF0", VA = "0x181DFC4F0")]
    private void LoadShader(ref Material material, ref Shader shader, string shaderPath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ABC token=0x6004ABC RVA=0x1DFC4F0");
    }

    [Token(Token = "0x6004ABD")]
    [Address(RVA = "0x1DFC8C0", Offset = "0x1DFB2C0", VA = "0x181DFC8C0")]
    public void CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ABD token=0x6004ABD RVA=0x1DFC8C0");
    }

    [Token(Token = "0x6004ABE")]
    [Address(RVA = "0x1DFD540", Offset = "0x1DFBF40", VA = "0x181DFD540")]
    private Material CreateMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ABE token=0x6004ABE RVA=0x1DFD540");
    }

    [Token(Token = "0x6004ABF")]
    [Address(RVA = "0x1DFD660", Offset = "0x1DFC060", VA = "0x181DFD660")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ABF token=0x6004ABF RVA=0x1DFD660");
    }

    [Token(Token = "0x6004AC0")]
    [Address(RVA = "0x1DFD7A0", Offset = "0x1DFC1A0", VA = "0x181DFD7A0")]
    public void ForceShadersReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC0 token=0x6004AC0 RVA=0x1DFD7A0");
    }

    [Token(Token = "0x6004AC1")]
    [Address(RVA = "0x1DFDDD0", Offset = "0x1DFC7D0", VA = "0x181DFDDD0")]
    private int GetNeededDownsamples()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC1 token=0x6004AC1 RVA=0x1DFDDD0");
    }

    [Token(Token = "0x6004AC2")]
    [Address(RVA = "0x1DFDE40", Offset = "0x1DFC840", VA = "0x181DFDE40")]
    private void ComputeBufferOptimization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC2 token=0x6004AC2 RVA=0x1DFDE40");
    }

    [Token(Token = "0x6004AC3")]
    [Address(RVA = "0x1DFE200", Offset = "0x1DFCC00", VA = "0x181DFE200")]
    private int GetGhostBokehLayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC3 token=0x6004AC3 RVA=0x1DFE200");
    }

    [Token(Token = "0x6004AC4")]
    [Address(RVA = "0x1DFE350", Offset = "0x1DFCD50", VA = "0x181DFE350")]
    private BlurSampleCount GetUpsamplingSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC4 token=0x6004AC4 RVA=0x1DFE350");
    }

    [Token(Token = "0x6004AC5")]
    [Address(RVA = "0x1DFE5D0", Offset = "0x1DFCFD0", VA = "0x181DFE5D0")]
    public void ComputeResolutionRelativeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC5 token=0x6004AC5 RVA=0x1DFE5D0");
    }

    [Token(Token = "0x6004AC6")]
    [Address(RVA = "0x1DFE660", Offset = "0x1DFD060", VA = "0x181DFE660")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC6 token=0x6004AC6 RVA=0x1DFE660");
    }

    [Token(Token = "0x6004AC7")]
    [Address(RVA = "0x1DFE840", Offset = "0x1DFD240", VA = "0x181DFE840")]
    private void OnRenderImageInternal(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC7 token=0x6004AC7 RVA=0x1DFE840");
    }

    [Token(Token = "0x6004AC8")]
    [Address(RVA = "0x1E00B70", Offset = "0x1DFF570", VA = "0x181E00B70")]
    private RenderTexture RenderStar(RenderTexture[] sources, BlurSampleCount upsamplingCount, int sourceWidth, int sourceHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC8 token=0x6004AC8 RVA=0x1E00B70");
    }

    [Token(Token = "0x6004AC9")]
    [Address(RVA = "0x1E01160", Offset = "0x1DFFB60", VA = "0x181E01160")]
    private void DoBlit(Texture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AC9 token=0x6004AC9 RVA=0x1E01160");
    }

    [Token(Token = "0x6004ACA")]
    [Address(RVA = "0x1E01210", Offset = "0x1DFFC10", VA = "0x181E01210")]
    private RenderTexture RenderStripe(
        RenderTexture[] sources,
        BlurSampleCount upsamplingCount,
        int sourceWidth,
        int sourceHeight,
        FlareStripeType type
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ACA token=0x6004ACA RVA=0x1E01210");
    }

    [Token(Token = "0x6004ACB")]
    [Address(RVA = "0x1E022F0", Offset = "0x1E00CF0", VA = "0x181E022F0")]
    private void RenderFlares(RenderTexture brightTexture, RenderTexture source, ref Texture flareRT)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ACB token=0x6004ACB RVA=0x1E022F0");
    }

    [Token(Token = "0x6004ACC")]
    [Address(RVA = "0x1E04260", Offset = "0x1E02C60", VA = "0x181E04260")]
    private void CachedUpsample(
        RenderTexture[] sources,
        RenderTexture[] destinations,
        int originalWidth,
        int originalHeight,
        BlurSampleCount upsamplingCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ACC token=0x6004ACC RVA=0x1E04260");
    }

    [Token(Token = "0x6004ACD")]
    [Address(RVA = "0x1E049B0", Offset = "0x1E033B0", VA = "0x181E049B0")]
    private void CachedDownsample(RenderTexture source, RenderTexture[] destinations, DeluxeFilmicCurve intensityCurve, bool hdr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ACD token=0x6004ACD RVA=0x1E049B0");
    }

    [Token(Token = "0x6004ACE")]
    [Address(RVA = "0x1E051A0", Offset = "0x1E03BA0", VA = "0x181E051A0")]
    private void BrightPass(RenderTexture source, RenderTexture destination, Vector4 treshold, MaterialPropertyBlock props)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ACE token=0x6004ACE RVA=0x1E051A0");
    }

    [Token(Token = "0x6004ACF")]
    [Address(RVA = "0x1E053E0", Offset = "0x1E03DE0", VA = "0x181E053E0")]
    private void BrightPassWithMask(
        RenderTexture source,
        RenderTexture destination,
        Vector4 treshold,
        Texture mask,
        MaterialPropertyBlock props
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ACF token=0x6004ACF RVA=0x1E053E0");
    }

    [Token(Token = "0x6004AD0")]
    [Address(RVA = "0x1E05610", Offset = "0x1E04010", VA = "0x181E05610")]
    private void RenderSimple(
        RenderTexture source,
        RenderTexture destination,
        float horizontalBlur,
        float verticalBlur,
        SimpleSampleCount sampleCount,
        MaterialPropertyBlock matBlock
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD0 token=0x6004AD0 RVA=0x1E05610");
    }

    [Token(Token = "0x6004AD1")]
    [Address(RVA = "0x1E059A0", Offset = "0x1E043A0", VA = "0x181E059A0")]
    private void GaussianBlur1(
        RenderTexture source,
        RenderTexture destination,
        float horizontalBlur,
        float verticalBlur,
        RenderTexture additiveTexture,
        BlurSampleCount sampleCount,
        Color tint,
        float intensity
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD1 token=0x6004AD1 RVA=0x1E059A0");
    }

    [Token(Token = "0x6004AD2")]
    [Address(RVA = "0x1E05F10", Offset = "0x1E04910", VA = "0x181E05F10")]
    private void GaussianBlur2(
        RenderTexture source,
        RenderTexture destination,
        float horizontalBlur,
        float verticalBlur,
        RenderTexture additiveTexture,
        BlurSampleCount sampleCount,
        Color tint,
        float intensity
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD2 token=0x6004AD2 RVA=0x1E05F10");
    }

    [Token(Token = "0x6004AD3")]
    [Address(RVA = "0x1E069B0", Offset = "0x1E053B0", VA = "0x181E069B0")]
    private void GaussianBlurSeparate(
        RenderTexture source,
        RenderTexture destination,
        float horizontalBlur,
        float verticalBlur,
        RenderTexture additiveTexture,
        BlurSampleCount sampleCount,
        Color tint,
        float intensity,
        MaterialPropertyBlock props
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD3 token=0x6004AD3 RVA=0x1E069B0");
    }

    [Token(Token = "0x6004AD4")]
    [Address(RVA = "0x1E07460", Offset = "0x1E05E60", VA = "0x181E07460")]
    private void RenderTextureAdditive(RenderTexture source, RenderTexture destination, float intensity, MaterialPropertyBlock prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD4 token=0x6004AD4 RVA=0x1E07460");
    }

    [Token(Token = "0x6004AD5")]
    [Address(RVA = "0x1E07840", Offset = "0x1E06240", VA = "0x181E07840")]
    private void BlitIntensity(RenderTexture source, RenderTexture destination, float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD5 token=0x6004AD5 RVA=0x1E07840");
    }

    [Token(Token = "0x6004AD6")]
    [Address(RVA = "0x1E07910", Offset = "0x1E06310", VA = "0x181E07910")]
    private void CombineAdditive(RenderTexture source, RenderTexture destination, float intensitySource, float intensityDestination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD6 token=0x6004AD6 RVA=0x1E07910");
    }

    [Token(Token = "0x6004AD7")]
    [Address(RVA = "0x1E07D60", Offset = "0x1E06760", VA = "0x181E07D60")]
    public void SetFilmicCurveParameters(float middle, float dark, float bright, float highlights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD7 token=0x6004AD7 RVA=0x1E07D60");
    }

    [Token(Token = "0x6004AD8")]
    [Address(RVA = "0x1E07DB0", Offset = "0x1E067B0", VA = "0x181E07DB0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD8 token=0x6004AD8 RVA=0x1E07DB0");
    }

    [Token(Token = "0x6004AD9")]
    [Address(RVA = "0x1E07E30", Offset = "0x1E06830", VA = "0x181E07E30")]
    public UltimateBloom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AD9 token=0x6004AD9 RVA=0x1E07E30");
    }

    [Token(Token = "0x6004ADA")]
    [Address(RVA = "0x1E08270", Offset = "0x1E06C70", VA = "0x181E08270")]
    static UltimateBloom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ADA token=0x6004ADA RVA=0x1E08270");
    }
}
