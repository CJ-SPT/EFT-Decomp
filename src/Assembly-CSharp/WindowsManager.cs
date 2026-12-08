// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using WindowsManagerUtilities;

[Token(Token = "0x2000F00")]
[ExecuteAlways]
public class WindowsManager : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000F01")]
    private class MyKeyValuePair<KeyType, ValueType>
    {
        [Token(Token = "0x4005D9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public KeyType key;

        [Token(Token = "0x4005D9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ValueType value;

        [Token(Token = "0x6006617")]
        public MyKeyValuePair()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006617 token=0x6006617 RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x2000F02")]
    private class BreakerIdInstanceIdPair : MyKeyValuePair<string, int>
    {
        [Token(Token = "0x6006618")]
        [Address(RVA = "0x20B97F0", Offset = "0x20B81F0", VA = "0x1820B97F0")]
        public static List<BreakerIdInstanceIdPair> ListFromDictionary(Dictionary<string, int> dict)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006618 token=0x6006618 RVA=0x20B97F0");
        }

        [Token(Token = "0x6006619")]
        [Address(RVA = "0x20B9B20", Offset = "0x20B8520", VA = "0x1820B9B20")]
        public static Dictionary<string, int> DictFromList(List<BreakerIdInstanceIdPair> list)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006619 token=0x6006619 RVA=0x20B9B20");
        }

        [Token(Token = "0x600661A")]
        [Address(RVA = "0x20B9D30", Offset = "0x20B8730", VA = "0x1820B9D30")]
        public BreakerIdInstanceIdPair()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600661A token=0x600661A RVA=0x20B9D30");
        }
    }

    [Serializable]
    [Token(Token = "0x2000F03")]
    private class InteractableIdInstancesIdsPair : MyKeyValuePair<string, List<int>>
    {
        [Token(Token = "0x600661B")]
        [Address(RVA = "0x20B9D60", Offset = "0x20B8760", VA = "0x1820B9D60")]
        public static List<InteractableIdInstancesIdsPair> ListFromDictionary(Dictionary<string, List<int>> dict)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600661B token=0x600661B RVA=0x20B9D60");
        }

        [Token(Token = "0x600661C")]
        [Address(RVA = "0x20BA0E0", Offset = "0x20B8AE0", VA = "0x1820BA0E0")]
        public static Dictionary<string, List<int>> DictFromList(List<InteractableIdInstancesIdsPair> list)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600661C token=0x600661C RVA=0x20BA0E0");
        }

        [Token(Token = "0x600661D")]
        [Address(RVA = "0x20BA2F0", Offset = "0x20B8CF0", VA = "0x1820BA2F0")]
        public InteractableIdInstancesIdsPair()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600661D token=0x600661D RVA=0x20BA2F0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000F04")]
    private class BreakerTextureOffsetsPair : MyKeyValuePair<int, TexturesOffsets>
    {
        [Token(Token = "0x600661E")]
        [Address(RVA = "0x20BA320", Offset = "0x20B8D20", VA = "0x1820BA320")]
        public static List<BreakerTextureOffsetsPair> ListFromDictionary(Dictionary<int, TexturesOffsets> dict)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600661E token=0x600661E RVA=0x20BA320");
        }

        [Token(Token = "0x600661F")]
        [Address(RVA = "0x20BA600", Offset = "0x20B9000", VA = "0x1820BA600")]
        public static Dictionary<int, TexturesOffsets> DictFromList(List<BreakerTextureOffsetsPair> list)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600661F token=0x600661F RVA=0x20BA600");
        }

        [Token(Token = "0x6006620")]
        [Address(RVA = "0x20BA810", Offset = "0x20B9210", VA = "0x1820BA810")]
        public BreakerTextureOffsetsPair()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006620 token=0x6006620 RVA=0x20BA810");
        }
    }

    [Token(Token = "0x2000F05")]
    private struct PiecesQueueElement
    {
        [Token(Token = "0x4005D9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string breakerId;

        [Token(Token = "0x4005D9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public string pieceId;

        [Token(Token = "0x4005DA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MeshRenderer renderer;

        [Token(Token = "0x4005DA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Mesh mesh;

        [Token(Token = "0x4005DA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Material material;
    }

    [Token(Token = "0x4005D09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static WindowsManager _instance;

    [Token(Token = "0x4005D0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Dictionary<EntityId, CameraRenderData> _commandBuffers;

    [Token(Token = "0x4005D0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Dictionary<EntityId, Camera> _cameras;

    [Token(Token = "0x4005D0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public Material WindowsMaterial;

    [Token(Token = "0x4005D0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public Material CopyCubemapMaterial;

    [Token(Token = "0x4005D0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public Material MBOITBlitOpaque;

    [Token(Token = "0x4005D0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public Material QuarterMomentsUpscaler;

    [Token(Token = "0x4005D10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public ComputeShader FrustumCullShader;

    [Token(Token = "0x4005D11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public ComputeShader OcclusionCullShader;

    [Token(Token = "0x4005D12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public ComputeShader ParticlesIndirectArgsCleaner;

    [Token(Token = "0x4005D13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public ComputeShader ParticlesTexturesCopyShader;

    [Token(Token = "0x4005D14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public ComputeShader ParticlesRenderDataCopyShader;

    [Token(Token = "0x4005D15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public ComputeShader MBOITFogBlurShader;

    [Token(Token = "0x4005D16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public int OcclusionAccuracy;

    [Token(Token = "0x4005D17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    public float OcclusionOffset;

    [Token(Token = "0x4005D18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public bool IsActive;

    [Token(Token = "0x4005D19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x89")]
    public bool ScatterBlur;

    [Token(Token = "0x4005D1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    public int FogBlurSamplesCount;

    [Token(Token = "0x4005D1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public float FogBlurRadiusScale;

    [Token(Token = "0x4005D1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    public float BackgroundSplitDistance;

    [Token(Token = "0x4005D1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Renderer[] RenderersForOITMoments;

    [Token(Token = "0x4005D1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static bool IsDynamicRenderersArrayDirty;

    [Token(Token = "0x4005D1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static Dictionary<EntityId, int> DynamicRenderersOffsets;

    [Token(Token = "0x4005D20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static ParticleSystemRenderer[] DynamicRenderersArray;

    [Token(Token = "0x4005D21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static HashSet<ParticleSystem> DynamicParticleSystems;

    [Token(Token = "0x4005D22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static int _lastEmptyRendererIdx;

    [Token(Token = "0x4005D23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private HashSet<ParticleSystem> ProcessedDynamicParticleSystems;

    [Token(Token = "0x4005D24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    public static bool EnableIsManageFunction;

    [Token(Token = "0x4005D25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D")]
    public static bool UseUnityMathCullingForParticles;

    [Token(Token = "0x4005D26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E")]
    public static bool EnableParticlesCulling;

    [Token(Token = "0x4005D27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _renderParticles;

    [Token(Token = "0x4005D28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private static int PROPERTY_MBOITForeground;

    [Token(Token = "0x4005D29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private static int PROPERTY_CameraParameters;

    [Token(Token = "0x4005D2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private static int PROPERTY_WindowsVerticesIDs;

    [Token(Token = "0x4005D2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private static int PROPERTY_WindowsVerticesInstances;

    [Token(Token = "0x4005D2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private static int PROPERTY_WindowsVerticesLocalOffsets;

    [Token(Token = "0x4005D2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private static int PROPERTY_WindowsInstancesMeshesIndices;

    [Token(Token = "0x4005D2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private static int PROPERTY_WindowsInstancesMeshesOffsets;

    [Token(Token = "0x4005D2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private static int PROPERTY_WindowsMeshesVerticesCount;

    [Token(Token = "0x4005D30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private static int PROPERTY_WindowsVertices;

    [Token(Token = "0x4005D31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private static int PROPERTY_WindowsBounds;

    [Token(Token = "0x4005D32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private static int PROPERTY_WindowsLocalToWorld;

    [Token(Token = "0x4005D33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private static int PROPERTY_WindowsTriangles;

    [Token(Token = "0x4005D34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private static int PROPERTY_WindowsTexturesOffsets;

    [Token(Token = "0x4005D35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private static int PROPERTY_InstanceIdToStartVertexId;

    [Token(Token = "0x4005D36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private static int PROPERTY_MaterialsProperties;

    [Token(Token = "0x4005D37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private static int PROPERTY_LightsParameters;

    [Token(Token = "0x4005D38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private static int PROPERTY_GlobalReflectionStrength;

    [Token(Token = "0x4005D39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private static int PROPERTY_CustomFogStrength;

    [Token(Token = "0x4005D3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private static int PROPERTY_ScatterStrength;

    [Token(Token = "0x4005D3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private static int PROPERTY_WindowsSpecTex;

    [Token(Token = "0x4005D3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private static int PROPERTY_WindowsCubeTex;

    [Token(Token = "0x4005D3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    private static int PROPERTY_moments;

    [Token(Token = "0x4005D3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private static int PROPERTY_zeroth_moment;

    [Token(Token = "0x4005D3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    private static int PROPERTY_zeroth_moment_foreground;

    [Token(Token = "0x4005D40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private static int PROPERTY_MainTex;

    [Token(Token = "0x4005D41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private static int PROPERTY_DepthTex;

    [Token(Token = "0x4005D42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private static int PROPERTY_WindowsInstancesCount;

    [Token(Token = "0x4005D43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private static int PROPERTY_FrustumPlanes;

    [Token(Token = "0x4005D44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private static int PROPERTY_FrustumPlanesPNFactors;

    [Token(Token = "0x4005D45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private static int PROPERTY_InstancesBounds;

    [Token(Token = "0x4005D46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private static int PROPERTY_VerticesCountForeground;

    [Token(Token = "0x4005D47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private static int PROPERTY_VerticesIDsForeground;

    [Token(Token = "0x4005D48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private static int PROPERTY_VerticesCountBackground;

    [Token(Token = "0x4005D49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private static int PROPERTY_VerticesIDsBackground;

    [Token(Token = "0x4005D4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private static int PROPERTY_WindowsInstancesCountForeground;

    [Token(Token = "0x4005D4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    private static int PROPERTY_OcclusionGroupsCountForeground;

    [Token(Token = "0x4005D4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private static int PROPERTY_WindowsInstancesCountBackground;

    [Token(Token = "0x4005D4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private static int PROPERTY_OcclusionGroupsCountBackground;

    [Token(Token = "0x4005D4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private static int PROPERTY_VerticesCount;

    [Token(Token = "0x4005D4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    private static int PROPERTY_VerticesIDs;

    [Token(Token = "0x4005D50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private static int PROPERTY_InstancesId;

    [Token(Token = "0x4005D51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    private static int PROPERTY_ProjViewMatrix;

    [Token(Token = "0x4005D52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private static int PROPERTY_WindowsInstancesEnabled;

    [Token(Token = "0x4005D53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    private static int PROPERTY_occlusionAccuracy;

    [Token(Token = "0x4005D54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private static int PROPERTY_occlusionOffset;

    [Token(Token = "0x4005D55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private static int PROPERTY_hiZMap;

    [Token(Token = "0x4005D56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private static int PROPERTY_hiZTxtrSize;

    [Token(Token = "0x4005D57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    private static int PROPERTY_momentsLowRes;

    [Token(Token = "0x4005D58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private static int PROPERTY_zeroth_momentLowRes;

    [Token(Token = "0x4005D59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    private static int PROPERTY_transmittance_sum_rcp;

    [Token(Token = "0x4005D5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private static int PROPERTY_UnpackedVertexOffsetInstanceId;

    [Token(Token = "0x4005D5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
    private static int PROPERTY_FrustumCornersWS;

    [Token(Token = "0x4005D5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Dictionary<Mesh, MeshOffsets> _meshesOffsets;

    [Token(Token = "0x4005D5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private List<Texture2D> _requiredTexturesList;

    [Token(Token = "0x4005D5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private List<Cubemap> _requiredCubemapsList;

    [Token(Token = "0x4005D5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private List<LightProperties> _lightsProperties;

    [Token(Token = "0x4005D60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private List<MaterialParameters> _materialsParameters;

    [Token(Token = "0x4005D61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Vector4[] _gpuPlanesBuffer;

    [Token(Token = "0x4005D62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Vector3 _v3buf;

    [Token(Token = "0x4005D63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public static int PiecesInstancesRingSize;

    [Token(Token = "0x4005D64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    public static int PiecesVerticesRingSize;

    [Token(Token = "0x4005D65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public static int PiecesIndicesRingSize;

    [Token(Token = "0x4005D66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private Dictionary<int, PieceOffsets> _pieces;

    [Token(Token = "0x4005D67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Queue<PieceOffsets> _piecesQueue;

    [Token(Token = "0x4005D68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private PieceOffsets _lastPieceOffset;

    [Token(Token = "0x4005D69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private PieceOffsets _firstPieceOffset;

    [Token(Token = "0x4005D6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private PieceOffsets _updateableZoneStartOffset;

    [Token(Token = "0x4005D6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private InstancesBuffers _instancesGeometry;

    [Token(Token = "0x4005D6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private GeometryBuffers _geometryData;

    [Token(Token = "0x4005D6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private SceneDataContainer _sceneData;

    [Token(Token = "0x4005D6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private GeometryComputeBuffers _renderData;

    [Token(Token = "0x4005D6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private MBOITParticlesManager _particlesManager;

    [Token(Token = "0x4005D70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private bool _isInitialPopulateParticlesSystemsIsEcecuted;

    [Token(Token = "0x4005D71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private Light _skyLight;

    [Token(Token = "0x4005D72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private Texture2DArray _texture2DArray;

    [Token(Token = "0x4005D73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [SerializeField]
    private CubemapArray _cubemapArray;

    [Token(Token = "0x4005D74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private List<int> _instancesEnable;

    [Token(Token = "0x4005D75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private Dictionary<string, int> _breakerIdInstanceId;

    [Token(Token = "0x4005D76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [SerializeField]
    private List<BreakerIdInstanceIdPair> _breakerIdInstanceIdList;

    [Token(Token = "0x4005D77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Dictionary<string, List<int>> _interactableIdInstanceId;

    [Token(Token = "0x4005D78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [SerializeField]
    private List<InteractableIdInstancesIdsPair> _interactableIdInstanceIdList;

    [Token(Token = "0x4005D79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [SerializeField]
    private List<BreakerTextureOffsetsPair> _breakersTexturesOffsetsList;

    [Token(Token = "0x4005D7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private Dictionary<int, TexturesOffsets> _breakersTexturesOffsets;

    [Token(Token = "0x4005D7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private static float4[] FrustumPlanesBuf;

    [Token(Token = "0x4005D7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private Plane[] _cameraPlanesBuffer;

    [Token(Token = "0x4005D7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private Plane[] _cameraBackgroundPlanesBuffer;

    [Token(Token = "0x4005D7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private Dictionary<int, PiecesQueueElement> _earlyPiecesQueue;

    [Token(Token = "0x4005D7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private List<string> _earlyWindowsQueue;

    [Token(Token = "0x4005D80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private List<MaterialParameters> _materialsParametersBufList;

    [Token(Token = "0x4005D81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private List<MeshOffsets> _meshesOffsetsBufList;

    [Token(Token = "0x4005D82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private List<int> _meshesVerticesCountBufList;

    [Token(Token = "0x4005D83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private List<WindowVertex> _allVerticesBufList;

    [Token(Token = "0x4005D84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private List<int> _allTrianglesBufList;

    [Token(Token = "0x4005D85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private WindowVertex _windowVertexBuf;

    [Token(Token = "0x4005D86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private List<int> _instanceIdToStartVertexIdBufList;

    [Token(Token = "0x4005D87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    private List<int> _verticesInstancesBufList;

    [Token(Token = "0x4005D88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    private List<int> _verticesLocalOffsetsBufList;

    [Token(Token = "0x4005D89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private PieceOffsets _requiredSizes;

    [Token(Token = "0x4005D8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    private List<Matrix4x4> _allTransformsBufList;

    [Token(Token = "0x4005D8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    private List<Vector3> _allBoundsBufList;

    [Token(Token = "0x4005D8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private List<int> _meshIndexBufList;

    [Token(Token = "0x4005D8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    private List<TexturesOffsets> _texturesOffsetsBufList;

    [Token(Token = "0x4005D8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    private List<int> _enableBufList;

    [Token(Token = "0x4005D8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    private Dictionary<string, Matrix4x4> _earlyInteractablesTransforms;

    [Token(Token = "0x4005D90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private static Vector3 v0v7;

    [Token(Token = "0x4005D91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    private static Vector3 v1v6;

    [Token(Token = "0x4005D92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private static Vector3 v4v3;

    [Token(Token = "0x4005D93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    private static Vector3 v5v2;

    [Token(Token = "0x4005D94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private static Vector3[] _dirs;

    [Token(Token = "0x4005D95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private static IntVec2[] _dirsPointsIDs;

    [Token(Token = "0x4005D96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private static Vector3[] _pointsLerpFactors;

    [Token(Token = "0x4005D97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private static float[] CameraParametersBuffer;

    [Token(Token = "0x4005D98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private static readonly float[] CameraLogarithmicDepthSliceData;

    [Token(Token = "0x4005D99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private static readonly int _CameraLogarithmicDepthSliceData;

    [Token(Token = "0x4005D9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    private List<int> breakerBuf;

    [Token(Token = "0x4005D9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private static HashSet<string> suitableShaders;

    [Token(Token = "0x17000FC1")]
    public static WindowsManager Instance
    {
        [Token(Token = "0x60065D0")]
        [Address(RVA = "0x209D280", Offset = "0x209BC80", VA = "0x18209D280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D0 token=0x60065D0 RVA=0x209D280"); }
    }

    [Token(Token = "0x17000FC2")]
    public MBOITParticlesManager ParticlesManager
    {
        [Token(Token = "0x60065D2")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        get
        {
            // Reimplemented token=0x060065D2 nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._particlesManager;
        }
    }

    [Token(Token = "0x60065D1")]
    [Address(RVA = "0x209D2E0", Offset = "0x209BCE0", VA = "0x18209D2E0")]
    public static bool InstanceIsActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D1 token=0x60065D1 RVA=0x209D2E0");
    }

    [Token(Token = "0x60065D3")]
    [Address(RVA = "0x209D420", Offset = "0x209BE20", VA = "0x18209D420")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D3 token=0x60065D3 RVA=0x209D420");
    }

    [Token(Token = "0x60065D4")]
    [Address(RVA = "0x209D740", Offset = "0x209C140", VA = "0x18209D740")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D4 token=0x60065D4 RVA=0x209D740");
    }

    [Token(Token = "0x60065D5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ProcessAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D5 token=0x60065D5 RVA=0x6C2000");
    }

    [Token(Token = "0x60065D6")]
    [Address(RVA = "0x209DA20", Offset = "0x209C420", VA = "0x18209DA20")]
    public void EnableMeshRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D6 token=0x60065D6 RVA=0x209DA20");
    }

    [Token(Token = "0x60065D7")]
    [Address(RVA = "0x209DA30", Offset = "0x209C430", VA = "0x18209DA30")]
    public void DisableMeshRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D7 token=0x60065D7 RVA=0x209DA30");
    }

    [Token(Token = "0x60065D8")]
    [Address(RVA = "0x209DA40", Offset = "0x209C440", VA = "0x18209DA40")]
    public void CheckInteractablesIDs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D8 token=0x60065D8 RVA=0x209DA40");
    }

    [Token(Token = "0x60065D9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void RunAwakeForSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065D9 token=0x60065D9 RVA=0x6C2000");
    }

    [Token(Token = "0x60065DA")]
    [Address(RVA = "0x209DDD0", Offset = "0x209C7D0", VA = "0x18209DDD0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065DA token=0x60065DA RVA=0x209DDD0");
    }

    [Token(Token = "0x60065DB")]
    [Address(RVA = "0x209DF60", Offset = "0x209C960", VA = "0x18209DF60")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065DB token=0x60065DB RVA=0x209DF60");
    }

    [Token(Token = "0x60065DC")]
    [Address(RVA = "0x209E0D0", Offset = "0x209CAD0", VA = "0x18209E0D0")]
    private void CollectMeshRenderersInCullingSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065DC token=0x60065DC RVA=0x209E0D0");
    }

    [Token(Token = "0x60065DD")]
    [Address(RVA = "0x209E360", Offset = "0x209CD60", VA = "0x18209E360")]
    public void CollectAndDisableMeshRenderers(bool collect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065DD token=0x60065DD RVA=0x209E360");
    }

    [Token(Token = "0x60065DE")]
    [Address(RVA = "0x209E390", Offset = "0x209CD90", VA = "0x18209E390")]
    private void EnableMeshRenderers(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065DE token=0x60065DE RVA=0x209E390");
    }

    [Token(Token = "0x60065DF")]
    [Address(RVA = "0x209E710", Offset = "0x209D110", VA = "0x18209E710")]
    public void CollectAndEnableMeshRenderers(bool collect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065DF token=0x60065DF RVA=0x209E710");
    }

    [Token(Token = "0x60065E0")]
    [Address(RVA = "0x209E740", Offset = "0x209D140", VA = "0x18209E740")]
    private void RegenRenderData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E0 token=0x60065E0 RVA=0x209E740");
    }

    [Token(Token = "0x60065E1")]
    [Address(RVA = "0x209E770", Offset = "0x209D170", VA = "0x18209E770")]
    public void ClearRenderData(bool releaseTextures)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E1 token=0x60065E1 RVA=0x209E770");
    }

    [Token(Token = "0x60065E2")]
    [Address(RVA = "0x209E7A0", Offset = "0x209D1A0", VA = "0x18209E7A0")]
    public void Discard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E2 token=0x60065E2 RVA=0x209E7A0");
    }

    [Token(Token = "0x60065E3")]
    [Address(RVA = "0x209E890", Offset = "0x209D290", VA = "0x18209E890")]
    private MBOITParticlesManager InitializeParticlesManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E3 token=0x60065E3 RVA=0x209E890");
    }

    [Token(Token = "0x60065E4")]
    [Address(RVA = "0x209E9C0", Offset = "0x209D3C0", VA = "0x18209E9C0")]
    private void PreCull(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E4 token=0x60065E4 RVA=0x209E9C0");
    }

    [Token(Token = "0x60065E5")]
    [Address(RVA = "0x20A0320", Offset = "0x209ED20", VA = "0x1820A0320")]
    private void DoProcessingForParticles(ref CameraRenderData crd, Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E5 token=0x60065E5 RVA=0x20A0320");
    }

    [Token(Token = "0x60065E6")]
    [Address(RVA = "0x20A15E0", Offset = "0x209FFE0", VA = "0x1820A15E0")]
    private void DoProcessingForPieces(ref CameraRenderData crd, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E6 token=0x60065E6 RVA=0x20A15E0");
    }

    [Token(Token = "0x60065E7")]
    [Address(RVA = "0x20A22C0", Offset = "0x20A0CC0", VA = "0x1820A22C0")]
    private void FillCameraParameters(ref float[] cameraParameters, Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E7 token=0x60065E7 RVA=0x20A22C0");
    }

    [Token(Token = "0x60065E8")]
    [Address(RVA = "0x20A2AF0", Offset = "0x20A14F0", VA = "0x1820A2AF0")]
    private void ClearData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E8 token=0x60065E8 RVA=0x20A2AF0");
    }

    [Token(Token = "0x60065E9")]
    [Address(RVA = "0x20A3070", Offset = "0x20A1A70", VA = "0x1820A3070")]
    private void ClearCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065E9 token=0x60065E9 RVA=0x20A3070");
    }

    [Token(Token = "0x60065EA")]
    [Address(RVA = "0x20A33F0", Offset = "0x20A1DF0", VA = "0x1820A33F0")]
    private void ClearRenderBuffers(bool releaseTextures = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065EA token=0x60065EA RVA=0x20A33F0");
    }

    [Token(Token = "0x60065EB")]
    [Address(RVA = "0x20A3810", Offset = "0x20A2210", VA = "0x1820A3810")]
    public static bool IsManagedByWindowsManager(Renderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065EB token=0x60065EB RVA=0x20A3810");
    }

    [Token(Token = "0x60065EC")]
    [Address(RVA = "0x20A3990", Offset = "0x20A2390", VA = "0x1820A3990")]
    private static bool ValidateMeshRenderer(MeshRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065EC token=0x60065EC RVA=0x20A3990");
    }

    [Token(Token = "0x60065ED")]
    [Address(RVA = "0x20A3B90", Offset = "0x20A2590", VA = "0x1820A3B90")]
    private List<MeshRenderer> ValidateMeshRenderers(MeshRenderer[] meshRenderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065ED token=0x60065ED RVA=0x20A3B90");
    }

    [Token(Token = "0x60065EE")]
    [Address(RVA = "0x20A3D10", Offset = "0x20A2710", VA = "0x1820A3D10")]
    private void FillLightProperties(ref List<LightProperties> props)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065EE token=0x60065EE RVA=0x20A3D10");
    }

    [Token(Token = "0x60065EF")]
    [Address(RVA = "0x20A3DF0", Offset = "0x20A27F0", VA = "0x1820A3DF0")]
    private void UpdateLightProperties(ref List<LightProperties> props)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065EF token=0x60065EF RVA=0x20A3DF0");
    }

    [Token(Token = "0x60065F0")]
    [Address(RVA = "0x20A4420", Offset = "0x20A2E20", VA = "0x1820A4420")]
    private bool DoesFitInBufferTail(PieceOffsets last, PieceOffsets desiredSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F0 token=0x60065F0 RVA=0x20A4420");
    }

    [Token(Token = "0x60065F1")]
    [Address(RVA = "0x20A4870", Offset = "0x20A3270", VA = "0x1820A4870")]
    private bool DoesFitInBufferHead(PieceOffsets bufferHead, PieceOffsets first, PieceOffsets desiredSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F1 token=0x60065F1 RVA=0x20A4870");
    }

    [Token(Token = "0x60065F2")]
    [Address(RVA = "0x20A4920", Offset = "0x20A3320", VA = "0x1820A4920")]
    private bool DoesFitInBetween(PieceOffsets left, PieceOffsets right, PieceOffsets desiredSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F2 token=0x60065F2 RVA=0x20A4920");
    }

    [Token(Token = "0x60065F3")]
    [Address(RVA = "0x20A49F0", Offset = "0x20A33F0", VA = "0x1820A49F0")]
    private PieceOffsets GetPieceOffsets(string pieceId, int pieceIdHash, PieceOffsets desiredSizes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F3 token=0x60065F3 RVA=0x20A49F0");
    }

    [Token(Token = "0x60065F4")]
    [Address(RVA = "0x20A57E0", Offset = "0x20A41E0", VA = "0x1820A57E0")]
    private static bool IsMaterialValid(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F4 token=0x60065F4 RVA=0x20A57E0");
    }

    [Token(Token = "0x60065F5")]
    [Address(RVA = "0x20A5A90", Offset = "0x20A4490", VA = "0x1820A5A90")]
    public bool AddPiece(string breakerId, string pieceId, MeshRenderer renderer, Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F5 token=0x60065F5 RVA=0x20A5A90");
    }

    [Token(Token = "0x60065F6")]
    [Address(RVA = "0x20A7300", Offset = "0x20A5D00", VA = "0x1820A7300")]
    private void UpdateEarlyPiecesQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F6 token=0x60065F6 RVA=0x20A7300");
    }

    [Token(Token = "0x60065F7")]
    [Address(RVA = "0x20A77B0", Offset = "0x20A61B0", VA = "0x1820A77B0")]
    public void UpdatePieceTransform(string pieceId, Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F7 token=0x60065F7 RVA=0x20A77B0");
    }

    [Token(Token = "0x60065F8")]
    [Address(RVA = "0x20A7A40", Offset = "0x20A6440", VA = "0x1820A7A40")]
    private void DoProcessingForEarlyInteractables()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F8 token=0x60065F8 RVA=0x20A7A40");
    }

    [Token(Token = "0x60065F9")]
    [Address(RVA = "0x20A8070", Offset = "0x20A6A70", VA = "0x1820A8070")]
    public void UpdateInteractableTransform(string id, Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065F9 token=0x60065F9 RVA=0x20A8070");
    }

    [Token(Token = "0x60065FA")]
    [Address(RVA = "0x20A84A0", Offset = "0x20A6EA0", VA = "0x1820A84A0")]
    private void UpdateInteractableTransform(List<int> offsets, Matrix4x4 transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065FA token=0x60065FA RVA=0x20A84A0");
    }

    [Token(Token = "0x60065FB")]
    [Address(RVA = "0x20A86D0", Offset = "0x20A70D0", VA = "0x1820A86D0")]
    private void CleanupDisabledPieces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065FB token=0x60065FB RVA=0x20A86D0");
    }

    [Token(Token = "0x60065FC")]
    [Address(RVA = "0x20A8910", Offset = "0x20A7310", VA = "0x1820A8910")]
    public void RemovePiece(string pieceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065FC token=0x60065FC RVA=0x20A8910");
    }

    [Token(Token = "0x60065FD")]
    private ComputeBuffer CreateComputeBufferWithData<T>(
        List<T> data,
        int tailReserveCount,
        [Optional] [DefaultParameterValue("")] string name,
        [Optional] [MetadataOffset(Offset = "0x1068B0")] ComputeBufferType bufferType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065FD token=0x60065FD RVA=unavailable");
    }

    [Token(Token = "0x60065FE")]
    private ComputeBuffer CreateComputeBufferWithData<T>(
        T[] data,
        int tailReserveCount,
        [Optional] [DefaultParameterValue("")] string name,
        [Optional] [MetadataOffset(Offset = "0x1068B2")] ComputeBufferType bufferType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065FE token=0x60065FE RVA=unavailable");
    }

    [Token(Token = "0x60065FF")]
    [Address(RVA = "0x20A8B60", Offset = "0x20A7560", VA = "0x1820A8B60")]
    private static Texture2DArray CreateTexture2DArray(List<Texture2D> textures, string name, int firstMipLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065FF token=0x60065FF RVA=0x20A8B60");
    }

    [Token(Token = "0x6006600")]
    [Address(RVA = "0x20A96A0", Offset = "0x20A80A0", VA = "0x1820A96A0")]
    private static CubemapArray CreateCubemapArray(List<Cubemap> textures, string name, int firstMipLevel, Material copyMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006600 token=0x6006600 RVA=0x20A96A0");
    }

    [Token(Token = "0x6006601")]
    [Address(RVA = "0x20AA280", Offset = "0x20A8C80", VA = "0x1820AA280")]
    private static void CalculateFrustumPNFactors(Camera camera, ref Vector3[] result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006601 token=0x6006601 RVA=0x20AA280");
    }

    [Token(Token = "0x6006602")]
    [Address(RVA = "0x20AA620", Offset = "0x20A9020", VA = "0x1820AA620")]
    private void DestroyRenderTexture(RenderTexture renderTexture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006602 token=0x6006602 RVA=0x20AA620");
    }

    [Token(Token = "0x6006603")]
    [Address(RVA = "0x20AA740", Offset = "0x20A9140", VA = "0x1820AA740")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006603 token=0x6006603 RVA=0x20AA740");
    }

    [Token(Token = "0x6006604")]
    [Address(RVA = "0x20AA9A0", Offset = "0x20A93A0", VA = "0x1820AA9A0")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006604 token=0x6006604 RVA=0x20AA9A0");
    }

    [Token(Token = "0x6006605")]
    [Address(RVA = "0x20AAC00", Offset = "0x20A9600", VA = "0x1820AAC00")]
    private void BlitMBOITFog(CommandBuffer cmdBuf, RenderTexture quarterOIT)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006605 token=0x6006605 RVA=0x20AAC00");
    }

    [Token(Token = "0x6006606")]
    [Address(RVA = "0x20AAE30", Offset = "0x20A9830", VA = "0x1820AAE30")]
    private void CreateRenderTextures(
        ref CameraRenderData crd,
        Camera camera,
        int w,
        int h,
        GraphicsFormat momentsFormat,
        GraphicsFormat momentsRcpFormat
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006606 token=0x6006606 RVA=0x20AAE30");
    }

    [Token(Token = "0x6006607")]
    [Address(RVA = "0x20ACD90", Offset = "0x20AB790", VA = "0x1820ACD90")]
    private void ComputeFrustumCorners(CameraRenderData crd, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006607 token=0x6006607 RVA=0x20ACD90");
    }

    [Token(Token = "0x6006608")]
    [Address(RVA = "0x20AD810", Offset = "0x20AC210", VA = "0x1820AD810")]
    private void UpdateCommandBuffer(ref CameraRenderData crd, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006608 token=0x6006608 RVA=0x20AD810");
    }

    [Token(Token = "0x6006609")]
    [Address(RVA = "0x20B4960", Offset = "0x20B3360", VA = "0x1820B4960")]
    public void EnableMBOITParticles(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006609 token=0x6006609 RVA=0x20B4960");
    }

    [Token(Token = "0x600660A")]
    [Address(RVA = "0x20B49A0", Offset = "0x20B33A0", VA = "0x1820B49A0")]
    public bool TryGetCameraParameters(Camera cam, out ComputeBuffer parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600660A token=0x600660A RVA=0x20B49A0");
    }

    [Token(Token = "0x600660B")]
    [Address(RVA = "0x20B4AA0", Offset = "0x20B34A0", VA = "0x1820B4AA0")]
    private void EnableParticlesKeyword(CommandBuffer cmdBuf, string keyword)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600660B token=0x600660B RVA=0x20B4AA0");
    }

    [Token(Token = "0x600660C")]
    [Address(RVA = "0x20B4BA0", Offset = "0x20B35A0", VA = "0x1820B4BA0")]
    public void BreakWindow(string breakerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600660C token=0x600660C RVA=0x20B4BA0");
    }

    [Token(Token = "0x600660D")]
    [Address(RVA = "0x20B4D80", Offset = "0x20B3780", VA = "0x1820B4D80")]
    public void PopulateRenderersForOITMomentsLists()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600660D token=0x600660D RVA=0x20B4D80");
    }

    [Token(Token = "0x600660E")]
    [Address(RVA = "0x20B53C0", Offset = "0x20B3DC0", VA = "0x1820B53C0")]
    public List<ParticleSystemRenderer> FindSuitableParticlesSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600660E token=0x600660E RVA=0x20B53C0");
    }

    [Token(Token = "0x600660F")]
    [Address(RVA = "0x20B5520", Offset = "0x20B3F20", VA = "0x1820B5520")]
    public static bool IsParticleSystemRendererSuitableForMBOIT(ParticleSystemRenderer psr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600660F token=0x600660F RVA=0x20B5520");
    }

    [Token(Token = "0x6006610")]
    [Address(RVA = "0x20B5720", Offset = "0x20B4120", VA = "0x1820B5720")]
    private static void ReservePSRenderersArraySpace(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006610 token=0x6006610 RVA=0x20B5720");
    }

    [Token(Token = "0x6006611")]
    [Address(RVA = "0x20B5910", Offset = "0x20B4310", VA = "0x1820B5910")]
    public static void AddParticleSystem(ParticleSystem ps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006611 token=0x6006611 RVA=0x20B5910");
    }

    [Token(Token = "0x6006612")]
    [Address(RVA = "0x20B5D90", Offset = "0x20B4790", VA = "0x1820B5D90")]
    public static void AddParticleSystemsList(List<ParticleSystem> psList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006612 token=0x6006612 RVA=0x20B5D90");
    }

    [Token(Token = "0x6006613")]
    [Address(RVA = "0x20B62C0", Offset = "0x20B4CC0", VA = "0x1820B62C0")]
    public static void RemoveParticleSystemsList(List<ParticleSystem> psList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006613 token=0x6006613 RVA=0x20B62C0");
    }

    [Token(Token = "0x6006614")]
    [Address(RVA = "0x20B6700", Offset = "0x20B5100", VA = "0x1820B6700")]
    public static void RemoveParticleSystem(ParticleSystem ps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006614 token=0x6006614 RVA=0x20B6700");
    }

    [Token(Token = "0x6006615")]
    [Address(RVA = "0x20B6B70", Offset = "0x20B5570", VA = "0x1820B6B70")]
    public WindowsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006615 token=0x6006615 RVA=0x20B6B70");
    }

    [Token(Token = "0x6006616")]
    [Address(RVA = "0x20B80F0", Offset = "0x20B6AF0", VA = "0x1820B80F0")]
    static WindowsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006616 token=0x6006616 RVA=0x20B80F0");
    }
}
