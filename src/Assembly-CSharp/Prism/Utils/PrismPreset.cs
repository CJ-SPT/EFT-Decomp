// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Prism.Utils;

[Serializable]
[Token(Token = "0x20012F0")]
public class PrismPreset : ScriptableObject
{
    [Token(Token = "0x4007280")]
    [FieldOffset(Offset = "0x18")]
    public string PresetDescription;

    [Token(Token = "0x4007281")]
    [FieldOffset(Offset = "0x20")]
    public PrismPresetType presetType;

    [Token(Token = "0x4007282")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    public bool useBloom;

    [Token(Token = "0x4007283")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    public BloomType bloomType;

    [Token(Token = "0x4007284")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    public bool bloomUseScreenBlend;

    [Token(Token = "0x4007285")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    public int bloomDownsample;

    [Token(Token = "0x4007286")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    public int bloomBlurPasses;

    [Token(Token = "0x4007287")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public float bloomIntensity;

    [Token(Token = "0x4007288")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    public float bloomThreshold;

    [Token(Token = "0x4007289")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    public bool useBloomStability;

    [Token(Token = "0x400728A")]
    [FieldOffset(Offset = "0x41")]
    [SerializeField]
    public bool useBloomLensdirt;

    [Token(Token = "0x400728B")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    public float bloomLensdirtIntensity;

    [Token(Token = "0x400728C")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    public Texture2D bloomLensdirtTexture;

    [Token(Token = "0x400728D")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    public bool useFullScreenBlur;

    [Token(Token = "0x400728E")]
    [FieldOffset(Offset = "0x51")]
    [SerializeField]
    public bool useUIBlur;

    [Token(Token = "0x400728F")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    public int uiBlurGrabTextureFromPassNumber;

    [Token(Token = "0x4007290")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    public bool useFog;

    [Token(Token = "0x4007291")]
    [FieldOffset(Offset = "0x59")]
    [SerializeField]
    public bool fogAffectSkybox;

    [Token(Token = "0x4007292")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    public float fogIntensity;

    [Token(Token = "0x4007293")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    public float fogHeight;

    [Token(Token = "0x4007294")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    public float fogStartPoint;

    [Token(Token = "0x4007295")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    public float fogDistance;

    [Token(Token = "0x4007296")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    public Color fogColor;

    [Token(Token = "0x4007297")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    public Color fogEndColor;

    [Token(Token = "0x4007298")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    public bool useDoF;

    [Token(Token = "0x4007299")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    public float dofRadius;

    [Token(Token = "0x400729A")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    public DoFSamples dofSampleCount;

    [Token(Token = "0x400729B")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    public float dofBokehFactor;

    [Token(Token = "0x400729C")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    public float dofFocusPoint;

    [Token(Token = "0x400729D")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    public float dofFocusDistance;

    [Token(Token = "0x400729E")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    public bool useNearBlur;

    [Token(Token = "0x400729F")]
    [FieldOffset(Offset = "0xA5")]
    [SerializeField]
    public bool dofBlurSkybox;

    [Token(Token = "0x40072A0")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    public float dofNearFocusDistance;

    [Token(Token = "0x40072A1")]
    [FieldOffset(Offset = "0xAC")]
    [SerializeField]
    public bool dofForceEnableMedian;

    [Token(Token = "0x40072A2")]
    [FieldOffset(Offset = "0xAD")]
    [SerializeField]
    public bool useAmbientObscurance;

    [Token(Token = "0x40072A3")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    public float aoIntensity;

    [Token(Token = "0x40072A4")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    public float aoRadius;

    [Token(Token = "0x40072A5")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    public float aoBias;

    [Token(Token = "0x40072A6")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    public bool aoDownsample;

    [Token(Token = "0x40072A7")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    public int aoBlurIterations;

    [Token(Token = "0x40072A8")]
    [FieldOffset(Offset = "0xC4")]
    [SerializeField]
    public float aoBlurFilterDistance;

    [Token(Token = "0x40072A9")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    public bool useAODistanceCutoff;

    [Token(Token = "0x40072AA")]
    [FieldOffset(Offset = "0xCC")]
    [SerializeField]
    public float aoDistanceCutoffLength;

    [Token(Token = "0x40072AB")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    public float aoDistanceCutoffStart;

    [Token(Token = "0x40072AC")]
    [FieldOffset(Offset = "0xD4")]
    [SerializeField]
    public SampleCount aoSampleCount;

    [Token(Token = "0x40072AD")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    public AOBlurType aoBlurType;

    [Token(Token = "0x40072AE")]
    [FieldOffset(Offset = "0xDC")]
    [SerializeField]
    public float aoLightingContribution;

    [Token(Token = "0x40072AF")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    public bool useChromaticAb;

    [Token(Token = "0x40072B0")]
    [FieldOffset(Offset = "0xE4")]
    [SerializeField]
    public AberrationType aberrationType;

    [Token(Token = "0x40072B1")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    public float chromIntensity;

    [Token(Token = "0x40072B2")]
    [FieldOffset(Offset = "0xEC")]
    [SerializeField]
    public float chromStart;

    [Token(Token = "0x40072B3")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    public float chromEnd;

    [Token(Token = "0x40072B4")]
    [FieldOffset(Offset = "0xF4")]
    [SerializeField]
    public bool useChromaticBlur;

    [Token(Token = "0x40072B5")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    public float chromaticBlurWidth;

    [Token(Token = "0x40072B6")]
    [FieldOffset(Offset = "0xFC")]
    [SerializeField]
    public bool useVignette;

    [Token(Token = "0x40072B7")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    public float vignetteStart;

    [Token(Token = "0x40072B8")]
    [FieldOffset(Offset = "0x104")]
    [SerializeField]
    public float vignetteEnd;

    [Token(Token = "0x40072B9")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    public float vignetteIntensity;

    [Token(Token = "0x40072BA")]
    [FieldOffset(Offset = "0x10C")]
    [SerializeField]
    public Color vignetteColor;

    [Token(Token = "0x40072BB")]
    [FieldOffset(Offset = "0x11C")]
    [SerializeField]
    public bool useNoise;

    [Token(Token = "0x40072BC")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    public float noiseIntensity;

    [Token(Token = "0x40072BD")]
    [FieldOffset(Offset = "0x124")]
    [SerializeField]
    public bool useTonemap;

    [Token(Token = "0x40072BE")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    public TonemapType toneType;

    [Token(Token = "0x40072BF")]
    [FieldOffset(Offset = "0x12C")]
    [SerializeField]
    public Vector3 toneValues;

    [Token(Token = "0x40072C0")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    public Vector3 secondaryToneValues;

    [Token(Token = "0x40072C1")]
    [FieldOffset(Offset = "0x144")]
    [SerializeField]
    public bool useGammaCorrection;

    [Token(Token = "0x40072C2")]
    [FieldOffset(Offset = "0x148")]
    [SerializeField]
    public float gammaValue;

    [Token(Token = "0x40072C3")]
    [FieldOffset(Offset = "0x14C")]
    [SerializeField]
    public bool useExposure;

    [Token(Token = "0x40072C4")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    public float exposureSpeed;

    [Token(Token = "0x40072C5")]
    [FieldOffset(Offset = "0x154")]
    [SerializeField]
    public float exposureMiddleGrey;

    [Token(Token = "0x40072C6")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    public float exposureLowerLimit;

    [Token(Token = "0x40072C7")]
    [FieldOffset(Offset = "0x15C")]
    [SerializeField]
    public float exposureUpperLimit;

    [Token(Token = "0x40072C8")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    public bool useLUT;

    [Token(Token = "0x40072C9")]
    [FieldOffset(Offset = "0x168")]
    [SerializeField]
    public string lutPath;

    [Token(Token = "0x40072CA")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    public float lutIntensity;

    [Token(Token = "0x40072CB")]
    [FieldOffset(Offset = "0x178")]
    [SerializeField]
    public Texture2D twoDLookupTex;

    [Token(Token = "0x40072CC")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    public bool useSecondLut;

    [Token(Token = "0x40072CD")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    public string secondaryLutPath;

    [Token(Token = "0x40072CE")]
    [FieldOffset(Offset = "0x190")]
    [SerializeField]
    public Texture2D secondaryTwoDLookupTex;

    [Token(Token = "0x40072CF")]
    [FieldOffset(Offset = "0x198")]
    [SerializeField]
    public float secondaryLutLerpAmount;

    [Token(Token = "0x40072D0")]
    [FieldOffset(Offset = "0x19C")]
    [SerializeField]
    public bool useNV;

    [Token(Token = "0x40072D1")]
    [FieldOffset(Offset = "0x1A0")]
    [SerializeField]
    public Color nvColor;

    [Token(Token = "0x40072D2")]
    [FieldOffset(Offset = "0x1B0")]
    [SerializeField]
    public Color nvBleachColor;

    [Token(Token = "0x40072D3")]
    [FieldOffset(Offset = "0x1C0")]
    [SerializeField]
    public float nvLightingContrib;

    [Token(Token = "0x40072D4")]
    [FieldOffset(Offset = "0x1C4")]
    [SerializeField]
    public float nvLightSensitivity;

    [Token(Token = "0x40072D5")]
    [FieldOffset(Offset = "0x1C8")]
    [SerializeField]
    public bool useRays;

    [Token(Token = "0x40072D6")]
    [FieldOffset(Offset = "0x1CC")]
    [SerializeField]
    public float rayWeight;

    [Token(Token = "0x40072D7")]
    [FieldOffset(Offset = "0x1D0")]
    [SerializeField]
    public Color rayColor;

    [Token(Token = "0x40072D8")]
    [FieldOffset(Offset = "0x1E0")]
    [SerializeField]
    public Color rayThreshold;

    [Token(Token = "0x6007AE6")]
    [Address(RVA = "0x226EA70", Offset = "0x226D470", VA = "0x18226EA70")]
    public PrismPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AE6 token=0x6007AE6 RVA=0x226EA70");
    }
}
