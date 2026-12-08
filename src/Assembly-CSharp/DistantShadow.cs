// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

[Token(Token = "0x2000D78")]
[ExecuteInEditMode]
public class DistantShadow : MonoBehaviour
{
    [Token(Token = "0x2000D79")]
    public enum ResolutionState
    {
        [Token(Token = "0x4005168")]
        QUARTER,

        [Token(Token = "0x4005169")]
        HALF,

        [Token(Token = "0x400516A")]
        FULL,
    }

    [Token(Token = "0x2000D7A")]
    private class CachedParameters
    {
        [Token(Token = "0x400516B")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 _cachedLightDirection;

        [Token(Token = "0x400516C")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 _cachedShadowCameraPosition;

        [Token(Token = "0x400516D")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 _cachedShadowCameraForward;

        [Token(Token = "0x400516E")]
        [FieldOffset(Offset = "0x34")]
        public Vector3 _cachedShadowCameraRight;

        [Token(Token = "0x400516F")]
        [FieldOffset(Offset = "0x40")]
        public Vector3 _cachedShadowCameraUp;

        [Token(Token = "0x4005170")]
        [FieldOffset(Offset = "0x4C")]
        public Matrix4x4 _cachedGlobalShadowWorldToScreen;

        [Token(Token = "0x4005171")]
        [FieldOffset(Offset = "0x8C")]
        public Matrix4x4 _cachedGlobalShadowWorldToView;

        [Token(Token = "0x4005172")]
        [FieldOffset(Offset = "0xCC")]
        public Matrix4x4 _cachedGlobalShadowProjGPU;

        [Token(Token = "0x4005173")]
        [FieldOffset(Offset = "0x10C")]
        public Matrix4x4 _cachedGlobalShadowProj;

        [Token(Token = "0x4005174")]
        [FieldOffset(Offset = "0x14C")]
        public float _cachedNearPlane;

        [Token(Token = "0x4005175")]
        [FieldOffset(Offset = "0x150")]
        public float _cachedFarPlane;

        [Token(Token = "0x4005176")]
        [FieldOffset(Offset = "0x154")]
        public bool _buffersDataIsPropagated;

        [Token(Token = "0x4005177")]
        [FieldOffset(Offset = "0x158")]
        public Matrix4x4[] _cachedGlobalShadowWorldToScreenData;

        [Token(Token = "0x4005178")]
        [FieldOffset(Offset = "0x160")]
        public Matrix4x4[] _cachedGlobalShadowWorldToViewData;

        [Token(Token = "0x4005179")]
        [FieldOffset(Offset = "0x168")]
        public Matrix4x4[] _cachedGlobalShadowProjData;

        [Token(Token = "0x400517A")]
        [FieldOffset(Offset = "0x170")]
        public Vector4[] _cachedOffsetScaleData;

        [Token(Token = "0x400517B")]
        [FieldOffset(Offset = "0x178")]
        public ComputeBuffer _cachedGlobalShadowWorldToScreenBuffer;

        [Token(Token = "0x400517C")]
        [FieldOffset(Offset = "0x180")]
        public ComputeBuffer _cachedGlobalShadowWorldToViewBuffer;

        [Token(Token = "0x400517D")]
        [FieldOffset(Offset = "0x188")]
        public ComputeBuffer _cachedGlobalShadowProjBuffer;

        [Token(Token = "0x400517E")]
        [FieldOffset(Offset = "0x190")]
        public ComputeBuffer _cachedOffsetScaleBuffer;

        [Token(Token = "0x6005C88")]
        [Address(RVA = "0x1F9A0D0", Offset = "0x1F98AD0", VA = "0x181F9A0D0")]
        public CachedParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C88 token=0x6005C88 RVA=0x1F9A0D0");
        }
    }

    [Token(Token = "0x2000D7B")]
    private class DrawRecord
    {
        [Token(Token = "0x400517F")]
        [FieldOffset(Offset = "0x10")]
        public Mesh mesh;

        [Token(Token = "0x4005180")]
        [FieldOffset(Offset = "0x18")]
        public Material material;

        [Token(Token = "0x4005181")]
        [FieldOffset(Offset = "0x20")]
        public int submeshIdx;

        [Token(Token = "0x4005182")]
        [FieldOffset(Offset = "0x24")]
        public Matrix4x4 drawTransform;

        [Token(Token = "0x6005C89")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DrawRecord()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C89 token=0x6005C89 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40050E1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int GLOBAL_SHADOW_SAMPLED_TEXTURE_ID;

    [Token(Token = "0x40050E2")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int GLOBAL_SHADOW_WORLD_TO_SCREEN_MTRX_ID;

    [Token(Token = "0x40050E3")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int GLOBAL_SHADOW_WORLD_TO_VIEW_MTRX_ID;

    [Token(Token = "0x40050E4")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int GLOBAL_SHADOW_PROJECTION_MTRX_ID;

    [Token(Token = "0x40050E5")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int GLOBAL_SHADOW_SETTINGS_VEC_ID;

    [Token(Token = "0x40050E6")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int GLOBAL_SHADOW_SAMPLED_2_TEXTURE_ID;

    [Token(Token = "0x40050E7")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int GLOBAL_SHADOW_WORLD_TO_SCREEN_2_MTRX_ID;

    [Token(Token = "0x40050E8")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int GLOBAL_SHADOW_WORLD_TO_VIEW_2_MTRX_ID;

    [Token(Token = "0x40050E9")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int GLOBAL_SHADOW_PROJECTION_2_MTRX_ID;

    [Token(Token = "0x40050EA")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int GLOBAL_SHADOW_PROJ_VEC_ID;

    [Token(Token = "0x40050EB")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int GLOBALSHADOWTEXELSIZE_VEC_ID;

    [Token(Token = "0x40050EC")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int DEBUGPARAMS_VEC_ID;

    [Token(Token = "0x40050ED")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int GLOBALSHADOWL0_VEC_ID;

    [Token(Token = "0x40050EE")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int GLOBALSHADOWL1_VEC_ID;

    [Token(Token = "0x40050EF")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int PARALLAXSEARCHMUL_FLOAT_ID;

    [Token(Token = "0x40050F0")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int DEPTHTEXTURE_TEXELSIZE_VEC_ID;

    [Token(Token = "0x40050F1")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int GLOBALSHADOWL0_OLD_VEC_ID;

    [Token(Token = "0x40050F2")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int HALTONOFFSETS_BUFF_ID;

    [Token(Token = "0x40050F3")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int SHADOWMASKLOWRES_TEXTURE_ID;

    [Token(Token = "0x40050F4")]
    [FieldOffset(Offset = "0x4C")]
    private static readonly int BLURMASK_TEXTURE_ID;

    [Token(Token = "0x40050F5")]
    [FieldOffset(Offset = "0x50")]
    private static readonly int MAINTEX_TEXTURE_ID;

    [Token(Token = "0x40050F6")]
    [FieldOffset(Offset = "0x54")]
    private static readonly int PRECOMPUTEDGLOBALSHADOW_TEXTURE_ID;

    [Token(Token = "0x40050F7")]
    [FieldOffset(Offset = "0x58")]
    private static readonly int _lowresdepth_TEXTURE_ID;

    [Token(Token = "0x40050F8")]
    [FieldOffset(Offset = "0x5C")]
    private static readonly int DSBlurThreshold_FLOAT_ID;

    [Token(Token = "0x40050F9")]
    [FieldOffset(Offset = "0x20")]
    public Camera MasterCamera;

    [Token(Token = "0x40050FA")]
    [FieldOffset(Offset = "0x28")]
    private SSAA m_ssaa;

    [Token(Token = "0x40050FB")]
    [FieldOffset(Offset = "0x30")]
    public bool EnableShadowsBlend;

    [Token(Token = "0x40050FC")]
    [FieldOffset(Offset = "0x31")]
    public bool EnableAdaptiveBias;

    [Token(Token = "0x40050FD")]
    [FieldOffset(Offset = "0x34")]
    public float AdaptiveBiasK;

    [Token(Token = "0x40050FE")]
    [FieldOffset(Offset = "0x38")]
    public float ConstantBias;

    [Token(Token = "0x40050FF")]
    [FieldOffset(Offset = "0x3C")]
    public float PCFShift;

    [Token(Token = "0x4005100")]
    [FieldOffset(Offset = "0x40")]
    public int ShadowPixelsSize;

    [Token(Token = "0x4005101")]
    [FieldOffset(Offset = "0x44")]
    public bool DisableWind;

    [Token(Token = "0x4005102")]
    [FieldOffset(Offset = "0x45")]
    public bool ShouldApplySettings;

    [Token(Token = "0x4005103")]
    [FieldOffset(Offset = "0x48")]
    public float GlobalShadowHalfSize;

    [Token(Token = "0x4005104")]
    [FieldOffset(Offset = "0x4C")]
    public float OffsetTowardsLight;

    [Token(Token = "0x4005105")]
    [FieldOffset(Offset = "0x50")]
    public float BlendTime;

    [Token(Token = "0x4005106")]
    [FieldOffset(Offset = "0x54")]
    public float LightDirectionExtrapolateFactor;

    [Token(Token = "0x4005107")]
    [FieldOffset(Offset = "0x58")]
    public float ObjectSizeFilter;

    [Token(Token = "0x4005108")]
    [FieldOffset(Offset = "0x5C")]
    public bool FixGlowEffect;

    [Token(Token = "0x4005109")]
    [FieldOffset(Offset = "0x5D")]
    public bool EnableDistantShadowKeyword;

    [Token(Token = "0x400510A")]
    [FieldOffset(Offset = "0x5E")]
    public bool EnableDistantShadowPCF;

    [Token(Token = "0x400510B")]
    [FieldOffset(Offset = "0x5F")]
    public bool EnableMultiviewTiles;

    [Token(Token = "0x400510C")]
    [FieldOffset(Offset = "0x60")]
    public bool EnablePCFShift;

    [Token(Token = "0x400510D")]
    [FieldOffset(Offset = "0x61")]
    public bool ReduceBlurSamples;

    [Token(Token = "0x400510E")]
    [FieldOffset(Offset = "0x64")]
    public float BlurDepthThreshold;

    [NonSerialized]
    [Token(Token = "0x400510F")]
    [FieldOffset(Offset = "0x68")]
    public bool InvalidateRenderersOnNextUpdate;

    [Token(Token = "0x4005110")]
    [FieldOffset(Offset = "0x6C")]
    private float SunAltSpeed;

    [Token(Token = "0x4005111")]
    [FieldOffset(Offset = "0x70")]
    private float SunAltCosine;

    [Token(Token = "0x4005112")]
    [FieldOffset(Offset = "0x74")]
    private float SunDeltaTime;

    [Token(Token = "0x4005113")]
    [FieldOffset(Offset = "0x78")]
    private bool IsSunAltSpeedInitialized;

    [Token(Token = "0x4005114")]
    [FieldOffset(Offset = "0x79")]
    public bool PreComputeMask;

    [Token(Token = "0x4005115")]
    [FieldOffset(Offset = "0x7A")]
    public bool EnableShadowmaskBlur;

    [Token(Token = "0x4005116")]
    [FieldOffset(Offset = "0x7B")]
    public bool EnableBlurMask;

    [Token(Token = "0x4005117")]
    [FieldOffset(Offset = "0x7C")]
    public bool EnableParallax;

    [Token(Token = "0x4005118")]
    [FieldOffset(Offset = "0x80")]
    private float ParallaxSearchMul;

    [Token(Token = "0x4005119")]
    [FieldOffset(Offset = "0x84")]
    private bool AutoParallaxSearchMul;

    [Token(Token = "0x400511A")]
    [FieldOffset(Offset = "0x88")]
    [Range(0.01f, 1f)]
    private float AutoMulChangeSpeed;

    [Token(Token = "0x400511B")]
    [FieldOffset(Offset = "0x60")]
    public static int ObjectsToRenderInfo;

    [Token(Token = "0x400511C")]
    [FieldOffset(Offset = "0x64")]
    public static int ObjectsToRenderPerFrameInfo;

    [Token(Token = "0x400511D")]
    [FieldOffset(Offset = "0x68")]
    public static float LastTimeToUpdateInfo;

    [Token(Token = "0x400511E")]
    [FieldOffset(Offset = "0x8C")]
    public float LastTimeToUpdate;

    [Token(Token = "0x400511F")]
    [FieldOffset(Offset = "0x90")]
    private float _weatherUpdateTime;

    [Token(Token = "0x4005120")]
    [FieldOffset(Offset = "0x94")]
    public float NearPlane;

    [Token(Token = "0x4005121")]
    [FieldOffset(Offset = "0x98")]
    public float FarPlane;

    [Token(Token = "0x4005122")]
    [FieldOffset(Offset = "0x9C")]
    public int ObjectsPerFrame;

    [Token(Token = "0x4005123")]
    [FieldOffset(Offset = "0xA0")]
    private int WarmupFramesCount;

    [Token(Token = "0x4005124")]
    [FieldOffset(Offset = "0xA4")]
    private int PostWarmupFramesCount;

    [Token(Token = "0x4005125")]
    [FieldOffset(Offset = "0xA8")]
    private float ParallaxSearchMulFadeInTimeCur;

    [Token(Token = "0x4005126")]
    private const float ParallaxSearchMulFadeInTime = 10f;

    [Token(Token = "0x4005127")]
    [FieldOffset(Offset = "0xAC")]
    public bool UseGaussDistribution;

    [Token(Token = "0x4005128")]
    [FieldOffset(Offset = "0xB0")]
    public float SamplingRotation;

    [Token(Token = "0x4005129")]
    [FieldOffset(Offset = "0xB4")]
    private uint ImpostorsPerFrame;

    [Token(Token = "0x400512A")]
    [FieldOffset(Offset = "0xB8")]
    private CommandBuffer _renderObjectsCmdBuf;

    [Token(Token = "0x400512B")]
    [FieldOffset(Offset = "0xC0")]
    private CommandBuffer _afterShadowCmdBuf;

    [Token(Token = "0x400512C")]
    [FieldOffset(Offset = "0xC8")]
    private CommandBuffer _disableKeywordsCmdBuf;

    [Token(Token = "0x400512D")]
    [FieldOffset(Offset = "0xD0")]
    private CommandBuffer _enableKeywordsCmdBuf;

    [Token(Token = "0x400512E")]
    [FieldOffset(Offset = "0xD8")]
    private CommandBuffer _disableOpticKeywordsCmdBuf;

    [Token(Token = "0x400512F")]
    [FieldOffset(Offset = "0xE0")]
    private CommandBuffer _enableOpticKeywordsCmdBuf;

    [Token(Token = "0x4005130")]
    [FieldOffset(Offset = "0xE8")]
    private CommandBuffer _computeMaskCmdBuf;

    [Token(Token = "0x4005131")]
    [FieldOffset(Offset = "0xF0")]
    private CommandBuffer _computeMaskOpticCmdBuf;

    [Token(Token = "0x4005132")]
    [FieldOffset(Offset = "0xF8")]
    private RenderTexture _lowResDepth;

    [Token(Token = "0x4005133")]
    [FieldOffset(Offset = "0x100")]
    private RenderTexture _lowResDepthOptic;

    [Token(Token = "0x4005134")]
    [MetadataOffset(Offset = "0x106597")]
    private const GraphicsFormat LowResDepthFormat = default(GraphicsFormat);

    [Token(Token = "0x4005135")]
    [FieldOffset(Offset = "0x108")]
    private RenderTexture _shadowMaskQuarter;

    [Token(Token = "0x4005136")]
    [FieldOffset(Offset = "0x110")]
    private RenderTexture _shadowMaskQuarterOptic;

    [Token(Token = "0x4005137")]
    [FieldOffset(Offset = "0x118")]
    private RenderTexture _blurMask;

    [Token(Token = "0x4005138")]
    [FieldOffset(Offset = "0x120")]
    private RenderTexture _blurMaskOptic;

    [Token(Token = "0x4005139")]
    [MetadataOffset(Offset = "0x106598")]
    private const GraphicsFormat ShadowMaskFormat = default(GraphicsFormat);

    [Token(Token = "0x400513A")]
    [FieldOffset(Offset = "0x128")]
    private RenderTexture _shadowMaskFull;

    [Token(Token = "0x400513B")]
    [FieldOffset(Offset = "0x130")]
    private RenderTexture _shadowMaskFullBuf;

    [Token(Token = "0x400513C")]
    [FieldOffset(Offset = "0x138")]
    private RenderTexture _shadowMaskFullOptic;

    [Token(Token = "0x400513D")]
    [FieldOffset(Offset = "0x140")]
    private RenderTexture _shadowMaskFullOpticBuf;

    [Token(Token = "0x400513E")]
    private const int HaltonOffsetsCount = 25;

    [Token(Token = "0x400513F")]
    [FieldOffset(Offset = "0x148")]
    private ComputeBuffer _haltonOffsetsBuffer;

    [Token(Token = "0x4005140")]
    [FieldOffset(Offset = "0x150")]
    private int _activeShadowDepthTextureOld;

    [Token(Token = "0x4005141")]
    [FieldOffset(Offset = "0x154")]
    private int _activeShadowDepthTexture;

    [Token(Token = "0x4005142")]
    [FieldOffset(Offset = "0x158")]
    private int _activeRenderDepthTexture;

    [Token(Token = "0x4005143")]
    [FieldOffset(Offset = "0x15C")]
    private float _currentBlendTime;

    [Token(Token = "0x4005144")]
    [FieldOffset(Offset = "0x160")]
    private int _objectsToRenderCount;

    [Token(Token = "0x4005145")]
    [FieldOffset(Offset = "0x164")]
    private int _impostorsToRenderCount;

    [Token(Token = "0x4005146")]
    [FieldOffset(Offset = "0x168")]
    private string BlendKeyword;

    [Token(Token = "0x4005147")]
    [FieldOffset(Offset = "0x170")]
    private string AdaptiveDepthBiasKeyword;

    [Token(Token = "0x4005148")]
    [FieldOffset(Offset = "0x178")]
    private string DistantShadowKeyword;

    [Token(Token = "0x4005149")]
    [FieldOffset(Offset = "0x180")]
    private string DistantShadowPCFKeyword;

    [Token(Token = "0x400514A")]
    [FieldOffset(Offset = "0x188")]
    private string MultiprojectionKeyword;

    [Token(Token = "0x400514B")]
    [FieldOffset(Offset = "0x190")]
    private string PCFShiftKeyword;

    [Token(Token = "0x400514C")]
    [FieldOffset(Offset = "0x198")]
    private string DisableWindKeyword;

    [Token(Token = "0x400514D")]
    [FieldOffset(Offset = "0x1A0")]
    private string RenderForScopeKeyword;

    [Token(Token = "0x400514E")]
    [FieldOffset(Offset = "0x1A8")]
    private string UseGaussianKeyword;

    [Token(Token = "0x400514F")]
    [FieldOffset(Offset = "0x1B0")]
    private string PreComputeMaskKeyword;

    [Token(Token = "0x4005150")]
    [FieldOffset(Offset = "0x1B8")]
    private string EnableParallaxKeyword;

    [Token(Token = "0x4005151")]
    [FieldOffset(Offset = "0x1C0")]
    private string ReduceSamplesKeyword;

    [Token(Token = "0x4005152")]
    [FieldOffset(Offset = "0x1C8")]
    private string BlurMaskKeyword;

    [Token(Token = "0x4005153")]
    [FieldOffset(Offset = "0x1D0")]
    private string DistantShadowFixGlow;

    [Token(Token = "0x4005154")]
    [FieldOffset(Offset = "0x1D8")]
    private int id;

    [Token(Token = "0x4005155")]
    [FieldOffset(Offset = "0x1E0")]
    private Camera _opticCamera;

    [Token(Token = "0x4005156")]
    [FieldOffset(Offset = "0x1E8")]
    public ResolutionState CurrentMaskResolution;

    [Token(Token = "0x4005157")]
    [FieldOffset(Offset = "0x1EC")]
    private int _lowResDepthScale;

    [Token(Token = "0x4005158")]
    [FieldOffset(Offset = "0x1F0")]
    private List<CachedParameters> CameraParametersCache;

    [Token(Token = "0x4005159")]
    [FieldOffset(Offset = "0x1F8")]
    private float _startShadowmapRenderTime;

    [Token(Token = "0x400515A")]
    [FieldOffset(Offset = "0x1FC")]
    private float _fullShadowmapRenderTime;

    [Token(Token = "0x400515B")]
    [FieldOffset(Offset = "0x200")]
    private Vector3 _lightDirection;

    [Token(Token = "0x400515C")]
    [FieldOffset(Offset = "0x210")]
    private RenderTexture[] _depthRTs;

    [Token(Token = "0x400515D")]
    [FieldOffset(Offset = "0x218")]
    private int _depthRTsCount;

    [Token(Token = "0x400515E")]
    [FieldOffset(Offset = "0x220")]
    private RenderTexture _currentTargetTexture;

    [Token(Token = "0x400515F")]
    [FieldOffset(Offset = "0x228")]
    private List<DrawRecord> _renderList;

    [Token(Token = "0x4005160")]
    [FieldOffset(Offset = "0x230")]
    private MaterialPropertyBlock _mpb0;

    [Token(Token = "0x4005161")]
    [FieldOffset(Offset = "0x238")]
    private MaterialPropertyBlock _mpb1;

    [Token(Token = "0x4005162")]
    [FieldOffset(Offset = "0x240")]
    public Material DownscaleDepthMaterial;

    [Token(Token = "0x4005163")]
    [FieldOffset(Offset = "0x248")]
    public Material ComputeShadowMaskMaterial;

    [Token(Token = "0x4005164")]
    [FieldOffset(Offset = "0x250")]
    public Material UpscaleShadowMaskMaterial;

    [Token(Token = "0x4005165")]
    [FieldOffset(Offset = "0x258")]
    public Material ShadowMaskBlurMaterial;

    [Token(Token = "0x4005166")]
    [FieldOffset(Offset = "0x260")]
    private Mesh mesh;

    [Token(Token = "0x17000DEE")]
    public RenderTexture LowResDepth
    {
        [Token(Token = "0x6005C6C")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        get
        {
            // Reimplemented token=0x06005C6C nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lowResDepth;
        }
    }

    [Token(Token = "0x17000DEF")]
    private float GetOffsetTowardsLight
    {
        [Token(Token = "0x6005C6D")]
        [Address(RVA = "0x1F8EDA0", Offset = "0x1F8D7A0", VA = "0x181F8EDA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C6D token=0x6005C6D RVA=0x1F8EDA0"); }
    }

    [Token(Token = "0x17000DF0")]
    private float GetFarPlane
    {
        [Token(Token = "0x6005C6E")]
        [Address(RVA = "0x1F8EEC0", Offset = "0x1F8D8C0", VA = "0x181F8EEC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C6E token=0x6005C6E RVA=0x1F8EEC0"); }
    }

    [Token(Token = "0x6005C6F")]
    [Address(RVA = "0x1F8EFF0", Offset = "0x1F8D9F0", VA = "0x181F8EFF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C6F token=0x6005C6F RVA=0x1F8EFF0");
    }

    [Token(Token = "0x6005C70")]
    [Address(RVA = "0x1F8F200", Offset = "0x1F8DC00", VA = "0x181F8F200")]
    private void ApplySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C70 token=0x6005C70 RVA=0x1F8F200");
    }

    [Token(Token = "0x6005C71")]
    [Address(RVA = "0x1F8F510", Offset = "0x1F8DF10", VA = "0x181F8F510")]
    private int InvalidateRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C71 token=0x6005C71 RVA=0x1F8F510");
    }

    [Token(Token = "0x6005C72")]
    [Address(RVA = "0x1F90470", Offset = "0x1F8EE70", VA = "0x181F90470")]
    private Matrix4x4 GetOrthoMatrix()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C72 token=0x6005C72 RVA=0x1F90470");
    }

    [Token(Token = "0x6005C73")]
    public static List<T> FindObjectsByTypeAll<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C73 token=0x6005C73 RVA=unavailable");
    }

    [Token(Token = "0x6005C74")]
    [Address(RVA = "0x1F905C0", Offset = "0x1F8EFC0", VA = "0x181F905C0")]
    private float ComputeParallaxSearchMul(double angleCosSpeed, double angleCos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C74 token=0x6005C74 RVA=0x1F905C0");
    }

    [Token(Token = "0x6005C75")]
    [Address(RVA = "0x1F90630", Offset = "0x1F8F030", VA = "0x181F90630")]
    private int FullResWidth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C75 token=0x6005C75 RVA=0x1F90630");
    }

    [Token(Token = "0x6005C76")]
    [Address(RVA = "0x1F90780", Offset = "0x1F8F180", VA = "0x181F90780")]
    private int FullResHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C76 token=0x6005C76 RVA=0x1F90780");
    }

    [Token(Token = "0x6005C77")]
    [Address(RVA = "0x1F908D0", Offset = "0x1F8F2D0", VA = "0x181F908D0")]
    private void DestroyRenderTexture(RenderTexture renderTexture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C77 token=0x6005C77 RVA=0x1F908D0");
    }

    [Token(Token = "0x6005C78")]
    [Address(RVA = "0x1F909F0", Offset = "0x1F8F3F0", VA = "0x181F909F0")]
    private RenderTexture CreateRenderTexture(
        RenderTexture initialRenderTexture,
        int width,
        int height,
        string name,
        GraphicsFormat format,
        bool UAV = false,
        int depth = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C78 token=0x6005C78 RVA=0x1F909F0");
    }

    [Token(Token = "0x6005C79")]
    [Address(RVA = "0x1F90B80", Offset = "0x1F8F580", VA = "0x181F90B80")]
    private RenderTexture CreateRenderTexture(
        RenderTexture initialRenderTexture,
        int width,
        int height,
        string name,
        RenderTextureFormat format,
        bool UAV = false,
        int depth = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C79 token=0x6005C79 RVA=0x1F90B80");
    }

    [Token(Token = "0x6005C7A")]
    [Address(RVA = "0x1F90D10", Offset = "0x1F8F710", VA = "0x181F90D10")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C7A token=0x6005C7A RVA=0x1F90D10");
    }

    [Token(Token = "0x6005C7B")]
    [Address(RVA = "0x1F91AA0", Offset = "0x1F904A0", VA = "0x181F91AA0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C7B token=0x6005C7B RVA=0x1F91AA0");
    }

    [Token(Token = "0x6005C7C")]
    [Address(RVA = "0x1F94CC0", Offset = "0x1F936C0", VA = "0x181F94CC0")]
    private void SetupComputeShadowMaskCommandBuffer(
        CommandBuffer cmdBuf,
        int targetIdx,
        int targetIdxOld,
        Vector4 GlobalShadowProj,
        Vector4 TextureParams,
        Rect lowResViewport,
        Rect fullResViewport,
        ResolutionState resState,
        RenderTexture lowResDepth,
        RenderTexture lowResShadowMask,
        RenderTexture blurMask,
        RenderTexture hiResShadowMask,
        RenderTexture hiResShadowMaskBuf
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C7C token=0x6005C7C RVA=0x1F94CC0");
    }

    [Token(Token = "0x6005C7D")]
    [Address(RVA = "0x7298C0", Offset = "0x7282C0", VA = "0x1807298C0")]
    public void WarmupForFrames(int frames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C7D token=0x6005C7D RVA=0x7298C0");
    }

    [Token(Token = "0x6005C7E")]
    [Address(RVA = "0x1F96CF0", Offset = "0x1F956F0", VA = "0x181F96CF0")]
    private void SetupKeywords(CommandBuffer cmdBuf, bool opticCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C7E token=0x6005C7E RVA=0x1F96CF0");
    }

    [Token(Token = "0x6005C7F")]
    [Address(RVA = "0x1F96F00", Offset = "0x1F95900", VA = "0x181F96F00")]
    private void DisableKeywords(CommandBuffer cmdBuf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C7F token=0x6005C7F RVA=0x1F96F00");
    }

    [Token(Token = "0x6005C80")]
    [Address(RVA = "0x1F97010", Offset = "0x1F95A10", VA = "0x181F97010")]
    private void CacheParameters(int idx)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C80 token=0x6005C80 RVA=0x1F97010");
    }

    [Token(Token = "0x6005C81")]
    [Address(RVA = "0x1F979F0", Offset = "0x1F963F0", VA = "0x181F979F0")]
    private void UpdateTransformations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C81 token=0x6005C81 RVA=0x1F979F0");
    }

    [Token(Token = "0x6005C82")]
    [Address(RVA = "0x1F97EE0", Offset = "0x1F968E0", VA = "0x181F97EE0")]
    private void CheckDepthRenderTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C82 token=0x6005C82 RVA=0x1F97EE0");
    }

    [Token(Token = "0x6005C83")]
    [Address(RVA = "0x1F98220", Offset = "0x1F96C20", VA = "0x181F98220")]
    private bool CheckCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C83 token=0x6005C83 RVA=0x1F98220");
    }

    [Token(Token = "0x6005C84")]
    [Address(RVA = "0x1F98F30", Offset = "0x1F97930", VA = "0x181F98F30")]
    public void DisableFeature()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C84 token=0x6005C84 RVA=0x1F98F30");
    }

    [Token(Token = "0x6005C85")]
    [Address(RVA = "0x1F99150", Offset = "0x1F97B50", VA = "0x181F99150")]
    public void EnableFeature()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C85 token=0x6005C85 RVA=0x1F99150");
    }

    [Token(Token = "0x6005C86")]
    [Address(RVA = "0x1F991D0", Offset = "0x1F97BD0", VA = "0x181F991D0")]
    public DistantShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C86 token=0x6005C86 RVA=0x1F991D0");
    }

    [Token(Token = "0x6005C87")]
    [Address(RVA = "0x1F99AE0", Offset = "0x1F984E0", VA = "0x181F99AE0")]
    static DistantShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C87 token=0x6005C87 RVA=0x1F99AE0");
    }
}
