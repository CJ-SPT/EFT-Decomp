// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20000A0")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera MBOIT Scattering")]
public class MBOIT_Scattering : TOD_ImageEffect
{
    [Token(Token = "0x20000A1")]
    private struct MboitScatterParameters
    {
        [Token(Token = "0x400032E")]
        [FieldOffset(Offset = "0x0")]
        public float ColorMultiplierRed;

        [Token(Token = "0x400032F")]
        [FieldOffset(Offset = "0x4")]
        public float ColorMultiplierGreen;

        [Token(Token = "0x4000330")]
        [FieldOffset(Offset = "0x8")]
        public float ColorMultiplierBlue;

        [Token(Token = "0x4000331")]
        [FieldOffset(Offset = "0xC")]
        public float ScatterDensityMultiplier;

        [Token(Token = "0x4000332")]
        [FieldOffset(Offset = "0x10")]
        public float ScatterDensityPower;

        [Token(Token = "0x4000333")]
        [FieldOffset(Offset = "0x14")]
        public float ScatterDensityBias;

        [Token(Token = "0x4000334")]
        [FieldOffset(Offset = "0x18")]
        public float ScatterGreyscale;

        [Token(Token = "0x4000335")]
        [FieldOffset(Offset = "0x1C")]
        public float HeightFalloffFactor;
    }

    [Token(Token = "0x4000304")]
    public const int SLICES_COUNT = 10;

    [Token(Token = "0x4000305")]
    [FieldOffset(Offset = "0x38")]
    public bool Lighten;

    [Token(Token = "0x4000306")]
    [FieldOffset(Offset = "0x39")]
    public bool FromLevelSettings;

    [Token(Token = "0x4000307")]
    [FieldOffset(Offset = "0x40")]
    public ComputeShader ScatteringSlicesComputeShader;

    [Token(Token = "0x4000308")]
    [FieldOffset(Offset = "0x48")]
    public ComputeShader ScatteringMBOITComputeShader;

    [Token(Token = "0x4000309")]
    [FieldOffset(Offset = "0x50")]
    public ComputeShader ScatteringMBOITRCPComputeShader;

    [Token(Token = "0x400030A")]
    [FieldOffset(Offset = "0x58")]
    public ComputeShader ScatteringMBOITFinalPassComputeShader;

    [Token(Token = "0x400030B")]
    [FieldOffset(Offset = "0x60")]
    public Color ScatterColorMultiplier;

    [Token(Token = "0x400030C")]
    [FieldOffset(Offset = "0x70")]
    public float ScatterGreyscale;

    [Token(Token = "0x400030D")]
    [FieldOffset(Offset = "0x74")]
    public float ScatterDensityMultiplier;

    [Token(Token = "0x400030E")]
    [FieldOffset(Offset = "0x78")]
    public float ScatterDensityPower;

    [Token(Token = "0x400030F")]
    [FieldOffset(Offset = "0x7C")]
    public float ScatterDensityBias;

    [Token(Token = "0x4000310")]
    [FieldOffset(Offset = "0x80")]
    public float HeightFalloffFactor;

    [Token(Token = "0x4000311")]
    [FieldOffset(Offset = "0x84")]
    public float SOFT_SCALE;

    [Token(Token = "0x4000312")]
    [FieldOffset(Offset = "0x88")]
    public float SOFT_CONTRAST_POWER;

    [Token(Token = "0x4000313")]
    [FieldOffset(Offset = "0x90")]
    public Texture2D DitheringTexture;

    [Token(Token = "0x4000314")]
    [FieldOffset(Offset = "0x98")]
    [Range(0f, 0.2f)]
    public float GlobalDensity;

    [Token(Token = "0x4000315")]
    [FieldOffset(Offset = "0x9C")]
    [Range(0f, 1f)]
    public float HeightFalloff;

    [Token(Token = "0x4000316")]
    [FieldOffset(Offset = "0xA0")]
    [Range(0.95f, 1f)]
    public float SunrizeGlow;

