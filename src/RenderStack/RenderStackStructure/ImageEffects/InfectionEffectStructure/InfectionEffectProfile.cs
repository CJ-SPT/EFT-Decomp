// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.InfectionEffectStructure;

[Token(Token = "0x2000071")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Infection Effect")]
public class InfectionEffectProfile : ImageEffectProfile<InfectionEffect>
{
    [Token(Token = "0x4000354")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4000355")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AnimationCurve _refractCurve;

    [Token(Token = "0x4000356")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _infectCurve;

    [Token(Token = "0x4000357")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _effectValue;

    [Token(Token = "0x17000133")]
    public Material Material
    {
        [Token(Token = "0x60002E2")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060002E2 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x17000134")]
    public AnimationCurve RefractCurve
    {
        [Token(Token = "0x60002E3")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060002E3 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._refractCurve;
        }
    }

    [Token(Token = "0x17000135")]
    public AnimationCurve InfectCurve
    {
        [Token(Token = "0x60002E4")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060002E4 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._infectCurve;
        }
    }

    [Token(Token = "0x17000136")]
    public float EffectValue
    {
        [Token(Token = "0x60002E5")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x060002E5 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._effectValue;
        }
    }

    [Token(Token = "0x60002E6")]
    [Address(RVA = "0x4A19990", Offset = "0x4A18390", VA = "0x184A19990", Slot = "6")]
    protected override InfectionEffect CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E6 token=0x60002E6 RVA=0x4A19990");
    }

    [Token(Token = "0x60002E7")]
    [Address(RVA = "0x4A19A40", Offset = "0x4A18440", VA = "0x184A19A40")]
    public InfectionEffectProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E7 token=0x60002E7 RVA=0x4A19A40");
    }
}
