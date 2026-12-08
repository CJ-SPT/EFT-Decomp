// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ScopeMaskRenderingStructure;

[Token(Token = "0x200016B")]
[CreateAssetMenu(menuName = "RenderStack/Features/Scope Overlay")]
public class ScopeOverlayProfile : FeatureProfile<ScopeOverlay>
{
    [Token(Token = "0x4000B18")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _beforeGBufferInjectionPoint;

    [Token(Token = "0x4000B19")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _lensInjectionPoint;

    [Token(Token = "0x4000B1A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _scopeMaskShader;

    [Token(Token = "0x4000B1B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _collimatorShader;

    [Token(Token = "0x4000B1C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Shader _lensShader;

    [Token(Token = "0x17000418")]
    public InjectionPoint BeforeGBufferInjectionPoint
    {
        [Token(Token = "0x60009D6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060009D6 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._beforeGBufferInjectionPoint;
        }
    }

    [Token(Token = "0x17000419")]
    public InjectionPoint LensInjectionPoint
    {
        [Token(Token = "0x60009D7")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060009D7 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lensInjectionPoint;
        }
    }

    [Token(Token = "0x1700041A")]
    public Shader ScopeMaskShader
    {
        [Token(Token = "0x60009D8")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060009D8 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scopeMaskShader;
        }
    }

    [Token(Token = "0x1700041B")]
    public Shader CollimatorShader
    {
        [Token(Token = "0x60009D9")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060009D9 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._collimatorShader;
        }
    }

    [Token(Token = "0x1700041C")]
    public Shader LensShader
    {
        [Token(Token = "0x60009DA")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060009DA nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lensShader;
        }
    }

    [Token(Token = "0x60009DB")]
    [Address(RVA = "0x4AF6FE0", Offset = "0x4AF59E0", VA = "0x184AF6FE0", Slot = "5")]
    protected override ScopeOverlay CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009DB token=0x60009DB RVA=0x4AF6FE0");
    }

    [Token(Token = "0x60009DC")]
    [Address(RVA = "0x4AF7130", Offset = "0x4AF5B30", VA = "0x184AF7130")]
    public ScopeOverlayProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009DC token=0x60009DC RVA=0x4AF7130");
    }
}
