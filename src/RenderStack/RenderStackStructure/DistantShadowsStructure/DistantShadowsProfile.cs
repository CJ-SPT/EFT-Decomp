// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002AF")]
[CreateAssetMenu(menuName = "RenderStack/Features/Distant Shadows")]
public sealed class DistantShadowsProfile : FeatureProfile<DistantShadows>
{
    [Token(Token = "0x4001204")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _setup;

    [Token(Token = "0x4001205")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _cleanup;

    [Token(Token = "0x4001206")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _sourceCameraType;

    [Token(Token = "0x4001207")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Min(0f)]
    private float _minimumCasterSize;

    [Token(Token = "0x4001208")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool _disableWind;

    [Token(Token = "0x4001209")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Min(256f)]
    private int _resolution;

    [Token(Token = "0x400120A")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Min(1f)]
    private float _halfExtent;

    [Token(Token = "0x400120B")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Min(0f)]
    private float _lightOffset;

    [Token(Token = "0x400120C")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    [Min(1f)]
    private float _depth;

    [Token(Token = "0x400120D")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Min(1f)]
    private int _drawsPerFrame;

    [Token(Token = "0x400120E")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [Min(1f)]
    private int _instancesPerFrame;

    [Token(Token = "0x400120F")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0.05f, 10f)]
    private float _rebuildAngle;

    [Token(Token = "0x4001210")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Min(1f)]
    private float _rebuildDistance;

    [Token(Token = "0x4001211")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(1f, 90f)]
    private float _instantRebuildAngle;

    [Token(Token = "0x4001212")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Min(0f)]
    private float _maximumBlendTime;

    [Token(Token = "0x4001213")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Min(0f)]
    private float _depthBias;

    [Token(Token = "0x4001214")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Min(0f)]
    private float _normalBias;

    [Token(Token = "0x4001215")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [Range(0f, 4f)]
    private float _filterRadius;

    [Token(Token = "0x4001216")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _cascadeBlend;

    [Token(Token = "0x4001217")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [Range(0.001f, 0.5f)]
    private float _edgeFade;

    [Token(Token = "0x4001218")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _farVegetationLight;

    [Token(Token = "0x17000719")]
    public InjectionPoint Setup
    {
        [Token(Token = "0x600122A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600122A nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._setup;
        }
    }

    [Token(Token = "0x1700071A")]
    public InjectionPoint Cleanup
    {
        [Token(Token = "0x600122B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600122B nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cleanup;
        }
    }

    [Token(Token = "0x1700071B")]
    public RenderStackStructure.Data.CameraType SourceCameraType
    {
        [Token(Token = "0x600122C")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600122C nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sourceCameraType;
        }
    }

    [Token(Token = "0x1700071C")]
    public float MinimumCasterSize
    {
        [Token(Token = "0x600122D")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x0600122D nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minimumCasterSize;
        }
    }

    [Token(Token = "0x1700071D")]
    public bool DisableWind
    {
        [Token(Token = "0x600122E")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
        get
        {
            // Reimplemented token=0x0600122E nativeRVA=0xBD7B00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._disableWind;
        }
    }

    [Token(Token = "0x1700071E")]
    public int Resolution
    {
        [Token(Token = "0x600122F")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x0600122F nativeRVA=0x759E00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resolution;
        }
    }

    [Token(Token = "0x1700071F")]
    public float HalfExtent
    {
        [Token(Token = "0x6001230")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x06001230 nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._halfExtent;
        }
    }

    [Token(Token = "0x17000720")]
    public float LightOffset
    {
        [Token(Token = "0x6001231")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06001231 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lightOffset;
        }
    }

    [Token(Token = "0x17000721")]
    public float Depth
    {
        [Token(Token = "0x6001232")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06001232 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depth;
        }
    }

    [Token(Token = "0x17000722")]
    public int DrawsPerFrame
    {
        [Token(Token = "0x6001233")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        get
        {
            // Reimplemented token=0x06001233 nativeRVA=0x73EC80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawsPerFrame;
        }
    }

    [Token(Token = "0x17000723")]
    public int InstancesPerFrame
    {
        [Token(Token = "0x6001234")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        get
        {
            // Reimplemented token=0x06001234 nativeRVA=0xDBE320.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._instancesPerFrame;
        }
    }

    [Token(Token = "0x17000724")]
    public float RebuildAngle
    {
        [Token(Token = "0x6001235")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06001235 nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rebuildAngle;
        }
    }

    [Token(Token = "0x17000725")]
    public float RebuildDistance
    {
        [Token(Token = "0x6001236")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06001236 nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rebuildDistance;
        }
    }

    [Token(Token = "0x17000726")]
    public float InstantRebuildAngle
    {
        [Token(Token = "0x6001237")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06001237 nativeRVA=0xBE6AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._instantRebuildAngle;
        }
    }

    [Token(Token = "0x17000727")]
    public float MaximumBlendTime
    {
        [Token(Token = "0x6001238")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x06001238 nativeRVA=0x78D420.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maximumBlendTime;
        }
    }

    [Token(Token = "0x17000728")]
    public float DepthBias
    {
        [Token(Token = "0x6001239")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x06001239 nativeRVA=0xBE6AB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depthBias;
        }
    }

    [Token(Token = "0x17000729")]
    public float NormalBias
    {
        [Token(Token = "0x600123A")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x0600123A nativeRVA=0xBE6AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._normalBias;
        }
    }

    [Token(Token = "0x1700072A")]
    public float FilterRadius
    {
        [Token(Token = "0x600123B")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x0600123B nativeRVA=0xA6F990.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._filterRadius;
        }
    }

    [Token(Token = "0x1700072B")]
    public float CascadeBlend
    {
        [Token(Token = "0x600123C")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x0600123C nativeRVA=0xBE6AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cascadeBlend;
        }
    }

    [Token(Token = "0x1700072C")]
    public float EdgeFade
    {
        [Token(Token = "0x600123D")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get
        {
            // Reimplemented token=0x0600123D nativeRVA=0xBE6AE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._edgeFade;
        }
    }

    [Token(Token = "0x1700072D")]
    public float FarVegetationLight
    {
        [Token(Token = "0x600123E")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get
        {
            // Reimplemented token=0x0600123E nativeRVA=0xBE6AF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._farVegetationLight;
        }
    }

    [Token(Token = "0x600123F")]
    [Address(RVA = "0x4B72EA0", Offset = "0x4B718A0", VA = "0x184B72EA0", Slot = "5")]
    protected override DistantShadows CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123F token=0x600123F RVA=0x4B72EA0");
    }

    [Token(Token = "0x6001240")]
    [Address(RVA = "0x4B73080", Offset = "0x4B71A80", VA = "0x184B73080")]
    public DistantShadowsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001240 token=0x6001240 RVA=0x4B73080");
    }
}
