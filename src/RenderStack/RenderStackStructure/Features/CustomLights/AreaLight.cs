// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core.Attributes;
using UnityEngine;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x200032C")]
public sealed class AreaLight : BaseLight
{
    [Token(Token = "0x200032D")]
    public struct Data
    {
        [Token(Token = "0x4001562")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 _LightPos;

        [Token(Token = "0x4001563")]
        [FieldOffset(Offset = "0x10")]
        public uint _PackedKeywords;

        [Token(Token = "0x4001564")]
        [FieldOffset(Offset = "0x14")]
        public float _pad0;

        [Token(Token = "0x4001565")]
        [FieldOffset(Offset = "0x18")]
        public float _ShadowPlaneFeather;

        [Token(Token = "0x4001566")]
        [FieldOffset(Offset = "0x1C")]
        public float _InvertedShadowPlaneFeather;

        [Token(Token = "0x4001567")]
        [FieldOffset(Offset = "0x20")]
        public unsafe fixed float _ShadowPlanes[24];

        [Token(Token = "0x4001568")]
        [FieldOffset(Offset = "0x80")]
        public unsafe fixed float _InvertedShadowPlanes[24];

        [Token(Token = "0x4001569")]
        [FieldOffset(Offset = "0xE0")]
        public Matrix4x4 _ShadowProjectionMatrix;

        [Token(Token = "0x400156A")]
        [FieldOffset(Offset = "0x120")]
        public Matrix4x4 _ClipCube;

        [Token(Token = "0x400156B")]
        [FieldOffset(Offset = "0x160")]
        public float _Hardness;

        [Token(Token = "0x400156C")]
        [FieldOffset(Offset = "0x164")]
        public float _AtanFov;

        [Token(Token = "0x400156D")]
        [FieldOffset(Offset = "0x168")]
        public float _SpecularScale;

        [Token(Token = "0x400156E")]
        [FieldOffset(Offset = "0x16C")]
        public float _pad1;

        [Token(Token = "0x400156F")]
        [FieldOffset(Offset = "0x170")]
        public Vector4 _LightDir;

        [Token(Token = "0x4001570")]
        [FieldOffset(Offset = "0x180")]
        public Matrix4x4 _LightVerts;
    }

    [Token(Token = "0x400153F")]
    [FieldOffset(Offset = "0x28")]
    [HideInInspectorButNotInDebug]
    public bool m_RenderSource;

    [Token(Token = "0x4001540")]
    [FieldOffset(Offset = "0x2C")]
    [HideInInspectorButNotInDebug]
    public Color m_SourceColor;

    [Token(Token = "0x4001541")]
    [FieldOffset(Offset = "0x40")]
    [HideInInspectorButNotInDebug]
    public Material SourceMaterial;

    [Token(Token = "0x4001542")]
    [FieldOffset(Offset = "0x48")]
    [HideInInspector]
    public Mesh m_Quad;

    [Token(Token = "0x4001543")]
    [FieldOffset(Offset = "0x50")]
    private LazyComponent<MeshRenderer> _sourceRenderer;

    [Token(Token = "0x4001544")]
    [FieldOffset(Offset = "0x58")]
    private Mesh _sourceMesh;

    [Token(Token = "0x4001545")]
    [FieldOffset(Offset = "0x60")]
    private MaterialPropertyBlock _props;

