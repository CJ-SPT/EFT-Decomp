// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Systems.Effects;
using UnityEngine;

[Token(Token = "0x2000D20")]
[ExecuteInEditMode]
public sealed class TubeLight : BaseLight
{
    [Token(Token = "0x2000D21")]
    public struct Data
    {
        [Token(Token = "0x4004D80")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 _LightPos;

        [Token(Token = "0x4004D81")]
        [FieldOffset(Offset = "0x10")]
        public Vector4 _LightAxis;

        [Token(Token = "0x4004D82")]
        [FieldOffset(Offset = "0x20")]
        public float _LightLength;

        [Token(Token = "0x4004D83")]
        [FieldOffset(Offset = "0x24")]
        public float _LightRadius;

        [Token(Token = "0x4004D84")]
        [FieldOffset(Offset = "0x28")]
        public uint _PackedKeywords;

        [Token(Token = "0x4004D85")]
        [FieldOffset(Offset = "0x2C")]
        public float _ShadowPlaneFeather;

        [Token(Token = "0x4004D86")]
        [FieldOffset(Offset = "0x30")]
        public float _InvertedShadowPlaneFeather;

        [Token(Token = "0x4004D87")]
        [FieldOffset(Offset = "0x34")]
        public float _SpecularScale;

        [Token(Token = "0x4004D88")]
        [FieldOffset(Offset = "0x38")]
        public float _pad0;

        [Token(Token = "0x4004D89")]
        [FieldOffset(Offset = "0x3C")]
        public float _pad1;

        [Token(Token = "0x4004D8A")]
        [FieldOffset(Offset = "0x40")]
        public unsafe fixed float _ShadowPlanes[24];

        [Token(Token = "0x4004D8B")]
        [FieldOffset(Offset = "0xA0")]
        public unsafe fixed float _InvertedShadowPlanes[24];
    }

    [Token(Token = "0x4004D5F")]
    private const float K_MIN_RADIUS = 0.001f;

