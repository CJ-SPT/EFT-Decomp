// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000343")]
public sealed class TubeLight : BaseLight
{
    [Token(Token = "0x2000344")]
    public struct Data
    {
        [Token(Token = "0x4001603")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 _LightPos;

        [Token(Token = "0x4001604")]
        [FieldOffset(Offset = "0x10")]
        public Vector4 _LightAxis;

        [Token(Token = "0x4001605")]
        [FieldOffset(Offset = "0x20")]
        public float _LightLength;

        [Token(Token = "0x4001606")]
        [FieldOffset(Offset = "0x24")]
        public float _LightRadius;

        [Token(Token = "0x4001607")]
        [FieldOffset(Offset = "0x28")]
        public uint _PackedKeywords;

        [Token(Token = "0x4001608")]
        [FieldOffset(Offset = "0x2C")]
        public float _ShadowPlaneFeather;

        [Token(Token = "0x4001609")]
        [FieldOffset(Offset = "0x30")]
        public float _InvertedShadowPlaneFeather;

        [Token(Token = "0x400160A")]
        [FieldOffset(Offset = "0x34")]
        public float _SpecularScale;

        [Token(Token = "0x400160B")]
        [FieldOffset(Offset = "0x38")]
        public float _pad0;

        [Token(Token = "0x400160C")]
        [FieldOffset(Offset = "0x3C")]
        public float _pad1;

        [Token(Token = "0x400160D")]
        [FieldOffset(Offset = "0x40")]
        public unsafe fixed float _ShadowPlanes[24];

        [Token(Token = "0x400160E")]
        [FieldOffset(Offset = "0xA0")]
        public unsafe fixed float _InvertedShadowPlanes[24];
    }

    [Token(Token = "0x40015E5")]
    private const float K_MIN_RADIUS = 0.001f;

