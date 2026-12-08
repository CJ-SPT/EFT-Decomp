// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AmplifyMotion;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[Token(Token = "0x2000069")]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("")]
public class AmplifyMotionEffectBase : MonoBehaviour
{
    [Token(Token = "0x400011A")]
    [FieldOffset(Offset = "0x20")]
    [Header("Motion Blur")]
    public Quality QualityLevel;

    [Token(Token = "0x400011B")]
    [FieldOffset(Offset = "0x24")]
    public int QualitySteps;

    [Token(Token = "0x400011C")]
    [FieldOffset(Offset = "0x28")]
    public float MotionScale;

    [Token(Token = "0x400011D")]
    [FieldOffset(Offset = "0x2C")]
    public float CameraMotionMult;

    [Token(Token = "0x400011E")]
    [FieldOffset(Offset = "0x30")]
    public float MinVelocity;

    [Token(Token = "0x400011F")]
    [FieldOffset(Offset = "0x34")]
    public float MaxVelocity;

    [Token(Token = "0x4000120")]
    [FieldOffset(Offset = "0x38")]
    public float DepthThreshold;

    [Token(Token = "0x4000121")]
    [FieldOffset(Offset = "0x3C")]
    public bool Noise;

    [Token(Token = "0x4000122")]
    [FieldOffset(Offset = "0x40")]
    [Header("Camera")]
    public Camera[] OverlayCameras;

    [Token(Token = "0x4000123")]
    [FieldOffset(Offset = "0x48")]
    public LayerMask CullingMask;

    [Token(Token = "0x4000124")]
    [FieldOffset(Offset = "0x4C")]
    [Header("Objects")]
    public bool AutoRegisterObjs;

    [Token(Token = "0x4000125")]
    [FieldOffset(Offset = "0x50")]
    public float MinResetDeltaDist;

    [NonSerialized]
    [Token(Token = "0x4000126")]
    [FieldOffset(Offset = "0x54")]
    public float MinResetDeltaDistSqr;

    [Token(Token = "0x4000127")]
    [FieldOffset(Offset = "0x58")]
    public int ResetFrameDelay;

    [Token(Token = "0x4000128")]
    [FieldOffset(Offset = "0x5C")]
    [Header("Low-Level")]
    [FormerlySerializedAs("workerThreads")]
    public int WorkerThreads;

    [Token(Token = "0x4000129")]
    [FieldOffset(Offset = "0x60")]
    public bool SystemThreadPool;

    [Token(Token = "0x400012A")]
    [FieldOffset(Offset = "0x61")]
    public bool ForceCPUOnly;

    [Token(Token = "0x400012B")]
    [FieldOffset(Offset = "0x62")]
    public bool DebugMode;

    [Token(Token = "0x400012C")]
    [FieldOffset(Offset = "0x68")]
    private Camera m_camera;

    [Token(Token = "0x400012D")]
    [FieldOffset(Offset = "0x70")]
    private bool m_starting;

    [Token(Token = "0x400012E")]
    [FieldOffset(Offset = "0x74")]
    private int m_width;

    [Token(Token = "0x400012F")]
    [FieldOffset(Offset = "0x78")]
    private int m_height;

    [Token(Token = "0x4000130")]
    [FieldOffset(Offset = "0x80")]
    private RenderTexture m_motionRT;

    [Token(Token = "0x4000131")]
    [FieldOffset(Offset = "0x88")]
    private Material m_blurMaterial;

    [Token(Token = "0x4000132")]
    [FieldOffset(Offset = "0x90")]
    private Material m_solidVectorsMaterial;

    [Token(Token = "0x4000133")]
    [FieldOffset(Offset = "0x98")]
    private Material m_skinnedVectorsMaterial;

    [Token(Token = "0x4000134")]
    [FieldOffset(Offset = "0xA0")]
    private Material m_clothVectorsMaterial;

    [Token(Token = "0x4000135")]
    [FieldOffset(Offset = "0xA8")]
    private Material m_reprojectionMaterial;

    [Token(Token = "0x4000136")]
    [FieldOffset(Offset = "0xB0")]
    private Material m_combineMaterial;

    [Token(Token = "0x4000137")]
    [FieldOffset(Offset = "0xB8")]
    private Material m_dilationMaterial;

    [Token(Token = "0x4000138")]
    [FieldOffset(Offset = "0xC0")]
    private Material m_depthMaterial;

