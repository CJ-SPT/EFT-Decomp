// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.GlobalReflectionStructure;

[Token(Token = "0x2000282")]
[CreateAssetMenu(menuName = "RenderStack/Features/GlobalReflection")]
public class GlobalReflectionProfile : FeatureProfile<GlobalReflection>
{
    [Token(Token = "0x400110A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _resolution;

    [Token(Token = "0x400110B")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private LayerMask _cullingMask;

    [Token(Token = "0x400110C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _cameraType;

    [Token(Token = "0x400110D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _renderDelay;

    [Token(Token = "0x170006AA")]
    public int Resolution
    {
        [Token(Token = "0x60010DF")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x060010DF nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resolution;
        }
    }

    [Token(Token = "0x170006AB")]
    public LayerMask CullingMask
    {
        [Token(Token = "0x60010E0")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E0 token=0x60010E0 RVA=0x70EAE0"); }
    }

    [Token(Token = "0x170006AC")]
    public float RenderDelay
    {
        [Token(Token = "0x60010E1")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060010E1 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._renderDelay;
        }
    }

    [Token(Token = "0x170006AD")]
    public RenderStackStructure.Data.CameraType CameraType
    {
        [Token(Token = "0x60010E2")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060010E2 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cameraType;
        }
    }

    [Token(Token = "0x60010E3")]
    [Address(RVA = "0x4B5E180", Offset = "0x4B5CB80", VA = "0x184B5E180", Slot = "5")]
    protected override GlobalReflection CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E3 token=0x60010E3 RVA=0x4B5E180");
    }

    [Token(Token = "0x60010E4")]
    [Address(RVA = "0x4B5E1E0", Offset = "0x4B5CBE0", VA = "0x184B5E1E0")]
    public GlobalReflectionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010E4 token=0x60010E4 RVA=0x4B5E1E0");
    }
}