    [Token(Token = "0x40015E6")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _emissionColor;

    [Token(Token = "0x40015E7")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    public bool m_RenderSource;

    [Token(Token = "0x40015E8")]
    [FieldOffset(Offset = "0x2C")]
    public Color m_SourceColor;

    [Token(Token = "0x40015E9")]
    [FieldOffset(Offset = "0x40")]
    public Material SourceMaterial;

    [Token(Token = "0x40015EA")]
    [FieldOffset(Offset = "0x48")]
    private LazyComponent<MeshRenderer> _sourceRenderer;

    [Token(Token = "0x40015EB")]
    [FieldOffset(Offset = "0x50")]
    private Mesh _sourceMesh;

    [Token(Token = "0x40015EC")]
    [FieldOffset(Offset = "0x58")]
    private float _lastLength;

    [Token(Token = "0x40015ED")]
    [FieldOffset(Offset = "0x5C")]
    private float _lastRange;

    [Token(Token = "0x40015EE")]
    [FieldOffset(Offset = "0x60")]
    private float _lastRadius;

    [Token(Token = "0x40015EF")]
    [FieldOffset(Offset = "0x68")]
    private MaterialPropertyBlock _props;

    [Token(Token = "0x40015F0")]
    [FieldOffset(Offset = "0x4")]
    private static ColorSpace _currentColorSpace;

    [Token(Token = "0x40015F1")]
    [FieldOffset(Offset = "0x70")]
    public Color m_Color;

    [Token(Token = "0x40015F2")]
    [FieldOffset(Offset = "0x80")]
    [Range(0f, 2f)]
    public float m_SpecularScale;

    [Token(Token = "0x40015F3")]
    [FieldOffset(Offset = "0x84")]
    [Range(0f, 500f)]
    public float m_Range;

    [Token(Token = "0x40015F4")]
    [FieldOffset(Offset = "0x88")]
    [Range(0.001f, 30f)]
    public float m_Radius;

    [Token(Token = "0x40015F5")]
    [FieldOffset(Offset = "0x8C")]
    [Range(0f, 100f)]
    public float m_Length;

    [Token(Token = "0x40015F6")]
    [FieldOffset(Offset = "0x90")]
    public MeshRenderer ShadowCube;

    [Token(Token = "0x40015F7")]
    [FieldOffset(Offset = "0x98")]
    public MeshRenderer InvertedShadowCube;

    [Token(Token = "0x40015F8")]
    [FieldOffset(Offset = "0xA0")]
    [Range(0f, 10f)]
    public float ShadowFeather;

    [Token(Token = "0x40015F9")]
    [FieldOffset(Offset = "0xA4")]
    [Range(0f, 10f)]
    public float InvertedShadowFeather;

    [Token(Token = "0x40015FA")]
    [FieldOffset(Offset = "0xA8")]
    [HideInInspector]
    public Mesh m_Capsule;

    [Token(Token = "0x40015FB")]
    [FieldOffset(Offset = "0xB0")]
    [Space]
    public bool m_Ambient;

    [Token(Token = "0x40015FC")]
    [FieldOffset(Offset = "0xB1")]
    public bool m_Negative;

    [Token(Token = "0x40015FD")]
    [FieldOffset(Offset = "0xB2")]
    public bool m_Specular;

    [Token(Token = "0x40015FE")]
    [FieldOffset(Offset = "0xB3")]
    private bool _initialized;

    [Token(Token = "0x40015FF")]
    [FieldOffset(Offset = "0xB4")]
    private Data _cachedData;

    [Token(Token = "0x4001600")]
    [FieldOffset(Offset = "0x1B4")]
    private Matrix4x4 _cachedPosition;

    [Token(Token = "0x4001601")]
    [FieldOffset(Offset = "0x1F4")]
    private bool _isCached;

    [Token(Token = "0x4001602")]
    [FieldOffset(Offset = "0x1F8")]
    [CompilerGenerated]
    private Bounds Bounds__BackingField;

    [Token(Token = "0x1700081D")]
    private bool RenderSource
    {
        [Token(Token = "0x60015F0")]
        [Address(RVA = "0x1F48750", Offset = "0x1F47150", VA = "0x181F48750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F0 token=0x60015F0 RVA=0x1F48750"); }
    }

    [Token(Token = "0x1700081E")]
    public static bool IsNeedForUpdateData
    {
        [Token(Token = "0x60015F3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F3 token=0x60015F3 RVA=0x6C3680"); }
    }

    [Token(Token = "0x1700081F")]
    public Bounds Bounds
    {
        [Token(Token = "0x60015F7")]
        [Address(RVA = "0x1F49CA0", Offset = "0x1F486A0", VA = "0x181F49CA0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F7 token=0x60015F7 RVA=0x1F49CA0"); }
        [Token(Token = "0x60015F8")]
        [Address(RVA = "0x1F49CC0", Offset = "0x1F486C0", VA = "0x181F49CC0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F8 token=0x60015F8 RVA=0x1F49CC0"); }
    }

    [Token(Token = "0x17000820")]
    public bool IsCached
    {
        [Token(Token = "0x60015F9")]
        [Address(RVA = "0x1F49CE0", Offset = "0x1F486E0", VA = "0x181F49CE0")]
        get
        {
            // Reimplemented token=0x060015F9 nativeRVA=0x1F49CE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isCached;
        }
    }

    [Token(Token = "0x17000821")]
    public override float m_Intensity
    {
        [Token(Token = "0x60015FA")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FA token=0x60015FA RVA=0x7D5CA0"); }
        [Token(Token = "0x60015FB")]
        [Address(RVA = "0x4A484D0", Offset = "0x4A46ED0", VA = "0x184A484D0", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FB token=0x60015FB RVA=0x4A484D0"); }
    }

    [Token(Token = "0x17000822")]
    private static ITubeLights Host
    {
        [Token(Token = "0x60015FC")]
        [Address(RVA = "0x4A48530", Offset = "0x4A46F30", VA = "0x184A48530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FC token=0x60015FC RVA=0x4A48530"); }
    }

    [Token(Token = "0x60015EF")]
    [Address(RVA = "0x1F47E20", Offset = "0x1F46820", VA = "0x181F47E20")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EF token=0x60015EF RVA=0x1F47E20");
    }

    [Token(Token = "0x60015F1")]
    [Address(RVA = "0x4A47040", Offset = "0x4A45A40", VA = "0x184A47040")]
    private void InitRenderSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F1 token=0x60015F1 RVA=0x4A47040");
    }

    [Token(Token = "0x60015F2")]
    [Address(RVA = "0x4A47C10", Offset = "0x4A46610", VA = "0x184A47C10")]
    private void CleanupRenderSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F2 token=0x60015F2 RVA=0x4A47C10");
    }

    [Token(Token = "0x60015F4")]
    [Address(RVA = "0x1F43170", Offset = "0x1F41B70", VA = "0x181F43170")]
    private static Bounds GetAABB(Matrix4x4 m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F4 token=0x60015F4 RVA=0x1F43170");
    }

    [Token(Token = "0x60015F5")]
    [Address(RVA = "0x4A47D70", Offset = "0x4A46770", VA = "0x184A47D70")]
    private static unsafe void FillShadowCubePlanes(MeshRenderer cube, float* planes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F5 token=0x60015F5 RVA=0x4A47D70");
    }

    [Token(Token = "0x60015F6")]
    [Address(RVA = "0x4A482F0", Offset = "0x4A46CF0", VA = "0x184A482F0")]
    public Color GetColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F6 token=0x60015F6 RVA=0x4A482F0");
    }

    [Token(Token = "0x60015FD")]
    [Address(RVA = "0x4A48570", Offset = "0x4A46F70", VA = "0x184A48570")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FD token=0x60015FD RVA=0x4A48570");
    }

    [Token(Token = "0x60015FE")]
    [Address(RVA = "0x4A48620", Offset = "0x4A47020", VA = "0x184A48620")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FE token=0x60015FE RVA=0x4A48620");
    }

    [Token(Token = "0x60015FF")]
    [Address(RVA = "0x4A486D0", Offset = "0x4A470D0", VA = "0x184A486D0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FF token=0x60015FF RVA=0x4A486D0");
    }

    [Token(Token = "0x6001600")]
    [Address(RVA = "0x4A487D0", Offset = "0x4A471D0", VA = "0x184A487D0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001600 token=0x6001600 RVA=0x4A487D0");
    }

    [Token(Token = "0x6001601")]
    [Address(RVA = "0x4A48900", Offset = "0x4A47300", VA = "0x184A48900", Slot = "4")]
    public override void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001601 token=0x6001601 RVA=0x4A48900");
    }

    [Token(Token = "0x6001602")]
    [Address(RVA = "0x4A489C0", Offset = "0x4A473C0", VA = "0x184A489C0")]
    internal void Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001602 token=0x6001602 RVA=0x4A489C0");
    }