    [Token(Token = "0x4004D60")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _emissionColor;

    [Token(Token = "0x4004D61")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    public bool m_RenderSource;

    [Token(Token = "0x4004D62")]
    [FieldOffset(Offset = "0x2C")]
    public Color m_SourceColor;

    [Token(Token = "0x4004D63")]
    [FieldOffset(Offset = "0x40")]
    public Material SourceMaterial;

    [Token(Token = "0x4004D64")]
    [FieldOffset(Offset = "0x48")]
    private LazyComponent<MeshRenderer> _sourceRenderer;

    [Token(Token = "0x4004D65")]
    [FieldOffset(Offset = "0x50")]
    private Mesh _sourceMesh;

    [Token(Token = "0x4004D66")]
    [FieldOffset(Offset = "0x58")]
    private float _lastLength;

    [Token(Token = "0x4004D67")]
    [FieldOffset(Offset = "0x5C")]
    private float _lastRange;

    [Token(Token = "0x4004D68")]
    [FieldOffset(Offset = "0x60")]
    private float _lastRadius;

    [Token(Token = "0x4004D69")]
    [FieldOffset(Offset = "0x68")]
    private MaterialPropertyBlock _props;

    [Token(Token = "0x4004D6A")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Storage<TubeLight> _storage;

    [Token(Token = "0x4004D6B")]
    [FieldOffset(Offset = "0x10")]
    private static ColorSpace _currentColorSpace;

    [Token(Token = "0x4004D6C")]
    [FieldOffset(Offset = "0x70")]
    public Color m_Color;

    [Token(Token = "0x4004D6D")]
    [FieldOffset(Offset = "0x80")]
    [Range(0f, 2f)]
    public float m_SpecularScale;

    [Token(Token = "0x4004D6E")]
    [FieldOffset(Offset = "0x84")]
    [Range(0f, 500f)]
    public float m_Range;

    [Token(Token = "0x4004D6F")]
    [FieldOffset(Offset = "0x88")]
    [Range(0.001f, 30f)]
    public float m_Radius;

    [Token(Token = "0x4004D70")]
    [FieldOffset(Offset = "0x8C")]
    [Range(0f, 100f)]
    public float m_Length;

    [Token(Token = "0x4004D71")]
    [FieldOffset(Offset = "0x90")]
    public MeshRenderer ShadowCube;

    [Token(Token = "0x4004D72")]
    [FieldOffset(Offset = "0x98")]
    public MeshRenderer InvertedShadowCube;

    [Token(Token = "0x4004D73")]
    [FieldOffset(Offset = "0xA0")]
    [Range(0f, 10f)]
    public float ShadowFeather;

    [Token(Token = "0x4004D74")]
    [FieldOffset(Offset = "0xA4")]
    [Range(0f, 10f)]
    public float InvertedShadowFeather;

    [Token(Token = "0x4004D75")]
    [FieldOffset(Offset = "0xA8")]
    [HideInInspector]
    public Mesh m_Capsule;

    [Token(Token = "0x4004D76")]
    [FieldOffset(Offset = "0xB0")]
    [Space]
    public bool m_Ambient;

    [Token(Token = "0x4004D77")]
    [FieldOffset(Offset = "0xB1")]
    public bool m_Negative;

    [Token(Token = "0x4004D78")]
    [FieldOffset(Offset = "0xB2")]
    public bool m_Specular;

    [Token(Token = "0x4004D79")]
    [FieldOffset(Offset = "0xB3")]
    private bool _initialized;

    [Token(Token = "0x4004D7A")]
    [FieldOffset(Offset = "0xB4")]
    private Data _cachedData;

    [Token(Token = "0x4004D7B")]
    [FieldOffset(Offset = "0x1B4")]
    private Matrix4x4 _cachedPosition;

    [Token(Token = "0x4004D7C")]
    [FieldOffset(Offset = "0x1F4")]
    private bool _isCached;

    [Token(Token = "0x4004D7D")]
    [FieldOffset(Offset = "0x1F5")]
    [CompilerGenerated]
    private bool Subscribed__BackingField;

    [Token(Token = "0x4004D7E")]
    [FieldOffset(Offset = "0x1F8")]
    [CompilerGenerated]
    private Bounds Bounds__BackingField;

    [Token(Token = "0x4004D7F")]
    [FieldOffset(Offset = "0x210")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000D8D")]
    private bool RenderSource
    {
        [Token(Token = "0x60059D5")]
        [Address(RVA = "0x1F48750", Offset = "0x1F47150", VA = "0x181F48750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059D5 token=0x60059D5 RVA=0x1F48750"); }
    }

    [Token(Token = "0x17000D8E")]
    public static Storage<TubeLight>.ReadOnly GetStorageReadOnly
    {
        [Token(Token = "0x60059D8")]
        [Address(RVA = "0x1F494A0", Offset = "0x1F47EA0", VA = "0x181F494A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059D8 token=0x60059D8 RVA=0x1F494A0"); }
    }

    [Token(Token = "0x17000D8F")]
    public static bool IsNeedForUpdateData
    {
        [Token(Token = "0x60059D9")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059D9 token=0x60059D9 RVA=0x6C3680"); }
    }

    [Token(Token = "0x17000D90")]
    public bool Subscribed
    {
        [Token(Token = "0x60059DD")]
        [Address(RVA = "0x1F49C80", Offset = "0x1F48680", VA = "0x181F49C80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060059DD nativeRVA=0x1F49C80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Subscribed__BackingField;
        }
        [Token(Token = "0x60059DE")]
        [Address(RVA = "0x1F49C90", Offset = "0x1F48690", VA = "0x181F49C90")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060059DE nativeRVA=0x1F49C90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Subscribed__BackingField = value;
        }
    }

    [Token(Token = "0x17000D91")]
    public Bounds Bounds
    {
        [Token(Token = "0x60059DF")]
        [Address(RVA = "0x1F49CA0", Offset = "0x1F486A0", VA = "0x181F49CA0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059DF token=0x60059DF RVA=0x1F49CA0"); }
        [Token(Token = "0x60059E0")]
        [Address(RVA = "0x1F49CC0", Offset = "0x1F486C0", VA = "0x181F49CC0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059E0 token=0x60059E0 RVA=0x1F49CC0"); }
    }

    [Token(Token = "0x17000D92")]
    public bool IsCached
    {
        [Token(Token = "0x60059E1")]
        [Address(RVA = "0x1F49CE0", Offset = "0x1F486E0", VA = "0x181F49CE0")]
        get
        {
            // Reimplemented token=0x060059E1 nativeRVA=0x1F49CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isCached;
        }
    }

    [Token(Token = "0x17000D93")]
    public bool IsEnabled
    {
        [Token(Token = "0x60059E2")]
        [Address(RVA = "0xB80C00", Offset = "0xB7F600", VA = "0x180B80C00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060059E2 nativeRVA=0xB80C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60059E3")]
        [Address(RVA = "0xB80C10", Offset = "0xB7F610", VA = "0x180B80C10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060059E3 nativeRVA=0xB80C10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000D94")]
    public override float m_Intensity
    {
        [Token(Token = "0x60059E4")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059E4 token=0x60059E4 RVA=0x7D5CA0"); }
        [Token(Token = "0x60059E5")]
        [Address(RVA = "0x1F49CF0", Offset = "0x1F486F0", VA = "0x181F49CF0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059E5 token=0x60059E5 RVA=0x1F49CF0"); }
    }

    [Token(Token = "0x60059D4")]
    [Address(RVA = "0x1F47E20", Offset = "0x1F46820", VA = "0x181F47E20")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059D4 token=0x60059D4 RVA=0x1F47E20");
    }

    [Token(Token = "0x60059D6")]
    [Address(RVA = "0x1F48770", Offset = "0x1F47170", VA = "0x181F48770")]
    private bool InitRenderSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059D6 token=0x60059D6 RVA=0x1F48770");
    }

    [Token(Token = "0x60059D7")]
    [Address(RVA = "0x1F493F0", Offset = "0x1F47DF0", VA = "0x181F493F0")]
    private void CleanupRenderSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059D7 token=0x60059D7 RVA=0x1F493F0");
    }

    [Token(Token = "0x60059DA")]
    [Address(RVA = "0x1F43170", Offset = "0x1F41B70", VA = "0x181F43170")]
    private static Bounds GetAABB(Matrix4x4 m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059DA token=0x60059DA RVA=0x1F43170");
    }

    [Token(Token = "0x60059DB")]
    [Address(RVA = "0x1F49520", Offset = "0x1F47F20", VA = "0x181F49520")]
    private static unsafe void FillShadowCubePlanes(MeshRenderer cube, float* planes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059DB token=0x60059DB RVA=0x1F49520");
    }

    [Token(Token = "0x60059DC")]
    [Address(RVA = "0x1F49AA0", Offset = "0x1F484A0", VA = "0x181F49AA0")]
    public Color GetColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059DC token=0x60059DC RVA=0x1F49AA0");
    }

    [Token(Token = "0x60059E6")]
    [Address(RVA = "0x1F49D30", Offset = "0x1F48730", VA = "0x181F49D30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059E6 token=0x60059E6 RVA=0x1F49D30");
    }

    [Token(Token = "0x60059E7")]
    [Address(RVA = "0x1F49DE0", Offset = "0x1F487E0", VA = "0x181F49DE0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059E7 token=0x60059E7 RVA=0x1F49DE0");
    }

    [Token(Token = "0x60059E8")]
    [Address(RVA = "0x1F49E50", Offset = "0x1F48850", VA = "0x181F49E50")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059E8 token=0x60059E8 RVA=0x1F49E50");
    }

    [Token(Token = "0x60059E9")]
    [Address(RVA = "0x1F49E70", Offset = "0x1F48870", VA = "0x181F49E70")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059E9 token=0x60059E9 RVA=0x1F49E70");
    }

    [Token(Token = "0x60059EA")]
    [Address(RVA = "0x1F49FB0", Offset = "0x1F489B0", VA = "0x181F49FB0")]
    private void EnableInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059EA token=0x60059EA RVA=0x1F49FB0");
    }

    [Token(Token = "0x60059EB")]
    [Address(RVA = "0x1F4A0B0", Offset = "0x1F48AB0", VA = "0x181F4A0B0")]
    private void DisableInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059EB token=0x60059EB RVA=0x1F4A0B0");
    }

    [Token(Token = "0x60059EC")]
    [Address(RVA = "0x1F4A120", Offset = "0x1F48B20", VA = "0x181F4A120")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059EC token=0x60059EC RVA=0x1F4A120");
    }

    [Token(Token = "0x60059ED")]
    [Address(RVA = "0x1F4A1C0", Offset = "0x1F48BC0", VA = "0x181F4A1C0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059ED token=0x60059ED RVA=0x1F4A1C0");
    }

    [Token(Token = "0x60059EE")]
    [Address(RVA = "0x1F4A260", Offset = "0x1F48C60", VA = "0x181F4A260")]
    private bool InitIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059EE token=0x60059EE RVA=0x1F4A260");
    }

    [Token(Token = "0x60059EF")]
    [Address(RVA = "0x1F4A410", Offset = "0x1F48E10", VA = "0x181F4A410")]
    public void Reinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059EF token=0x60059EF RVA=0x1F4A410");
    }

    [Token(Token = "0x60059F0")]
    [Address(RVA = "0x1F4A5E0", Offset = "0x1F48FE0", VA = "0x181F4A5E0")]
    private void OnIntensityUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F0 token=0x60059F0 RVA=0x1F4A5E0");
    }

    [Token(Token = "0x60059F1")]
    [Address(RVA = "0x1F4A920", Offset = "0x1F49320", VA = "0x181F4A920")]
    public void GetDefaultData(out Data data, out Matrix4x4 object2World, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F1 token=0x60059F1 RVA=0x1F4A920");
    }

    [Token(Token = "0x60059F2")]
    [Address(RVA = "0x1F4B3A0", Offset = "0x1F49DA0", VA = "0x181F4B3A0")]
    public TubeLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F2 token=0x60059F2 RVA=0x1F4B3A0");
    }

    [Token(Token = "0x60059F3")]
    [Address(RVA = "0x1F4B440", Offset = "0x1F49E40", VA = "0x181F4B440")]
    static TubeLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F3 token=0x60059F3 RVA=0x1F4B440");
    }
}
