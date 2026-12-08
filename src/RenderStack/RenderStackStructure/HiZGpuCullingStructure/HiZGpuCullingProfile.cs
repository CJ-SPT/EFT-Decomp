// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001E7")]
[CreateAssetMenu(menuName = "RenderStack/Features/HiZ GPU Culling")]
public class HiZGpuCullingProfile : FeatureProfile<HiZGpuCulling>
{
    [Token(Token = "0x4000E61")]
    private const int MaxSupportedMipCount = 15;

    [Token(Token = "0x4000E62")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _buildHiZPoint;

    [Token(Token = "0x4000E63")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _cullPoint;

    [Token(Token = "0x4000E64")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ComputeShader _hiZPyramidCompute;

    [Token(Token = "0x4000E65")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ComputeShader _cullingCompute;

    [Token(Token = "0x4000E66")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(1f, 15f)]
    private int _maxMipCount;

    [Token(Token = "0x170005B9")]
    public InjectionPoint BuildHiZPoint
    {
        [Token(Token = "0x6000DAC")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000DAC nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._buildHiZPoint;
        }
    }

    [Token(Token = "0x170005BA")]
    public InjectionPoint CullPoint
    {
        [Token(Token = "0x6000DAD")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000DAD nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cullPoint;
        }
    }

    [Token(Token = "0x170005BB")]
    public ComputeShader HiZPyramidCompute
    {
        [Token(Token = "0x6000DAE")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000DAE nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hiZPyramidCompute;
        }
    }

    [Token(Token = "0x170005BC")]
    public ComputeShader CullingCompute
    {
        [Token(Token = "0x6000DAF")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000DAF nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cullingCompute;
        }
    }

    [Token(Token = "0x170005BD")]
    public int MaxMipCount
    {
        [Token(Token = "0x6000DB0")]
        [Address(RVA = "0x4B31A50", Offset = "0x4B30450", VA = "0x184B31A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DB0 token=0x6000DB0 RVA=0x4B31A50"); }
    }

    [Token(Token = "0x6000DB1")]
    [Address(RVA = "0x4B31A70", Offset = "0x4B30470", VA = "0x184B31A70", Slot = "5")]
    protected override HiZGpuCulling CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DB1 token=0x6000DB1 RVA=0x4B31A70");
    }

    [Token(Token = "0x6000DB2")]
    [Address(RVA = "0x4B31AD0", Offset = "0x4B304D0", VA = "0x184B31AD0")]
    public HiZGpuCullingProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DB2 token=0x6000DB2 RVA=0x4B31AD0");
    }
}
