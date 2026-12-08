// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Utilities;
using GPUInstancer;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F96")]
[ExecuteInEditMode]
public class GPUCullingManager : MonoBehaviourSingleton<GPUCullingManager>
{
    [Token(Token = "0x2000F97")]
    private interface IBindable
    {
        [Token(Token = "0x60069A7")]
        void Bind(GPUCullingManager host);
    }

    [Token(Token = "0x2000F98")]
    public class DispatchHandler : IDisposable, IBindable
    {
        [Token(Token = "0x400618A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static readonly GraphicsBuffer.IndirectDrawIndexedArgs[] _tempArray;

        [Token(Token = "0x400618B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private GPUCullingManager _host;

        [Token(Token = "0x400618C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private GraphicsBuffer _visibleAppend;

        [Token(Token = "0x400618D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private GraphicsBuffer _indirectDraws;

        [Token(Token = "0x400618E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private GraphicsBuffer _positions;

        [Token(Token = "0x400618F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ConstantBuffer<HiZOcclusionCullingPerDispatchCB> _cb;

        [Token(Token = "0x4006190")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private readonly EHiZGpuCullingType Type__BackingField;

        [Token(Token = "0x17001041")]
        public GraphicsBuffer AppendBuffer
        {
            [Token(Token = "0x60069A8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            get
            {
                // Reimplemented token=0x060069A8 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._visibleAppend;
            }
        }

        [Token(Token = "0x17001042")]
        public GraphicsBuffer Draws
        {
            [Token(Token = "0x60069A9")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            get
            {
                // Reimplemented token=0x060069A9 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._indirectDraws;
            }
        }

        [Token(Token = "0x17001043")]
        public GraphicsBuffer Positions
        {
            [Token(Token = "0x60069AA")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
            get
            {
                // Reimplemented token=0x060069AA nativeRVA=0x7246A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._positions;
            }
            [Token(Token = "0x60069AB")]
            [Address(RVA = "0x2126EE0", Offset = "0x21258E0", VA = "0x182126EE0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069AB token=0x60069AB RVA=0x2126EE0"); }
        }

        [Token(Token = "0x17001044")]
        public HiZOcclusionCullingPerDispatchCB Data
        {
            [Token(Token = "0x60069AC")]
            [Address(RVA = "0x21271D0", Offset = "0x2125BD0", VA = "0x1821271D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069AC token=0x60069AC RVA=0x21271D0"); }
            [Token(Token = "0x60069AD")]
            [Address(RVA = "0x2127250", Offset = "0x2125C50", VA = "0x182127250")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069AD token=0x60069AD RVA=0x2127250"); }
        }

        [Token(Token = "0x17001045")]
        public bool Valid
        {
            [Token(Token = "0x60069AE")]
            [Address(RVA = "0x21273A0", Offset = "0x2125DA0", VA = "0x1821273A0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069AE token=0x60069AE RVA=0x21273A0"); }
        }

        [Token(Token = "0x17001046")]
        public EHiZGpuCullingType Type
        {
            [Token(Token = "0x60069AF")]
            [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060069AF nativeRVA=0x871A70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Type__BackingField;
            }
        }

        [Token(Token = "0x60069B0")]
        [Address(RVA = "0x21273C0", Offset = "0x2125DC0", VA = "0x1821273C0")]
        public DispatchHandler(in PerDispatchParams param)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B0 token=0x60069B0 RVA=0x21273C0");
        }

        [Token(Token = "0x60069B1")]
        [Address(RVA = "0x2127790", Offset = "0x2126190", VA = "0x182127790", Slot = "1")]
        ~DispatchHandler()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B1 token=0x60069B1 RVA=0x2127790");
        }

        [Token(Token = "0x60069B2")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780", Slot = "5")]
        private void Systems_002EEffects_002EGPUCullingManager_002EIBindable_002EBind(GPUCullingManager host)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B2 token=0x60069B2 RVA=0x700780");
        }

        [Token(Token = "0x60069B3")]
        [Address(RVA = "0x21277F0", Offset = "0x21261F0", VA = "0x1821277F0")]
        public void BindCBTo(CommandBuffer buffer, ComputeShader cs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B3 token=0x60069B3 RVA=0x21277F0");
        }

        [Token(Token = "0x60069B4")]
        [Address(RVA = "0x21279D0", Offset = "0x21263D0", VA = "0x1821279D0")]
        public void BindCBTo(CommandBuffer buffer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B4 token=0x60069B4 RVA=0x21279D0");
        }

        [Token(Token = "0x60069B5")]
        [Address(RVA = "0x2127AF0", Offset = "0x21264F0", VA = "0x182127AF0")]
        public void UnbindCBFrom(ComputeShader cs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B5 token=0x60069B5 RVA=0x2127AF0");
        }

        [Token(Token = "0x60069B6")]
        [Address(RVA = "0x2127BD0", Offset = "0x21265D0", VA = "0x182127BD0", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B6 token=0x60069B6 RVA=0x2127BD0");
        }

        [Token(Token = "0x60069B7")]
        [Address(RVA = "0x2127C30", Offset = "0x2126630", VA = "0x182127C30")]
        private void Dispose(bool disposing)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B7 token=0x60069B7 RVA=0x2127C30");
        }

        [Token(Token = "0x60069B8")]
        [Address(RVA = "0x2127FF0", Offset = "0x21269F0", VA = "0x182127FF0")]
        static DispatchHandler()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B8 token=0x60069B8 RVA=0x2127FF0");
        }
    }

    [Token(Token = "0x2000F99")]
    public enum EHiZGpuCullingType
    {
        [Token(Token = "0x4006192")]
        AABB,

        [Token(Token = "0x4006193")]
        Sphere,
    }

    [Token(Token = "0x2000F9A")]
    public struct PerDispatchParams
    {
        [Token(Token = "0x4006194")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GraphicsBuffer Positions;

        [Token(Token = "0x4006195")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public HiZOcclusionCullingPerDispatchCB Data;

        [Token(Token = "0x4006196")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GraphicsBuffer.IndirectDrawIndexedArgs Args;

        [Token(Token = "0x4006197")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public EHiZGpuCullingType Type;
    }

    [Token(Token = "0x2000F9B")]
    public struct PerFrameParams
    {
        [Token(Token = "0x4006198")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Camera Camera;

        [Token(Token = "0x4006199")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Vector2 TextureSize;

        [Token(Token = "0x400619A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int MaxMip;

        [Token(Token = "0x400619B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float OcclusionBias;
    }

    [Token(Token = "0x2000F9C")]
    public struct HiZOcclusionCullingPerFrameCB
    {
        [Token(Token = "0x400619C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Vector2Int _TextureSize;

        [Token(Token = "0x400619D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public uint _MaxMip;

        [Token(Token = "0x400619E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float _OcclusionBias;

        [Token(Token = "0x400619F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Matrix4x4 _WorldToView;

        [Token(Token = "0x40061A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Matrix4x4 _Projection;

        [Token(Token = "0x40061A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public Matrix4x4 _ViewProj;

        [Token(Token = "0x40061A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        public unsafe fixed float _FrustumPlanes[24];

        [Token(Token = "0x60069B9")]
        [Address(RVA = "0x21280B0", Offset = "0x2126AB0", VA = "0x1821280B0")]
        public HiZOcclusionCullingPerFrameCB(in PerFrameParams param)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069B9 token=0x60069B9 RVA=0x21280B0");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60069BA")]
        [Address(RVA = "0x2126CC0", Offset = "0x21256C0", VA = "0x182126CC0")]
        public static bool IsDirty(ref HiZOcclusionCullingPerFrameCB cached, in PerFrameParams param)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069BA token=0x60069BA RVA=0x2126CC0");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60069BB")]
        [Address(RVA = "0x2128420", Offset = "0x2126E20", VA = "0x182128420")]
        private static bool CompareMatrix(ref Matrix4x4 a, ref Matrix4x4 b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069BB token=0x60069BB RVA=0x2128420");
        }
    }

    [Token(Token = "0x2000F9E")]
    public struct HiZOcclusionCullingPerDispatchCB
    {
        [Token(Token = "0x40061A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _InstanceCount;

        [Token(Token = "0x40061A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public Vector3 _Extents;

        [Token(Token = "0x40061A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public uint _EnableFrustumCulling;

        [Token(Token = "0x40061A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float _MinPixelSize;

        [Token(Token = "0x40061A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Vector2 _Pad0;

        [Token(Token = "0x60069BC")]
        [Address(RVA = "0x2128480", Offset = "0x2126E80", VA = "0x182128480")]
        public HiZOcclusionCullingPerDispatchCB(int count, Vector3 extents, bool enableFrustumCulling, float minPixelSize)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069BC token=0x60069BC RVA=0x2128480");
        }

        [Token(Token = "0x60069BD")]
        [Address(RVA = "0x21284B0", Offset = "0x2126EB0", VA = "0x1821284B0")]
        public static HiZOcclusionCullingPerDispatchCB Default(int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069BD token=0x60069BD RVA=0x21284B0");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60069BE")]
        [Address(RVA = "0x21284F0", Offset = "0x2126EF0", VA = "0x1821284F0")]
        public static bool IsEquals(ref HiZOcclusionCullingPerDispatchCB left, ref HiZOcclusionCullingPerDispatchCB right)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069BE token=0x60069BE RVA=0x21284F0");
        }
    }

    [Token(Token = "0x2000F9F")]
    private sealed class PerCameraData
    {
        [Token(Token = "0x40061A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ConstantBuffer<HiZOcclusionCullingPerFrameCB> FrameData;

        [Token(Token = "0x40061AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SortedSet<DispatchHandler> Handlers;

        [Token(Token = "0x40061AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GPUInstancerHiZOcclusionGenerator Generator;

        [Token(Token = "0x60069BF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerCameraData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069BF token=0x60069BF RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000FA0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40061AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x60069C0")]
        [Address(RVA = "0x2128520", Offset = "0x2126F20", VA = "0x182128520")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C0 token=0x60069C0 RVA=0x2128520");
        }

        [Token(Token = "0x60069C1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C1 token=0x60069C1 RVA=0x6C2000");
        }

        [Token(Token = "0x60069C2")]
        [Address(RVA = "0x21285C0", Offset = "0x2126FC0", VA = "0x1821285C0")]
        internal int _003C_002Ecctor_003Eb__43_0(DispatchHandler x, DispatchHandler y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C2 token=0x60069C2 RVA=0x21285C0");
        }
    }

    [Token(Token = "0x4006176")]
    [MetadataOffset(Offset = "0x106989")]
    private const CameraEvent K_CAMERA_EVENT = default(CameraEvent);

    [Token(Token = "0x4006177")]
    private const int DEFAULT_CAMERA_CAPACITY = 4;

    [Token(Token = "0x4006178")]
    private const int DEFAULT_DISPATCH_CAPACITY = 8;

    [Token(Token = "0x4006179")]
    private const string _CubeName = "_CUBE";

    [Token(Token = "0x400617A")]
    private const string _SphereName = "_SPHERE";

    [Token(Token = "0x400617B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly int _HiZTextureID;

    [Token(Token = "0x400617C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    private static readonly int _ObjectToWorldID;

    [Token(Token = "0x400617D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly int _VisibleInstanceIndicesID;

    [Token(Token = "0x400617E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    private static readonly int _CullingTypeID;

    [Token(Token = "0x400617F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly List<Camera> _temp;

    [Token(Token = "0x4006180")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly CommandBufferManager _bufferManager;

    [Token(Token = "0x4006181")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Camera, PerCameraData> _perCameraData;

    [Token(Token = "0x4006182")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Dictionary<DispatchHandler, HashSet<Camera>> _handlersPerCamera;

    [Token(Token = "0x4006183")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    [HideInInspectorButNotInDebug]
    private Material _cullingDebugMaterial;

    [Token(Token = "0x4006184")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    [HideInInspectorButNotInDebug]
    private ComputeShader _cullingCS;

    [Token(Token = "0x4006185")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private int _occlusionBias;

    [Token(Token = "0x4006186")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private LocalKeyword _cubeKw;

    [Token(Token = "0x4006187")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private LocalKeyword _sphereKw;

    [Token(Token = "0x4006188")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _isDirty;

    [Token(Token = "0x4006189")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly Comparer<DispatchHandler> _comparer;

    [Token(Token = "0x6006997")]
    [Address(RVA = "0x21229A0", Offset = "0x21213A0", VA = "0x1821229A0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006997 token=0x6006997 RVA=0x21229A0");
    }

    [Token(Token = "0x6006998")]
    [Address(RVA = "0x2123890", Offset = "0x2122290", VA = "0x182123890", Slot = "4")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006998 token=0x6006998 RVA=0x2123890");
    }

    [Token(Token = "0x6006999")]
    [Address(RVA = "0x2123BC0", Offset = "0x21225C0", VA = "0x182123BC0", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006999 token=0x6006999 RVA=0x2123BC0");
    }

    [Token(Token = "0x600699A")]
    [Address(RVA = "0x2124020", Offset = "0x2122A20", VA = "0x182124020")]
    public DispatchHandler CreateHandler(Camera cam, PerDispatchParams param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600699A token=0x600699A RVA=0x2124020");
    }

    [Token(Token = "0x600699B")]
    [Address(RVA = "0x21240B0", Offset = "0x2122AB0", VA = "0x1821240B0")]
    public void Add(Camera cam, DispatchHandler handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600699B token=0x600699B RVA=0x21240B0");
    }

    [Token(Token = "0x600699C")]
    [Address(RVA = "0x21247C0", Offset = "0x21231C0", VA = "0x1821247C0")]
    public bool Remove(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600699C token=0x600699C RVA=0x21247C0");
    }

    [Token(Token = "0x600699D")]
    [Address(RVA = "0x2124B50", Offset = "0x2123550", VA = "0x182124B50")]
    public bool Remove(DispatchHandler handler, [Optional] Camera targetCam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600699D token=0x600699D RVA=0x2124B50");
    }

    [Token(Token = "0x600699E")]
    [Address(RVA = "0x2125120", Offset = "0x2123B20", VA = "0x182125120")]
    public bool DrawDebug(Camera cam, CommandBuffer buffer, DispatchHandler handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600699E token=0x600699E RVA=0x2125120");
    }

    [Token(Token = "0x600699F")]
    [Address(RVA = "0x21255C0", Offset = "0x2123FC0", VA = "0x1821255C0")]
    private void UpdateFrameDataIfNeeded(Camera cam, PerCameraData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600699F token=0x600699F RVA=0x21255C0");
    }

    [Token(Token = "0x60069A0")]
    [Address(RVA = "0x2125A30", Offset = "0x2124430", VA = "0x182125A30")]
    private GPUInstancerHiZOcclusionGenerator GetOrAddGenerator(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069A0 token=0x60069A0 RVA=0x2125A30");
    }

    [Token(Token = "0x60069A1")]
    [Address(RVA = "0x2125D10", Offset = "0x2124710", VA = "0x182125D10")]
    private ConstantBuffer<HiZOcclusionCullingPerFrameCB> CreateFrameCB(Camera cam, GPUInstancerHiZOcclusionGenerator generator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069A1 token=0x60069A1 RVA=0x2125D10");
    }

    [Token(Token = "0x60069A2")]
    [Address(RVA = "0x2125F10", Offset = "0x2124910", VA = "0x182125F10")]
    private PerFrameParams CreatePerFrameParams(Camera cam, GPUInstancerHiZOcclusionGenerator generator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069A2 token=0x60069A2 RVA=0x2125F10");
    }

    [Token(Token = "0x60069A3")]
    [Address(RVA = "0x2125FC0", Offset = "0x21249C0", VA = "0x182125FC0")]
    private void SetKeywordTo(EHiZGpuCullingType type, CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069A3 token=0x60069A3 RVA=0x2125FC0");
    }

    [Token(Token = "0x60069A4")]
    [Address(RVA = "0x2126060", Offset = "0x2124A60", VA = "0x182126060")]
    public bool DrawDebugCpu(Mesh mesh, Camera cam, CommandBuffer buffer, DispatchHandler handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069A4 token=0x60069A4 RVA=0x2126060");
    }

    [Token(Token = "0x60069A5")]
    [Address(RVA = "0x2126470", Offset = "0x2124E70", VA = "0x182126470")]
    public GPUCullingManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069A5 token=0x60069A5 RVA=0x2126470");
    }

    [Token(Token = "0x60069A6")]
    [Address(RVA = "0x2126800", Offset = "0x2125200", VA = "0x182126800")]
    static GPUCullingManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069A6 token=0x60069A6 RVA=0x2126800");
    }
}
