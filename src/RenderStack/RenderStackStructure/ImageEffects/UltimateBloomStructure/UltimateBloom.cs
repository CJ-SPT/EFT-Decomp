// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015A token=0x600015A RVA=0x4A05810");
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
    private static readonly int MaskTexId;

    [Token(Token = "0x4000146")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int IntensityId;

    [Token(Token = "0x4000147")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int FlareIntensityId;

    [Token(Token = "0x4000148")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ColorBufferId;

    [Token(Token = "0x4000149")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int FlareTextureId;

    [Token(Token = "0x400014A")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int AdditiveTextureId;

    [Token(Token = "0x400014B")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int BrightTextureId;

    [Token(Token = "0x400014C")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int DirtIntensityId;

    [Token(Token = "0x400014D")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int DirtLightIntensityId;

    [Token(Token = "0x400014E")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int ScreenMaxIntensityId;

    [Token(Token = "0x400014F")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int CurveExposureId;

    [Token(Token = "0x4000150")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int KId;

    [Token(Token = "0x4000151")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int CrossoverId;

    [Token(Token = "0x4000152")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int ToeId;

    [Token(Token = "0x4000153")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int ShoulderId;

    [Token(Token = "0x4000154")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int MaxValueId;

    [Token(Token = "0x4000155")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int ThreshholdId;

    [Token(Token = "0x4000156")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int OffsetInfosId;

    [Token(Token = "0x4000157")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int TintId;

    [Token(Token = "0x4000158")]
    [FieldOffset(Offset = "0x10")]
    private readonly UltimateBloomProfile _profile;

    [Token(Token = "0x4000159")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<UltimateBloomSettings> _value;

    [Token(Token = "0x400015A")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<RTHandle> _temporaryRts;

    [Token(Token = "0x400015B")]
    [FieldOffset(Offset = "0x28")]
    private int _temporaryRtIndex;

    [Token(Token = "0x400015C")]
    [FieldOffset(Offset = "0x2C")]
    private int _mLastDownscaleCount;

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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000114 token=0x6000114 RVA=0x49FFA30"); }
        [Token(Token = "0x6000115")]
        [Address(RVA = "0x49FFA80", Offset = "0x49FE480", VA = "0x1849FFA80", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000115 token=0x6000115 RVA=0x49FFA80"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000119 token=0x6000119 RVA=0x722A40"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000125 token=0x6000125 RVA=0x722BD0"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000127 token=0x6000127 RVA=0x722C40"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000129 token=0x6000129 RVA=0x722CB0"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012B token=0x600012B RVA=0x722D20"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000131 token=0x6000131 RVA=0x722DF0"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000133 token=0x6000133 RVA=0x722E60"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000135 token=0x6000135 RVA=0x722ED0"); }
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000110 token=0x6000110 RVA=0x49FF250");
    }

    [Token(Token = "0x6000111")]
    [Address(RVA = "0x49FF5D0", Offset = "0x49FDFD0", VA = "0x1849FF5D0")]
    private void ReleaseTemporaryRTs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000111 token=0x6000111 RVA=0x49FF5D0");
    }

    [Token(Token = "0x6000112")]
    [Address(RVA = "0x49FF700", Offset = "0x49FE100", VA = "0x1849FF700")]
    private void SetGlobalTexture(int nameId, RTHandle texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000112 token=0x6000112 RVA=0x49FF700");
    }

    [Token(Token = "0x6000113")]
    [Address(RVA = "0x49FF890", Offset = "0x49FE290", VA = "0x1849FF890")]
    private void SetGlobalTexture(int nameId, Texture texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000113 token=0x6000113 RVA=0x49FF890");
    }

    [Token(Token = "0x6000142")]
    [Address(RVA = "0x49FFB40", Offset = "0x49FE540", VA = "0x1849FFB40")]
    public UltimateBloom(ImageEffectContext context, UltimateBloomProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000142 token=0x6000142 RVA=0x49FFB40");
    }

    [Token(Token = "0x6000143")]
    [Address(RVA = "0x4A00440", Offset = "0x49FEE40", VA = "0x184A00440", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000143 token=0x6000143 RVA=0x4A00440");
    }

    [Token(Token = "0x6000144")]
    [Address(RVA = "0x4A00540", Offset = "0x49FEF40", VA = "0x184A00540", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000144 token=0x6000144 RVA=0x4A00540");
    }

    [Token(Token = "0x6000145")]
    [Address(RVA = "0x4A005D0", Offset = "0x49FEFD0", VA = "0x184A005D0")]
    private void CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000145 token=0x6000145 RVA=0x4A005D0");
    }

    [Token(Token = "0x6000146")]
    [Address(RVA = "0x4A01020", Offset = "0x49FFA20", VA = "0x184A01020")]
    private void CleanResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000146 token=0x6000146 RVA=0x4A01020");
    }

    [Token(Token = "0x6000147")]
    [Address(RVA = "0x4A01190", Offset = "0x49FFB90", VA = "0x184A01190")]
    private int GetNeededDownsamples()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000147 token=0x6000147 RVA=0x4A01190");
    }

    [Token(Token = "0x6000148")]
    [Address(RVA = "0x4A01230", Offset = "0x49FFC30", VA = "0x184A01230")]
    private void ComputeBufferOptimization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000148 token=0x6000148 RVA=0x4A01230");
    }

    [Token(Token = "0x6000149")]
    [Address(RVA = "0x4A01540", Offset = "0x49FFF40", VA = "0x184A01540")]
    private BlurSampleCount GetUpsamplingSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000149 token=0x6000149 RVA=0x4A01540");
    }

    [Token(Token = "0x600014A")]
    [Address(RVA = "0x4A01710", Offset = "0x4A00110", VA = "0x184A01710")]
    private void ComputeResolutionRelativeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014A token=0x600014A RVA=0x4A01710");
    }

    [Token(Token = "0x600014B")]
    [Address(RVA = "0x4A017A0", Offset = "0x4A001A0", VA = "0x184A017A0")]
    private void BlitOrCopy(RenderTexture source, RTHandle destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014B token=0x600014B RVA=0x4A017A0");
    }

    [Token(Token = "0x600014C")]
    [Address(RVA = "0x4A017F0", Offset = "0x4A001F0", VA = "0x184A017F0")]
    private RenderResult OnRenderImageInternal(RenderTexture source, RenderTexture destination, ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014C token=0x600014C RVA=0x4A017F0");
    }

    [Token(Token = "0x600014D")]
    [Address(RVA = "0x4A017A0", Offset = "0x4A001A0", VA = "0x184A017A0")]
    private void DoBlit(Texture source, RTHandle destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014D token=0x600014D RVA=0x4A017A0");
    }

    [Token(Token = "0x600014E")]
    [Address(RVA = "0x4A023E0", Offset = "0x4A00DE0", VA = "0x184A023E0")]
    private void DoBlit(RTHandle source, RTHandle destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014E token=0x600014E RVA=0x4A023E0");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014F token=0x600014F RVA=0x4A02460");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000150 token=0x6000150 RVA=0x4A03140");
    }

    [Token(Token = "0x6000151")]
    [Address(RVA = "0x4A03670", Offset = "0x4A02070", VA = "0x184A03670")]
    private void CachedDownsample(RTHandle source, RTHandle[] destinations, DeluxeFilmicCurve intensityCurve, bool hdr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000151 token=0x6000151 RVA=0x4A03670");
    }

    [Token(Token = "0x6000152")]
    [Address(RVA = "0x4A03EC0", Offset = "0x4A028C0", VA = "0x184A03EC0")]
    private void BrightPass(RenderTexture source, RTHandle destination, Vector4 treshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000152 token=0x6000152 RVA=0x4A03EC0");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000153 token=0x6000153 RVA=0x4A04050");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000154 token=0x6000154 RVA=0x4A04360");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000155 token=0x6000155 RVA=0x4A046F0");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000156 token=0x6000156 RVA=0x4A04D40");
    }

    [Token(Token = "0x6000157")]
    [Address(RVA = "0x4A05380", Offset = "0x4A03D80", VA = "0x184A05380")]
    private static int GetPassFromSamples(BlurSampleCount sampleCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000157 token=0x6000157 RVA=0x4A05380");
    }

    [Token(Token = "0x6000158")]
    [Address(RVA = "0x4A053D0", Offset = "0x4A03DD0", VA = "0x184A053D0")]
    private static Material CreateMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000158 token=0x6000158 RVA=0x4A053D0");
    }

    [Token(Token = "0x6000159")]
    [Address(RVA = "0x4A05450", Offset = "0x4A03E50", VA = "0x184A05450")]
    static UltimateBloom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000159 token=0x6000159 RVA=0x4A05450");
    }
}
