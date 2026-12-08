// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.AmbientHighlightStructure;

[Serializable]
[Token(Token = "0x2000377")]
public class HighlightSettings
{
    [Token(Token = "0x400172E")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private float _highlightMinMultiplier;

    [Token(Token = "0x400172F")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _highlightMaxMultiplier;

    [Token(Token = "0x4001730")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private AnimationCurve _highlightIntensityCurve;

    [Token(Token = "0x4001731")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private StencilType _stencilTypeToUse;

    [Token(Token = "0x17000890")]
    public float HighlightMinMultiplier
    {
        [Token(Token = "0x600175E")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x0600175E nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._highlightMinMultiplier;
        }
    }

    [Token(Token = "0x17000891")]
    public float HighlightMaxMultiplier
    {
        [Token(Token = "0x600175F")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x0600175F nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._highlightMaxMultiplier;
        }
    }

    [Token(Token = "0x17000892")]
    public AnimationCurve HighlightIntensityCurve
    {
        [Token(Token = "0x6001760")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06001760 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._highlightIntensityCurve;
        }
    }

    [Token(Token = "0x17000893")]
    public StencilType StencilTypeToUse
    {
        [Token(Token = "0x6001761")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06001761 nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._stencilTypeToUse;
        }
    }

    [Token(Token = "0x6001762")]
    [Address(RVA = "0x4A5F3C0", Offset = "0x4A5DDC0", VA = "0x184A5F3C0")]
    public HighlightSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001762 token=0x6001762 RVA=0x4A5F3C0");
    }
}
