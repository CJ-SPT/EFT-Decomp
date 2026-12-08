// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.LaserBeamStructure;

[Token(Token = "0x20001C1")]
[CreateAssetMenu(menuName = "RenderStack/Features/Laser Beam")]
public class LaserBeamProfile : FeatureProfile<LaserBeam>
{
    [Token(Token = "0x4000D85")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4000D86")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _pointMaterial;

    [Token(Token = "0x4000D87")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _beamMaterial;

    [Token(Token = "0x4000D88")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _beamSize;

    [Token(Token = "0x4000D89")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _maxDistance;

    [Token(Token = "0x17000558")]
    public Material PointMaterial
    {
        [Token(Token = "0x6000CA3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000CA3 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pointMaterial;
        }
    }

    [Token(Token = "0x17000559")]
    public Material BeamMaterial
    {
        [Token(Token = "0x6000CA4")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000CA4 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._beamMaterial;
        }
    }

    [Token(Token = "0x1700055A")]
    public float BeamSize
    {
        [Token(Token = "0x6000CA5")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000CA5 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._beamSize;
        }
    }

    [Token(Token = "0x1700055B")]
    public float MaxDistance
    {
        [Token(Token = "0x6000CA6")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000CA6 nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxDistance;
        }
    }

    [Token(Token = "0x1700055C")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6000CA7")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000CA7 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x6000CA8")]
    [Address(RVA = "0x4B21350", Offset = "0x4B1FD50", VA = "0x184B21350", Slot = "5")]
    protected override LaserBeam CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CA8 token=0x6000CA8 RVA=0x4B21350");
    }

    [Token(Token = "0x6000CA9")]
    [Address(RVA = "0x4B213B0", Offset = "0x4B1FDB0", VA = "0x184B213B0")]
    public LaserBeamProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CA9 token=0x6000CA9 RVA=0x4B213B0");
    }
}
