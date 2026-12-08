// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[Token(Token = "0x2000DAF")]
[ExecuteInEditMode]
[ScriptOrder(19000)]
public class AmbientLight : OnRenderObjectConnector
{
    [Token(Token = "0x2000DB0")]
    private sealed class CamSettings : IDisposable
    {
        [Token(Token = "0x4005375")]
        [FieldOffset(Offset = "0x10")]
        public CommandBuffer CbStencil;

        [Token(Token = "0x4005376")]
        [FieldOffset(Offset = "0x18")]
        public CommandBuffer CbAmbient;

        [Token(Token = "0x4005377")]
        [FieldOffset(Offset = "0x20")]
        public RenderTexture Texture;

        [Token(Token = "0x4005378")]
        [FieldOffset(Offset = "0x28")]
        public bool HDR;

        [Token(Token = "0x6005D94")]
        [Address(RVA = "0x1FC2860", Offset = "0x1FC1260", VA = "0x181FC2860", Slot = "1")]
        ~CamSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D94 token=0x6005D94 RVA=0x1FC2860");
        }

        [Token(Token = "0x6005D95")]
        [Address(RVA = "0x1FC28C0", Offset = "0x1FC12C0", VA = "0x181FC28C0", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D95 token=0x6005D95 RVA=0x1FC28C0");
        }

        [Token(Token = "0x6005D96")]
        [Address(RVA = "0x1FC2920", Offset = "0x1FC1320", VA = "0x181FC2920")]
        private void Dispose(bool disposing)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D96 token=0x6005D96 RVA=0x1FC2920");
        }

