// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.PrecipitationOcclusionStructure;

[Token(Token = "0x2000183")]
public class PrecipitationOcclusion : IPrecipitationOcclusion, IFeature
{
    [Token(Token = "0x4000BBE")]
    private const float MAX_RAYCAST_DISTANCE = 100f;

    [Token(Token = "0x4000BBF")]
    private const float NEAR_PLANE = 0.1f;

    [Token(Token = "0x4000BC0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int StartId;

    [Token(Token = "0x4000BC1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int MapScaleId;

    [Token(Token = "0x4000BC2")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int WeatherDepthMapId;

    [Token(Token = "0x4000BC3")]
    [FieldOffset(Offset = "0xC")]
    private static readonly Quaternion TopDown;

    [Token(Token = "0x4000BC4")]
    [FieldOffset(Offset = "0x10")]
    private RenderTexture _target;

    [Token(Token = "0x4000BC5")]
    [FieldOffset(Offset = "0x18")]
    private CommandBuffer _commandBuffer;

    [Token(Token = "0x4000BC6")]
    [FieldOffset(Offset = "0x20")]
    private Material _material;

    [Token(Token = "0x4000BC7")]
    [FieldOffset(Offset = "0x28")]
    private Mesh _mesh;

    [Token(Token = "0x4000BC8")]
    [FieldOffset(Offset = "0x30")]
    private Bounds _bounds;

    [Token(Token = "0x4000BC9")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _mapStart;

    [Token(Token = "0x4000BCA")]
    [FieldOffset(Offset = "0x54")]
    private Vector3 _mapScale;

    [Token(Token = "0x4000BCB")]
    [FieldOffset(Offset = "0x60")]
    private bool _boundsChanged;

    [Token(Token = "0x4000BCC")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly PrecipitationOcclusionProfile Profile__BackingField;

    [Token(Token = "0x4000BCD")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private bool Enable__BackingField;

    [Token(Token = "0x4000BCE")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<Bounds> m_MapChanged;

    [Token(Token = "0x1700045B")]
    public PrecipitationOcclusionProfile Profile
    {
        [Token(Token = "0x6000A8E")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A8E nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x1700045C")]
    public bool Enable
    {
        [Token(Token = "0x6000A8F")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000A8F nativeRVA=0x1194870.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Enable__BackingField;
        }
        [Token(Token = "0x6000A90")]
        [Address(RVA = "0xE26990", Offset = "0xE25390", VA = "0x180E26990", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000A90 nativeRVA=0xE26990.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Enable__BackingField = value;
        }
    }

    [Token(Token = "0x1700045D")]
    private bool IsDirty
    {
        [Token(Token = "0x6000A93")]
        [Address(RVA = "0x4B02550", Offset = "0x4B00F50", VA = "0x184B02550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A93 token=0x6000A93 RVA=0x4B02550"); }
    }

    [Token(Token = "0x1700045E")]
    private float MapSize
    {
        [Token(Token = "0x6000A94")]
        [Address(RVA = "0x4B02560", Offset = "0x4B00F60", VA = "0x184B02560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A94 token=0x6000A94 RVA=0x4B02560"); }
    }

    [Token(Token = "0x14000010")]
    public event Action<Bounds> MapChanged
    {
        [Token(Token = "0x6000A91")]
        [Address(RVA = "0x4B02330", Offset = "0x4B00D30", VA = "0x184B02330")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A91 token=0x6000A91 RVA=0x4B02330"); }
        [Token(Token = "0x6000A92")]
        [Address(RVA = "0x4B02440", Offset = "0x4B00E40", VA = "0x184B02440")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A92 token=0x6000A92 RVA=0x4B02440"); }
    }

    [Token(Token = "0x6000A95")]
    [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
    public PrecipitationOcclusion(PrecipitationOcclusionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A95 token=0x6000A95 RVA=0x722840");
    }

    [Token(Token = "0x6000A96")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "9")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A96 token=0x6000A96 RVA=0x6C36F0");
    }

    [Token(Token = "0x6000A97")]
    [Address(RVA = "0x4B02580", Offset = "0x4B00F80", VA = "0x184B02580", Slot = "10")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A97 token=0x6000A97 RVA=0x4B02580");
    }

    [Token(Token = "0x6000A98")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A98 token=0x6000A98 RVA=0x6C2000");
    }

    [Token(Token = "0x6000A99")]
    [Address(RVA = "0x4B02860", Offset = "0x4B01260", VA = "0x184B02860", Slot = "12")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A99 token=0x6000A99 RVA=0x4B02860");
    }

    [Token(Token = "0x6000A9A")]
    [Address(RVA = "0x4B02AA0", Offset = "0x4B014A0", VA = "0x184B02AA0", Slot = "13")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A9A token=0x6000A9A RVA=0x4B02AA0");
    }

    [Token(Token = "0x6000A9B")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "6")]
    public void ProvideMesh(Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A9B token=0x6000A9B RVA=0x7246B0");
    }

    [Token(Token = "0x6000A9C")]
    [Address(RVA = "0x4B02C80", Offset = "0x4B01680", VA = "0x184B02C80", Slot = "7")]
    public void ProvideBounds(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A9C token=0x6000A9C RVA=0x4B02C80");
    }

    [Token(Token = "0x6000A9D")]
    [Address(RVA = "0x4B02CA0", Offset = "0x4B016A0", VA = "0x184B02CA0", Slot = "8")]
    public bool CheckIfCameraUnderRain(Transform transform, MeshCollider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A9D token=0x6000A9D RVA=0x4B02CA0");
    }

    [Token(Token = "0x6000A9E")]
    [Address(RVA = "0x4B02F40", Offset = "0x4B01940", VA = "0x184B02F40")]
    private void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A9E token=0x6000A9E RVA=0x4B02F40");
    }

    [Token(Token = "0x6000A9F")]
    [Address(RVA = "0x4B03720", Offset = "0x4B02120", VA = "0x184B03720")]
    private Matrix4x4 CreateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A9F token=0x6000A9F RVA=0x4B03720");
    }

    [Token(Token = "0x6000AA0")]
    [Address(RVA = "0x4B03930", Offset = "0x4B02330", VA = "0x184B03930")]
    private Matrix4x4 CreateProjection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA0 token=0x6000AA0 RVA=0x4B03930");
    }

    [Token(Token = "0x6000AA1")]
    [Address(RVA = "0x4B03A60", Offset = "0x4B02460", VA = "0x184B03A60")]
    private static RenderTexture CreateTarget(int dimension)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA1 token=0x6000AA1 RVA=0x4B03A60");
    }

    [Token(Token = "0x6000AA2")]
    [Address(RVA = "0x4B03B20", Offset = "0x4B02520", VA = "0x184B03B20")]
    static PrecipitationOcclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AA2 token=0x6000AA2 RVA=0x4B03B20");
    }
}
