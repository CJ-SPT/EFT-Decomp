// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x200010E")]
[CreateAssetMenu(menuName = "RenderStack/Features/Water")]
public class WaterProfile : FeatureProfile<Water>
{
    [Token(Token = "0x400086F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _waterEffectsInjectionPoint;

    [Token(Token = "0x4000870")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _waterInjectionPoint;

    [Token(Token = "0x4000871")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private InjectionPoint _underwaterInjectionPoint;

    [Token(Token = "0x4000872")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private WaterSettings _waterSettings;

    [Token(Token = "0x4000873")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private UnderwaterSettings _underwaterSettings;

    [Token(Token = "0x4000874")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private WaterEffectsSettings _waterEffectSettings;

    [Token(Token = "0x17000316")]
    public InjectionPoint WaterEffectsInjectionPoint
    {
        [Token(Token = "0x600074D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600074D nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._waterEffectsInjectionPoint;
        }
    }

    [Token(Token = "0x17000317")]
    public InjectionPoint WaterInjectionPoint
    {
        [Token(Token = "0x600074E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600074E nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._waterInjectionPoint;
        }
    }

    [Token(Token = "0x17000318")]
    public InjectionPoint UnderwaterInjectionPoint
    {
        [Token(Token = "0x600074F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600074F nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._underwaterInjectionPoint;
        }
    }

    [Token(Token = "0x17000319")]
    public WaterSettings WaterSettings
    {
        [Token(Token = "0x6000750")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000750 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._waterSettings;
        }
    }

    [Token(Token = "0x1700031A")]
    public UnderwaterSettings UnderwaterSettings
    {
        [Token(Token = "0x6000751")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000751 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._underwaterSettings;
        }
    }

    [Token(Token = "0x1700031B")]
    public WaterEffectsSettings WaterEffectsSettings
    {
        [Token(Token = "0x6000752")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000752 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._waterEffectSettings;
        }
    }

    [Token(Token = "0x6000753")]
    [Address(RVA = "0x4ACA230", Offset = "0x4AC8C30", VA = "0x184ACA230", Slot = "5")]
    protected override Water CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000753 token=0x6000753 RVA=0x4ACA230");
    }

    [Token(Token = "0x6000754")]
    [Address(RVA = "0x4ACA290", Offset = "0x4AC8C90", VA = "0x184ACA290")]
    public WaterProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000754 token=0x6000754 RVA=0x4ACA290");
    }
}