    [Token(Token = "0x4000139")]
    [FieldOffset(Offset = "0xC8")]
    private Material m_debugMaterial;

    [Token(Token = "0x400013A")]
    [FieldOffset(Offset = "0xD0")]
    private Dictionary<Camera, AmplifyMotionCamera> m_linkedCameras;

    [Token(Token = "0x400013B")]
    [FieldOffset(Offset = "0xD8")]
    internal Camera[] m_linkedCameraKeys;

    [Token(Token = "0x400013C")]
    [FieldOffset(Offset = "0xE0")]
    internal AmplifyMotionCamera[] m_linkedCameraValues;

    [Token(Token = "0x400013D")]
    [FieldOffset(Offset = "0xE8")]
    internal bool m_linkedCamerasChanged;

    [Token(Token = "0x400013E")]
    [FieldOffset(Offset = "0xF0")]
    private AmplifyMotionPostProcess m_currentPostProcess;

    [Token(Token = "0x400013F")]
    [FieldOffset(Offset = "0xF8")]
    private int m_globalObjectId;

    [Token(Token = "0x4000140")]
    [FieldOffset(Offset = "0xFC")]
    private float m_deltaTime;

    [Token(Token = "0x4000141")]
    [FieldOffset(Offset = "0x100")]
    private float m_fixedDeltaTime;

    [Token(Token = "0x4000142")]
    [FieldOffset(Offset = "0x104")]
    private float m_motionScaleNorm;

    [Token(Token = "0x4000143")]
    [FieldOffset(Offset = "0x108")]
    private float m_fixedMotionScaleNorm;

    [Token(Token = "0x4000144")]
    [FieldOffset(Offset = "0x10C")]
    private Quality m_qualityLevel;

    [Token(Token = "0x4000145")]
    [FieldOffset(Offset = "0x110")]
    private AmplifyMotionCamera m_baseCamera;

    [Token(Token = "0x4000146")]
    [FieldOffset(Offset = "0x118")]
    private WorkerThreadPool m_workerThreadPool;

    [Token(Token = "0x4000147")]
    [FieldOffset(Offset = "0x0")]
    public static Dictionary<GameObject, AmplifyMotionObjectBase> m_activeObjects;

    [Token(Token = "0x4000148")]
    [FieldOffset(Offset = "0x8")]
    public static Dictionary<Camera, AmplifyMotionCamera> m_activeCameras;

    [Token(Token = "0x4000149")]
    [FieldOffset(Offset = "0x10")]
    private static bool m_isD3D;

    [Token(Token = "0x400014A")]
    [FieldOffset(Offset = "0x120")]
    private bool m_canUseGPU;

    [Token(Token = "0x400014B")]
    [MetadataOffset(Offset = "0x103838")]
    private const CameraEvent m_updateCBEvent = default(CameraEvent);

    [Token(Token = "0x400014C")]
    [FieldOffset(Offset = "0x128")]
    private CommandBuffer m_updateCB;

    [Token(Token = "0x400014D")]
    [MetadataOffset(Offset = "0x103839")]
    private const CameraEvent m_fixedUpdateCBEvent = default(CameraEvent);

    [Token(Token = "0x400014E")]
    [FieldOffset(Offset = "0x130")]
    private CommandBuffer m_fixedUpdateCB;

    [Token(Token = "0x400014F")]
    [FieldOffset(Offset = "0x11")]
    private static bool m_ignoreMotionScaleWarning;

    [Token(Token = "0x4000150")]
    [FieldOffset(Offset = "0x18")]
    private static AmplifyMotionEffectBase m_firstInstance;

    [Token(Token = "0x1700010D")]
    [Obsolete("workerThreads is deprecated, please use WorkerThreads instead.")]
    public int workerThreads
    {
        [Token(Token = "0x600029B")]
        [Address(RVA = "0x702D00", Offset = "0x701700", VA = "0x180702D00")]
        get
        {
            // Reimplemented token=0x0600029B nativeRVA=0x702D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WorkerThreads;
        }
        [Token(Token = "0x600029C")]
        [Address(RVA = "0x702D10", Offset = "0x701710", VA = "0x180702D10")]
        set
        {
            // Reimplemented token=0x0600029C nativeRVA=0x702D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WorkerThreads = value;
        }
    }

