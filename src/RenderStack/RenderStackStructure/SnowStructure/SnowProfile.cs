// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.SnowStructure;

[Token(Token = "0x2000164")]
[CreateAssetMenu(menuName = "RenderStack/Features/Snow")]
public sealed class SnowProfile : FeatureProfile<Snow>
{
    [Token(Token = "0x4000AF0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4000AF1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4000AF2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private InjectionPoint _preparePoint;

    [Token(Token = "0x4000AF3")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private InjectionPoint _geometryEndPoint;

    [Token(Token = "0x17000408")]
    public Material Material
    {
        [Token(Token = "0x60009AB")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060009AB nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x17000409")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60009AC")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060009AC nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x1700040A")]
    public InjectionPoint PreparePoint
    {
        [Token(Token = "0x60009AD")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060009AD nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._preparePoint;
        }
    }

    [Token(Token = "0x1700040B")]
    public InjectionPoint GeometryEndPoint
    {
        [Token(Token = "0x60009AE")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060009AE nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._geometryEndPoint;
        }
    }

    [Token(Token = "0x60009AF")]
    [Address(RVA = "0x4AF4250", Offset = "0x4AF2C50", VA = "0x184AF4250", Slot = "5")]
    protected override Snow CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009AF token=0x60009AF RVA=0x4AF4250");
    }

    [Token(Token = "0x60009B0")]
    [Address(RVA = "0x4AF4400", Offset = "0x4AF2E00", VA = "0x184AF4400")]
    public SnowProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B0 token=0x60009B0 RVA=0x4AF4400");
    }
}