        [Token(Token = "0x6005D97")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CamSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D97 token=0x6005D97 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000DB1")]
    public class CullingSettings
    {
        [Token(Token = "0x4005379")]
        [FieldOffset(Offset = "0x10")]
        public float Distance;

        [Token(Token = "0x400537A")]
        [FieldOffset(Offset = "0x14")]
        public float FadeLength;

        [Token(Token = "0x400537B")]
        [FieldOffset(Offset = "0x18")]
        private float _maxSqrtDistance;

        [Token(Token = "0x400537C")]
        [FieldOffset(Offset = "0x1C")]
        private float _minSqrtDistance;

        [Token(Token = "0x400537D")]
        [FieldOffset(Offset = "0x20")]
        private float _invSqrtDistRange;

        [Token(Token = "0x6005D98")]
        [Address(RVA = "0x1FC2B50", Offset = "0x1FC1550", VA = "0x181FC2B50")]
        public void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D98 token=0x6005D98 RVA=0x1FC2B50");
        }

        [Token(Token = "0x6005D99")]
        [Address(RVA = "0x1FC2B90", Offset = "0x1FC1590", VA = "0x181FC2B90")]
        public bool PassCulling(float sqrtDistance, out float fadeValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D99 token=0x6005D99 RVA=0x1FC2B90");
        }

        [Token(Token = "0x6005D9A")]
        [Address(RVA = "0x1FC2BD0", Offset = "0x1FC15D0", VA = "0x181FC2BD0")]
        public CullingSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D9A token=0x6005D9A RVA=0x1FC2BD0");
        }
    }

    [Token(Token = "0x400533B")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<Camera, CamSettings> _cameras;

    [Token(Token = "0x400533C")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<Camera, CamSettings> _swap;

    [Token(Token = "0x400533D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<AnalyticSource> AnalyticSources;

    [Token(Token = "0x400533E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly SortedSet<AnalyticSource> AnalyticSourcesSorted;

    [Token(Token = "0x400533F")]
    [FieldOffset(Offset = "0x10")]
    private static readonly HashSet<DynamicAnalyticSource> DynamicAnalyticSources;

    [Token(Token = "0x4005340")]
    [FieldOffset(Offset = "0x18")]
    private static readonly SortedSet<DynamicAnalyticSource> DynamicAnalyticSourcesSorted;

    [Token(Token = "0x4005341")]
    [FieldOffset(Offset = "0x20")]
    private static readonly HashSet<StencilShadow> StencilShadowsObjects;

    [Token(Token = "0x4005342")]
    [FieldOffset(Offset = "0x28")]
    private static readonly SortedSet<StencilShadow> StencilShadowsObjectsSorted;

    [Token(Token = "0x4005343")]
    [FieldOffset(Offset = "0x30")]
    public static bool UseSortedSources;

    [Token(Token = "0x4005344")]
    [FieldOffset(Offset = "0x30")]
    [Help("Use method SetSH to set spherical harmonics")]
    public Shader DepthWriteShader;

    [Token(Token = "0x4005345")]
    [FieldOffset(Offset = "0x38")]
    public Shader ClearStencilShader;

    [Token(Token = "0x4005346")]
    [FieldOffset(Offset = "0x40")]
    public Shader WriteStencilShader;

    [Token(Token = "0x4005347")]
    [FieldOffset(Offset = "0x48")]
    public Shader ScreenAmbientShader;

    [Token(Token = "0x4005348")]
    [FieldOffset(Offset = "0x50")]
    [FormerlySerializedAs("AnalSourceShader")]
    public Shader AnalyticSourceShader;

    [Token(Token = "0x4005349")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    public float AmbientBlur;

    [Token(Token = "0x400534A")]
    [FieldOffset(Offset = "0x5C")]
    [Header("Reflections")]
    public float ReflectionIntensity;

    [Token(Token = "0x400534B")]
    [FieldOffset(Offset = "0x60")]
    public float ReflectionIntensitySSR;

    [Token(Token = "0x400534C")]
    [FieldOffset(Offset = "0x64")]
    public float RenderDelay;

    [Token(Token = "0x400534D")]
    [FieldOffset(Offset = "0x68")]
    public int QubemapResolution;

    [Token(Token = "0x400534E")]
    [FieldOffset(Offset = "0x6C")]
    public LayerMask CullingMask;

    [Token(Token = "0x400534F")]
    [FieldOffset(Offset = "0x70")]
    [Range(0f, 1f)]
    public float ReflectionBottomShade;

    [Token(Token = "0x4005350")]
    [FieldOffset(Offset = "0x78")]
    public AnimationCurve _reflectionWettingFunc;

    [Token(Token = "0x4005351")]
    [FieldOffset(Offset = "0x80")]
    private Material _depthWriteMaterial;

    [Token(Token = "0x4005352")]
    [FieldOffset(Offset = "0x88")]
    private Material _clearStencilMaterial;

    [Token(Token = "0x4005353")]
    [FieldOffset(Offset = "0x90")]
    private Material _writeStencilMaterial;

    [Token(Token = "0x4005354")]
    [FieldOffset(Offset = "0x98")]
    private Material _screenAmbientMaterial;

    [Token(Token = "0x4005355")]
    [FieldOffset(Offset = "0xA0")]
    private Material _analyticSourceMaterial;

    [Token(Token = "0x4005356")]
    [FieldOffset(Offset = "0xA8")]
    private MaterialPropertyBlock _screenAmbientBlock;

    [Token(Token = "0x4005357")]
    [FieldOffset(Offset = "0x38")]
    private static Mesh _quadMesh;

    [Token(Token = "0x4005358")]
    [FieldOffset(Offset = "0x40")]
    private static Mesh _qubeMesh;

    [Token(Token = "0x4005359")]
    [FieldOffset(Offset = "0x48")]
    private static readonly Matrix4x4 MatrixIdentity;

    [Token(Token = "0x400535A")]
    [FieldOffset(Offset = "0x88")]
    private static int[] _idSha;

    [Token(Token = "0x400535B")]
    [FieldOffset(Offset = "0x90")]
    private static int[] _idShb;

    [Token(Token = "0x400535C")]
    [FieldOffset(Offset = "0x98")]
    private static int _idShc;

    [Token(Token = "0x400535D")]
    [FieldOffset(Offset = "0xB0")]
    private bool _isInitialized;

    [Token(Token = "0x400535E")]
    [FieldOffset(Offset = "0xB8")]
    private readonly List<UnityEngine.Object> _removeList;

    [Token(Token = "0x400535F")]
    [FieldOffset(Offset = "0xC0")]
    private readonly List<StencilShadow> _stencilShadowsDrawList;

    [Token(Token = "0x4005360")]
    [FieldOffset(Offset = "0xA0")]
    private static readonly StencilShadowByPriorityComparer StencilShadowDrawComparer;

    [Token(Token = "0x4005361")]
    [FieldOffset(Offset = "0xC8")]
    private RenderTexture _cubeRT;

    [Token(Token = "0x4005362")]
    [FieldOffset(Offset = "0xD0")]
    private int _faceNum;

    [Token(Token = "0x4005363")]
    [FieldOffset(Offset = "0xD8")]
    private Camera _cubemapCamera;

    [Token(Token = "0x4005364")]
    [FieldOffset(Offset = "0xE0")]
    private float _nextRenderTime;

    [Token(Token = "0x4005365")]
    [FieldOffset(Offset = "0xA8")]
    private static readonly int _cullID;

    [Token(Token = "0x4005366")]
    [FieldOffset(Offset = "0xAC")]
    private static readonly int _zTestID;

    [Token(Token = "0x4005367")]
    [FieldOffset(Offset = "0xB0")]
    private static readonly int _srcBlendID;

    [Token(Token = "0x4005368")]
    [FieldOffset(Offset = "0xB4")]
    private static readonly int _dstBlendID;

    [Token(Token = "0x4005369")]
    [FieldOffset(Offset = "0xB8")]
    private static readonly int _cullingFade;

    [Token(Token = "0x400536A")]
    [FieldOffset(Offset = "0xBC")]
    private static readonly int _ambientBlur;

    [Token(Token = "0x400536B")]
    [FieldOffset(Offset = "0xC0")]
    private static readonly int _eftAmbientID;

    [Token(Token = "0x400536C")]
    [FieldOffset(Offset = "0xC4")]
    private static readonly int _reflectionIntensityID;

    [Token(Token = "0x400536D")]
    [FieldOffset(Offset = "0xC8")]
    private static readonly int _reflectionBottomShade;

    [Token(Token = "0x400536E")]
    [FieldOffset(Offset = "0xCC")]
    private static readonly int _myGlobalReflectionProbeID;

    [Token(Token = "0x400536F")]
    [FieldOffset(Offset = "0xD0")]
    private static readonly string _stencilShadowsMarkerName;

    [Token(Token = "0x4005370")]
    [FieldOffset(Offset = "0xD8")]
    private static readonly string _stencilShadowsUnitMarkerName;

    [Token(Token = "0x4005371")]
    [FieldOffset(Offset = "0xE0")]
    private static readonly string _stencilAnalyticSourcesMarkerName;

    [Token(Token = "0x4005372")]
    [FieldOffset(Offset = "0xE8")]
    private static readonly string _stencilAnalyticSourcesUnitMarkerName;

    [Token(Token = "0x4005373")]
    [FieldOffset(Offset = "0xF0")]
    private static readonly string _stencilDynamicAnalyticSourcesMarkerName;

    [Token(Token = "0x4005374")]
    [FieldOffset(Offset = "0xF8")]
    private static List<AnalyticSource> _runtimeStaticSources;

    [Token(Token = "0x17000E0C")]
    public bool IsInitialized
    {
        [Token(Token = "0x6005D66")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        get
        {
            // Reimplemented token=0x06005D66 nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isInitialized;
        }
    }

    [Token(Token = "0x17000E0D")]
    private RenderTexture CubeRT
    {
        [Token(Token = "0x6005D67")]
        [Address(RVA = "0x1FB9B80", Offset = "0x1FB8580", VA = "0x181FB9B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D67 token=0x6005D67 RVA=0x1FB9B80"); }
    }

    [Token(Token = "0x17000E0E")]
    private bool IsSSREnable
    {
        [Token(Token = "0x6005D68")]
        [Address(RVA = "0x1FB9DE0", Offset = "0x1FB87E0", VA = "0x181FB9DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D68 token=0x6005D68 RVA=0x1FB9DE0"); }
    }

    [Token(Token = "0x6005D69")]
    [Address(RVA = "0xD99320", Offset = "0xD97D20", VA = "0x180D99320")]
    public void SetReflectionIntensity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D69 token=0x6005D69 RVA=0xD99320");
    }

    [Token(Token = "0x6005D6A")]
    [Address(RVA = "0x1FB9E70", Offset = "0x1FB8870", VA = "0x181FB9E70")]
    public static void AddAnalyticSource(AnalyticSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D6A token=0x6005D6A RVA=0x1FB9E70");
    }

    [Token(Token = "0x6005D6B")]
    [Address(RVA = "0x1FB9F50", Offset = "0x1FB8950", VA = "0x181FB9F50")]
    public static void RemoveAnalyticSource(AnalyticSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D6B token=0x6005D6B RVA=0x1FB9F50");
    }

    [Token(Token = "0x6005D6C")]
    [Address(RVA = "0x1FBA020", Offset = "0x1FB8A20", VA = "0x181FBA020")]
    public static void AddDynamicAnalyticSource(DynamicAnalyticSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D6C token=0x6005D6C RVA=0x1FBA020");
    }

    [Token(Token = "0x6005D6D")]
    [Address(RVA = "0x1FBA100", Offset = "0x1FB8B00", VA = "0x181FBA100")]
    public static void RemoveDynamicAnalyticSource(DynamicAnalyticSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D6D token=0x6005D6D RVA=0x1FBA100");
    }

    [Token(Token = "0x6005D6E")]
    [Address(RVA = "0x1FBA1D0", Offset = "0x1FB8BD0", VA = "0x181FBA1D0")]
    public static void AddStencilShadow(StencilShadow shadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D6E token=0x6005D6E RVA=0x1FBA1D0");
    }

    [Token(Token = "0x6005D6F")]
    [Address(RVA = "0x1FBA2B0", Offset = "0x1FB8CB0", VA = "0x181FBA2B0")]
    public static void RemoveStencilShadow(StencilShadow shadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D6F token=0x6005D6F RVA=0x1FBA2B0");
    }

    [Token(Token = "0x6005D70")]
    [Address(RVA = "0x1FBA380", Offset = "0x1FB8D80", VA = "0x181FBA380")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D70 token=0x6005D70 RVA=0x1FBA380");
    }

    [Token(Token = "0x6005D71")]
    [Address(RVA = "0x1FBA510", Offset = "0x1FB8F10", VA = "0x181FBA510")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D71 token=0x6005D71 RVA=0x1FBA510");
    }

    [Token(Token = "0x6005D72")]
    [Address(RVA = "0x1FBA6E0", Offset = "0x1FB90E0", VA = "0x181FBA6E0", Slot = "6")]
    public override void ManualOnRenderObject(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D72 token=0x6005D72 RVA=0x1FBA6E0");
    }

    [Token(Token = "0x6005D73")]
    [Address(RVA = "0x1FBAEB0", Offset = "0x1FB98B0", VA = "0x181FBAEB0")]
    private void DisposeCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D73 token=0x6005D73 RVA=0x1FBAEB0");
    }

    [Token(Token = "0x6005D74")]
    [Address(RVA = "0x1FBB290", Offset = "0x1FB9C90", VA = "0x181FBB290", Slot = "5")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D74 token=0x6005D74 RVA=0x1FBB290");
    }

    [Token(Token = "0x6005D75")]
    [Address(RVA = "0x1FBB490", Offset = "0x1FB9E90", VA = "0x181FBB490")]
    private void RenderCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D75 token=0x6005D75 RVA=0x1FBB490");
    }

    [Token(Token = "0x6005D76")]
    [Address(RVA = "0x1FBBCB0", Offset = "0x1FBA6B0", VA = "0x181FBBCB0")]
    private void RenderToCubemap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D76 token=0x6005D76 RVA=0x1FBBCB0");
    }

    [Token(Token = "0x6005D77")]
    [Address(RVA = "0x1FBC2B0", Offset = "0x1FBACB0", VA = "0x181FBC2B0")]
    private static bool IsInLoadingScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D77 token=0x6005D77 RVA=0x1FBC2B0");
    }

    [Token(Token = "0x6005D78")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void ControlReflectionIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D78 token=0x6005D78 RVA=0x6C2000");
    }

    [Token(Token = "0x6005D79")]
    [Address(RVA = "0x1FBC430", Offset = "0x1FBAE30", VA = "0x181FBC430")]
    private void DrawStencil(CamSettings camSettings, Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D79 token=0x6005D79 RVA=0x1FBC430");
    }

    [Token(Token = "0x6005D7A")]
    [Address(RVA = "0x1FBC700", Offset = "0x1FBB100", VA = "0x181FBC700")]
    private void InitStencilBuffer(CommandBuffer commandBuffer, RenderTexture renderTexture, string shaderTextureName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D7A token=0x6005D7A RVA=0x1FBC700");
    }

    [Token(Token = "0x6005D7B")]
    [Address(RVA = "0x1FBCA90", Offset = "0x1FBB490", VA = "0x181FBCA90")]
    private void InitAmbientBuffer(CamSettings camSettings, Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D7B token=0x6005D7B RVA=0x1FBCA90");
    }

    [Token(Token = "0x6005D7C")]
    [Address(RVA = "0x1FBD170", Offset = "0x1FBBB70", VA = "0x181FBD170")]
    private void DrawStencilShadow(CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D7C token=0x6005D7C RVA=0x1FBD170");
    }

    [Token(Token = "0x6005D7D")]
    [Address(RVA = "0x1FBD9C0", Offset = "0x1FBC3C0", VA = "0x181FBD9C0")]
    private bool DrawStencilShadow(CommandBuffer cmdBuf, StencilShadow ss, Vector3 camPos, bool disableColorPass = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D7D token=0x6005D7D RVA=0x1FBD9C0");
    }

    [Token(Token = "0x6005D7E")]
    [Address(RVA = "0x1FBDE60", Offset = "0x1FBC860", VA = "0x181FBDE60")]
    private void DrawAnalyticSources(CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D7E token=0x6005D7E RVA=0x1FBDE60");
    }

    [Token(Token = "0x6005D7F")]
    [Address(RVA = "0x1FBDE90", Offset = "0x1FBC890", VA = "0x181FBDE90")]
    private void DrawAnalyticSource(AnalyticSource source, CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D7F token=0x6005D7F RVA=0x1FBDE90");
    }

    [Token(Token = "0x6005D80")]
    [Address(RVA = "0x1FBE4B0", Offset = "0x1FBCEB0", VA = "0x181FBE4B0")]
    private static RenderTexture CreateIndoorTexture(int width, int height, string name = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D80 token=0x6005D80 RVA=0x1FBE4B0");
    }

    [Token(Token = "0x6005D81")]
    [Address(RVA = "0x1FBE590", Offset = "0x1FBCF90", VA = "0x181FBE590")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D81 token=0x6005D81 RVA=0x1FBE590");
    }

    [Token(Token = "0x6005D82")]
    [Address(RVA = "0x1FBEF50", Offset = "0x1FBD950", VA = "0x181FBEF50")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D82 token=0x6005D82 RVA=0x1FBEF50");
    }

    [Token(Token = "0x6005D83")]
    [Address(RVA = "0x1FBEF60", Offset = "0x1FBD960", VA = "0x181FBEF60", Slot = "4")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D83 token=0x6005D83 RVA=0x1FBEF60");
    }

    [Token(Token = "0x6005D84")]
    [Address(RVA = "0x1FBEF50", Offset = "0x1FBD950", VA = "0x181FBEF50")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D84 token=0x6005D84 RVA=0x1FBEF50");
    }

    [Token(Token = "0x6005D85")]
    [Address(RVA = "0x1FBEFC0", Offset = "0x1FBD9C0", VA = "0x181FBEFC0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D85 token=0x6005D85 RVA=0x1FBEFC0");
    }

    [Token(Token = "0x6005D86")]
    [Address(RVA = "0x1FBF060", Offset = "0x1FBDA60", VA = "0x181FBF060")]
    public void SetSH(SphericalHarmonicsL2 sh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D86 token=0x6005D86 RVA=0x1FBF060");
    }

    [Token(Token = "0x6005D87")]
    [Address(RVA = "0x1FBF590", Offset = "0x1FBDF90", VA = "0x181FBF590")]
    public Color GetColorTop(SphericalHarmonicsL2 sh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D87 token=0x6005D87 RVA=0x1FBF590");
    }

    [Token(Token = "0x6005D88")]
    [Address(RVA = "0x1FBF8F0", Offset = "0x1FBE2F0", VA = "0x181FBF8F0")]
    public Color GetColor(SphericalHarmonicsL2 sh, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D88 token=0x6005D88 RVA=0x1FBF8F0");
    }

    [Token(Token = "0x6005D89")]
    [Address(RVA = "0x1FBFD70", Offset = "0x1FBE770", VA = "0x181FBFD70")]
    public static Mesh GetQuadMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D89 token=0x6005D89 RVA=0x1FBFD70");
    }

    [Token(Token = "0x6005D8A")]
    [Address(RVA = "0x1FC0030", Offset = "0x1FBEA30", VA = "0x181FC0030")]
    private static Mesh CreateQuad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D8A token=0x6005D8A RVA=0x1FC0030");
    }

    [Token(Token = "0x6005D8B")]
    [Address(RVA = "0x1FC0440", Offset = "0x1FBEE40", VA = "0x181FC0440")]
    private static Mesh GetCubeMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D8B token=0x6005D8B RVA=0x1FC0440");
    }

    [Token(Token = "0x6005D8C")]
    [Address(RVA = "0x1FC06F0", Offset = "0x1FBF0F0", VA = "0x181FC06F0")]
    private bool IsCorrectLayer(int cullingMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D8C token=0x6005D8C RVA=0x1FC06F0");
    }

    [Token(Token = "0x6005D8D")]
    [Address(RVA = "0x1FC07B0", Offset = "0x1FBF1B0", VA = "0x181FC07B0")]
    public static void RuntimeForceAnalyticSourceVisibility(bool flag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D8D token=0x6005D8D RVA=0x1FC07B0");
    }

    [Token(Token = "0x6005D8E")]
    [Address(RVA = "0x1FC0950", Offset = "0x1FBF350", VA = "0x181FC0950")]
    public static void RuntimeOptimizePrepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D8E token=0x6005D8E RVA=0x1FC0950");
    }

    [Token(Token = "0x6005D8F")]
    [Address(RVA = "0x1FC0F40", Offset = "0x1FBF940", VA = "0x181FC0F40")]
    public static void RuntimeOptimizeClear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D8F token=0x6005D8F RVA=0x1FC0F40");
    }

    [Token(Token = "0x6005D90")]
    [Address(RVA = "0x1FC1070", Offset = "0x1FBFA70", VA = "0x181FC1070")]
    public void RuntimeDrawStaticSourcesOptimized(CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D90 token=0x6005D90 RVA=0x1FC1070");
    }

    [Token(Token = "0x6005D91")]
    [Address(RVA = "0x1FC1290", Offset = "0x1FBFC90", VA = "0x181FC1290")]
    private void DrawAnalyticSourceOptimized(AnalyticSource source, CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D91 token=0x6005D91 RVA=0x1FC1290");
    }

    [Token(Token = "0x6005D92")]
    [Address(RVA = "0x1FC1860", Offset = "0x1FC0260", VA = "0x181FC1860")]
    public AmbientLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D92 token=0x6005D92 RVA=0x1FC1860");
    }

    [Token(Token = "0x6005D93")]
    [Address(RVA = "0x1FC1BE0", Offset = "0x1FC05E0", VA = "0x181FC1BE0")]
    static AmbientLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D93 token=0x6005D93 RVA=0x1FC1BE0");
    }
}