    [Token(Token = "0x1700010E")]
    internal Material ReprojectionMaterial
    {
        [Token(Token = "0x600029D")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        get
        {
            // Reimplemented token=0x0600029D nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_reprojectionMaterial;
        }
    }

    [Token(Token = "0x1700010F")]
    internal Material SolidVectorsMaterial
    {
        [Token(Token = "0x600029E")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x0600029E nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_solidVectorsMaterial;
        }
    }

    [Token(Token = "0x17000110")]
    internal Material SkinnedVectorsMaterial
    {
        [Token(Token = "0x600029F")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get
        {
            // Reimplemented token=0x0600029F nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_skinnedVectorsMaterial;
        }
    }

    [Token(Token = "0x17000111")]
    internal Material ClothVectorsMaterial
    {
        [Token(Token = "0x60002A0")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x060002A0 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_clothVectorsMaterial;
        }
    }

    [Token(Token = "0x17000112")]
    internal RenderTexture MotionRenderTexture
    {
        [Token(Token = "0x60002A1")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x060002A1 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_motionRT;
        }
    }

    [Token(Token = "0x17000113")]
    public Dictionary<Camera, AmplifyMotionCamera> LinkedCameras
    {
        [Token(Token = "0x60002A2")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get
        {
            // Reimplemented token=0x060002A2 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_linkedCameras;
        }
    }

    [Token(Token = "0x17000114")]
    internal float MotionScaleNorm
    {
        [Token(Token = "0x60002A3")]
        [Address(RVA = "0x702D80", Offset = "0x701780", VA = "0x180702D80")]
        get
        {
            // Reimplemented token=0x060002A3 nativeRVA=0x702D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_motionScaleNorm;
        }
    }

    [Token(Token = "0x17000115")]
    internal float FixedMotionScaleNorm
    {
        [Token(Token = "0x60002A4")]
        [Address(RVA = "0x702D90", Offset = "0x701790", VA = "0x180702D90")]
        get
        {
            // Reimplemented token=0x060002A4 nativeRVA=0x702D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_fixedMotionScaleNorm;
        }
    }

    [Token(Token = "0x17000116")]
    public AmplifyMotionCamera BaseCamera
    {
        [Token(Token = "0x60002A5")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        get
        {
            // Reimplemented token=0x060002A5 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_baseCamera;
        }
    }

    [Token(Token = "0x17000117")]
    internal WorkerThreadPool WorkerPool
    {
        [Token(Token = "0x60002A6")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        get
        {
            // Reimplemented token=0x060002A6 nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_workerThreadPool;
        }
    }

    [Token(Token = "0x17000118")]
    public static bool IsD3D
    {
        [Token(Token = "0x60002A7")]
        [Address(RVA = "0x702DC0", Offset = "0x7017C0", VA = "0x180702DC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A7 token=0x60002A7 RVA=0x702DC0"); }
    }

    [Token(Token = "0x17000119")]
    public bool CanUseGPU
    {
        [Token(Token = "0x60002A8")]
        [Address(RVA = "0x702E20", Offset = "0x701820", VA = "0x180702E20")]
        get
        {
            // Reimplemented token=0x060002A8 nativeRVA=0x702E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_canUseGPU;
        }
    }

    [Token(Token = "0x1700011A")]
    public static bool IgnoreMotionScaleWarning
    {
        [Token(Token = "0x60002A9")]
        [Address(RVA = "0x702E30", Offset = "0x701830", VA = "0x180702E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A9 token=0x60002A9 RVA=0x702E30"); }
    }

    [Token(Token = "0x1700011B")]
    public static AmplifyMotionEffectBase FirstInstance
    {
        [Token(Token = "0x60002AA")]
        [Address(RVA = "0x702E90", Offset = "0x701890", VA = "0x180702E90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AA token=0x60002AA RVA=0x702E90"); }
    }

    [Token(Token = "0x1700011C")]
    public static AmplifyMotionEffectBase Instance
    {
        [Token(Token = "0x60002AB")]
        [Address(RVA = "0x702EF0", Offset = "0x7018F0", VA = "0x180702EF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AB token=0x60002AB RVA=0x702EF0"); }
    }

    [Token(Token = "0x60002AC")]
    [Address(RVA = "0x702F50", Offset = "0x701950", VA = "0x180702F50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AC token=0x60002AC RVA=0x702F50");
    }

    [Token(Token = "0x60002AD")]
    [Address(RVA = "0x703220", Offset = "0x701C20", VA = "0x180703220")]
    internal void ResetObjectId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AD token=0x60002AD RVA=0x703220");
    }

    [Token(Token = "0x60002AE")]
    [Address(RVA = "0x703230", Offset = "0x701C30", VA = "0x180703230")]
    internal int GenerateObjectId(GameObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AE token=0x60002AE RVA=0x703230");
    }

    [Token(Token = "0x60002AF")]
    [Address(RVA = "0x703320", Offset = "0x701D20", VA = "0x180703320")]
    private void SafeDestroyMaterial(ref Material mat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AF token=0x60002AF RVA=0x703320");
    }

    [Token(Token = "0x60002B0")]
    [Address(RVA = "0x7034A0", Offset = "0x701EA0", VA = "0x1807034A0")]
    private bool CheckMaterialAndShader(Material material, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B0 token=0x60002B0 RVA=0x7034A0");
    }

    [Token(Token = "0x60002B1")]
    [Address(RVA = "0x7036F0", Offset = "0x7020F0", VA = "0x1807036F0")]
    private void DestroyMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B1 token=0x60002B1 RVA=0x7036F0");
    }

    [Token(Token = "0x60002B2")]
    [Address(RVA = "0x7037A0", Offset = "0x7021A0", VA = "0x1807037A0")]
    private bool CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B2 token=0x60002B2 RVA=0x7037A0");
    }

    [Token(Token = "0x60002B3")]
    [Address(RVA = "0x704130", Offset = "0x702B30", VA = "0x180704130")]
    private RenderTexture CreateRenderTexture(string name, int depth, RenderTextureFormat fmt, RenderTextureReadWrite rw, FilterMode fm)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B3 token=0x60002B3 RVA=0x704130");
    }

    [Token(Token = "0x60002B4")]
    [Address(RVA = "0x7042A0", Offset = "0x702CA0", VA = "0x1807042A0")]
    private void SafeDestroyRenderTexture(ref RenderTexture rt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B4 token=0x60002B4 RVA=0x7042A0");
    }

    [Token(Token = "0x60002B5")]
    [Address(RVA = "0x7044B0", Offset = "0x702EB0", VA = "0x1807044B0")]
    private void SafeDestroyTexture(ref Texture tex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B5 token=0x60002B5 RVA=0x7044B0");
    }

    [Token(Token = "0x60002B6")]
    [Address(RVA = "0x704630", Offset = "0x703030", VA = "0x180704630")]
    private void DestroyRenderTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B6 token=0x60002B6 RVA=0x704630");
    }

