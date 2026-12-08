// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000303")]
[CreateAssetMenu(menuName = "RenderStack/Features/Details")]
public sealed class DetailsProfile : FeatureProfile<Details>
{
    [Serializable]
    [Token(Token = "0x2000304")]
    public struct CameraDistance
    {
        [Token(Token = "0x4001428")]
        [FieldOffset(Offset = "0x0")]
        public RenderStackStructure.Data.CameraType CameraType;

        [Token(Token = "0x4001429")]
        [FieldOffset(Offset = "0x8")]
        [Min(0f)]
        public float MaxDrawDistance;
    }

    [Token(Token = "0x4001414")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _castShadows;

    [Token(Token = "0x4001415")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Min(0f)]
    private float _shadowDistance;

    [Token(Token = "0x4001416")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _shadowCameraType;

    [Token(Token = "0x4001417")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private InjectionPoint _drawPoint;

    [Token(Token = "0x4001418")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private InjectionPoint _motionPoint;

    [Token(Token = "0x4001419")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private DetailWindSettings _wind;

    [Token(Token = "0x400141A")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _streamingCameraType;

    [Token(Token = "0x400141B")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Min(0f)]
    private float _defaultMaxDrawDistance;

    [Token(Token = "0x400141C")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private CameraDistance[] _cameraDistances;

    [Token(Token = "0x400141D")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _terrainDensityScale;

    [Token(Token = "0x400141E")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _sparseSink;

    [Token(Token = "0x400141F")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Min(2f)]
    private int _sparseSinkFullCount;

    [Token(Token = "0x4001420")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Min(0f)]
    private float _occlusionBias;

    [Token(Token = "0x4001421")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [Min(0.1f)]
    private float _trampleRadius;

    [Token(Token = "0x4001422")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    private bool _streaming;

    [Token(Token = "0x4001423")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [Min(1f)]
    private float _uploadRadiusMultiplier;

    [Token(Token = "0x4001424")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    [Min(1f)]
    private float _unloadRadiusMultiplier;

    [Token(Token = "0x4001425")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [Min(0f)]
    private int _uploadLimit;

    [Token(Token = "0x4001426")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private bool _compactionDoubleBuffer;

    [Token(Token = "0x4001427")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private DetailsResourcesAsset _resources;

    [Token(Token = "0x170007B3")]
    public DetailsResourcesAsset Resources
    {
        [Token(Token = "0x600144A")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x0600144A nativeRVA=0x7229D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resources;
        }
    }

    [Token(Token = "0x170007B4")]
    public DetailWindSettings Wind
    {
        [Token(Token = "0x600144B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600144B nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._wind;
        }
    }

    [Token(Token = "0x170007B5")]
    public Texture2D HealthyDryNoiseTexture
    {
        [Token(Token = "0x600144C")]
        [Address(RVA = "0x4B98680", Offset = "0x4B97080", VA = "0x184B98680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144C token=0x600144C RVA=0x4B98680"); }
    }

    [Token(Token = "0x170007B6")]
    public ComputeShader CullingCompute
    {
        [Token(Token = "0x600144D")]
        [Address(RVA = "0x4B98770", Offset = "0x4B97170", VA = "0x184B98770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144D token=0x600144D RVA=0x4B98770"); }
    }

    [Token(Token = "0x170007B7")]
    public ComputeShader GpuCopyCompute
    {
        [Token(Token = "0x600144E")]
        [Address(RVA = "0x4B98860", Offset = "0x4B97260", VA = "0x184B98860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144E token=0x600144E RVA=0x4B98860"); }
    }

    [Token(Token = "0x170007B8")]
    public ComputeShader UnpackCompute
    {
        [Token(Token = "0x600144F")]
        [Address(RVA = "0x4B98950", Offset = "0x4B97350", VA = "0x184B98950")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600144F token=0x600144F RVA=0x4B98950"); }
    }

    [Token(Token = "0x170007B9")]
    public InjectionPoint DrawPoint
    {
        [Token(Token = "0x6001450")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001450 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawPoint;
        }
    }

    [Token(Token = "0x170007BA")]
    public InjectionPoint MotionPoint
    {
        [Token(Token = "0x6001451")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06001451 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._motionPoint;
        }
    }

    [Token(Token = "0x170007BB")]
    public bool CastShadows
    {
        [Token(Token = "0x6001452")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06001452 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._castShadows;
        }
    }

    [Token(Token = "0x170007BC")]
    public float ShadowDistance
    {
        [Token(Token = "0x6001453")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x06001453 nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowDistance;
        }
    }

    [Token(Token = "0x170007BD")]
    public Shader MotionCompositeShader
    {
        [Token(Token = "0x6001454")]
        [Address(RVA = "0x4B98A40", Offset = "0x4B97440", VA = "0x184B98A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001454 token=0x6001454 RVA=0x4B98A40"); }
    }

    [Token(Token = "0x170007BE")]
    public RenderStackStructure.Data.CameraType ShadowCameraType
    {
        [Token(Token = "0x6001455")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001455 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowCameraType;
        }
    }

    [Token(Token = "0x170007BF")]
    public RenderStackStructure.Data.CameraType StreamingCameraType
    {
        [Token(Token = "0x6001456")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06001456 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._streamingCameraType;
        }
    }

    [Token(Token = "0x170007C0")]
    public float TerrainDensityScale
    {
        [Token(Token = "0x6001457")]
        [Address(RVA = "0x4B98B30", Offset = "0x4B97530", VA = "0x184B98B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001457 token=0x6001457 RVA=0x4B98B30"); }
    }

    [Token(Token = "0x170007C1")]
    public float SparseSink
    {
        [Token(Token = "0x6001458")]
        [Address(RVA = "0x4B98B50", Offset = "0x4B97550", VA = "0x184B98B50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001458 token=0x6001458 RVA=0x4B98B50"); }
    }

    [Token(Token = "0x170007C2")]
    public int SparseSinkFullCount
    {
        [Token(Token = "0x6001459")]
        [Address(RVA = "0x4B98B70", Offset = "0x4B97570", VA = "0x184B98B70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001459 token=0x6001459 RVA=0x4B98B70"); }
    }

    [Token(Token = "0x170007C3")]
    public bool Streaming
    {
        [Token(Token = "0x600145A")]
        [Address(RVA = "0x1271520", Offset = "0x126FF20", VA = "0x181271520")]
        get
        {
            // Reimplemented token=0x0600145A nativeRVA=0x1271520.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._streaming;
        }
    }

    [Token(Token = "0x170007C4")]
    public float UploadRadius
    {
        [Token(Token = "0x600145B")]
        [Address(RVA = "0x4B98B80", Offset = "0x4B97580", VA = "0x184B98B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600145B token=0x600145B RVA=0x4B98B80"); }
    }

    [Token(Token = "0x170007C5")]
    public float UnloadRadiusMultiplier
    {
        [Token(Token = "0x600145C")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get
        {
            // Reimplemented token=0x0600145C nativeRVA=0xBE6AF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._unloadRadiusMultiplier;
        }
    }

    [Token(Token = "0x170007C6")]
    public int UploadLimit
    {
        [Token(Token = "0x600145D")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        get
        {
            // Reimplemented token=0x0600145D nativeRVA=0xBAC3F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._uploadLimit;
        }
    }

    [Token(Token = "0x170007C7")]
    public bool CompactionDoubleBuffer
    {
        [Token(Token = "0x600145E")]
        [Address(RVA = "0xE486A0", Offset = "0xE470A0", VA = "0x180E486A0")]
        get
        {
            // Reimplemented token=0x0600145E nativeRVA=0xE486A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._compactionDoubleBuffer;
        }
    }

    [Token(Token = "0x170007C8")]
    public float OcclusionBias
    {
        [Token(Token = "0x600145F")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x0600145F nativeRVA=0xBE6AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._occlusionBias;
        }
    }

    [Token(Token = "0x170007C9")]
    public float TrampleRadius
    {
        [Token(Token = "0x6001460")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x06001460 nativeRVA=0xA6F990.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._trampleRadius;
        }
    }

    [Token(Token = "0x170007CA")]
    private float MaxDrawDistance
    {
        [Token(Token = "0x6001461")]
        [Address(RVA = "0x4B98C10", Offset = "0x4B97610", VA = "0x184B98C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001461 token=0x6001461 RVA=0x4B98C10"); }
    }

    [Token(Token = "0x6001462")]
    [Address(RVA = "0x4B98C80", Offset = "0x4B97680", VA = "0x184B98C80")]
    public float GetMaxDrawDistance(RenderStackStructure.Data.CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001462 token=0x6001462 RVA=0x4B98C80");
    }

    [Token(Token = "0x6001463")]
    [Address(RVA = "0x4B98E40", Offset = "0x4B97840", VA = "0x184B98E40", Slot = "5")]
    protected override Details CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001463 token=0x6001463 RVA=0x4B98E40");
    }

    [Token(Token = "0x6001464")]
    [Address(RVA = "0x4B98EA0", Offset = "0x4B978A0", VA = "0x184B98EA0")]
    public DetailsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001464 token=0x6001464 RVA=0x4B98EA0");
    }
}
