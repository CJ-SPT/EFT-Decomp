// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Utilities;
using Il2CppDummyDll;
using Systems.Effects;
using UnityEngine;

[Token(Token = "0x2000D13")]
[ExecuteInEditMode]
public sealed class AreaLight : BaseLight
{
    [Token(Token = "0x2000D14")]
    public struct Data
    {
        [Token(Token = "0x4004D31")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 _LightPos;

        [Token(Token = "0x4004D32")]
        [FieldOffset(Offset = "0x10")]
        public uint _PackedKeywords;

        [Token(Token = "0x4004D33")]
        [FieldOffset(Offset = "0x14")]
        public float _pad0;

        [Token(Token = "0x4004D34")]
        [FieldOffset(Offset = "0x18")]
        public float _ShadowPlaneFeather;

        [Token(Token = "0x4004D35")]
        [FieldOffset(Offset = "0x1C")]
        public float _InvertedShadowPlaneFeather;

        [Token(Token = "0x4004D36")]
        [FieldOffset(Offset = "0x20")]
        public unsafe fixed float _ShadowPlanes[24];

        [Token(Token = "0x4004D37")]
        [FieldOffset(Offset = "0x80")]
        public unsafe fixed float _InvertedShadowPlanes[24];

        [Token(Token = "0x4004D38")]
        [FieldOffset(Offset = "0xE0")]
        public Matrix4x4 _ShadowProjectionMatrix;

        [Token(Token = "0x4004D39")]
        [FieldOffset(Offset = "0x120")]
        public Matrix4x4 _ClipCube;

        [Token(Token = "0x4004D3A")]
        [FieldOffset(Offset = "0x160")]
        public float _Hardness;

        [Token(Token = "0x4004D3B")]
        [FieldOffset(Offset = "0x164")]
        public float _AtanFov;

        [Token(Token = "0x4004D3C")]
        [FieldOffset(Offset = "0x168")]
        public float _SpecularScale;

        [Token(Token = "0x4004D3D")]
        [FieldOffset(Offset = "0x16C")]
        public float _pad1;

        [Token(Token = "0x4004D3E")]
        [FieldOffset(Offset = "0x170")]
        public Vector4 _LightDir;

        [Token(Token = "0x4004D3F")]
        [FieldOffset(Offset = "0x180")]
        public Matrix4x4 _LightVerts;
    }

    [Token(Token = "0x4004D0B")]
    [FieldOffset(Offset = "0x28")]
    [HideInInspectorButNotInDebug]
    public bool m_RenderSource;

    [Token(Token = "0x4004D0C")]
    [FieldOffset(Offset = "0x2C")]
    [HideInInspectorButNotInDebug]
    public Color m_SourceColor;

    [Token(Token = "0x4004D0D")]
    [FieldOffset(Offset = "0x40")]
    [HideInInspectorButNotInDebug]
    public Material SourceMaterial;

    [Token(Token = "0x4004D0E")]
    [FieldOffset(Offset = "0x48")]
    [HideInInspector]
    public Mesh m_Quad;

    [Token(Token = "0x4004D0F")]
    [FieldOffset(Offset = "0x50")]
    private LazyComponent<MeshRenderer> _sourceRenderer;

    [Token(Token = "0x4004D10")]
    [FieldOffset(Offset = "0x58")]
    private Mesh _sourceMesh;

    [Token(Token = "0x4004D11")]
    [FieldOffset(Offset = "0x60")]
    private MaterialPropertyBlock _props;