    [Token(Token = "0x6001603")]
    [Address(RVA = "0x4A48A20", Offset = "0x4A47420", VA = "0x184A48A20")]
    private void ShowSource(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001603 token=0x6001603 RVA=0x4A48A20");
    }

    [Token(Token = "0x6001604")]
    [Address(RVA = "0x4A48A90", Offset = "0x4A47490", VA = "0x184A48A90")]
    private void InitIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001604 token=0x6001604 RVA=0x4A48A90");
    }

    [Token(Token = "0x6001605")]
    [Address(RVA = "0x4A48CF0", Offset = "0x4A476F0", VA = "0x184A48CF0")]
    private void OnIntensityUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001605 token=0x6001605 RVA=0x4A48CF0");
    }

    [Token(Token = "0x6001606")]
    [Address(RVA = "0x4A490A0", Offset = "0x4A47AA0", VA = "0x184A490A0")]
    public void GetDefaultData(out Data data, out Matrix4x4 object2World, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001606 token=0x6001606 RVA=0x4A490A0");
    }

    [Token(Token = "0x6001607")]
    [Address(RVA = "0x4A49B20", Offset = "0x4A48520", VA = "0x184A49B20")]
    public TubeLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001607 token=0x6001607 RVA=0x4A49B20");
    }

    [Token(Token = "0x6001608")]
    [Address(RVA = "0x4A49BC0", Offset = "0x4A485C0", VA = "0x184A49BC0")]
    static TubeLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001608 token=0x6001608 RVA=0x4A49BC0");
    }
}
