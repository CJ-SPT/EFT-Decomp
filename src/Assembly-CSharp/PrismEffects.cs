// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Prism.Utils;
using UnityEngine;

[Token(Token = "0x2000A7F")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("PRISM/Prism Effects")]
public class PrismEffects : MonoBehaviour
{
    [Token(Token = "0x4003DF6")]
    [FieldOffset(Offset = "0x20")]
    public PrismPreset currentPrismPreset;

    [Token(Token = "0x4003DF7")]
    [FieldOffset(Offset = "0x28")]
    private bool shouldSkipNextFrame;

    [Token(Token = "0x4003DF8")]
    [FieldOffset(Offset = "0x29")]
    public bool isParentPrism;

    [Token(Token = "0x4003DF9")]
    [FieldOffset(Offset = "0x2A")]
    public bool isChildPrism;

    [Token(Token = "0x4003DFA")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture depthTex;

    [Token(Token = "0x4003DFB")]
    [FieldOffset(Offset = "0x38")]
    public Material m_Material;

    [Token(Token = "0x4003DFC")]
    [FieldOffset(Offset = "0x40")]
    public Shader m_Shader;

    [Token(Token = "0x4003DFD")]
    [FieldOffset(Offset = "0x48")]
    public Material m_Material2;

    [Token(Token = "0x4003DFE")]
    [FieldOffset(Offset = "0x50")]
    public Shader m_Shader2;

    [Token(Token = "0x4003DFF")]
    [FieldOffset(Offset = "0x58")]
    public PrismEffects m_MasterEffectExposure;

    [Token(Token = "0x4003E00")]
    [FieldOffset(Offset = "0x60")]
    private List<PrismEffects> m_DependentEffectsExposure;

    [Token(Token = "0x4003E01")]
    [FieldOffset(Offset = "0x68")]
    public Material m_AOMaterial;

    [Token(Token = "0x4003E02")]
    [FieldOffset(Offset = "0x70")]
    public Shader m_AOShader;

    [Token(Token = "0x4003E03")]
    [FieldOffset(Offset = "0x78")]
    public Material m_Material3;

    [Token(Token = "0x4003E04")]
    [FieldOffset(Offset = "0x80")]
    public Shader m_Shader3;

    [Token(Token = "0x4003E05")]
    [FieldOffset(Offset = "0x88")]
    private Camera m_Camera;

    [Token(Token = "0x4003E06")]
    [FieldOffset(Offset = "0x90")]
    private SSAA m_SSAA;

    [Token(Token = "0x4003E07")]
    [FieldOffset(Offset = "0x98")]
    public bool doBigPass;

    [Token(Token = "0x4003E08")]
    [FieldOffset(Offset = "0x99")]
    public bool useSeparableBlur;

    [Token(Token = "0x4003E09")]
    [FieldOffset(Offset = "0xA0")]
    public Texture2D lensDirtTexture;

    [Token(Token = "0x4003E0A")]
    [FieldOffset(Offset = "0xA8")]
    public bool useLensDirt;

    [Token(Token = "0x4003E0B")]
    [FieldOffset(Offset = "0xA9")]
    [Space(10f)]
    public bool useBloom;

    [Token(Token = "0x4003E0C")]
    [FieldOffset(Offset = "0xAA")]
    public bool bloomUseScreenBlend;

    [Token(Token = "0x4003E0D")]
    [FieldOffset(Offset = "0xAC")]
    public BloomType bloomType;

    [Token(Token = "0x4003E0E")]
    [FieldOffset(Offset = "0xB0")]
    public bool debugBloomTex;

    [Token(Token = "0x4003E0F")]
    [FieldOffset(Offset = "0xB4")]
    [Range(1f, 12f)]
    public int bloomDownsample;

    [Token(Token = "0x4003E10")]
    [FieldOffset(Offset = "0xB8")]
    [Range(0f, 12f)]
    public int bloomBlurPasses;

    [Token(Token = "0x4003E11")]
    [FieldOffset(Offset = "0xBC")]
    public float bloomIntensity;

    [Token(Token = "0x4003E12")]
    [FieldOffset(Offset = "0xC0")]
    [Range(-2f, 2f)]
    public float bloomThreshold;

    [Token(Token = "0x4003E13")]
    [FieldOffset(Offset = "0xC4")]
    public float dirtIntensity;

    [Token(Token = "0x4003E14")]
    [FieldOffset(Offset = "0xC8")]
    public bool useBloomStability;

    [Token(Token = "0x4003E15")]
    [FieldOffset(Offset = "0xD0")]
    private RenderTexture accumulationBuffer;

    [Token(Token = "0x4003E16")]
    [FieldOffset(Offset = "0xD8")]
    public bool useUIBlur;

    [Token(Token = "0x4003E17")]
    [FieldOffset(Offset = "0xDC")]
    public int uiBlurGrabTextureFromPassNumber;

    [Token(Token = "0x4003E18")]
    [FieldOffset(Offset = "0xE0")]
    private RenderTexture uiBlurTexture;

    [Token(Token = "0x4003E19")]
    [FieldOffset(Offset = "0xE8")]
    [Space(10f)]
    public bool useVignette;

    [Token(Token = "0x4003E1A")]
    [FieldOffset(Offset = "0xEC")]
    public float vignetteStart;

    [Token(Token = "0x4003E1B")]
    [FieldOffset(Offset = "0xF0")]
    public float vignetteEnd;

    [Token(Token = "0x4003E1C")]
    [FieldOffset(Offset = "0xF4")]
    public float vignetteStrength;

    [Token(Token = "0x4003E1D")]
    [FieldOffset(Offset = "0xF8")]
    public Color vignetteColor;

    [Token(Token = "0x4003E1E")]
    [FieldOffset(Offset = "0x108")]
    [Space(10f)]
    public bool useNightVision;

    [Token(Token = "0x4003E1F")]
    [FieldOffset(Offset = "0x10C")]
    [SerializeField]
    [Tooltip("The main color of the NV effect")]
    public Color m_NVColor;

    [Token(Token = "0x4003E20")]
    [FieldOffset(Offset = "0x11C")]
    [SerializeField]
    [Tooltip("The color that the NV effect will 'bleach' towards (white = default)")]
    public Color m_TargetBleachColor;

    [Token(Token = "0x4003E21")]
    [FieldOffset(Offset = "0x12C")]
    [Range(0f, 0.1f)]
    [Tooltip("How much base lighting does the NV effect pick up")]
    public float m_baseLightingContribution;

    [Token(Token = "0x4003E22")]
    [FieldOffset(Offset = "0x130")]
    [Range(0f, 128f)]
    [Tooltip("The higher this value, the more bright areas will get 'bleached out'")]
    public float m_LightSensitivityMultiplier;

    [Token(Token = "0x4003E23")]
    [FieldOffset(Offset = "0x134")]
    [Space(10f)]
    public bool useNoise;

    [Token(Token = "0x4003E24")]
    [FieldOffset(Offset = "0x138")]
    public Texture2D noiseTexture;

    [Token(Token = "0x4003E25")]
    [FieldOffset(Offset = "0x140")]
    public float noiseScale;

    [Token(Token = "0x4003E26")]
    [FieldOffset(Offset = "0x144")]
    public float noiseIntensity;

    [Token(Token = "0x4003E27")]
    [FieldOffset(Offset = "0x148")]
    public NoiseType noiseType;

    [Token(Token = "0x4003E28")]
    [FieldOffset(Offset = "0x14C")]
    [Space(10f)]
    public bool useChromaticAberration;

    [Token(Token = "0x4003E29")]
    [FieldOffset(Offset = "0x150")]
    public AberrationType aberrationType;

    [Token(Token = "0x4003E2A")]
    [FieldOffset(Offset = "0x154")]
    [Range(0f, 1f)]
    public float chromaticDistanceOne;

    [Token(Token = "0x4003E2B")]
    [FieldOffset(Offset = "0x158")]
    [Range(0f, 1f)]
    public float chromaticDistanceTwo;

    [Token(Token = "0x4003E2C")]
    [FieldOffset(Offset = "0x15C")]
    public float chromaticIntensity;

    [Token(Token = "0x4003E2D")]
    [FieldOffset(Offset = "0x160")]
    public float chromaticBlurWidth;

    [Token(Token = "0x4003E2E")]
    [FieldOffset(Offset = "0x164")]
    public bool useChromaticBlur;

    [Token(Token = "0x4003E2F")]
    [FieldOffset(Offset = "0x165")]
    [Space(10f)]
    public bool useTonemap;

    [Token(Token = "0x4003E30")]
    [FieldOffset(Offset = "0x168")]
    public TonemapType tonemapType;

    [Token(Token = "0x4003E31")]
    [FieldOffset(Offset = "0x16C")]
    public Vector3 toneValues;

    [Token(Token = "0x4003E32")]
    [FieldOffset(Offset = "0x178")]
    public Vector3 secondaryToneValues;

    [Token(Token = "0x4003E33")]
    [FieldOffset(Offset = "0x184")]
    public Vector4 shadowToneValues;

    [Token(Token = "0x4003E34")]
    [FieldOffset(Offset = "0x194")]
    public bool useExposure;

    [Token(Token = "0x4003E35")]
    [FieldOffset(Offset = "0x195")]
    public bool debugViewExposure;

    [Token(Token = "0x4003E36")]
    [FieldOffset(Offset = "0x198")]
    private RenderTexture currentAdaptationTexture;

    [Token(Token = "0x4003E37")]
    [FieldOffset(Offset = "0x1A0")]
    public float exposureMiddleGrey;

    [Token(Token = "0x4003E38")]
    [FieldOffset(Offset = "0x1A4")]
    public float exposureLowerLimit;

    [Token(Token = "0x4003E39")]
    [FieldOffset(Offset = "0x1A8")]
    public float exposureUpperLimit;

    [Token(Token = "0x4003E3A")]
    [FieldOffset(Offset = "0x1AC")]
    public float exposureSpeed;

    [Token(Token = "0x4003E3B")]
    [FieldOffset(Offset = "0x1B0")]
    public int histWidth;

    [Token(Token = "0x4003E3C")]
    [FieldOffset(Offset = "0x1B4")]
    public int histHeight;

    [Token(Token = "0x4003E3D")]
    [FieldOffset(Offset = "0x1B8")]
    private bool firstRun;

    [Token(Token = "0x4003E3E")]
    [FieldOffset(Offset = "0x1B9")]
    public bool useGammaCorrection;

    [Token(Token = "0x4003E3F")]
    [FieldOffset(Offset = "0x1BC")]
    public float gammaValue;

    [Token(Token = "0x4003E40")]
    [FieldOffset(Offset = "0x1C0")]
    [Space(10f)]
    public bool useDof;

    [Token(Token = "0x4003E41")]
    [FieldOffset(Offset = "0x1C1")]
    public bool dofForceEnableMedian;

    [Token(Token = "0x4003E42")]
    [FieldOffset(Offset = "0x1C2")]
    public bool useNearDofBlur;

    [Token(Token = "0x4003E43")]
    [FieldOffset(Offset = "0x1C3")]
    public bool useFullScreenBlur;

    [Token(Token = "0x4003E44")]
    [FieldOffset(Offset = "0x1C4")]
    public float dofNearFocusDistance;

    [Token(Token = "0x4003E45")]
    [FieldOffset(Offset = "0x1C8")]
    public float dofFocusPoint;

    [Token(Token = "0x4003E46")]
    [FieldOffset(Offset = "0x1CC")]
    public float dofFocusDistance;

    [Token(Token = "0x4003E47")]
    [FieldOffset(Offset = "0x1D0")]
    public float dofRadius;

    [Token(Token = "0x4003E48")]
    [FieldOffset(Offset = "0x1D4")]
    public float dofBokehFactor;

    [Token(Token = "0x4003E49")]
    [FieldOffset(Offset = "0x1D8")]
    public DoFSamples dofSampleAmount;

    [Token(Token = "0x4003E4A")]
    [FieldOffset(Offset = "0x1DC")]
    public bool dofBlurSkybox;

    [Token(Token = "0x4003E4B")]
    [FieldOffset(Offset = "0x1DD")]
    public bool debugDofPass;

    [Token(Token = "0x4003E4C")]
    [FieldOffset(Offset = "0x1E0")]
    public Transform dofFocusTransform;

    [Token(Token = "0x4003E4D")]
    [FieldOffset(Offset = "0x1E8")]
    [Space(10f)]
    public bool useLut;

    [Token(Token = "0x4003E4E")]
    [FieldOffset(Offset = "0x1F0")]
    public Texture2D twoDLookupTex;

    [Token(Token = "0x4003E4F")]
    [FieldOffset(Offset = "0x1F8")]
    public Texture3D threeDLookupTex;

    [Token(Token = "0x4003E50")]
    [FieldOffset(Offset = "0x200")]
    public string basedOnTempTex;

    [Token(Token = "0x4003E51")]
    [FieldOffset(Offset = "0x208")]
    public float lutLerpAmount;

    [Token(Token = "0x4003E52")]
    [FieldOffset(Offset = "0x20C")]
    public bool useSecondLut;

    [Token(Token = "0x4003E53")]
    [FieldOffset(Offset = "0x210")]
    public Texture2D secondaryTwoDLookupTex;

    [Token(Token = "0x4003E54")]
    [FieldOffset(Offset = "0x218")]
    public Texture3D secondaryThreeDLookupTex;

    [Token(Token = "0x4003E55")]
    [FieldOffset(Offset = "0x220")]
    public string secondaryBasedOnTempTex;

    [Token(Token = "0x4003E56")]
    [FieldOffset(Offset = "0x228")]
    public float secondaryLutLerpAmount;

    [Token(Token = "0x4003E57")]
    [FieldOffset(Offset = "0x22C")]
    [Space(10f)]
    public bool useSharpen;

    [Token(Token = "0x4003E58")]
    [FieldOffset(Offset = "0x230")]
    public float sharpenAmount;

    [Token(Token = "0x4003E59")]
    [FieldOffset(Offset = "0x234")]
    public bool useFog;

    [Token(Token = "0x4003E5A")]
    [FieldOffset(Offset = "0x235")]
    public bool fogAffectSkybox;

    [Token(Token = "0x4003E5B")]
    [FieldOffset(Offset = "0x238")]
    public float fogIntensity;

    [Token(Token = "0x4003E5C")]
    [FieldOffset(Offset = "0x23C")]
    public float fogStartPoint;

    [Token(Token = "0x4003E5D")]
    [FieldOffset(Offset = "0x240")]
    public float fogDistance;

    [Token(Token = "0x4003E5E")]
    [FieldOffset(Offset = "0x244")]
    public Color fogColor;

    [Token(Token = "0x4003E5F")]
    [FieldOffset(Offset = "0x254")]
    public Color fogEndColor;

    [Token(Token = "0x4003E60")]
    [FieldOffset(Offset = "0x264")]
    public float fogHeight;

    [Token(Token = "0x4003E61")]
    [FieldOffset(Offset = "0x268")]
    public bool useAmbientObscurance;

    [Token(Token = "0x4003E62")]
    [FieldOffset(Offset = "0x26C")]
    public SampleCount aoSampleCount;

    [Token(Token = "0x4003E63")]
    [FieldOffset(Offset = "0x270")]
    public bool useAODistanceCutoff;

    [Token(Token = "0x4003E64")]
    [FieldOffset(Offset = "0x274")]
    public float aoDistanceCutoffLength;

    [Token(Token = "0x4003E65")]
    [FieldOffset(Offset = "0x278")]
    public float aoDistanceCutoffStart;

    [Token(Token = "0x4003E66")]
    [FieldOffset(Offset = "0x27C")]
    public float aoIntensity;

    [Token(Token = "0x4003E67")]
    [FieldOffset(Offset = "0x280")]
    public float aoMinIntensity;

    [Token(Token = "0x4003E68")]
    [FieldOffset(Offset = "0x284")]
    public float aoRadius;

    [Token(Token = "0x4003E69")]
    [FieldOffset(Offset = "0x288")]
    public bool aoDownsample;

    [Token(Token = "0x4003E6A")]
    [FieldOffset(Offset = "0x28C")]
    public AOBlurType aoBlurType;

    [Token(Token = "0x4003E6B")]
    [FieldOffset(Offset = "0x290")]
    [Range(0f, 3f)]
    public int aoBlurIterations;

    [Token(Token = "0x4003E6C")]
    [FieldOffset(Offset = "0x294")]
    public float aoBias;

    [Token(Token = "0x4003E6D")]
    [FieldOffset(Offset = "0x298")]
    public float aoBlurFilterDistance;

    [Token(Token = "0x4003E6E")]
    [FieldOffset(Offset = "0x29C")]
    public float aoLightingContribution;

    [Token(Token = "0x4003E6F")]
    [FieldOffset(Offset = "0x2A0")]
    public bool aoShowDebug;

    [Token(Token = "0x4003E70")]
    [FieldOffset(Offset = "0x2A1")]
    public bool useRays;

    [Token(Token = "0x4003E71")]
    [FieldOffset(Offset = "0x2A8")]
    public Transform rayTransform;

    [Token(Token = "0x4003E72")]
    [FieldOffset(Offset = "0x2B0")]
    public float rayWeight;

    [Token(Token = "0x4003E73")]
    [FieldOffset(Offset = "0x2B4")]
    public Color rayColor;

    [Token(Token = "0x4003E74")]
    [FieldOffset(Offset = "0x2C4")]
    public Color rayThreshold;

    [Token(Token = "0x4003E75")]
    [FieldOffset(Offset = "0x2D4")]
    public bool raysShowDebug;

    [Token(Token = "0x4003E76")]
    [FieldOffset(Offset = "0x2D5")]
    [Space(10f)]
    public bool advancedVignette;

    [Token(Token = "0x4003E77")]
    [FieldOffset(Offset = "0x2D6")]
    public bool advancedAO;

    [Token(Token = "0x4003E78")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _bloomIntensity;

    [Token(Token = "0x4003E79")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _bloomThreshold;

    [Token(Token = "0x4003E7A")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _dirtIntensity;

    [Token(Token = "0x4003E7B")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _fogIntensity;

    [Token(Token = "0x4003E7C")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _vignetteStart;

    [Token(Token = "0x4003E7D")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _vignetteEnd;

    [Token(Token = "0x4003E7E")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _vignetteIntensity;

    [Token(Token = "0x4003E7F")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _vignetteColor;

    [Token(Token = "0x4003E80")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _nvColor;

    [Token(Token = "0x4003E81")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _targetWhiteColor;

    [Token(Token = "0x4003E82")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _baseLightingContribution;

    [Token(Token = "0x4003E83")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _lightSensitivityMultiplier;

    [Token(Token = "0x4003E84")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _grainIntensity;

    [Token(Token = "0x4003E85")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _grainTex;

    [Token(Token = "0x4003E86")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _randomInts;

    [Token(Token = "0x4003E87")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int _chromaticIntensity;

    [Token(Token = "0x4003E88")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int _chromaticParams;

    [Token(Token = "0x4003E89")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int _toneParams;

    [Token(Token = "0x4003E8A")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int _secondaryToneParams;

    [Token(Token = "0x4003E8B")]
    [FieldOffset(Offset = "0x4C")]
    private static readonly int _shadowToneParams;

    [Token(Token = "0x4003E8C")]
    [FieldOffset(Offset = "0x50")]
    private static readonly int _gamma;

    [Token(Token = "0x4003E8D")]
    [FieldOffset(Offset = "0x54")]
    private static readonly int _sharpenAmount;

    [Token(Token = "0x4003E8E")]
    [FieldOffset(Offset = "0x58")]
    private static readonly int _dirtTex;

    [Token(Token = "0x4003E8F")]
    [FieldOffset(Offset = "0x5C")]
    private static readonly int _exposureLowerLimit;

    [Token(Token = "0x4003E90")]
    [FieldOffset(Offset = "0x60")]
    private static readonly int _exposureUpperLimit;

    [Token(Token = "0x4003E91")]
    [FieldOffset(Offset = "0x64")]
    private static readonly int _exposureMiddleGrey;

    [Token(Token = "0x4003E92")]
    [FieldOffset(Offset = "0x68")]
    private static readonly int _exposureSpeed;

    [Token(Token = "0x4003E93")]
    [FieldOffset(Offset = "0x6C")]
    private static readonly int _useNoise;

    [Token(Token = "0x4003E94")]
    [FieldOffset(Offset = "0x70")]
    private static readonly int _useNightVision;

    [Token(Token = "0x4003E95")]
    [FieldOffset(Offset = "0x74")]
    private static readonly int _sunWeight;

    [Token(Token = "0x4003E96")]
    [FieldOffset(Offset = "0x78")]
    private static readonly int _aoIntensity;

    [Token(Token = "0x4003E97")]
    [FieldOffset(Offset = "0x7C")]
    private static readonly int _aoLuminanceWeighting;

    [Token(Token = "0x4003E98")]
    [FieldOffset(Offset = "0x80")]
    private static readonly int _aoSampleCount;

    [Token(Token = "0x4003E99")]
    [FieldOffset(Offset = "0x84")]
    private static readonly int _aoSpiralTurns;

    [Token(Token = "0x4003E9A")]
    [FieldOffset(Offset = "0x88")]
    private static readonly int _sunColor;

    [Token(Token = "0x4003E9B")]
    [FieldOffset(Offset = "0x8C")]
    private static readonly int _sunThreshold;

    [Token(Token = "0x4003E9C")]
    [FieldOffset(Offset = "0x90")]
    private static readonly int _sunPosition;

    [Token(Token = "0x4003E9D")]
    [FieldOffset(Offset = "0x94")]
    private static readonly int _fogHeight;

    [Token(Token = "0x4003E9E")]
    [FieldOffset(Offset = "0x98")]
    private static readonly int _fogDistance;

    [Token(Token = "0x4003E9F")]
    [FieldOffset(Offset = "0x9C")]
    private static readonly int _fogStart;

    [Token(Token = "0x4003EA0")]
    [FieldOffset(Offset = "0xA0")]
    private static readonly int _fogColor;

    [Token(Token = "0x4003EA1")]
    [FieldOffset(Offset = "0xA4")]
    private static readonly int _fogEndColor;

    [Token(Token = "0x4003EA2")]
    [FieldOffset(Offset = "0xA8")]
    private static readonly int _fogBlurSkybox;

    [Token(Token = "0x4003EA3")]
    [FieldOffset(Offset = "0xAC")]
    private static readonly int _inverseView;

    [Token(Token = "0x4003EA4")]
    [FieldOffset(Offset = "0xB0")]
    private static readonly int _aoRadius;

    [Token(Token = "0x4003EA5")]
    [FieldOffset(Offset = "0xB4")]
    private static readonly int _aoBias;

    [Token(Token = "0x4003EA6")]
    [FieldOffset(Offset = "0xB8")]
    private static readonly int _aoTargetScale;

    [Token(Token = "0x4003EA7")]
    [FieldOffset(Offset = "0xBC")]
    private static readonly int _aoCutoff;

    [Token(Token = "0x4003EA8")]
    [FieldOffset(Offset = "0xC0")]
    private static readonly int _aoCutoffRange;

    [Token(Token = "0x4003EA9")]
    [FieldOffset(Offset = "0xC4")]
    private static readonly int _aoCameraModelView;

    [Token(Token = "0x4003EAA")]
    [FieldOffset(Offset = "0xC8")]
    private static readonly int _aoProjInfo;

    [Token(Token = "0x4003EAB")]
    [FieldOffset(Offset = "0xCC")]
    private static readonly int _lutScale;

    [Token(Token = "0x4003EAC")]
    [FieldOffset(Offset = "0xD0")]
    private static readonly int _lutOffset;

    [Token(Token = "0x4003EAD")]
    [FieldOffset(Offset = "0xD4")]
    private static readonly int _lutTex;

    [Token(Token = "0x4003EAE")]
    [FieldOffset(Offset = "0xD8")]
    private static readonly int _lutAmount;

    [Token(Token = "0x4003EAF")]
    [FieldOffset(Offset = "0xDC")]
    private static readonly int _secondLutScale;

    [Token(Token = "0x4003EB0")]
    [FieldOffset(Offset = "0xE0")]
    private static readonly int _secondLutOffset;

    [Token(Token = "0x4003EB1")]
    [FieldOffset(Offset = "0xE4")]
    private static readonly int _secondLutTex;

    [Token(Token = "0x4003EB2")]
    [FieldOffset(Offset = "0xE8")]
    private static readonly int _secondLutAmount;

    [Token(Token = "0x4003EB3")]
    [FieldOffset(Offset = "0xEC")]
    private static readonly int _dofFocusPoint;

    [Token(Token = "0x4003EB4")]
    [FieldOffset(Offset = "0xF0")]
    private static readonly int _dofFocusDistance;

    [Token(Token = "0x4003EB5")]
    [FieldOffset(Offset = "0xF4")]
    private static readonly int _dofRadius;

    [Token(Token = "0x4003EB6")]
    [FieldOffset(Offset = "0xF8")]
    private static readonly int _dofFactor;

    [Token(Token = "0x4003EB7")]
    [FieldOffset(Offset = "0xFC")]
    private static readonly int _dofUseNearBlur;

    [Token(Token = "0x4003EB8")]
    [FieldOffset(Offset = "0x100")]
    private static readonly int _dofNearFocusDistance;

    [Token(Token = "0x4003EB9")]
    [FieldOffset(Offset = "0x104")]
    private static readonly int _dofBlurSkybox;

    [Token(Token = "0x4003EBA")]
    [FieldOffset(Offset = "0x108")]
    private static readonly int _brightnessTexture;

    [Token(Token = "0x4003EBB")]
    [FieldOffset(Offset = "0x10C")]
    private static readonly int _blurVector;

    [Token(Token = "0x4003EBC")]
    [FieldOffset(Offset = "0x110")]
    private static readonly int _lastCameraDepthTexture1;

    [Token(Token = "0x4003EBD")]
    [FieldOffset(Offset = "0x114")]
    private static readonly int _doF1;

    [Token(Token = "0x4003EBE")]
    [FieldOffset(Offset = "0x118")]
    private static readonly int _dofUseLerp;

    [Token(Token = "0x4003EBF")]
    [FieldOffset(Offset = "0x11C")]
    private static readonly int _currentIteration;

    [Token(Token = "0x4003EC0")]
    [FieldOffset(Offset = "0x120")]
    private static readonly int _blurredScreenTex;

    [Token(Token = "0x4003EC1")]
    [FieldOffset(Offset = "0x124")]
    private static readonly int _bloom1;

    [Token(Token = "0x4003EC2")]
    [FieldOffset(Offset = "0x128")]
    private static readonly int _bloomAcc;

    [Token(Token = "0x4003EC3")]
    [FieldOffset(Offset = "0x12C")]
    private static readonly int _bloom2;

    [Token(Token = "0x4003EC4")]
    [FieldOffset(Offset = "0x130")]
    private static readonly int _bloom3;

    [Token(Token = "0x4003EC5")]
    [FieldOffset(Offset = "0x134")]
    private static readonly int _bloom4;

    [Token(Token = "0x4003EC6")]
    [FieldOffset(Offset = "0x138")]
    private static readonly int _aoBlurVector;

    [Token(Token = "0x4003EC7")]
    [FieldOffset(Offset = "0x13C")]
    private static readonly int _aoTex;

    [Token(Token = "0x4003EC8")]
    [FieldOffset(Offset = "0x140")]
    private static readonly int _raysTexture;

    [Token(Token = "0x4003EC9")]
    [FieldOffset(Offset = "0x2D7")]
    private bool _supportsRenderTextureFormatR8;

    [Token(Token = "0x4003ECA")]
    [FieldOffset(Offset = "0x2D8")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x17000BB7")]
    public bool forceSecondChromaticPass
    {
        [Token(Token = "0x6004A57")]
        [Address(RVA = "0x1DE6F10", Offset = "0x1DE5910", VA = "0x181DE6F10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A57 token=0x6004A57 RVA=0x1DE6F10"); }
    }

    [Token(Token = "0x17000BB8")]
    public RenderTexture AdaptationTexture
    {
        [Token(Token = "0x6004A58")]
        [Address(RVA = "0x809A00", Offset = "0x808400", VA = "0x180809A00")]
        get
        {
            // Reimplemented token=0x06004A58 nativeRVA=0x809A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.currentAdaptationTexture;
        }
    }

    [Token(Token = "0x17000BB9")]
    public bool useMedianDoF
    {
        [Token(Token = "0x6004A59")]
        [Address(RVA = "0x1DE6F40", Offset = "0x1DE5940", VA = "0x181DE6F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A59 token=0x6004A59 RVA=0x1DE6F40"); }
    }

    [Token(Token = "0x17000BBA")]
    private RenderTextureFormat aoTextureFormat
    {
        [Token(Token = "0x6004A5A")]
        [Address(RVA = "0x1DE6F70", Offset = "0x1DE5970", VA = "0x181DE6F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A5A token=0x6004A5A RVA=0x1DE6F70"); }
    }

    [Token(Token = "0x17000BBB")]
    public int aoSampleCountValue
    {
        [Token(Token = "0x6004A5B")]
        [Address(RVA = "0x1DE6F80", Offset = "0x1DE5980", VA = "0x181DE6F80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A5B token=0x6004A5B RVA=0x1DE6F80"); }
        [Token(Token = "0x6004A5C")]
        [Address(RVA = "0x1DE6FC0", Offset = "0x1DE59C0", VA = "0x181DE6FC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A5C token=0x6004A5C RVA=0x1DE6FC0"); }
    }

    [Token(Token = "0x17000BBC")]
    public bool UsingTerrain
    {
        [Token(Token = "0x6004A5D")]
        [Address(RVA = "0x1DE6FD0", Offset = "0x1DE59D0", VA = "0x181DE6FD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A5D token=0x6004A5D RVA=0x1DE6FD0"); }
    }

    [Token(Token = "0x17000BBD")]
    public bool IsGBufferAvailable
    {
        [Token(Token = "0x6004A5E")]
        [Address(RVA = "0x1DE70A0", Offset = "0x1DE5AA0", VA = "0x181DE70A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A5E token=0x6004A5E RVA=0x1DE70A0"); }
    }

    [Token(Token = "0x6004A5F")]
    [Address(RVA = "0x1DE7150", Offset = "0x1DE5B50", VA = "0x181DE7150")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A5F token=0x6004A5F RVA=0x1DE7150");
    }

    [Token(Token = "0x6004A60")]
    [Address(RVA = "0x8D1B40", Offset = "0x8D0540", VA = "0x1808D1B40")]
    public void DontRenderPrismThisFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A60 token=0x6004A60 RVA=0x8D1B40");
    }

    [Token(Token = "0x6004A61")]
    [Address(RVA = "0x1DE71F0", Offset = "0x1DE5BF0", VA = "0x181DE71F0")]
    public Camera GetPrismCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A61 token=0x6004A61 RVA=0x1DE71F0");
    }

    [Token(Token = "0x6004A62")]
    [Address(RVA = "0x1DE73C0", Offset = "0x1DE5DC0", VA = "0x181DE73C0")]
    public void ResetToneParamsRomB()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A62 token=0x6004A62 RVA=0x1DE73C0");
    }

    [Token(Token = "0x6004A63")]
    [Address(RVA = "0x1DE7410", Offset = "0x1DE5E10", VA = "0x181DE7410")]
    public void ResetToneParamsFilmic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A63 token=0x6004A63 RVA=0x1DE7410");
    }

    [Token(Token = "0x6004A64")]
    [Address(RVA = "0x1DE7470", Offset = "0x1DE5E70", VA = "0x181DE7470")]
    public void ResetToneParamsACES()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A64 token=0x6004A64 RVA=0x1DE7470");
    }

    [Token(Token = "0x6004A65")]
    [Address(RVA = "0x1DE74D0", Offset = "0x1DE5ED0", VA = "0x181DE74D0")]
    public void SetGamma(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A65 token=0x6004A65 RVA=0x1DE74D0");
    }

    [Token(Token = "0x6004A66")]
    [Address(RVA = "0x1DE74E0", Offset = "0x1DE5EE0", VA = "0x181DE74E0")]
    public void SetChromaticIntensity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A66 token=0x6004A66 RVA=0x1DE74E0");
    }

    [Token(Token = "0x6004A67")]
    [Address(RVA = "0x1AC38C0", Offset = "0x1AC22C0", VA = "0x181AC38C0")]
    public void SetNoiseIntensity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A67 token=0x6004A67 RVA=0x1AC38C0");
    }

    [Token(Token = "0x6004A68")]
    [Address(RVA = "0x1DE74F0", Offset = "0x1DE5EF0", VA = "0x181DE74F0")]
    public void SetVignetteStrength(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A68 token=0x6004A68 RVA=0x1DE74F0");
    }

    [Token(Token = "0x6004A69")]
    [Address(RVA = "0x1DE7500", Offset = "0x1DE5F00", VA = "0x181DE7500")]
    public void SetPrimaryLutStrength(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A69 token=0x6004A69 RVA=0x1DE7500");
    }

    [Token(Token = "0x6004A6A")]
    [Address(RVA = "0x1DE7510", Offset = "0x1DE5F10", VA = "0x181DE7510")]
    public void SetSecondaryLutStrength(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A6A token=0x6004A6A RVA=0x1DE7510");
    }

    [Token(Token = "0x6004A6B")]
    [Address(RVA = "0x1DE7520", Offset = "0x1DE5F20", VA = "0x181DE7520")]
    public void SetPrismPreset(PrismPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A6B token=0x6004A6B RVA=0x1DE7520");
    }

    [Token(Token = "0x6004A6C")]
    [Address(RVA = "0x1DE7E10", Offset = "0x1DE6810", VA = "0x181DE7E10")]
    public void LerpToPreset(PrismPreset preset, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A6C token=0x6004A6C RVA=0x1DE7E10");
    }

    [Token(Token = "0x6004A6D")]
    [Address(RVA = "0x1DE8DC0", Offset = "0x1DE77C0", VA = "0x181DE8DC0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A6D token=0x6004A6D RVA=0x1DE8DC0");
    }

    [Token(Token = "0x6004A6E")]
    [Address(RVA = "0x1DE9D20", Offset = "0x1DE8720", VA = "0x181DE9D20")]
    [ContextMenu("DontRenderDepthTexture")]
    private void DontRenderDepthTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A6E token=0x6004A6E RVA=0x1DE9D20");
    }

    [Token(Token = "0x6004A6F")]
    [Address(RVA = "0x1DE9DC0", Offset = "0x1DE87C0", VA = "0x181DE9DC0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A6F token=0x6004A6F RVA=0x1DE9DC0");
    }

    [Token(Token = "0x6004A70")]
    [Address(RVA = "0x1DEA430", Offset = "0x1DE8E30", VA = "0x181DEA430")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A70 token=0x6004A70 RVA=0x1DEA430");
    }

    [Token(Token = "0x6004A71")]
    [Address(RVA = "0x1DEB250", Offset = "0x1DE9C50", VA = "0x181DEB250")]
    private Material CreateMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A71 token=0x6004A71 RVA=0x1DEB250");
    }

    [Token(Token = "0x6004A72")]
    [Address(RVA = "0x1DEB370", Offset = "0x1DE9D70", VA = "0x181DEB370")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A72 token=0x6004A72 RVA=0x1DEB370");
    }

    [Token(Token = "0x6004A73")]
    [Address(RVA = "0x1DEB390", Offset = "0x1DE9D90", VA = "0x181DEB390")]
    private bool CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A73 token=0x6004A73 RVA=0x1DEB390");
    }

    [Token(Token = "0x6004A74")]
    [Address(RVA = "0x1DEBEE0", Offset = "0x1DEA8E0", VA = "0x181DEBEE0")]
    public void UpdateShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A74 token=0x6004A74 RVA=0x1DEBEE0");
    }

    [Token(Token = "0x6004A75")]
    [Address(RVA = "0x1DED860", Offset = "0x1DEC260", VA = "0x181DED860")]
    private void SetBloomStablityValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A75 token=0x6004A75 RVA=0x1DED860");
    }

    [Token(Token = "0x6004A76")]
    [Address(RVA = "0x1DED990", Offset = "0x1DEC390", VA = "0x181DED990")]
    private void SetGodraysShaderValues(Material raysMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A76 token=0x6004A76 RVA=0x1DED990");
    }

    [Token(Token = "0x6004A77")]
    [Address(RVA = "0x1DEE110", Offset = "0x1DECB10", VA = "0x181DEE110")]
    private void SetFogShaderValues(Material fogMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A77 token=0x6004A77 RVA=0x1DEE110");
    }

    [Token(Token = "0x6004A78")]
    [Address(RVA = "0x1DEE560", Offset = "0x1DECF60", VA = "0x181DEE560")]
    private void SetAOShaderValues(Material aoMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A78 token=0x6004A78 RVA=0x1DEE560");
    }

    [Token(Token = "0x6004A79")]
    [Address(RVA = "0x1DEEC90", Offset = "0x1DED690", VA = "0x181DEEC90")]
    private void SetPrimaryLutShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A79 token=0x6004A79 RVA=0x1DEEC90");
    }

    [Token(Token = "0x6004A7A")]
    [Address(RVA = "0x1DEEF40", Offset = "0x1DED940", VA = "0x181DEEF40")]
    private void SetSecondaryLutShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A7A token=0x6004A7A RVA=0x1DEEF40");
    }

    [Token(Token = "0x6004A7B")]
    [Address(RVA = "0x809D00", Offset = "0x808700", VA = "0x180809D00")]
    public void SetDofTransform(Transform target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A7B token=0x6004A7B RVA=0x809D00");
    }

    [Token(Token = "0x6004A7C")]
    [Address(RVA = "0x1DEF1F0", Offset = "0x1DEDBF0", VA = "0x181DEF1F0")]
    public void SetDofPoint(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A7C token=0x6004A7C RVA=0x1DEF1F0");
    }

    [Token(Token = "0x6004A7D")]
    [Address(RVA = "0x1DEF380", Offset = "0x1DEDD80", VA = "0x181DEF380")]
    public void ResetDofTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A7D token=0x6004A7D RVA=0x1DEF380");
    }

    [Token(Token = "0x6004A7E")]
    [Address(RVA = "0x1DEF3E0", Offset = "0x1DEDDE0", VA = "0x181DEF3E0")]
    private void SetDofValues(Material targetMat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A7E token=0x6004A7E RVA=0x1DEF3E0");
    }

    [Token(Token = "0x6004A7F")]
    [Address(RVA = "0x1DEF8F0", Offset = "0x1DEE2F0", VA = "0x181DEF8F0")]
    private void HandleExposure(RenderTexture source, RenderTextureFormat rtFormat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A7F token=0x6004A7F RVA=0x1DEF8F0");
    }

    [Token(Token = "0x6004A80")]
    [Address(RVA = "0x1DEFD00", Offset = "0x1DEE700", VA = "0x181DEFD00")]
    private RenderTexture BlurTex(RenderTexture tex, int iterations = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A80 token=0x6004A80 RVA=0x1DEFD00");
    }

    [Token(Token = "0x6004A81")]
    [Address(RVA = "0x1DF01E0", Offset = "0x1DEEBE0", VA = "0x181DF01E0")]
    [ImageEffectTransformsToLDR]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A81 token=0x6004A81 RVA=0x1DF01E0");
    }

    [Token(Token = "0x6004A82")]
    [Address(RVA = "0x1DF0450", Offset = "0x1DEEE50", VA = "0x181DF0450")]
    private void OnRenderImageInternal(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A82 token=0x6004A82 RVA=0x1DF0450");
    }

    [Token(Token = "0x6004A83")]
    [Address(RVA = "0x1DF3030", Offset = "0x1DF1A30", VA = "0x181DF3030")]
    private void HandleGodrays(RenderTexture quarterResMain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A83 token=0x6004A83 RVA=0x1DF3030");
    }

    [Token(Token = "0x6004A84")]
    [Address(RVA = "0x1DF3410", Offset = "0x1DF1E10", VA = "0x181DF3410")]
    public void SetIdentityLut(bool secondary = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A84 token=0x6004A84 RVA=0x1DF3410");
    }

    [Token(Token = "0x6004A85")]
    [Address(RVA = "0x1DF38E0", Offset = "0x1DF22E0", VA = "0x181DF38E0")]
    public bool ValidDimensions(Texture2D tex2d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A85 token=0x6004A85 RVA=0x1DF38E0");
    }

    [Token(Token = "0x6004A86")]
    [Address(RVA = "0x1DF3A10", Offset = "0x1DF2410", VA = "0x181DF3A10")]
    public void AddDependantEffectExposure(PrismEffects pe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A86 token=0x6004A86 RVA=0x1DF3A10");
    }

    [Token(Token = "0x6004A87")]
    [Address(RVA = "0x1DF3BC0", Offset = "0x1DF25C0", VA = "0x181DF3BC0")]
    public void Convert(Texture2D temp2DTex, bool secondaryLut = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A87 token=0x6004A87 RVA=0x1DF3BC0");
    }

    [Token(Token = "0x6004A88")]
    [Address(RVA = "0x1DF42A0", Offset = "0x1DF2CA0", VA = "0x181DF42A0")]
    public PrismEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A88 token=0x6004A88 RVA=0x1DF42A0");
    }

    [Token(Token = "0x6004A89")]
    [Address(RVA = "0x1DF46C0", Offset = "0x1DF30C0", VA = "0x181DF46C0")]
    static PrismEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A89 token=0x6004A89 RVA=0x1DF46C0");
    }
}