    [Token(Token = "0x4001546")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 _cachedSize;

    [Token(Token = "0x4001547")]
    [FieldOffset(Offset = "0x74")]
    private float _cachedAngle;

    [Token(Token = "0x4001548")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _emissionColor;

    [Token(Token = "0x4001549")]
    [FieldOffset(Offset = "0x8")]
    private static readonly float[,] _offsets;

    [Token(Token = "0x400154A")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Vector3[] _vertices;

    [Token(Token = "0x400154B")]
    [FieldOffset(Offset = "0x18")]
    private static ColorSpace _currentColorSpace;

    [Token(Token = "0x400154C")]
    [FieldOffset(Offset = "0x78")]
    [MinValue(0.001f)]
    public float size;

    [Token(Token = "0x400154D")]
    [FieldOffset(Offset = "0x7C")]
    [MinValue(1f)]
    public float length;

    [Token(Token = "0x400154E")]
    [FieldOffset(Offset = "0x80")]
    [MinValue(0f)]
    public float depth;

    [Token(Token = "0x400154F")]
    [FieldOffset(Offset = "0x84")]
    public Vector3 m_ClipBoxSize;

    [Token(Token = "0x4001550")]
    [FieldOffset(Offset = "0x90")]
    [Range(0f, 179f)]
    public float m_Angle;

    [Token(Token = "0x4001551")]
    [FieldOffset(Offset = "0x94")]
    [Range(0f, 0.99f)]
    public float m_Hardness;

    [Token(Token = "0x4001552")]
    [FieldOffset(Offset = "0x98")]
    [Range(0f, 2f)]
    public float m_SpecularScale;

    [Token(Token = "0x4001553")]
    [FieldOffset(Offset = "0x9C")]
    public Color m_Color;

    [Token(Token = "0x4001554")]
    [FieldOffset(Offset = "0xAC")]
    [Space]
    public bool m_Ambient;

    [Token(Token = "0x4001555")]
    [FieldOffset(Offset = "0xAD")]
    public bool m_Negative;

    [Token(Token = "0x4001556")]
    [FieldOffset(Offset = "0xAE")]
    public bool m_Specular;

    [Token(Token = "0x4001557")]
    [FieldOffset(Offset = "0xB0")]
    [HideInInspectorButNotInDebug]
    public MeshRenderer ShadowCube;

    [Token(Token = "0x4001558")]
    [FieldOffset(Offset = "0xB8")]
    [HideInInspectorButNotInDebug]
    public MeshRenderer InvertedShadowCube;

    [Token(Token = "0x4001559")]
    [FieldOffset(Offset = "0xC0")]
    [HideInInspectorButNotInDebug]
    [Range(0f, 10f)]
    public float ShadowFeather;

    [Token(Token = "0x400155A")]
    [FieldOffset(Offset = "0xC4")]
    [HideInInspectorButNotInDebug]
    [Range(0f, 10f)]
    public float InvertedShadowFeather;

    [Token(Token = "0x400155B")]
    [FieldOffset(Offset = "0xC8")]
    [HideInInspectorButNotInDebug]
    public bool m_Spot;

    [Token(Token = "0x400155C")]
    [FieldOffset(Offset = "0xCC")]
    private Vector3 m_Size;

    [Token(Token = "0x400155D")]
    [FieldOffset(Offset = "0xD8")]
    private bool _initialized;

    [Token(Token = "0x400155E")]
    [FieldOffset(Offset = "0xDC")]
    private Data _cachedData;

    [Token(Token = "0x400155F")]
    [FieldOffset(Offset = "0x29C")]
    private Matrix4x4 _cachedPosition;

    [Token(Token = "0x4001560")]
    [FieldOffset(Offset = "0x2DC")]
    private bool _isCached;

    [Token(Token = "0x4001561")]
    [FieldOffset(Offset = "0x2E0")]
    [CompilerGenerated]
    private Bounds Bounds__BackingField;

    [Token(Token = "0x170007FE")]
    public static bool IsNeedForUpdateData
    {
        [Token(Token = "0x600153F")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153F token=0x600153F RVA=0x6C3680"); }
    }

    [Token(Token = "0x170007FF")]
    public Bounds Bounds
    {
        [Token(Token = "0x600154A")]
        [Address(RVA = "0x1F44900", Offset = "0x1F43300", VA = "0x181F44900")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154A token=0x600154A RVA=0x1F44900"); }
        [Token(Token = "0x600154B")]
        [Address(RVA = "0x1F44920", Offset = "0x1F43320", VA = "0x181F44920")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154B token=0x600154B RVA=0x1F44920"); }
    }

    [Token(Token = "0x17000800")]
    public bool IsCached
    {
        [Token(Token = "0x600154C")]
        [Address(RVA = "0x1F44940", Offset = "0x1F43340", VA = "0x181F44940")]
        get
        {
            // Reimplemented token=0x0600154C nativeRVA=0x1F44940.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isCached;
        }
    }

    [Token(Token = "0x17000801")]
    public override float m_Intensity
    {
        [Token(Token = "0x600154D")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154D token=0x600154D RVA=0x7D5CA0"); }
        [Token(Token = "0x600154E")]
        [Address(RVA = "0x4A3AA70", Offset = "0x4A39470", VA = "0x184A3AA70", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154E token=0x600154E RVA=0x4A3AA70"); }
    }

    [Token(Token = "0x17000802")]
    private static IAreaLights Host
    {
        [Token(Token = "0x600154F")]
        [Address(RVA = "0x4A3AAD0", Offset = "0x4A394D0", VA = "0x184A3AAD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154F token=0x600154F RVA=0x4A3AAD0"); }
    }

    [Token(Token = "0x600153C")]
    [Address(RVA = "0x4A384E0", Offset = "0x4A36EE0", VA = "0x184A384E0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153C token=0x600153C RVA=0x4A384E0");
    }

    [Token(Token = "0x600153D")]
    [Address(RVA = "0x4A38E70", Offset = "0x4A37870", VA = "0x184A38E70")]
    private void InitRenderSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153D token=0x600153D RVA=0x4A38E70");
    }

    [Token(Token = "0x600153E")]
    [Address(RVA = "0x4A397E0", Offset = "0x4A381E0", VA = "0x184A397E0")]
    private void CleanupRenderSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153E token=0x600153E RVA=0x4A397E0");
    }

    [Token(Token = "0x6001540")]
    [Address(RVA = "0x1F432C0", Offset = "0x1F41CC0", VA = "0x181F432C0")]
    public float GetNearToCenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001540 token=0x6001540 RVA=0x1F432C0");
    }

    [Token(Token = "0x6001541")]
    [Address(RVA = "0x1F43320", Offset = "0x1F41D20", VA = "0x181F43320")]
    public Bounds GetFrustumBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001541 token=0x6001541 RVA=0x1F43320");
    }

    [Token(Token = "0x6001542")]
    [Address(RVA = "0x4A39940", Offset = "0x4A38340", VA = "0x184A39940")]
    public Vector4 GetColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001542 token=0x6001542 RVA=0x4A39940");
    }

    [Token(Token = "0x6001543")]
    [Address(RVA = "0x1F43DD0", Offset = "0x1F427D0", VA = "0x181F43DD0")]
    private void CalculateSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001543 token=0x6001543 RVA=0x1F43DD0");
    }

    [Token(Token = "0x6001544")]
    [Address(RVA = "0x4A39A20", Offset = "0x4A38420", VA = "0x184A39A20")]
    private Matrix4x4 GetProjectionMatrix(bool linearZ = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001544 token=0x6001544 RVA=0x4A39A20");
    }

    [Token(Token = "0x6001545")]
    [Address(RVA = "0x1F43170", Offset = "0x1F41B70", VA = "0x181F43170")]
    private static Bounds GetAABB(Matrix4x4 m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001545 token=0x6001545 RVA=0x1F43170");
    }

    [Token(Token = "0x6001546")]
    [Address(RVA = "0x1F43E70", Offset = "0x1F42870", VA = "0x181F43E70")]
    private static Matrix4x4 GetOffsetMatrix(float zOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001546 token=0x6001546 RVA=0x1F43E70");
    }

    [Token(Token = "0x6001547")]
    [Address(RVA = "0x1F43F10", Offset = "0x1F42910", VA = "0x181F43F10")]
    private static Matrix4x4 PerspectiveLinearZ(float fov, float aspect, float near, float far)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001547 token=0x6001547 RVA=0x1F43F10");
    }

    [Token(Token = "0x6001548")]
    [Address(RVA = "0x4A3A190", Offset = "0x4A38B90", VA = "0x184A3A190")]
    private static unsafe void FillShadowCubePlanes(MeshRenderer cube, float* planes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001548 token=0x6001548 RVA=0x4A3A190");
    }

    [Token(Token = "0x6001549")]
    [Address(RVA = "0x4A3A8A0", Offset = "0x4A392A0", VA = "0x184A3A8A0")]
    private static Color GetColorInLinear(Color color, float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001549 token=0x6001549 RVA=0x4A3A8A0");
    }

    [Token(Token = "0x6001550")]
    [Address(RVA = "0x4A3AB10", Offset = "0x4A39510", VA = "0x184A3AB10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001550 token=0x6001550 RVA=0x4A3AB10");
    }

    [Token(Token = "0x6001551")]
    [Address(RVA = "0x4A3ABC0", Offset = "0x4A395C0", VA = "0x184A3ABC0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001551 token=0x6001551 RVA=0x4A3ABC0");
    }

    [Token(Token = "0x6001552")]
    [Address(RVA = "0x4A3AC70", Offset = "0x4A39670", VA = "0x184A3AC70")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001552 token=0x6001552 RVA=0x4A3AC70");
    }

    [Token(Token = "0x6001553")]
    [Address(RVA = "0x4A3AD70", Offset = "0x4A39770", VA = "0x184A3AD70")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001553 token=0x6001553 RVA=0x4A3AD70");
    }

    [Token(Token = "0x6001554")]
    [Address(RVA = "0x4A3AEA0", Offset = "0x4A398A0", VA = "0x184A3AEA0", Slot = "4")]
    public override void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001554 token=0x6001554 RVA=0x4A3AEA0");
    }

    [Token(Token = "0x6001555")]
    [Address(RVA = "0x4A3AF60", Offset = "0x4A39960", VA = "0x184A3AF60")]
    internal void Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001555 token=0x6001555 RVA=0x4A3AF60");
    }