    [NonSerialized]
    [Token(Token = "0x4000317")]
    [FieldOffset(Offset = "0xA4")]
    public bool ThermalVisionIsEnabled;

    [Token(Token = "0x4000318")]
    [FieldOffset(Offset = "0xA8")]
    public float MBOITDitherScale;

    [Token(Token = "0x4000319")]
    [FieldOffset(Offset = "0xAC")]
    private float _slicesFarDistance;

    [Token(Token = "0x400031A")]
    [FieldOffset(Offset = "0xB0")]
    private float _slicesDistributionExponent;

    [Token(Token = "0x400031B")]
    [FieldOffset(Offset = "0xB4")]
    private bool _isDataUpdated;

    [Token(Token = "0x400031C")]
    [FieldOffset(Offset = "0xB5")]
    private bool _areSlicesDepthDurty;

    [Token(Token = "0x400031D")]
    [FieldOffset(Offset = "0xB8")]
    public float ZeroLevel;

    [Token(Token = "0x400031E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _frustumCornersWs;

    [Token(Token = "0x400031F")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _ditheringTexture;

    [Token(Token = "0x4000320")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _density;

    [Token(Token = "0x4000321")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _sunrizeGlow;

    [Token(Token = "0x4000322")]
    [FieldOffset(Offset = "0x10")]
    private static int _cameraParametersID;

    [Token(Token = "0x4000323")]
    [FieldOffset(Offset = "0xC0")]
    private ComputeBuffer _slicesBuffer;

    [Token(Token = "0x4000324")]
    [FieldOffset(Offset = "0xC8")]
    private RenderTexture _slicesColor2DArray;

    [Token(Token = "0x4000325")]
    [FieldOffset(Offset = "0xD0")]
    private RenderTexture _slicesAlpha2DArray;

    [Token(Token = "0x4000326")]
    [FieldOffset(Offset = "0xD8")]
    private RenderTexture _depthBuffer;

    [Token(Token = "0x4000327")]
    [FieldOffset(Offset = "0xE0")]
    private Mesh _mesh;

    [Token(Token = "0x4000328")]
    [FieldOffset(Offset = "0xE8")]
    private CommandBuffer _cmdBufEvaluate;

    [Token(Token = "0x4000329")]
    [FieldOffset(Offset = "0xF0")]
    private SSAA _ssaa;

    [Token(Token = "0x400032A")]
    [FieldOffset(Offset = "0xF8")]
    private Camera _camera;

    [Token(Token = "0x400032B")]
    [FieldOffset(Offset = "0x100")]
    private bool _isInitialized;

    [Token(Token = "0x400032C")]
    [FieldOffset(Offset = "0x108")]
    private ComputeBuffer _mboitScatterParameters;

    [Token(Token = "0x400032D")]
    [FieldOffset(Offset = "0x110")]
    private MboitScatterParameters[] _mboitScatterParametersArray;

    [Token(Token = "0x1700013A")]
    public float SlicesFarDistance
    {
        [Token(Token = "0x60003C6")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        get
        {
            // Reimplemented token=0x060003C6 nativeRVA=0x71BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._slicesFarDistance;
        }
    }

    [Token(Token = "0x1700013B")]
    public float SlicesDistributionExponent
    {
        [Token(Token = "0x60003C7")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0")]
        get
        {
            // Reimplemented token=0x060003C7 nativeRVA=0x71BCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._slicesDistributionExponent;
        }
        [Token(Token = "0x60003C8")]
        [Address(RVA = "0x71BD00", Offset = "0x71A700", VA = "0x18071BD00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003C8 token=0x60003C8 RVA=0x71BD00"); }
    }

    [Token(Token = "0x1700013C")]
    public bool IsDataUpdated
    {
        [Token(Token = "0x60003C9")]
        [Address(RVA = "0x71BD20", Offset = "0x71A720", VA = "0x18071BD20")]
        get
        {
            // Reimplemented token=0x060003C9 nativeRVA=0x71BD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isDataUpdated;
        }
    }

    [Token(Token = "0x60003CA")]
    [Address(RVA = "0x71BD30", Offset = "0x71A730", VA = "0x18071BD30")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003CA token=0x60003CA RVA=0x71BD30");
    }

    [Token(Token = "0x60003CB")]
    [Address(RVA = "0x71BD50", Offset = "0x71A750", VA = "0x18071BD50")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003CB token=0x60003CB RVA=0x71BD50");
    }

    [Token(Token = "0x60003CC")]
    [Address(RVA = "0x71C290", Offset = "0x71AC90", VA = "0x18071C290")]
    protected void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003CC token=0x60003CC RVA=0x71C290");
    }

    [Token(Token = "0x60003CD")]
    [Address(RVA = "0x71C680", Offset = "0x71B080", VA = "0x18071C680")]
    protected void OnPreCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003CD token=0x60003CD RVA=0x71C680");
    }

    [Token(Token = "0x60003CE")]
    [Address(RVA = "0x71CD20", Offset = "0x71B720", VA = "0x18071CD20")]
    private void ClearSlicesRT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003CE token=0x60003CE RVA=0x71CD20");
    }

    [Token(Token = "0x60003CF")]
    [Address(RVA = "0x71CFA0", Offset = "0x71B9A0", VA = "0x18071CFA0")]
    private void UpdateSlicesDepth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003CF token=0x60003CF RVA=0x71CFA0");
    }

    [Token(Token = "0x60003D0")]
    [Address(RVA = "0x71D130", Offset = "0x71BB30", VA = "0x18071D130")]
    private void InitRTSlices(int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D0 token=0x60003D0 RVA=0x71D130");
    }

    [Token(Token = "0x60003D1")]
    [Address(RVA = "0x71D590", Offset = "0x71BF90", VA = "0x18071D590")]
    protected void OnRenderImageMBOITMode(ComputeBuffer scatteringParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D1 token=0x60003D1 RVA=0x71D590");
    }

    [Token(Token = "0x60003D2")]
    [Address(RVA = "0x71F0A0", Offset = "0x71DAA0", VA = "0x18071F0A0")]
    public void RenderMoments(
        CommandBuffer cmd,
        RenderTexture depthBuffer,
        RenderTexture moments0UAV,
        RenderTexture moments1UAV,
        RenderTexture fogAlpha
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D2 token=0x60003D2 RVA=0x71F0A0");
    }

    [Token(Token = "0x60003D3")]
    [Address(RVA = "0x71FB70", Offset = "0x71E570", VA = "0x18071FB70")]
    public void RenderNormalizationFactor(CommandBuffer cmd, RenderTexture moments0UAV, RenderTexture moments1UAV, RenderTexture momentsRcp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D3 token=0x60003D3 RVA=0x71FB70");
    }

    [Token(Token = "0x60003D4")]
    [Address(RVA = "0x7205E0", Offset = "0x71EFE0", VA = "0x1807205E0")]
    public void RenderWithMBOIT(
        CommandBuffer cmd,
        RenderTexture moments0UAV,
        RenderTexture moments1UAV,
        RenderTexture momentsRcp,
        RenderTexture resultTexture
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D4 token=0x60003D4 RVA=0x7205E0");
    }

    [Token(Token = "0x60003D5")]
    [Address(RVA = "0x720F10", Offset = "0x71F910", VA = "0x180720F10")]
    public MBOIT_Scattering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D5 token=0x60003D5 RVA=0x720F10");
    }

    [Token(Token = "0x60003D6")]
    [Address(RVA = "0x721090", Offset = "0x71FA90", VA = "0x180721090")]
    static MBOIT_Scattering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003D6 token=0x60003D6 RVA=0x721090");
    }
}
