// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.CrosshairFeatureStructure;

[Token(Token = "0x200034B")]
[CreateAssetMenu(menuName = "RenderStack/Features/CrosshairFeature")]
public class CrosshairFeatureProfile : FeatureProfile<CrosshairFeature>
{
    [Token(Token = "0x4001626")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4001627")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x17000831")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001638")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001638 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x17000832")]
    public Shader Shader
    {
        [Token(Token = "0x6001639")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001639 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x600163A")]
    [Address(RVA = "0x4A4BF40", Offset = "0x4A4A940", VA = "0x184A4BF40", Slot = "5")]
    protected override CrosshairFeature CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600163A token=0x600163A RVA=0x4A4BF40");
    }

    [Token(Token = "0x600163B")]
    [Address(RVA = "0x4A4BFD0", Offset = "0x4A4A9D0", VA = "0x184A4BFD0")]
    public CrosshairFeatureProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600163B token=0x600163B RVA=0x4A4BFD0");
    }
}