    [Token(Token = "0x6001556")]
    [Address(RVA = "0x4A3AFC0", Offset = "0x4A399C0", VA = "0x184A3AFC0")]
    private void ShowSource(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001556 token=0x6001556 RVA=0x4A3AFC0");
    }

    [Token(Token = "0x6001557")]
    [Address(RVA = "0x4A3B030", Offset = "0x4A39A30", VA = "0x184A3B030")]
    private void OnIntensityUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001557 token=0x6001557 RVA=0x4A3B030");
    }

    [Token(Token = "0x6001558")]
    [Address(RVA = "0x1F45210", Offset = "0x1F43C10", VA = "0x181F45210")]
    private void CheckLocalScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001558 token=0x6001558 RVA=0x1F45210");
    }

    [Token(Token = "0x6001559")]
    [Address(RVA = "0x4A3B2E0", Offset = "0x4A39CE0", VA = "0x184A3B2E0")]
    private void InitIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001559 token=0x6001559 RVA=0x4A3B2E0");
    }

    [Token(Token = "0x600155A")]
    [Address(RVA = "0x4A3B520", Offset = "0x4A39F20", VA = "0x184A3B520")]
    public void GetDefaultData(out Data data, out Matrix4x4 object2World, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155A token=0x600155A RVA=0x4A3B520");
    }

    [Token(Token = "0x600155B")]
    [Address(RVA = "0x1F46A00", Offset = "0x1F45400", VA = "0x181F46A00")]
    public AreaLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155B token=0x600155B RVA=0x1F46A00");
    }

    [Token(Token = "0x600155C")]
    [Address(RVA = "0x4A3C6F0", Offset = "0x4A3B0F0", VA = "0x184A3C6F0")]
    static AreaLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155C token=0x600155C RVA=0x4A3C6F0");
    }
}
