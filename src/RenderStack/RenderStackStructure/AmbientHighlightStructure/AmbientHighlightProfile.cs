// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.AmbientHighlightStructure;

[Token(Token = "0x2000375")]
[CreateAssetMenu(menuName = "RenderStack/Features/AmbientHighlight")]
public class AmbientHighlightProfile : FeatureProfile<AmbientHighlight>
{
    [Token(Token = "0x400171D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x400171E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _ambientBlur;

    [Token(Token = "0x400171F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _ambientMaterial;

    [Token(Token = "0x4001720")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private HighlightSettings[] _highlightSettings;

    [Token(Token = "0x1700088B")]
    public float AmbientBlur
    {
        [Token(Token = "0x6001751")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06001751 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientBlur;
        }
    }

    [Token(Token = "0x1700088C")]
    public Material AmbientMaterial
    {
        [Token(Token = "0x6001752")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001752 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientMaterial;
        }
    }

    [Token(Token = "0x1700088D")]
    public IReadOnlyList<HighlightSettings> HighlightSettings
    {
        [Token(Token = "0x6001753")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001753 token=0x6001753 RVA=0x72C150"); }
    }

    [Token(Token = "0x1700088E")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001754")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001754 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x6001755")]
    [Address(RVA = "0x4A5DC80", Offset = "0x4A5C680", VA = "0x184A5DC80", Slot = "5")]
    protected override AmbientHighlight CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001755 token=0x6001755 RVA=0x4A5DC80");
    }

    [Token(Token = "0x6001756")]
    [Address(RVA = "0x4A5DDD0", Offset = "0x4A5C7D0", VA = "0x184A5DDD0")]
    public AmbientHighlightProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001756 token=0x6001756 RVA=0x4A5DDD0");
    }
}
