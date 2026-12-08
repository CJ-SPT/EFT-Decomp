// NATIVE-BACKED GAME SOURCE. Ultimate Bloom; original reviewed leaves retained.
// Evidence: evidence/renderstack-ultimate-bloom-recovery.json; evidence/renderstack-ultimate-bloom-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.UltimateBloomStructure;

[Token(Token = "0x200003B")]
public class UltimateBloom : IImageEffect
{
    [Token(Token = "0x200003C")]
    private sealed class RTHandle
    {
        [Token(Token = "0x400017E")]
        [FieldOffset(Offset = "0x10")]
        public readonly int Id;

        [Token(Token = "0x400017F")]
        [FieldOffset(Offset = "0x14")]
        public readonly int Width;

        [Token(Token = "0x4000180")]
        [FieldOffset(Offset = "0x18")]
        public readonly int Height;

        [Token(Token = "0x4000181")]
        [FieldOffset(Offset = "0x1C")]
        public readonly int Depth;

        [Token(Token = "0x4000182")]
        [FieldOffset(Offset = "0x20")]
        public readonly RenderTextureFormat Format;

        [Token(Token = "0x4000183")]
        [FieldOffset(Offset = "0x28")]
        public readonly RenderTargetIdentifier Target;

        [Token(Token = "0x600015A")]
        [Address(RVA = "0x4A05810", Offset = "0x4A04210", VA = "0x184A05810")]
        public RTHandle(int id, int width, int height, int depth, RenderTextureFormat format)
        {
            // Reimplemented token=0x0600015A; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            Id = id;
            Width = width;
            Height = height;
            Depth = depth;
            Format = format;
            Target = new RenderTargetIdentifier(id);
        }
    }

    [Token(Token = "0x200003D")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000184")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<UltimateBloomSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000145")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MaskTexId = Shader.PropertyToID("_MaskTex");