    [Token(Token = "0x60002B7")]
    [Address(RVA = "0x7046D0", Offset = "0x7030D0", VA = "0x1807046D0")]
    private void UpdateRenderTextures(bool qualityChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B7 token=0x60002B7 RVA=0x7046D0");
    }

    [Token(Token = "0x60002B8")]
    [Address(RVA = "0x704AE0", Offset = "0x7034E0", VA = "0x180704AE0")]
    private void InitializeThreadPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B8 token=0x60002B8 RVA=0x704AE0");
    }

    [Token(Token = "0x60002B9")]
    [Address(RVA = "0x704BC0", Offset = "0x7035C0", VA = "0x180704BC0")]
    private void ShutdownThreadPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B9 token=0x60002B9 RVA=0x704BC0");
    }

    [Token(Token = "0x60002BA")]
    [Address(RVA = "0x704C40", Offset = "0x703640", VA = "0x180704C40")]
    private void InitializeCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BA token=0x60002BA RVA=0x704C40");
    }

    [Token(Token = "0x60002BB")]
    [Address(RVA = "0x704E90", Offset = "0x703890", VA = "0x180704E90")]
    private void ShutdownCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BB token=0x60002BB RVA=0x704E90");
    }

    [Token(Token = "0x60002BC")]
    [Address(RVA = "0x705000", Offset = "0x703A00", VA = "0x180705000")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BC token=0x60002BC RVA=0x705000");
    }

    [Token(Token = "0x60002BD")]
    [Address(RVA = "0x705570", Offset = "0x703F70", VA = "0x180705570")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BD token=0x60002BD RVA=0x705570");
    }

    [Token(Token = "0x60002BE")]
    [Address(RVA = "0x7056E0", Offset = "0x7040E0", VA = "0x1807056E0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BE token=0x60002BE RVA=0x7056E0");
    }

    [Token(Token = "0x60002BF")]
    [Address(RVA = "0x7056F0", Offset = "0x7040F0", VA = "0x1807056F0")]
    internal void RemoveCamera(Camera reference)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BF token=0x60002BF RVA=0x7056F0");
    }

    [Token(Token = "0x60002C0")]
    [Address(RVA = "0x705750", Offset = "0x704150", VA = "0x180705750")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C0 token=0x60002C0 RVA=0x705750");
    }

    [Token(Token = "0x60002C1")]
    [Address(RVA = "0x705B50", Offset = "0x704550", VA = "0x180705B50")]
    private GameObject RecursiveFindCamera(GameObject obj, string auxCameraName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C1 token=0x60002C1 RVA=0x705B50");
    }

    [Token(Token = "0x60002C2")]
    [Address(RVA = "0x705EA0", Offset = "0x7048A0", VA = "0x180705EA0")]
    private void InitializeCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C2 token=0x60002C2 RVA=0x705EA0");
    }

    [Token(Token = "0x60002C3")]
    [Address(RVA = "0x7063D0", Offset = "0x704DD0", VA = "0x1807063D0")]
    public void UpdateActiveCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C3 token=0x60002C3 RVA=0x7063D0");
    }

    [Token(Token = "0x60002C4")]
    [Address(RVA = "0x7063E0", Offset = "0x704DE0", VA = "0x1807063E0")]
    internal static void RegisterCamera(AmplifyMotionCamera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C4 token=0x60002C4 RVA=0x7063E0");
    }

    [Token(Token = "0x60002C5")]
    [Address(RVA = "0x706750", Offset = "0x705150", VA = "0x180706750")]
    internal static void UnregisterCamera(AmplifyMotionCamera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C5 token=0x60002C5 RVA=0x706750");
    }

    [Token(Token = "0x60002C6")]
    [Address(RVA = "0x706A50", Offset = "0x705450", VA = "0x180706A50")]
    public void UpdateActiveObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C6 token=0x60002C6 RVA=0x706A50");
    }

    [Token(Token = "0x60002C7")]
    [Address(RVA = "0x706BF0", Offset = "0x7055F0", VA = "0x180706BF0")]
    internal static void RegisterObject(AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C7 token=0x60002C7 RVA=0x706BF0");
    }

    [Token(Token = "0x60002C8")]
    [Address(RVA = "0x706EC0", Offset = "0x7058C0", VA = "0x180706EC0")]
    internal static void UnregisterObject(AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C8 token=0x60002C8 RVA=0x706EC0");
    }

    [Token(Token = "0x60002C9")]
    [Address(RVA = "0x707250", Offset = "0x705C50", VA = "0x180707250")]
    internal static bool FindValidTag(Material[] materials)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C9 token=0x60002C9 RVA=0x707250");
    }

    [Token(Token = "0x60002CA")]
    [Address(RVA = "0x707490", Offset = "0x705E90", VA = "0x180707490")]
    internal static bool CanRegister(GameObject gameObj, bool autoReg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CA token=0x60002CA RVA=0x707490");
    }

    [Token(Token = "0x60002CB")]
    [Address(RVA = "0x707870", Offset = "0x706270", VA = "0x180707870")]
    internal static void TryRegister(GameObject gameObj, bool autoReg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CB token=0x60002CB RVA=0x707870");
    }

    [Token(Token = "0x60002CC")]
    [Address(RVA = "0x707A20", Offset = "0x706420", VA = "0x180707A20")]
    internal static void TryUnregister(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CC token=0x60002CC RVA=0x707A20");
    }

    [Token(Token = "0x60002CD")]
    [Address(RVA = "0x707B70", Offset = "0x706570", VA = "0x180707B70")]
    public void Register(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CD token=0x60002CD RVA=0x707B70");
    }

    [Token(Token = "0x60002CE")]
    [Address(RVA = "0x707C40", Offset = "0x706640", VA = "0x180707C40")]
    public static void RegisterS(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CE token=0x60002CE RVA=0x707C40");
    }

    [Token(Token = "0x60002CF")]
    [Address(RVA = "0x707D10", Offset = "0x706710", VA = "0x180707D10")]
    public void RegisterRecursively(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CF token=0x60002CF RVA=0x707D10");
    }

    [Token(Token = "0x60002D0")]
    [Address(RVA = "0x708090", Offset = "0x706A90", VA = "0x180708090")]
    public static void RegisterRecursivelyS(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D0 token=0x60002D0 RVA=0x708090");
    }

    [Token(Token = "0x60002D1")]
    [Address(RVA = "0x708420", Offset = "0x706E20", VA = "0x180708420")]
    public void Unregister(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D1 token=0x60002D1 RVA=0x708420");
    }

    [Token(Token = "0x60002D2")]
    [Address(RVA = "0x7084E0", Offset = "0x706EE0", VA = "0x1807084E0")]
    public static void UnregisterS(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D2 token=0x60002D2 RVA=0x7084E0");
    }

    [Token(Token = "0x60002D3")]
    [Address(RVA = "0x7085A0", Offset = "0x706FA0", VA = "0x1807085A0")]
    public void UnregisterRecursively(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D3 token=0x60002D3 RVA=0x7085A0");
    }

    [Token(Token = "0x60002D4")]
    [Address(RVA = "0x708920", Offset = "0x707320", VA = "0x180708920")]
    public static void UnregisterRecursivelyS(GameObject gameObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D4 token=0x60002D4 RVA=0x708920");
    }

    [Token(Token = "0x60002D5")]
    [Address(RVA = "0x708CB0", Offset = "0x7076B0", VA = "0x180708CB0")]
    private void UpdatePostProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D5 token=0x60002D5 RVA=0x708CB0");
    }

    [Token(Token = "0x60002D6")]
    [Address(RVA = "0x709700", Offset = "0x708100", VA = "0x180709700")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D6 token=0x60002D6 RVA=0x709700");
    }

    [Token(Token = "0x60002D7")]
    [Address(RVA = "0x709920", Offset = "0x708320", VA = "0x180709920")]
    public void StopAutoStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D7 token=0x60002D7 RVA=0x709920");
    }

    [Token(Token = "0x60002D8")]
    [Address(RVA = "0x709B60", Offset = "0x708560", VA = "0x180709B60")]
    public void StartAutoStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D8 token=0x60002D8 RVA=0x709B60");
    }

    [Token(Token = "0x60002D9")]
    [Address(RVA = "0x709D90", Offset = "0x708790", VA = "0x180709D90")]
    public void Step(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D9 token=0x60002D9 RVA=0x709D90");
    }

    [Token(Token = "0x60002DA")]
    [Address(RVA = "0x709FD0", Offset = "0x7089D0", VA = "0x180709FD0")]
    private void UpdateLinkedCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DA token=0x60002DA RVA=0x709FD0");
    }

    [Token(Token = "0x60002DB")]
    [Address(RVA = "0x70A2A0", Offset = "0x708CA0", VA = "0x18070A2A0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DB token=0x60002DB RVA=0x70A2A0");
    }

    [Token(Token = "0x60002DC")]
    [Address(RVA = "0x70A550", Offset = "0x708F50", VA = "0x18070A550")]
    private void OnPreRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DC token=0x60002DC RVA=0x70A550");
    }

    [Token(Token = "0x60002DD")]
    [Address(RVA = "0x70A8B0", Offset = "0x7092B0", VA = "0x18070A8B0")]
    private void OnPostRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DD token=0x60002DD RVA=0x70A8B0");
    }

    [Token(Token = "0x60002DE")]
    [Address(RVA = "0x70AFF0", Offset = "0x7099F0", VA = "0x18070AFF0")]
    private void ApplyMotionBlur(RenderTexture source, RenderTexture destination, Vector4 blurStep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DE token=0x60002DE RVA=0x70AFF0");
    }

    [Token(Token = "0x60002DF")]
    [Address(RVA = "0x70B890", Offset = "0x70A290", VA = "0x18070B890")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DF token=0x60002DF RVA=0x70B890");
    }

    [Token(Token = "0x60002E0")]
    [Address(RVA = "0x70B9C0", Offset = "0x70A3C0", VA = "0x18070B9C0")]
    public void PostProcess(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E0 token=0x60002E0 RVA=0x70B9C0");
    }

    [Token(Token = "0x60002E1")]
    [Address(RVA = "0x70BE60", Offset = "0x70A860", VA = "0x18070BE60")]
    public AmplifyMotionEffectBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E1 token=0x60002E1 RVA=0x70BE60");
    }

    [Token(Token = "0x60002E2")]
    [Address(RVA = "0x70C040", Offset = "0x70AA40", VA = "0x18070C040")]
    static AmplifyMotionEffectBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E2 token=0x60002E2 RVA=0x70C040");
    }
}