    [Token(Token = "0x4004D12")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 _cachedSize;

    [Token(Token = "0x4004D13")]
    [FieldOffset(Offset = "0x74")]
    private float _cachedAngle;

    [Token(Token = "0x4004D14")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Storage<AreaLight> _storage;

    [Token(Token = "0x4004D15")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _emissionColor;

    [Token(Token = "0x4004D16")]
    [FieldOffset(Offset = "0x10")]
    private static readonly float[,] _offsets;

    [Token(Token = "0x4004D17")]
    [FieldOffset(Offset = "0x18")]
    private static readonly Vector3[] _vertices;

    [Token(Token = "0x4004D18")]
    [FieldOffset(Offset = "0x20")]
    private static ColorSpace _currentColorSpace;

    [Token(Token = "0x4004D19")]
    [FieldOffset(Offset = "0x78")]
    [MinValue(0.001f)]
    public float size;

    [Token(Token = "0x4004D1A")]
    [FieldOffset(Offset = "0x7C")]
    [MinValue(1f)]
    public float length;

    [Token(Token = "0x4004D1B")]
    [FieldOffset(Offset = "0x80")]
    [MinValue(0f)]
    public float depth;

    [Token(Token = "0x4004D1C")]
    [FieldOffset(Offset = "0x84")]
    public Vector3 m_ClipBoxSize;

    [Token(Token = "0x4004D1D")]
    [FieldOffset(Offset = "0x90")]
    [Range(0f, 179f)]
    public float m_Angle;

    [Token(Token = "0x4004D1E")]
    [FieldOffset(Offset = "0x94")]
    [Range(0f, 0.99f)]
    public float m_Hardness;

    [Token(Token = "0x4004D1F")]
    [FieldOffset(Offset = "0x98")]
    [Range(0f, 2f)]
    public float m_SpecularScale;

    [Token(Token = "0x4004D20")]
    [FieldOffset(Offset = "0x9C")]
    public Color m_Color;

    [Token(Token = "0x4004D21")]
    [FieldOffset(Offset = "0xAC")]
    [Space]
    public bool m_Ambient;

    [Token(Token = "0x4004D22")]
    [FieldOffset(Offset = "0xAD")]
    public bool m_Negative;

    [Token(Token = "0x4004D23")]
    [FieldOffset(Offset = "0xAE")]
    public bool m_Specular;

    [Token(Token = "0x4004D24")]
    [FieldOffset(Offset = "0xB0")]
    [HideInInspectorButNotInDebug]
    public MeshRenderer ShadowCube;

    [Token(Token = "0x4004D25")]
    [FieldOffset(Offset = "0xB8")]
    [HideInInspectorButNotInDebug]
    public MeshRenderer InvertedShadowCube;

    [Token(Token = "0x4004D26")]
    [FieldOffset(Offset = "0xC0")]
    [HideInInspectorButNotInDebug]
    [Range(0f, 10f)]
    public float ShadowFeather;

    [Token(Token = "0x4004D27")]
    [FieldOffset(Offset = "0xC4")]
    [HideInInspectorButNotInDebug]
    [Range(0f, 10f)]
    public float InvertedShadowFeather;

    [Token(Token = "0x4004D28")]
    [FieldOffset(Offset = "0xC8")]
    [HideInInspectorButNotInDebug]
    public bool m_Spot;

    [Token(Token = "0x4004D29")]
    [FieldOffset(Offset = "0xCC")]
    private Vector3 m_Size;

    [Token(Token = "0x4004D2A")]
    [FieldOffset(Offset = "0xD8")]
    private bool _initialized;

    [Token(Token = "0x4004D2B")]
    [FieldOffset(Offset = "0xDC")]
    private Data _cachedData;

    [Token(Token = "0x4004D2C")]
    [FieldOffset(Offset = "0x29C")]
    private Matrix4x4 _cachedPosition;

    [Token(Token = "0x4004D2D")]
    [FieldOffset(Offset = "0x2DC")]
    private bool _isCached;

    [Token(Token = "0x4004D2E")]
    [FieldOffset(Offset = "0x2DD")]
    [CompilerGenerated]
    private bool Subscribed__BackingField;

    [Token(Token = "0x4004D2F")]
    [FieldOffset(Offset = "0x2E0")]
    [CompilerGenerated]
    private Bounds Bounds__BackingField;

    [Token(Token = "0x4004D30")]
    [FieldOffset(Offset = "0x2F8")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000D7D")]
    public static Storage<AreaLight>.ReadOnly GetStorageReadOnly
    {
        [Token(Token = "0x600598E")]
        [Address(RVA = "0x1F430F0", Offset = "0x1F41AF0", VA = "0x181F430F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600598E token=0x600598E RVA=0x1F430F0"); }
    }

    [Token(Token = "0x17000D7E")]
    public static bool IsNeedForUpdateData
    {
        [Token(Token = "0x600598F")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600598F token=0x600598F RVA=0x6C3680"); }
    }

    [Token(Token = "0x17000D7F")]
    public bool Subscribed
    {
        [Token(Token = "0x600599A")]
        [Address(RVA = "0x1F448E0", Offset = "0x1F432E0", VA = "0x181F448E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600599A nativeRVA=0x1F448E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Subscribed__BackingField;
        }
        [Token(Token = "0x600599B")]
        [Address(RVA = "0x1F448F0", Offset = "0x1F432F0", VA = "0x181F448F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600599B nativeRVA=0x1F448F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Subscribed__BackingField = value;
        }
    }

    [Token(Token = "0x17000D80")]
    public Bounds Bounds
    {
        [Token(Token = "0x600599C")]
        [Address(RVA = "0x1F44900", Offset = "0x1F43300", VA = "0x181F44900")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600599C token=0x600599C RVA=0x1F44900"); }
        [Token(Token = "0x600599D")]
        [Address(RVA = "0x1F44920", Offset = "0x1F43320", VA = "0x181F44920")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600599D token=0x600599D RVA=0x1F44920"); }
    }

    [Token(Token = "0x17000D81")]
    public bool IsCached
    {
        [Token(Token = "0x600599E")]
        [Address(RVA = "0x1F44940", Offset = "0x1F43340", VA = "0x181F44940")]
        get
        {
            // Reimplemented token=0x0600599E nativeRVA=0x1F44940.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isCached;
        }
    }

    [Token(Token = "0x17000D82")]
    public bool IsEnabled
    {
        [Token(Token = "0x600599F")]
        [Address(RVA = "0x1F44950", Offset = "0x1F43350", VA = "0x181F44950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600599F nativeRVA=0x1F44950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60059A0")]
        [Address(RVA = "0x1F44960", Offset = "0x1F43360", VA = "0x181F44960")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060059A0 nativeRVA=0x1F44960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000D83")]
    public override float m_Intensity
    {
        [Token(Token = "0x60059A1")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A1 token=0x60059A1 RVA=0x7D5CA0"); }
        [Token(Token = "0x60059A2")]
        [Address(RVA = "0x1F44970", Offset = "0x1F43370", VA = "0x181F44970", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A2 token=0x60059A2 RVA=0x1F44970"); }
    }

    [Token(Token = "0x600598B")]
    [Address(RVA = "0x1F41D20", Offset = "0x1F40720", VA = "0x181F41D20")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600598B token=0x600598B RVA=0x1F41D20");
    }

    [Token(Token = "0x600598C")]
    [Address(RVA = "0x1F426B0", Offset = "0x1F410B0", VA = "0x181F426B0")]
    private bool InitRenderSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600598C token=0x600598C RVA=0x1F426B0");
    }

    [Token(Token = "0x600598D")]
    [Address(RVA = "0x1F43040", Offset = "0x1F41A40", VA = "0x181F43040")]
    private void CleanupRenderSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600598D token=0x600598D RVA=0x1F43040");
    }

    [Token(Token = "0x6005990")]
    [Address(RVA = "0x1F43170", Offset = "0x1F41B70", VA = "0x181F43170")]
    private static Bounds GetAABB(Matrix4x4 m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005990 token=0x6005990 RVA=0x1F43170");
    }

    [Token(Token = "0x6005991")]
    [Address(RVA = "0x1F432C0", Offset = "0x1F41CC0", VA = "0x181F432C0")]
    public float GetNearToCenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005991 token=0x6005991 RVA=0x1F432C0");
    }

    [Token(Token = "0x6005992")]
    [Address(RVA = "0x1F43320", Offset = "0x1F41D20", VA = "0x181F43320")]
    public Bounds GetFrustumBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005992 token=0x6005992 RVA=0x1F43320");
    }

    [Token(Token = "0x6005993")]
    [Address(RVA = "0x1F43580", Offset = "0x1F41F80", VA = "0x181F43580")]
    public Vector4 GetColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005993 token=0x6005993 RVA=0x1F43580");
    }

    [Token(Token = "0x6005994")]
    [Address(RVA = "0x1F43660", Offset = "0x1F42060", VA = "0x181F43660")]
    private Matrix4x4 GetProjectionMatrix(bool linearZ = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005994 token=0x6005994 RVA=0x1F43660");
    }

    [Token(Token = "0x6005995")]
    [Address(RVA = "0x1F43DD0", Offset = "0x1F427D0", VA = "0x181F43DD0")]
    private void CalculateSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005995 token=0x6005995 RVA=0x1F43DD0");
    }

    [Token(Token = "0x6005996")]
    [Address(RVA = "0x1F43E70", Offset = "0x1F42870", VA = "0x181F43E70")]
    private static Matrix4x4 GetOffsetMatrix(float zOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005996 token=0x6005996 RVA=0x1F43E70");
    }

    [Token(Token = "0x6005997")]
    [Address(RVA = "0x1F43F10", Offset = "0x1F42910", VA = "0x181F43F10")]
    private static Matrix4x4 PerspectiveLinearZ(float fov, float aspect, float near, float far)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005997 token=0x6005997 RVA=0x1F43F10");
    }

    [Token(Token = "0x6005998")]
    [Address(RVA = "0x1F44000", Offset = "0x1F42A00", VA = "0x181F44000")]
    private static unsafe void FillShadowCubePlanes(MeshRenderer cube, float* planes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005998 token=0x6005998 RVA=0x1F44000");
    }

    [Token(Token = "0x6005999")]
    [Address(RVA = "0x1F44710", Offset = "0x1F43110", VA = "0x181F44710")]
    private static Color GetColorInLinear(Color color, float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005999 token=0x6005999 RVA=0x1F44710");
    }

    [Token(Token = "0x60059A3")]
    [Address(RVA = "0x1F449B0", Offset = "0x1F433B0", VA = "0x181F449B0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A3 token=0x60059A3 RVA=0x1F449B0");
    }

    [Token(Token = "0x60059A4")]
    [Address(RVA = "0x1F44A50", Offset = "0x1F43450", VA = "0x181F44A50")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A4 token=0x60059A4 RVA=0x1F44A50");
    }

    [Token(Token = "0x60059A5")]
    [Address(RVA = "0x1F44AF0", Offset = "0x1F434F0", VA = "0x181F44AF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A5 token=0x60059A5 RVA=0x1F44AF0");
    }

    [Token(Token = "0x60059A6")]
    [Address(RVA = "0x1F44BA0", Offset = "0x1F435A0", VA = "0x181F44BA0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A6 token=0x60059A6 RVA=0x1F44BA0");
    }

    [Token(Token = "0x60059A7")]
    [Address(RVA = "0x1F44C10", Offset = "0x1F43610", VA = "0x181F44C10")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A7 token=0x60059A7 RVA=0x1F44C10");
    }

    [Token(Token = "0x60059A8")]
    [Address(RVA = "0x1F44C30", Offset = "0x1F43630", VA = "0x181F44C30")]
    private void EnableInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A8 token=0x60059A8 RVA=0x1F44C30");
    }

    [Token(Token = "0x60059A9")]
    [Address(RVA = "0x1F44D30", Offset = "0x1F43730", VA = "0x181F44D30")]
    private void DisableInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059A9 token=0x60059A9 RVA=0x1F44D30");
    }

    [Token(Token = "0x60059AA")]
    [Address(RVA = "0x1F44DA0", Offset = "0x1F437A0", VA = "0x181F44DA0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059AA token=0x60059AA RVA=0x1F44DA0");
    }

    [Token(Token = "0x60059AB")]
    [Address(RVA = "0x1F44EE0", Offset = "0x1F438E0", VA = "0x181F44EE0")]
    private void OnIntensityUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059AB token=0x60059AB RVA=0x1F44EE0");
    }

    [Token(Token = "0x60059AC")]
    [Address(RVA = "0x1F45210", Offset = "0x1F43C10", VA = "0x181F45210")]
    private void CheckLocalScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059AC token=0x60059AC RVA=0x1F45210");
    }

    [Token(Token = "0x60059AD")]
    [Address(RVA = "0x1F45410", Offset = "0x1F43E10", VA = "0x181F45410")]
    private bool InitIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059AD token=0x60059AD RVA=0x1F45410");
    }

    [Token(Token = "0x60059AE")]
    [Address(RVA = "0x1F45660", Offset = "0x1F44060", VA = "0x181F45660")]
    public void Reinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059AE token=0x60059AE RVA=0x1F45660");
    }

    [Token(Token = "0x60059AF")]
    [Address(RVA = "0x1F45830", Offset = "0x1F44230", VA = "0x181F45830")]
    public void GetDefaultData(out Data data, out Matrix4x4 object2World, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059AF token=0x60059AF RVA=0x1F45830");
    }

    [Token(Token = "0x60059B0")]
    [Address(RVA = "0x1F46A00", Offset = "0x1F45400", VA = "0x181F46A00")]
    public AreaLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B0 token=0x60059B0 RVA=0x1F46A00");
    }

    [Token(Token = "0x60059B1")]
    [Address(RVA = "0x1F46AD0", Offset = "0x1F454D0", VA = "0x181F46AD0")]
    static AreaLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B1 token=0x60059B1 RVA=0x1F46AD0");
    }
}