    [Token(Token = "0x4000146")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int IntensityId = Shader.PropertyToID("_Intensity");

    [Token(Token = "0x4000147")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int FlareIntensityId = Shader.PropertyToID("_FlareIntensity");

    [Token(Token = "0x4000148")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ColorBufferId = Shader.PropertyToID("_ColorBuffer");

    [Token(Token = "0x4000149")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int FlareTextureId = Shader.PropertyToID("_FlareTexture");

    [Token(Token = "0x400014A")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int AdditiveTextureId = Shader.PropertyToID("_AdditiveTexture");

    [Token(Token = "0x400014B")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int BrightTextureId = Shader.PropertyToID("_brightTexture");

    [Token(Token = "0x400014C")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int DirtIntensityId = Shader.PropertyToID("_DirtIntensity");

    [Token(Token = "0x400014D")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int DirtLightIntensityId = Shader.PropertyToID("_DirtLightIntensity");

    [Token(Token = "0x400014E")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int ScreenMaxIntensityId = Shader.PropertyToID("_ScreenMaxIntensity");

    [Token(Token = "0x400014F")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int CurveExposureId = Shader.PropertyToID("_CurveExposure");

    [Token(Token = "0x4000150")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int KId = Shader.PropertyToID("_K");

    [Token(Token = "0x4000151")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int CrossoverId = Shader.PropertyToID("_Crossover");

    [Token(Token = "0x4000152")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int ToeId = Shader.PropertyToID("_Toe");

    [Token(Token = "0x4000153")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int ShoulderId = Shader.PropertyToID("_Shoulder");

    [Token(Token = "0x4000154")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int MaxValueId = Shader.PropertyToID("_MaxValue");

    [Token(Token = "0x4000155")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int ThreshholdId = Shader.PropertyToID("_Threshhold");

    [Token(Token = "0x4000156")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int OffsetInfosId = Shader.PropertyToID("_OffsetInfos");

    [Token(Token = "0x4000157")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int TintId = Shader.PropertyToID("_Tint");

    [Token(Token = "0x4000158")]
    [FieldOffset(Offset = "0x10")]
    private readonly UltimateBloomProfile _profile;

    [Token(Token = "0x4000159")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<UltimateBloomSettings> _value;

    [Token(Token = "0x400015A")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<RTHandle> _temporaryRts = new List<RTHandle>();

    [Token(Token = "0x400015B")]
    [FieldOffset(Offset = "0x28")]
    private int _temporaryRtIndex;

    [Token(Token = "0x400015C")]
    [FieldOffset(Offset = "0x2C")]
    private int _mLastDownscaleCount = 5;

    [Token(Token = "0x400015D")]
    [FieldOffset(Offset = "0x30")]
    private int _mLastAnamorphicDownscaleCount;

    [Token(Token = "0x400015E")]
    [FieldOffset(Offset = "0x38")]
    private bool[] _mBufferUsage;

    [Token(Token = "0x400015F")]
    [FieldOffset(Offset = "0x40")]
    private RenderTextureFormat _mFormat;

    [Token(Token = "0x4000160")]
    [FieldOffset(Offset = "0x48")]
    private RTHandle[] _mAnamorphicUpscales;

    [Token(Token = "0x4000161")]
    [FieldOffset(Offset = "0x50")]
    private RTHandle[] _mDownSamples;

    [Token(Token = "0x4000162")]
    [FieldOffset(Offset = "0x58")]
    private RTHandle[] _mUpSamples;

    [Token(Token = "0x4000163")]
    [FieldOffset(Offset = "0x60")]
    private RTHandle _mLastBloomUpsample;

    [Token(Token = "0x4000164")]
    [FieldOffset(Offset = "0x68")]
    private Material _mSamplingMaterial;

    [Token(Token = "0x4000165")]
    [FieldOffset(Offset = "0x70")]
    private Material _mCombineMaterial;

    [Token(Token = "0x4000166")]
    [FieldOffset(Offset = "0x78")]
    private Material _mBrightpassMaterial;

    [Token(Token = "0x4000167")]
    [FieldOffset(Offset = "0x80")]
    private CommandBuffer _commandBuffer;

    [Token(Token = "0x4000168")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private float m_SamplingMinHeight__BackingField;

    [Token(Token = "0x4000169")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private float[] m_ResSamplingPixelCount__BackingField;

    [Token(Token = "0x400016A")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private SamplingMode m_SamplingMode__BackingField;

    [Token(Token = "0x400016B")]
    [FieldOffset(Offset = "0x9C")]
    [CompilerGenerated]
    private BlendMode m_BlendMode__BackingField;

    [Token(Token = "0x400016C")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private float m_ScreenMaxIntensity__BackingField;

    [Token(Token = "0x400016D")]
    [FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private int m_DownscaleCount__BackingField;

    [Token(Token = "0x400016E")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private BloomIntensityManagement m_IntensityManagement__BackingField;

    [Token(Token = "0x400016F")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private float[] m_BloomIntensities__BackingField;

    [Token(Token = "0x4000170")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Color[] m_BloomColors__BackingField;

    [Token(Token = "0x4000171")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private bool[] m_BloomUsages__BackingField;

    [Token(Token = "0x4000172")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private DeluxeFilmicCurve m_BloomCurve__BackingField;

    [Token(Token = "0x4000173")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private int m_AnamorphicDownscaleCount__BackingField;

    [Token(Token = "0x4000174")]
    [FieldOffset(Offset = "0xD4")]
    [CompilerGenerated]
    private int m_AnamorphicBlurPass__BackingField;

    [Token(Token = "0x4000175")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private float[] m_AnamorphicBloomIntensities__BackingField;

    [Token(Token = "0x4000176")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Color[] m_AnamorphicBloomColors__BackingField;

    [Token(Token = "0x4000177")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private bool[] m_AnamorphicBloomUsages__BackingField;

    [Token(Token = "0x4000178")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private bool m_AnamorphicSmallVerticalBlur__BackingField;

    [Token(Token = "0x4000179")]
    [FieldOffset(Offset = "0xF4")]
    [CompilerGenerated]
    private BloomSamplingQuality m_UpsamplingQuality__BackingField;

    [Token(Token = "0x400017A")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private bool m_TemporalStableDownsampling__BackingField;

    [Token(Token = "0x400017B")]
    [FieldOffset(Offset = "0xF9")]
    [CompilerGenerated]
    private bool m_DirectDownSample__BackingField;

    [Token(Token = "0x400017C")]
    [FieldOffset(Offset = "0xFA")]
    [CompilerGenerated]
    private bool m_DirectUpsample__BackingField;

    [Token(Token = "0x400017D")]
    [FieldOffset(Offset = "0xFB")]
    [CompilerGenerated]
    private bool m_InvertImage__BackingField;

    [Token(Token = "0x17000069")]
    public VolumeValue<UltimateBloomSettings> VolumeValue
    {
        [Token(Token = "0x600010F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600010F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700006A")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000114")]
        [Address(RVA = "0x49FFA30", Offset = "0x49FE430", VA = "0x1849FFA30", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000114; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x6000115")]
        [Address(RVA = "0x49FFA80", Offset = "0x49FE480", VA = "0x1849FFA80", Slot = "5")]
        set
        {
            // Reimplemented token=0x06000115; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            UltimateBloomSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x1700006B")]
    public float m_SamplingMinHeight
    {
        [Token(Token = "0x6000116")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000116 nativeRVA=0x8094C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_SamplingMinHeight__BackingField;
        }
        [Token(Token = "0x6000117")]
        [Address(RVA = "0x8094D0", Offset = "0x807ED0", VA = "0x1808094D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000117 nativeRVA=0x8094D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_SamplingMinHeight__BackingField = value;
        }
    }

    [Token(Token = "0x1700006C")]
    public float[] m_ResSamplingPixelCount
    {
        [Token(Token = "0x6000118")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000118 nativeRVA=0x702D30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_ResSamplingPixelCount__BackingField;
        }
        [Token(Token = "0x6000119")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000119; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            this.m_ResSamplingPixelCount__BackingField = value;
        }
    }

    [Token(Token = "0x1700006D")]
    public SamplingMode m_SamplingMode
    {
        [Token(Token = "0x600011A")]
        [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600011A nativeRVA=0xA3E400.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_SamplingMode__BackingField;
        }
        [Token(Token = "0x600011B")]
        [Address(RVA = "0xA3E410", Offset = "0xA3CE10", VA = "0x180A3E410")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600011B nativeRVA=0xA3E410.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_SamplingMode__BackingField = value;
        }
    }

    [Token(Token = "0x1700006E")]
    public BlendMode m_BlendMode
    {
        [Token(Token = "0x600011C")]
        [Address(RVA = "0x906230", Offset = "0x904C30", VA = "0x180906230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600011C nativeRVA=0x906230.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_BlendMode__BackingField;
        }
        [Token(Token = "0x600011D")]
        [Address(RVA = "0x2086140", Offset = "0x2084B40", VA = "0x182086140")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600011D nativeRVA=0x2086140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_BlendMode__BackingField = value;
        }
    }

    [Token(Token = "0x1700006F")]
    public float m_ScreenMaxIntensity
    {
        [Token(Token = "0x600011E")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600011E nativeRVA=0x87D2B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_ScreenMaxIntensity__BackingField;
        }
        [Token(Token = "0x600011F")]
        [Address(RVA = "0xA8CCE0", Offset = "0xA8B6E0", VA = "0x180A8CCE0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600011F nativeRVA=0xA8CCE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_ScreenMaxIntensity__BackingField = value;
        }
    }

    [Token(Token = "0x17000070")]
    public int m_DownscaleCount
    {
        [Token(Token = "0x6000120")]
        [Address(RVA = "0x7298D0", Offset = "0x7282D0", VA = "0x1807298D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000120 nativeRVA=0x7298D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_DownscaleCount__BackingField;
        }
        [Token(Token = "0x6000121")]
        [Address(RVA = "0x7298E0", Offset = "0x7282E0", VA = "0x1807298E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000121 nativeRVA=0x7298E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_DownscaleCount__BackingField = value;
        }
    }

    [Token(Token = "0x17000071")]
    public BloomIntensityManagement m_IntensityManagement
    {
        [Token(Token = "0x6000122")]
        [Address(RVA = "0x7298F0", Offset = "0x7282F0", VA = "0x1807298F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000122 nativeRVA=0x7298F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_IntensityManagement__BackingField;
        }
        [Token(Token = "0x6000123")]
        [Address(RVA = "0x729900", Offset = "0x728300", VA = "0x180729900")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000123 nativeRVA=0x729900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_IntensityManagement__BackingField = value;
        }
    }

    [Token(Token = "0x17000072")]
    public float[] m_BloomIntensities
    {
        [Token(Token = "0x6000124")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000124 nativeRVA=0x722BC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_BloomIntensities__BackingField;
        }
        [Token(Token = "0x6000125")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000125; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            this.m_BloomIntensities__BackingField = value;
        }
    }

    [Token(Token = "0x17000073")]
    public Color[] m_BloomColors
    {
        [Token(Token = "0x6000126")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000126 nativeRVA=0x722C30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_BloomColors__BackingField;
        }
        [Token(Token = "0x6000127")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000127; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            this.m_BloomColors__BackingField = value;
        }
    }

    [Token(Token = "0x17000074")]
    public bool[] m_BloomUsages
    {
        [Token(Token = "0x6000128")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000128 nativeRVA=0x722CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_BloomUsages__BackingField;
        }
        [Token(Token = "0x6000129")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000129; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            this.m_BloomUsages__BackingField = value;
        }
    }

    [Token(Token = "0x17000075")]
    public DeluxeFilmicCurve m_BloomCurve
    {
        [Token(Token = "0x600012A")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600012A nativeRVA=0x722D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_BloomCurve__BackingField;
        }
        [Token(Token = "0x600012B")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600012B; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            this.m_BloomCurve__BackingField = value;
        }
    }

    [Token(Token = "0x17000076")]
    public int m_AnamorphicDownscaleCount
    {
        [Token(Token = "0x600012C")]
        [Address(RVA = "0x729A30", Offset = "0x728430", VA = "0x180729A30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600012C nativeRVA=0x729A30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_AnamorphicDownscaleCount__BackingField;
        }
        [Token(Token = "0x600012D")]
        [Address(RVA = "0x729A40", Offset = "0x728440", VA = "0x180729A40")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600012D nativeRVA=0x729A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_AnamorphicDownscaleCount__BackingField = value;
        }
    }

    [Token(Token = "0x17000077")]
    public int m_AnamorphicBlurPass
    {
        [Token(Token = "0x600012E")]
        [Address(RVA = "0x729A50", Offset = "0x728450", VA = "0x180729A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600012E nativeRVA=0x729A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_AnamorphicBlurPass__BackingField;
        }
        [Token(Token = "0x600012F")]
        [Address(RVA = "0x729A60", Offset = "0x728460", VA = "0x180729A60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600012F nativeRVA=0x729A60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_AnamorphicBlurPass__BackingField = value;
        }
    }

    [Token(Token = "0x17000078")]
    public float[] m_AnamorphicBloomIntensities
    {
        [Token(Token = "0x6000130")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000130 nativeRVA=0x722DE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_AnamorphicBloomIntensities__BackingField;
        }
        [Token(Token = "0x6000131")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000131; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            this.m_AnamorphicBloomIntensities__BackingField = value;
        }
    }

    [Token(Token = "0x17000079")]
    public Color[] m_AnamorphicBloomColors
    {
        [Token(Token = "0x6000132")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000132 nativeRVA=0x722E50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_AnamorphicBloomColors__BackingField;
        }
        [Token(Token = "0x6000133")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000133; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            this.m_AnamorphicBloomColors__BackingField = value;
        }
    }

    [Token(Token = "0x1700007A")]
    public bool[] m_AnamorphicBloomUsages
    {
        [Token(Token = "0x6000134")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000134 nativeRVA=0x722EC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_AnamorphicBloomUsages__BackingField;
        }
        [Token(Token = "0x6000135")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000135; native variants in evidence/renderstack-ultimate-bloom-native.json.
            // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
            this.m_AnamorphicBloomUsages__BackingField = value;
        }
    }

    [Token(Token = "0x1700007B")]
    public bool m_AnamorphicSmallVerticalBlur
    {
        [Token(Token = "0x6000136")]
        [Address(RVA = "0xCAB080", Offset = "0xCA9A80", VA = "0x180CAB080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000136 nativeRVA=0xCAB080.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_AnamorphicSmallVerticalBlur__BackingField;
        }
        [Token(Token = "0x6000137")]
        [Address(RVA = "0xFAF380", Offset = "0xFADD80", VA = "0x180FAF380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000137 nativeRVA=0xFAF380.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_AnamorphicSmallVerticalBlur__BackingField = value;
        }
    }

    [Token(Token = "0x1700007C")]
    public BloomSamplingQuality m_UpsamplingQuality
    {
        [Token(Token = "0x6000138")]
        [Address(RVA = "0x729B50", Offset = "0x728550", VA = "0x180729B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000138 nativeRVA=0x729B50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_UpsamplingQuality__BackingField;
        }
        [Token(Token = "0x6000139")]
        [Address(RVA = "0x729B60", Offset = "0x728560", VA = "0x180729B60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000139 nativeRVA=0x729B60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_UpsamplingQuality__BackingField = value;
        }
    }

    [Token(Token = "0x1700007D")]
    public bool m_TemporalStableDownsampling
    {
        [Token(Token = "0x600013A")]
        [Address(RVA = "0x777450", Offset = "0x775E50", VA = "0x180777450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600013A nativeRVA=0x777450.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_TemporalStableDownsampling__BackingField;
        }
        [Token(Token = "0x600013B")]
        [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600013B nativeRVA=0x7C3D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_TemporalStableDownsampling__BackingField = value;
        }
    }

    [Token(Token = "0x1700007E")]
    public bool m_DirectDownSample
    {
        [Token(Token = "0x600013C")]
        [Address(RVA = "0x777510", Offset = "0x775F10", VA = "0x180777510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600013C nativeRVA=0x777510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_DirectDownSample__BackingField;
        }
        [Token(Token = "0x600013D")]
        [Address(RVA = "0x1401590", Offset = "0x13FFF90", VA = "0x181401590")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600013D nativeRVA=0x1401590.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_DirectDownSample__BackingField = value;
        }
    }

    [Token(Token = "0x1700007F")]
    public bool m_DirectUpsample
    {
        [Token(Token = "0x600013E")]
        [Address(RVA = "0x2835FA0", Offset = "0x28349A0", VA = "0x182835FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600013E nativeRVA=0x2835FA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_DirectUpsample__BackingField;
        }
        [Token(Token = "0x600013F")]
        [Address(RVA = "0x2835FB0", Offset = "0x28349B0", VA = "0x182835FB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600013F nativeRVA=0x2835FB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_DirectUpsample__BackingField = value;
        }
    }

    [Token(Token = "0x17000080")]
    public bool m_InvertImage
    {
        [Token(Token = "0x6000140")]
        [Address(RVA = "0x49FFB20", Offset = "0x49FE520", VA = "0x1849FFB20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000140 nativeRVA=0x49FFB20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.m_InvertImage__BackingField;
        }
        [Token(Token = "0x6000141")]
        [Address(RVA = "0x49FFB30", Offset = "0x49FE530", VA = "0x1849FFB30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000141 nativeRVA=0x49FFB30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.m_InvertImage__BackingField = value;
        }
    }

    [Token(Token = "0x6000110")]
    [Address(RVA = "0x49FF250", Offset = "0x49FDC50", VA = "0x1849FF250")]
    private RTHandle GetTemporaryRT(int width, int height, int depth, RenderTextureFormat format)
    {
        // Reimplemented token=0x06000110; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        width = Mathf.Max(1, width);
        height = Mathf.Max(1, height);
        if (_temporaryRtIndex == _temporaryRts.Count)
        {
            int id = Shader.PropertyToID(string.Format("_UltimateBloom_Temporary{0}", _temporaryRtIndex));
            _temporaryRts.Add(new RTHandle(id, width, height, depth, format));
        }
        RTHandle result = _temporaryRts[_temporaryRtIndex];
        if (result.Width != width || result.Height != height || result.Depth != depth || result.Format != format)
        {
            result = new RTHandle(result.Id, width, height, depth, format);
            _temporaryRts[_temporaryRtIndex] = result;
        }
        _temporaryRtIndex = unchecked(_temporaryRtIndex + 1);
        _commandBuffer.GetTemporaryRT(
            result.Id,
            width,
            height,
            depth,
            FilterMode.Bilinear,
            format,
            RenderTextureReadWrite.Default,
            1,
            false
        );
        return result;
    }

    [Token(Token = "0x6000111")]
    [Address(RVA = "0x49FF5D0", Offset = "0x49FDFD0", VA = "0x1849FF5D0")]
    private void ReleaseTemporaryRTs()
    {
        // Reimplemented token=0x06000111; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        for (int i = _temporaryRtIndex - 1; i >= 0; i--)
        {
            _commandBuffer.ReleaseTemporaryRT(_temporaryRts[i].Id);
        }
    }

    [Token(Token = "0x6000112")]
    [Address(RVA = "0x49FF700", Offset = "0x49FE100", VA = "0x1849FF700")]
    private void SetGlobalTexture(int nameId, RTHandle texture)
    {
        // Reimplemented token=0x06000112; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        CommandBuffer command = _commandBuffer;
        RenderTargetIdentifier target = texture != null ? texture.Target : Texture2D.blackTexture;
        command.SetGlobalTexture(nameId, target, RenderTextureSubElement.Default);
    }

    [Token(Token = "0x6000113")]
    [Address(RVA = "0x49FF890", Offset = "0x49FE290", VA = "0x1849FF890")]
    private void SetGlobalTexture(int nameId, Texture texture)
    {
        // Reimplemented token=0x06000113; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        CommandBuffer command = _commandBuffer;
        command.SetGlobalTexture(nameId, texture ? texture : Texture2D.blackTexture, RenderTextureSubElement.Default);
    }

    [Token(Token = "0x6000142")]
    [Address(RVA = "0x49FFB40", Offset = "0x49FE540", VA = "0x1849FFB40")]
    public UltimateBloom(ImageEffectContext context, UltimateBloomProfile profile)
    {
        // Reimplemented token=0x06000142; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        _profile = profile;
        UltimateBloomSettings initial = new UltimateBloomSettings
        {
            Enabled = profile.IsEnabled,
            Intensity = profile.m_BloomIntensity,
            Threshold = profile.m_BloomThreshhold,
            Tint = profile.m_BloomThreshholdColor,
            AnamorphicEnabled = profile.m_UseAnamorphicFlare,
            AnamorphicIntensity = profile.m_AnamorphicFlareIntensity,
            Direction = profile.m_AnamorphicDirection,
            Stretch = profile.m_AnamorphicScale,
            DirtIntensity = profile.DirtIntensity,
            DirtLightIntensity = profile.DirtLightIntensity,
        };
        _value = new VolumeValue<UltimateBloomSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<UltimateBloomSettings>.Normalizer(UltimateBloomSettings.Normalize)
        );
        m_SamplingMinHeight = profile.m_SamplingMinHeight;
        m_ResSamplingPixelCount = profile.m_ResSamplingPixelCount;
        m_SamplingMode = profile.m_SamplingMode;
        m_BlendMode = profile.m_BlendMode;
        m_ScreenMaxIntensity = profile.m_ScreenMaxIntensity;
        m_DownscaleCount = profile.m_DownscaleCount;
        m_IntensityManagement = profile.m_IntensityManagement;
        m_BloomIntensities = profile.m_BloomIntensities;
        m_BloomColors = profile.m_BloomColors;
        m_BloomUsages = profile.m_BloomUsages;
        m_BloomCurve = profile.m_BloomCurve;
        m_AnamorphicDownscaleCount = profile.m_AnamorphicDownscaleCount;
        m_AnamorphicBlurPass = profile.m_AnamorphicBlurPass;
        m_AnamorphicBloomIntensities = profile.m_AnamorphicBloomIntensities;
        m_AnamorphicBloomColors = profile.m_AnamorphicBloomColors;
        m_AnamorphicBloomUsages = profile.m_AnamorphicBloomUsages;
        m_AnamorphicSmallVerticalBlur = profile.m_AnamorphicSmallVerticalBlur;
        m_UpsamplingQuality = profile.m_UpsamplingQuality;
        m_TemporalStableDownsampling = profile.m_TemporalStableDownsampling;
        m_DirectDownSample = profile.m_DirectDownSample;
        m_DirectUpsample = profile.m_DirectUpsample;
        m_InvertImage = profile.m_InvertImage;
    }

    [Token(Token = "0x6000143")]
    [Address(RVA = "0x4A00440", Offset = "0x49FEE40", VA = "0x184A00440", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x06000143; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        _value.Dispose();
        CleanResources();
    }

    [Token(Token = "0x6000144")]
    [Address(RVA = "0x4A00540", Offset = "0x49FEF40", VA = "0x184A00540", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x06000144; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        _commandBuffer = context.CommandBuffer;
        return OnRenderImageInternal(context.Source, context.Destination, context);
    }

    [Token(Token = "0x6000145")]
    [Address(RVA = "0x4A005D0", Offset = "0x49FEFD0", VA = "0x184A005D0")]
    private void CreateMaterials()
    {
        // Reimplemented token=0x06000145; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        if (m_BloomIntensities == null || m_BloomIntensities.Length < 8)
        {
            m_BloomIntensities = new float[8];
            for (int i = 0; i < 8; i++)
                m_BloomIntensities[i] = 1f;
        }
        if (m_BloomColors == null || m_BloomColors.Length < 8)
        {
            m_BloomColors = new Color[8];
            for (int i = 0; i < 8; i++)
                m_BloomColors[i] = Color.white;
        }
        if (m_BloomUsages == null || m_BloomUsages.Length < 8)
        {
            m_BloomUsages = new bool[8];
            for (int i = 0; i < 8; i++)
                m_BloomUsages[i] = true;
        }
        if (m_AnamorphicBloomIntensities == null || m_AnamorphicBloomIntensities.Length < 8)
        {
            m_AnamorphicBloomIntensities = new float[8];
            for (int i = 0; i < 8; i++)
                m_AnamorphicBloomIntensities[i] = 1f;
        }
        if (m_AnamorphicBloomColors == null || m_AnamorphicBloomColors.Length < 8)
        {
            m_AnamorphicBloomColors = new Color[8];
            for (int i = 0; i < 8; i++)
                m_AnamorphicBloomColors[i] = Color.white;
        }
        if (m_AnamorphicBloomUsages == null || m_AnamorphicBloomUsages.Length < 8)
        {
            m_AnamorphicBloomUsages = new bool[8];
            for (int i = 0; i < 8; i++)
                m_AnamorphicBloomUsages[i] = true;
        }
        if (!_mSamplingMaterial)
        {
            _mDownSamples = new RTHandle[GetNeededDownsamples()];
            _mUpSamples = new RTHandle[m_DownscaleCount];
            _mAnamorphicUpscales = new RTHandle[m_AnamorphicDownscaleCount];
            _mSamplingMaterial = CreateMaterial(_profile.SamplingShader);
        }
        if (!_mBrightpassMaterial)
            _mBrightpassMaterial = CreateMaterial(_profile.BrightpassShader);
        if (!_mCombineMaterial)
            _mCombineMaterial = CreateMaterial(_profile.CombineShader);
    }

    [Token(Token = "0x6000146")]
    [Address(RVA = "0x4A01020", Offset = "0x49FFA20", VA = "0x184A01020")]
    private void CleanResources()
    {
        // Reimplemented token=0x06000146; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        RenderStackUtils.SafeDestroy(_mSamplingMaterial);
        _mSamplingMaterial = null;
        RenderStackUtils.SafeDestroy(_mCombineMaterial);
        _mCombineMaterial = null;
        RenderStackUtils.SafeDestroy(_mBrightpassMaterial);
        _mBrightpassMaterial = null;
    }

    [Token(Token = "0x6000147")]
    [Address(RVA = "0x4A01190", Offset = "0x49FFB90", VA = "0x184A01190")]
    private int GetNeededDownsamples()
    {
        // Reimplemented token=0x06000147; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        UltimateBloomSettings current = _value.Current;
        return Mathf.Max(0, Mathf.Max(m_DownscaleCount, current.AnamorphicEnabled ? m_AnamorphicDownscaleCount : 0));
    }

    [Token(Token = "0x6000148")]
    [Address(RVA = "0x4A01230", Offset = "0x49FFC30", VA = "0x184A01230")]
    private void ComputeBufferOptimization()
    {
        // Reimplemented token=0x06000148; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        UltimateBloomSettings current = _value.Current;
        if (_mBufferUsage == null)
        {
            _mBufferUsage = new bool[_mDownSamples.Length];
        }
        if (_mBufferUsage.Length != _mDownSamples.Length)
        {
            _mBufferUsage = new bool[_mDownSamples.Length];
        }
        for (int i = 0; i < _mBufferUsage.Length; i++)
        {
            _mBufferUsage[i] = false;
        }
        for (int i = 0; i < _mBufferUsage.Length; i++)
        {
            _mBufferUsage[i] = m_BloomUsages[i] || _mBufferUsage[i];
        }
        if (current.AnamorphicEnabled)
        {
            for (int i = 0; i < _mBufferUsage.Length; i++)
            {
                _mBufferUsage[i] = m_AnamorphicBloomUsages[i] || _mBufferUsage[i];
            }
        }
    }

    [Token(Token = "0x6000149")]
    [Address(RVA = "0x4A01540", Offset = "0x49FFF40", VA = "0x184A01540")]
    private BlurSampleCount GetUpsamplingSize()
    {
        // Reimplemented token=0x06000149; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        int index;
        if (m_SamplingMode == SamplingMode.Fixed)
        {
            switch (m_UpsamplingQuality)
            {
                case BloomSamplingQuality.VerySmallKernel:
                    return BlurSampleCount.Nine;
                case BloomSamplingQuality.SmallKernel:
                    return BlurSampleCount.Thirteen;
                case BloomSamplingQuality.MediumKernel:
                    return BlurSampleCount.Seventeen;
                case BloomSamplingQuality.LargeKernel:
                    return BlurSampleCount.TwentyThree;
                case BloomSamplingQuality.LargerKernel:
                    return BlurSampleCount.TwentySeven;
                default:
                    return BlurSampleCount.ThrirtyOne;
            }
        }
        float height = Screen.height;
        index = 0;
        float distance = float.MaxValue;
        for (int i = 0; i < m_ResSamplingPixelCount.Length; i++)
        {
            float candidate = Mathf.Abs(height - m_ResSamplingPixelCount[i]);
            if (candidate < distance)
            {
                distance = candidate;
                index = i;
            }
        }
        switch (index)
        {
            case 0:
                return BlurSampleCount.Nine;
            case 1:
                return BlurSampleCount.Thirteen;
            case 2:
                return BlurSampleCount.Seventeen;
            case 3:
                return BlurSampleCount.TwentyThree;
            case 4:
                return BlurSampleCount.TwentySeven;
            default:
                return BlurSampleCount.ThrirtyOne;
        }
    }

    [Token(Token = "0x600014A")]
    [Address(RVA = "0x4A01710", Offset = "0x4A00110", VA = "0x184A01710")]
    private void ComputeResolutionRelativeData()
    {
        // Reimplemented token=0x0600014A; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        float height = m_SamplingMinHeight;
        float sampleCount = 9f;
        for (int i = 0; i < m_ResSamplingPixelCount.Length; i++)
        {
            m_ResSamplingPixelCount[i] = height;
            float next = sampleCount + 4f;
            height *= next / sampleCount;
            sampleCount = next;
        }
    }

    [Token(Token = "0x600014B")]
    [Address(RVA = "0x4A017A0", Offset = "0x4A001A0", VA = "0x184A017A0")]
    private void BlitOrCopy(RenderTexture source, RTHandle destination)
    {
        // Reimplemented token=0x0600014B; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        _commandBuffer.Blit(source, destination.Target);
    }

    [Token(Token = "0x600014C")]
    [Address(RVA = "0x4A017F0", Offset = "0x4A001F0", VA = "0x184A017F0")]
    private RenderResult OnRenderImageInternal(RenderTexture source, RenderTexture destination, ImageEffectContext context)
    {
        // Reimplemented token=0x0600014C; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        UltimateBloomSettings current = _value.Current;
        _temporaryRtIndex = 0;
        _mFormat = context.Destination.format;
        if (_mDownSamples != null && _mDownSamples.Length != GetNeededDownsamples())
            CleanResources();
        if (_mLastDownscaleCount != m_DownscaleCount || _mLastAnamorphicDownscaleCount != m_AnamorphicDownscaleCount)
            CleanResources();
        _mLastDownscaleCount = m_DownscaleCount;
        _mLastAnamorphicDownscaleCount = m_AnamorphicDownscaleCount;
        CreateMaterials();
        if (m_DirectDownSample || m_DirectUpsample)
            ComputeBufferOptimization();
        if (m_SamplingMode == SamplingMode.HeightRelative)
            ComputeResolutionRelativeData();
        RTHandle bright = GetTemporaryRT(source.width, source.height, 0, _mFormat);
        if (m_IntensityManagement != BloomIntensityManagement.Threshold)
        {
            m_BloomCurve.UpdateCoefficients();
            BlitOrCopy(source, bright);
        }
        else
        {
            BrightPass(
                source,
                bright,
                new Vector4(
                    current.Tint.r * current.Threshold,
                    current.Tint.g * current.Threshold,
                    current.Tint.b * current.Threshold,
                    current.Tint.a * current.Threshold
                )
            );
        }
        CachedDownsample(bright, _mDownSamples, m_IntensityManagement != BloomIntensityManagement.Threshold ? m_BloomCurve : null, true);
        BlurSampleCount upsampling = GetUpsamplingSize();
        CachedUpsample(_mDownSamples, _mUpSamples, source.width, source.height, upsampling);
        RTHandle flare = null;
        if (current.AnamorphicEnabled)
            flare = RenderStripe(_mDownSamples, upsampling, source.width, source.height, FlareStripeType.Anamorphic);
        _mCombineMaterial.SetFloat(IntensityId, current.Intensity);
        _mCombineMaterial.SetFloat(FlareIntensityId, 0.25f);
        SetGlobalTexture(ColorBufferId, source);
        SetGlobalTexture(FlareTextureId, flare);
        SetGlobalTexture(AdditiveTextureId, _profile.DirtTexture ? _profile.DirtTexture : Texture2D.whiteTexture);
        SetGlobalTexture(BrightTextureId, bright);
        _mCombineMaterial.SetFloat(DirtIntensityId, current.DirtIntensity);
        _mCombineMaterial.SetFloat(DirtLightIntensityId, current.DirtLightIntensity);
        if (m_BlendMode == BlendMode.SCREEN)
            _mCombineMaterial.SetFloat(ScreenMaxIntensityId, m_ScreenMaxIntensity);
        if (_mLastBloomUpsample == null)
        {
            _commandBuffer.Blit(source, destination);
        }
        else
        {
            _commandBuffer.Blit(_mLastBloomUpsample.Target, destination, _mCombineMaterial, m_InvertImage ? 1 : 0);
        }
        ReleaseTemporaryRTs();
        return RenderResult.Execute;
    }

    [Token(Token = "0x600014D")]
    [Address(RVA = "0x4A017A0", Offset = "0x4A001A0", VA = "0x184A017A0")]
    private void DoBlit(Texture source, RTHandle destination)
    {
        // Reimplemented token=0x0600014D; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        _commandBuffer.Blit(source, destination.Target);
    }

    [Token(Token = "0x600014E")]
    [Address(RVA = "0x4A023E0", Offset = "0x4A00DE0", VA = "0x184A023E0")]
    private void DoBlit(RTHandle source, RTHandle destination)
    {
        // Reimplemented token=0x0600014E; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        _commandBuffer.Blit(source.Target, destination.Target);
    }

    [Token(Token = "0x600014F")]
    [Address(RVA = "0x4A02460", Offset = "0x4A00E60", VA = "0x184A02460")]
    private RTHandle RenderStripe(
        RTHandle[] sources,
        BlurSampleCount upsamplingCount,
        int sourceWidth,
        int sourceHeight,
        FlareStripeType type
    )
    {
        // Reimplemented token=0x0600014F; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        UltimateBloomSettings current = _value.Current;
        bool smallVerticalBlur = m_AnamorphicSmallVerticalBlur;
        float passes = m_AnamorphicBlurPass;
        RTHandle[] targets = _mAnamorphicUpscales;
        bool[] usages = m_AnamorphicBloomUsages;
        float[] intensities = m_AnamorphicBloomIntensities;
        Color[] colors = m_AnamorphicBloomColors;
        float horizontalAxis = 1f;
        float verticalAxis = 0f;
        if (current.Direction == AnamorphicDirection.Vertical)
        {
            horizontalAxis = 0f;
            verticalAxis = 1f;
        }
        for (int i = 0; i < targets.Length; i++)
            targets[i] = null;
        RTHandle previous = null;
        for (int i = targets.Length - 1; i >= 0; i--)
        {
            if (sources[i] == null && m_DirectUpsample)
                continue;
            if (!usages[i] && m_DirectUpsample)
                continue;
            float heightPower = Mathf.Pow(2f, i);
            int heightScale = heightPower >= -2147483648f && heightPower < 2147483648f ? (int)heightPower : int.MinValue;
            int height = sourceHeight / heightScale;
            float widthPower = Mathf.Pow(2f, i);
            int widthScale = widthPower >= -2147483648f && widthPower < 2147483648f ? (int)widthPower : int.MinValue;
            RTHandle destination = GetTemporaryRT(sourceWidth / widthScale, height, 0, _mFormat);
            targets[i] = destination;
            float horizontalPixel = 1f / destination.Width;
            float verticalPixel = 1f / destination.Height;
            RTHandle input = sources[i];
            if (usages[i])
            {
                if (smallVerticalBlur && previous != null)
                {
                    RTHandle temporary = GetTemporaryRT(destination.Width, destination.Height, 0, _mFormat);
                    GaussianBlur1(
                        previous,
                        temporary,
                        current.Direction == AnamorphicDirection.Vertical ? horizontalPixel : 0f,
                        current.Direction == AnamorphicDirection.Horizontal ? verticalPixel : 0f,
                        null,
                        BlurSampleCount.FourSimple,
                        Color.white,
                        1f
                    );
                    previous = temporary;
                }
                if (passes == 1f)
                {
                    if (type == FlareStripeType.Anamorphic)
                        GaussianBlur1(
                            input,
                            destination,
                            current.Stretch * horizontalPixel * horizontalAxis,
                            current.Stretch * verticalPixel * verticalAxis,
                            previous,
                            upsamplingCount,
                            colors[i],
                            current.AnamorphicIntensity * intensities[i]
                        );
                    else
                        GaussianBlur2(
                            input,
                            destination,
                            current.Stretch * horizontalPixel * horizontalAxis,
                            current.Stretch * verticalPixel * verticalAxis,
                            previous,
                            upsamplingCount,
                            colors[i],
                            current.AnamorphicIntensity * intensities[i]
                        );
                }
                else
                {
                    RTHandle temporary = GetTemporaryRT(destination.Width, destination.Height, 0, _mFormat);
                    bool temporaryHasResult = false;
                    for (int pass = 0; pass < passes; pass++)
                    {
                        RTHandle additive = pass == passes - 1f ? previous : null;
                        RTHandle passSource;
                        RTHandle passDestination;
                        float scale;
                        if (pass == 0)
                        {
                            passSource = input;
                            passDestination = temporary;
                            scale = 1f;
                        }
                        else
                        {
                            horizontalPixel = 1f / destination.Width;
                            verticalPixel = 1f / destination.Height;
                            if (pass % 2 == 0)
                            {
                                passSource = destination;
                                passDestination = temporary;
                                temporaryHasResult = true;
                            }
                            else
                            {
                                passSource = temporary;
                                passDestination = destination;
                                temporaryHasResult = false;
                            }
                            scale = 1.5f;
                        }
                        if (type == FlareStripeType.Anamorphic)
                            GaussianBlur1(
                                passSource,
                                passDestination,
                                current.Stretch * horizontalPixel * horizontalAxis * scale,
                                current.Stretch * verticalPixel * verticalAxis * scale,
                                additive,
                                upsamplingCount,
                                colors[i],
                                current.AnamorphicIntensity * intensities[i]
                            );
                        else
                            GaussianBlur2(
                                passSource,
                                passDestination,
                                current.Stretch * horizontalPixel * horizontalAxis * scale,
                                current.Stretch * verticalPixel * verticalAxis * scale,
                                additive,
                                upsamplingCount,
                                colors[i],
                                current.AnamorphicIntensity * intensities[i]
                            );
                    }
                    if (temporaryHasResult)
                        DoBlit(temporary, destination);
                }
            }
            else if (previous == null)
            {
                Texture black = Texture2D.blackTexture;
                _commandBuffer.Blit(black, destination.Target);
            }
            else if (!smallVerticalBlur)
            {
                DoBlit(previous, destination);
            }
            else
            {
                GaussianBlur1(
                    previous,
                    destination,
                    current.Direction == AnamorphicDirection.Vertical ? horizontalPixel : 0f,
                    current.Direction == AnamorphicDirection.Horizontal ? verticalPixel : 0f,
                    null,
                    BlurSampleCount.FourSimple,
                    Color.white,
                    1f
                );
            }
            previous = targets[i];
        }
        RTHandle result = null;
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null && result == null)
                result = targets[i];
        }
        return result;
    }

    [Token(Token = "0x6000150")]
    [Address(RVA = "0x4A03140", Offset = "0x4A01B40", VA = "0x184A03140")]
    private void CachedUpsample(
        RTHandle[] sources,
        RTHandle[] destinations,
        int originalWidth,
        int originalHeight,
        BlurSampleCount upsamplingCount
    )
    {
        // Reimplemented token=0x06000150; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        RTHandle previous = null;
        for (int i = 0; i < _mUpSamples.Length; i++)
            _mUpSamples[i] = null;
        for (int i = destinations.Length - 1; i >= 0; i--)
        {
            if (m_BloomUsages[i] || !m_DirectUpsample)
            {
                RTHandle[] targets = _mUpSamples;
                float heightPower = Mathf.Pow(2f, i);
                int heightScale = heightPower >= -2147483648f && heightPower < 2147483648f ? (int)heightPower : int.MinValue;
                int height = originalHeight / heightScale;
                float widthPower = Mathf.Pow(2f, i);
                int widthScale = widthPower >= -2147483648f && widthPower < 2147483648f ? (int)widthPower : int.MinValue;
                targets[i] = GetTemporaryRT(originalWidth / widthScale, height, 0, _mFormat);
            }
            if (!m_BloomUsages[i])
            {
                if (i >= m_DownscaleCount - 1)
                {
                    if (_mUpSamples[i] != null)
                        _commandBuffer.Blit(Texture2D.blackTexture, _mUpSamples[i].Target);
                }
                else if (!m_DirectUpsample && previous != null && _mUpSamples[i] != null)
                {
                    RenderSimple(previous, _mUpSamples[i], 1f / _mUpSamples[i].Width, 1f / _mUpSamples[i].Height, SimpleSampleCount.Four);
                }
            }
            else
            {
                RTHandle dimensions = sources[i];
                float horizontal = 1f / dimensions.Width;
                float vertical = 1f / dimensions.Height;
                GaussianBlurSeparate(
                    _mDownSamples[i],
                    _mUpSamples[i],
                    horizontal,
                    vertical,
                    previous,
                    upsamplingCount,
                    m_BloomColors[i],
                    m_BloomIntensities[i]
                );
            }
            if (m_BloomUsages[i] || !m_DirectUpsample)
                previous = _mUpSamples[i];
        }
        _mLastBloomUpsample = previous;
    }

    [Token(Token = "0x6000151")]
    [Address(RVA = "0x4A03670", Offset = "0x4A02070", VA = "0x184A03670")]
    private void CachedDownsample(RTHandle source, RTHandle[] destinations, DeluxeFilmicCurve intensityCurve, bool hdr)
    {
        // Reimplemented token=0x06000151; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        for (int i = 0; i < destinations.Length; i++)
            destinations[i] = null;
        RTHandle previous = source;
        bool curveApplied = false;
        for (int i = 0; i < destinations.Length; i++)
        {
            if (m_DirectDownSample && !_mBufferUsage[i])
                continue;
            float heightPower = Mathf.Pow(2f, i + 1);
            int heightScale = heightPower >= -2147483648f && heightPower < 2147483648f ? (int)heightPower : int.MinValue;
            int height = source.Height / heightScale;
            float widthPower = Mathf.Pow(2f, i + 1);
            int widthScale = widthPower >= -2147483648f && widthPower < 2147483648f ? (int)widthPower : int.MinValue;
            destinations[i] = GetTemporaryRT(source.Width / widthScale, height, 0, _mFormat);
            RTHandle destination = destinations[i];
            float horizontal = 1f / previous.Width;
            float vertical = 1f / previous.Height;
            if (intensityCurve != null && !curveApplied)
            {
                intensityCurve.StoreK();
                _mSamplingMaterial.SetFloat(CurveExposureId, intensityCurve.GetExposure());
                _mSamplingMaterial.SetFloat(KId, intensityCurve.m_k);
                _mSamplingMaterial.SetFloat(CrossoverId, intensityCurve.m_CrossOverPoint);
                _mSamplingMaterial.SetVector(ToeId, intensityCurve.m_ToeCoef);
                _mSamplingMaterial.SetVector(ShoulderId, intensityCurve.m_ShoulderCoef);
                _mSamplingMaterial.SetFloat(MaxValueId, hdr ? 2f : 1f);
                horizontal = 1f / previous.Width;
                vertical = 1f / previous.Height;
                RenderSimple(
                    previous,
                    destination,
                    horizontal,
                    vertical,
                    m_TemporalStableDownsampling ? SimpleSampleCount.ThirteenTemporalCurve : SimpleSampleCount.FourCurve
                );
                curveApplied = true;
            }
            else
            {
                RenderSimple(
                    previous,
                    destination,
                    horizontal,
                    vertical,
                    m_TemporalStableDownsampling ? SimpleSampleCount.ThirteenTemporal : SimpleSampleCount.Four
                );
            }
            previous = destinations[i];
        }
    }

    [Token(Token = "0x6000152")]
    [Address(RVA = "0x4A03EC0", Offset = "0x4A028C0", VA = "0x184A03EC0")]
    private void BrightPass(RenderTexture source, RTHandle destination, Vector4 treshold)
    {
        // Reimplemented token=0x06000152; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        _mBrightpassMaterial.SetTexture(MaskTexId, Texture2D.whiteTexture);
        _commandBuffer.SetGlobalVector(ThreshholdId, treshold);
        _commandBuffer.Blit(source, destination.Target, _mBrightpassMaterial, 0);
    }

    [Token(Token = "0x6000153")]
    [Address(RVA = "0x4A04050", Offset = "0x4A02A50", VA = "0x184A04050")]
    private void RenderSimple(
        RTHandle source,
        RTHandle destination,
        float horizontalBlur,
        float verticalBlur,
        SimpleSampleCount sampleCount
    )
    {
        // Reimplemented token=0x06000153; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        _commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
        switch (sampleCount)
        {
            case SimpleSampleCount.Four:
                _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 0);
                break;
            case SimpleSampleCount.Nine:
                _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 1);
                break;
            case SimpleSampleCount.FourCurve:
                _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 5);
                break;
            case SimpleSampleCount.ThirteenTemporal:
                _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 11);
                break;
            case SimpleSampleCount.ThirteenTemporalCurve:
                _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 12);
                break;
        }
    }

    [Token(Token = "0x6000154")]
    [Address(RVA = "0x4A04360", Offset = "0x4A02D60", VA = "0x184A04360")]
    private void GaussianBlur1(
        RTHandle source,
        RTHandle destination,
        float horizontalBlur,
        float verticalBlur,
        RTHandle additiveTexture,
        BlurSampleCount sampleCount,
        Color tint,
        float intensity
    )
    {
        // Reimplemented token=0x06000154; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        int pass = GetPassFromSamples(sampleCount);
        SetGlobalTexture(AdditiveTextureId, additiveTexture);
        _commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
        _commandBuffer.SetGlobalVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
        _commandBuffer.SetGlobalFloat(IntensityId, intensity);
        _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, pass);
    }

    [Token(Token = "0x6000155")]
    [Address(RVA = "0x4A046F0", Offset = "0x4A030F0", VA = "0x184A046F0")]
    private void GaussianBlur2(
        RTHandle source,
        RTHandle destination,
        float horizontalBlur,
        float verticalBlur,
        RTHandle additiveTexture,
        BlurSampleCount sampleCount,
        Color tint,
        float intensity
    )
    {
        // Reimplemented token=0x06000155; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        RTHandle temporary = GetTemporaryRT(destination.Width, destination.Height, destination.Depth, destination.Format);
        int pass = GetPassFromSamples(sampleCount);
        SetGlobalTexture(AdditiveTextureId, additiveTexture);
        _commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
        _commandBuffer.SetGlobalVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
        _commandBuffer.SetGlobalFloat(IntensityId, intensity);
        _commandBuffer.Blit(source.Target, temporary.Target, _mSamplingMaterial, pass);
        SetGlobalTexture(AdditiveTextureId, temporary);
        _commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(-horizontalBlur, verticalBlur, 0f, 0f));
        _commandBuffer.SetGlobalVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
        _commandBuffer.SetGlobalFloat(IntensityId, intensity);
        _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, pass);
    }

    [Token(Token = "0x6000156")]
    [Address(RVA = "0x4A04D40", Offset = "0x4A03740", VA = "0x184A04D40")]
    private void GaussianBlurSeparate(
        RTHandle source,
        RTHandle destination,
        float horizontalBlur,
        float verticalBlur,
        RTHandle additiveTexture,
        BlurSampleCount sampleCount,
        Color tint,
        float intensity
    )
    {
        // Reimplemented token=0x06000156; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        RTHandle temporary = GetTemporaryRT(destination.Width, destination.Height, destination.Depth, destination.Format);
        int pass = GetPassFromSamples(sampleCount);
        SetGlobalTexture(AdditiveTextureId, Texture2D.blackTexture);
        _commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(0f, verticalBlur, 0f, 0f));
        _commandBuffer.SetGlobalVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
        _commandBuffer.SetGlobalFloat(IntensityId, intensity);
        _commandBuffer.Blit(source.Target, temporary.Target, _mSamplingMaterial, pass);
        SetGlobalTexture(AdditiveTextureId, additiveTexture);
        _commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(horizontalBlur, 0f, 1f / destination.Width, 1f / destination.Height));
        _commandBuffer.SetGlobalVector(TintId, new Vector4(1f, 1f, 1f, 1f));
        _commandBuffer.SetGlobalFloat(IntensityId, 1f);
        _commandBuffer.Blit(temporary.Target, destination.Target, _mSamplingMaterial, pass);
    }

    [Token(Token = "0x6000157")]
    [Address(RVA = "0x4A05380", Offset = "0x4A03D80", VA = "0x184A05380")]
    private static int GetPassFromSamples(BlurSampleCount sampleCount)
    {
        // Reimplemented token=0x06000157; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        switch (sampleCount)
        {
            case BlurSampleCount.Nine:
                return 4;
            case BlurSampleCount.Seventeen:
                return 3;
            case BlurSampleCount.NineCurve:
                return 6;
            case BlurSampleCount.FourSimple:
                return 7;
            case BlurSampleCount.Thirteen:
                return 8;
            case BlurSampleCount.TwentyThree:
                return 9;
            case BlurSampleCount.TwentySeven:
                return 10;
            default:
                return 2;
        }
    }

    [Token(Token = "0x6000158")]
    [Address(RVA = "0x4A053D0", Offset = "0x4A03DD0", VA = "0x184A053D0")]
    private static Material CreateMaterial(Shader shader)
    {
        // Reimplemented token=0x06000158; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        return new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
    }

    // Original initializer token=0x06000159 nativeRVA=0x4A05450; field initializers preserve BeforeFieldInit.
}
