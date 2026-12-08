// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.StencilShadowsStructure;

[Token(Token = "0x200014C")]
[CreateAssetMenu(menuName = "RenderStack/Features/StencilShadows")]
public class StencilShadowsProfile : FeatureProfile<StencilShadows>
{
    [Token(Token = "0x4000A25")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _depthWriteShader;

    [Token(Token = "0x4000A26")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _clearStencilShader;

    [Token(Token = "0x4000A27")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _writeStencilShader;

    [Token(Token = "0x4000A28")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _analyticSourceShader;

    [Token(Token = "0x4000A29")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x170003BF")]
    public Shader DepthWriteShader
    {
        [Token(Token = "0x60008EE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060008EE nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depthWriteShader;
        }
    }

    [Token(Token = "0x170003C0")]
    public Shader ClearStencilShader
    {
        [Token(Token = "0x60008EF")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060008EF nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._clearStencilShader;
        }
    }

    [Token(Token = "0x170003C1")]
    public Shader WriteStencilShader
    {
        [Token(Token = "0x60008F0")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060008F0 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._writeStencilShader;
        }
    }

    [Token(Token = "0x170003C2")]
    public Shader AnalyticSourceShader
    {
        [Token(Token = "0x60008F1")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060008F1 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._analyticSourceShader;
        }
    }

    [Token(Token = "0x170003C3")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60008F2")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060008F2 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x60008F3")]
    [Address(RVA = "0x4AE7A60", Offset = "0x4AE6460", VA = "0x184AE7A60", Slot = "5")]
    protected override StencilShadows CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F3 token=0x60008F3 RVA=0x4AE7A60");
    }

    [Token(Token = "0x60008F4")]
    [Address(RVA = "0x4AE7AC0", Offset = "0x4AE64C0", VA = "0x184AE7AC0")]
    public StencilShadowsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F4 token=0x60008F4 RVA=0x4AE7AC0");
    }
}
