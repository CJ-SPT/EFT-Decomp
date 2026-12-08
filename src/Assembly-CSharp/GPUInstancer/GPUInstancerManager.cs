// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace GPUInstancer;

[Token(Token = "0x200131A")]
public abstract class GPUInstancerManager : MonoBehaviour
{
    [Token(Token = "0x200131B")]
    public class GPUIThreadData
    {
        [Token(Token = "0x400748A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Thread thread;

        [Token(Token = "0x400748B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public object parameter;

        [Token(Token = "0x6007C4A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public GPUIThreadData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C4A token=0x6007C4A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200131C")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400748C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action<EftDisplaySettings> _003C0_003E__OnResolutionChangeStatic;
    }

    [Serializable]
    [Token(Token = "0x200131D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400748D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400748E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Predicate<GPUInstancerPrototype> _003C_003E9__90_0;

        [Token(Token = "0x6007C4B")]
        [Address(RVA = "0x22972C0", Offset = "0x2295CC0", VA = "0x1822972C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C4B token=0x6007C4B RVA=0x22972C0");
        }

        [Token(Token = "0x6007C4C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C4C token=0x6007C4C RVA=0x6C2000");
        }

        [Token(Token = "0x6007C4D")]
        [Address(RVA = "0x2297360", Offset = "0x2295D60", VA = "0x182297360")]
        internal bool _003CGeneratePrototypes_003Eb__90_0(GPUInstancerPrototype p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C4D token=0x6007C4D RVA=0x2297360");
        }
    }

    [Token(Token = "0x4007455")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public bool IsOptic;

    [Token(Token = "0x4007456")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public List<GPUInstancerPrototype> prototypeList;

    [Token(Token = "0x4007457")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public GPUInstancerCameraData cameraData;

    [Token(Token = "0x4007458")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public bool useFloatingOriginHandler;

    [Token(Token = "0x4007459")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public Transform floatingOriginTransform;

    [Token(Token = "0x400745A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public GPUInstancerFloatingOriginHandler floatingOriginHandler;

    [Token(Token = "0x400745B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public GPUInstancerTerrainSettings terrainSettings;

    [Token(Token = "0x400745C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public List<GPUInstancerRuntimeData> runtimeDataList;

    [Token(Token = "0x400745D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public Bounds instancingBounds;

    [Token(Token = "0x400745E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public bool isFrustumCulling;

    [Token(Token = "0x400745F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    public bool isOcclusionCulling;

    [Token(Token = "0x4007460")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    public float minCullingDistance;

    [Token(Token = "0x4007461")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    protected GPUInstancerSpatialPartitioningData<GPUInstancerCell> spData;

    [Token(Token = "0x4007462")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static List<GPUInstancerManager> activeManagerList;

    [Token(Token = "0x4007463")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static bool showRenderedAmount;

    [Token(Token = "0x4007464")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected static ComputeShader _cameraComputeShader;

    [Token(Token = "0x4007465")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected static int[] _cameraComputeKernelIDs;

    [Token(Token = "0x4007466")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected static ComputeShader _visibilityComputeShader;

    [Token(Token = "0x4007467")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected static int[] _instanceVisibilityComputeKernelIDs;

    [Token(Token = "0x4007468")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected static ComputeShader _bufferToTextureComputeShader;

    [Token(Token = "0x4007469")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected static int _bufferToTextureComputeKernelID;

    [Token(Token = "0x400746A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public int maxThreads;

    [Token(Token = "0x400746B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public readonly List<Thread> activeThreads;

    [Token(Token = "0x400746C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public readonly Queue<GPUIThreadData> threadStartQueue;

    [Token(Token = "0x400746D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public readonly Queue<Action> threadQueue;

    [Token(Token = "0x400746E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public static int lastTreePositionUpdate;

    [Token(Token = "0x400746F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public static GameObject treeProxyParent;

    [Token(Token = "0x4007470")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public static Dictionary<GameObject, Transform> treeProxyList;

    [Token(Token = "0x4007471")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public static int lastDrawCallFrame;

    [Token(Token = "0x4007472")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    public static float lastDrawCallTime;

    [Token(Token = "0x4007473")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public static float timeSinceLastDrawCall;

    [Token(Token = "0x4007474")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    protected static Vector4 _windVector;

    [Token(Token = "0x4007475")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    protected bool isInitial;

    [Token(Token = "0x4007476")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    public bool isInitialized;

    [Token(Token = "0x4007477")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public Dictionary<GPUInstancerPrototype, GPUInstancerRuntimeData> runtimeDataDictionary;

    [Token(Token = "0x4007478")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public LayerMask layerMask;

    [Token(Token = "0x4007479")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    protected static CommandBuffer motionVectorsCb;

    [Token(Token = "0x400747A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    protected static CommandBuffer motionVectorsAfterCb;

    [Token(Token = "0x400747B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    protected static RenderTexture motionVectorsRt;

    [Token(Token = "0x400747C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    protected static RenderTexture motionVectorsRtDepth;

    [Token(Token = "0x400747D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    protected static CommandBuffer motionVectorsCbOptic;

    [Token(Token = "0x400747E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    protected static CommandBuffer motionVectorsAfterCbOptic;

    [Token(Token = "0x400747F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    protected static RenderTexture motionVectorsRtOptic;

    [Token(Token = "0x4007480")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    protected static RenderTexture motionVectorsRtDepthOptic;

    [Token(Token = "0x4007481")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    protected static RenderTargetIdentifier[] mrt;

    [Token(Token = "0x4007482")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    protected static RenderTargetIdentifier[] mrtOptic;

    [Token(Token = "0x4007483")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    protected static bool isMotionVectorDataClear;

    [Token(Token = "0x4007484")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC1")]
    protected static bool isMotionVectorDataClearOptic;

    [Token(Token = "0x4007485")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC2")]
    protected static bool isMotionVectorsInit;

    [Token(Token = "0x4007486")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    protected readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x4007487")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public Exception threadException;

    [Token(Token = "0x4007488")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private static readonly int _wind;

    [Token(Token = "0x4007489")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private static readonly int _blendGrassMv;

    [Token(Token = "0x1700129A")]
    protected virtual bool isCulled
    {
        [Token(Token = "0x6007C17")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06007C17 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700129B")]
    protected Camera Camera
    {
        [Token(Token = "0x6007C18")]
        [Address(RVA = "0x228BBC0", Offset = "0x228A5C0", VA = "0x18228BBC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C18 token=0x6007C18 RVA=0x228BBC0"); }
    }

    [Token(Token = "0x1700129C")]
    protected SSAA CameraSSAA
    {
        [Token(Token = "0x6007C19")]
        [Address(RVA = "0x228BBD0", Offset = "0x228A5D0", VA = "0x18228BBD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C19 token=0x6007C19 RVA=0x228BBD0"); }
    }

    [Token(Token = "0x1700129D")]
    public CommandBuffer MotionVectorsCommandBuffer
    {
        [Token(Token = "0x6007C1A")]
        [Address(RVA = "0x228BBE0", Offset = "0x228A5E0", VA = "0x18228BBE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C1A token=0x6007C1A RVA=0x228BBE0"); }
    }

    [Token(Token = "0x1700129E")]
    public CommandBuffer MotionVectorsAfterCommandBuffer
    {
        [Token(Token = "0x6007C1B")]
        [Address(RVA = "0x228BC70", Offset = "0x228A670", VA = "0x18228BC70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C1B token=0x6007C1B RVA=0x228BC70"); }
    }

    [Token(Token = "0x1700129F")]
    public RenderTexture MotionVectorsTexture
    {
        [Token(Token = "0x6007C1C")]
        [Address(RVA = "0x228BD00", Offset = "0x228A700", VA = "0x18228BD00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C1C token=0x6007C1C RVA=0x228BD00"); }
    }

    [Token(Token = "0x170012A0")]
    public RenderTexture MotionVectorsDepth
    {
        [Token(Token = "0x6007C1D")]
        [Address(RVA = "0x228BD90", Offset = "0x228A790", VA = "0x18228BD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C1D token=0x6007C1D RVA=0x228BD90"); }
    }

    [Token(Token = "0x170012A1")]
    public bool IsMotionVectorDataClear
    {
        [Token(Token = "0x6007C1E")]
        [Address(RVA = "0x228BE20", Offset = "0x228A820", VA = "0x18228BE20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C1E token=0x6007C1E RVA=0x228BE20"); }
        [Token(Token = "0x6007C1F")]
        [Address(RVA = "0x228BEB0", Offset = "0x228A8B0", VA = "0x18228BEB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C1F token=0x6007C1F RVA=0x228BEB0"); }
    }

    [Token(Token = "0x170012A2")]
    public RenderTargetIdentifier[] MRT
    {
        [Token(Token = "0x6007C20")]
        [Address(RVA = "0x228BF50", Offset = "0x228A950", VA = "0x18228BF50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C20 token=0x6007C20 RVA=0x228BF50"); }
    }

    [Token(Token = "0x170012A3")]
    protected static bool bGenerateMotionVectors
    {
        [Token(Token = "0x6007C21")]
        [Address(RVA = "0x228BFE0", Offset = "0x228A9E0", VA = "0x18228BFE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C21 token=0x6007C21 RVA=0x228BFE0"); }
    }

    [Token(Token = "0x170012A4")]
    protected static bool isTaaEnabled
    {
        [Token(Token = "0x6007C22")]
        [Address(RVA = "0x228C1B0", Offset = "0x228ABB0", VA = "0x18228C1B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C22 token=0x6007C22 RVA=0x228C1B0"); }
    }

    [Token(Token = "0x170012A5")]
    protected static int OpticResolution
    {
        [Token(Token = "0x6007C23")]
        [Address(RVA = "0x228C2B0", Offset = "0x228ACB0", VA = "0x18228C2B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C23 token=0x6007C23 RVA=0x228C2B0"); }
    }

    [Token(Token = "0x6007C24")]
    [Address(RVA = "0x228C330", Offset = "0x228AD30", VA = "0x18228C330", Slot = "5")]
    public virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C24 token=0x6007C24 RVA=0x228C330");
    }

    [Token(Token = "0x6007C25")]
    [Address(RVA = "0x228D5C0", Offset = "0x228BFC0", VA = "0x18228D5C0")]
    protected static void OnResolutionChangeStatic(EftDisplaySettings displaySettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C25 token=0x6007C25 RVA=0x228D5C0");
    }

    [Token(Token = "0x6007C26")]
    [Address(RVA = "0x228D620", Offset = "0x228C020", VA = "0x18228D620")]
    private static void OnResolutionChangeMain(EftResolution resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C26 token=0x6007C26 RVA=0x228D620");
    }

    [Token(Token = "0x6007C27")]
    [Address(RVA = "0x228DDE0", Offset = "0x228C7E0", VA = "0x18228DDE0")]
    private static void OnResolutionChangeOptic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C27 token=0x6007C27 RVA=0x228DDE0");
    }

    [Token(Token = "0x6007C28")]
    [Address(RVA = "0x228E5E0", Offset = "0x228CFE0", VA = "0x18228E5E0")]
    protected void CreateMotionVectorsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C28 token=0x6007C28 RVA=0x228E5E0");
    }

    [Token(Token = "0x6007C29")]
    [Address(RVA = "0x228F9C0", Offset = "0x228E3C0", VA = "0x18228F9C0", Slot = "6")]
    public virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C29 token=0x6007C29 RVA=0x228F9C0");
    }

    [Token(Token = "0x6007C2A")]
    [Address(RVA = "0x228FFF0", Offset = "0x228E9F0", VA = "0x18228FFF0")]
    protected void ClearMotionVectorData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C2A token=0x6007C2A RVA=0x228FFF0");
    }

    [Token(Token = "0x6007C2B")]
    [Address(RVA = "0x2290B10", Offset = "0x228F510", VA = "0x182290B10", Slot = "7")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C2B token=0x6007C2B RVA=0x2290B10");
    }

    [Token(Token = "0x6007C2C")]
    [Address(RVA = "0x2291DF0", Offset = "0x22907F0", VA = "0x182291DF0")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C2C token=0x6007C2C RVA=0x2291DF0");
    }

    [Token(Token = "0x6007C2D")]
    [Address(RVA = "0x2291E00", Offset = "0x2290800", VA = "0x182291E00", Slot = "8")]
    public virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C2D token=0x6007C2D RVA=0x2291E00");
    }

    [Token(Token = "0x6007C2E")]
    [Address(RVA = "0x2291E40", Offset = "0x2290840", VA = "0x182291E40")]
    public void DisposeMotionVectorsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C2E token=0x6007C2E RVA=0x2291E40");
    }

    [Token(Token = "0x6007C2F")]
    [Address(RVA = "0x22929A0", Offset = "0x22913A0", VA = "0x1822929A0", Slot = "9")]
    public virtual void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C2F token=0x6007C2F RVA=0x22929A0");
    }

    [Token(Token = "0x6007C30")]
    [Address(RVA = "0x2292A20", Offset = "0x2291420", VA = "0x182292A20", Slot = "10")]
    public virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C30 token=0x6007C30 RVA=0x2292A20");
    }

    [Token(Token = "0x6007C31")]
    [Address(RVA = "0x2292B20", Offset = "0x2291520", VA = "0x182292B20", Slot = "11")]
    public virtual void ClearInstancingData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C31 token=0x6007C31 RVA=0x2292B20");
    }

    [Token(Token = "0x6007C32")]
    [Address(RVA = "0x2292CB0", Offset = "0x22916B0", VA = "0x182292CB0", Slot = "12")]
    public virtual void GeneratePrototypes(bool forceNew = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C32 token=0x6007C32 RVA=0x2292CB0");
    }

    [Token(Token = "0x6007C33")]
    [Address(RVA = "0x2293070", Offset = "0x2291A70", VA = "0x182293070", Slot = "13")]
    public virtual void InitializeRuntimeDataAndBuffers(bool forceNew = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C33 token=0x6007C33 RVA=0x2293070");
    }

    [Token(Token = "0x6007C34")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public virtual void InitializeSpatialPartitioning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C34 token=0x6007C34 RVA=0x6C2000");
    }

    [Token(Token = "0x6007C35")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    public virtual void UpdateSpatialPartitioningCells(GPUInstancerCameraData renderingCameraData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C35 token=0x6007C35 RVA=0x6C2000");
    }

    [Token(Token = "0x6007C36")]
    [Address(RVA = "0x22934C0", Offset = "0x2291EC0", VA = "0x1822934C0", Slot = "16")]
    public virtual void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C36 token=0x6007C36 RVA=0x22934C0");
    }

    [Token(Token = "0x6007C37")]
    [Address(RVA = "0x2293590", Offset = "0x2291F90", VA = "0x182293590", Slot = "17")]
    public virtual void RemoveInstancesInsideBounds(Bounds bounds, float offset, [Optional] List<GPUInstancerPrototype> prototypeFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C37 token=0x6007C37 RVA=0x2293590");
    }

    [Token(Token = "0x6007C38")]
    [Address(RVA = "0x22937D0", Offset = "0x22921D0", VA = "0x1822937D0", Slot = "18")]
    public virtual void RemoveInstancesInsideCollider(
        Collider collider,
        float offset,
        [Optional] List<GPUInstancerPrototype> prototypeFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C38 token=0x6007C38 RVA=0x22937D0");
    }

    [Token(Token = "0x6007C39")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public virtual void SetGlobalPositionOffset(Vector3 offsetPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C39 token=0x6007C39 RVA=0x6C2000");
    }

    [Token(Token = "0x6007C3A")]
    [Address(RVA = "0x2293CC0", Offset = "0x22926C0", VA = "0x182293CC0")]
    public void ClearCompletedThreads()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C3A token=0x6007C3A RVA=0x2293CC0");
    }

    [Token(Token = "0x6007C3B")]
    [Address(RVA = "0x2293E10", Offset = "0x2292810", VA = "0x182293E10")]
    public void InitializeCameraData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C3B token=0x6007C3B RVA=0x2293E10");
    }

    [Token(Token = "0x6007C3C")]
    [Address(RVA = "0x2294080", Offset = "0x2292A80", VA = "0x182294080")]
    public void SetupOcclusionCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C3C token=0x6007C3C RVA=0x2294080");
    }

    [Token(Token = "0x6007C3D")]
    [Address(RVA = "0x2294280", Offset = "0x2292C80", VA = "0x182294280")]
    public void UpdateBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C3D token=0x6007C3D RVA=0x2294280");
    }

    [Token(Token = "0x6007C3E")]
    [Address(RVA = "0x22948A0", Offset = "0x22932A0", VA = "0x1822948A0")]
    public void SetCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C3E token=0x6007C3E RVA=0x22948A0");
    }

    [Token(Token = "0x6007C3F")]
    [Address(RVA = "0x2294AA0", Offset = "0x22934A0", VA = "0x182294AA0")]
    public ComputeBuffer GetTransformDataBuffer(GPUInstancerPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C3F token=0x6007C3F RVA=0x2294AA0");
    }

    [Token(Token = "0x6007C40")]
    [Address(RVA = "0x2294AD0", Offset = "0x22934D0", VA = "0x182294AD0")]
    public void SetLODBias(float newLODBias, List<GPUInstancerPrototype> prototypeFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C40 token=0x6007C40 RVA=0x2294AD0");
    }

    [Token(Token = "0x6007C41")]
    [Address(RVA = "0x2294D80", Offset = "0x2293780", VA = "0x182294D80")]
    public void UpdateTreeMPB()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C41 token=0x6007C41 RVA=0x2294D80");
    }

    [Token(Token = "0x6007C42")]
    [Address(RVA = "0x2295230", Offset = "0x2293C30", VA = "0x182295230")]
    public static void AddTreeProxy(GPUInstancerPrototype treePrototype, GPUInstancerRuntimeData runtimeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C42 token=0x6007C42 RVA=0x2295230");
    }

    [Token(Token = "0x6007C43")]
    [Address(RVA = "0x2296050", Offset = "0x2294A50", VA = "0x182296050")]
    public static void InstantiateTreeProxyObject(
        GameObject treePrefab,
        GameObject proxyObjectParent,
        Material[] proxyMaterials,
        Mesh proxyMesh,
        bool setBounds
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C43 token=0x6007C43 RVA=0x2296050");
    }

    [Token(Token = "0x6007C44")]
    [Address(RVA = "0x2296910", Offset = "0x2295310", VA = "0x182296910")]
    public static Vector4 GetWindVector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C44 token=0x6007C44 RVA=0x2296910");
    }

    [Token(Token = "0x6007C45")]
    [Address(RVA = "0x2296A80", Offset = "0x2295480", VA = "0x182296A80")]
    public static void UpdateSceneWind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C45 token=0x6007C45 RVA=0x2296A80");
    }

    [Token(Token = "0x6007C46")]
    [Address(RVA = "0x2296CD0", Offset = "0x22956D0", VA = "0x182296CD0")]
    public void LogThreadException()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C46 token=0x6007C46 RVA=0x2296CD0");
    }

    [Token(Token = "0x6007C47")]
    [Address(RVA = "0x2296D30", Offset = "0x2295730", VA = "0x182296D30")]
    public GPUInstancerRuntimeData GetRuntimeData(GPUInstancerPrototype prototype, bool logError = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C47 token=0x6007C47 RVA=0x2296D30");
    }

    [Token(Token = "0x6007C48")]
    [Address(RVA = "0x2296E50", Offset = "0x2295850", VA = "0x182296E50")]
    protected GPUInstancerManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C48 token=0x6007C48 RVA=0x2296E50");
    }

    [Token(Token = "0x6007C49")]
    [Address(RVA = "0x22971E0", Offset = "0x2295BE0", VA = "0x1822971E0")]
    static GPUInstancerManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C49 token=0x6007C49 RVA=0x22971E0");
    }
}
