// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.HighlightStructure;

[Token(Token = "0x20001DA")]
[CreateAssetMenu(menuName = "RenderStack/Features/Highlight")]
public class HighlightProfile : FeatureProfile<Highlight>
{
    [Token(Token = "0x4000E27")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _overlay;

    [Token(Token = "0x4000E28")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private Color _color;

    [Token(Token = "0x4000E29")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Min(0.01f)]
    private float _lineWidth;

    [Token(Token = "0x4000E2A")]
    [FieldOffset(Offset = "0x38")]
    [Space]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000E2B")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x1700059B")]
    public bool Overlay
    {
        [Token(Token = "0x6000D56")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06000D56 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlay;
        }
    }

    [Token(Token = "0x1700059C")]
    public float LineWidth
    {
        [Token(Token = "0x6000D57")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000D57 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lineWidth;
        }
    }

    [Token(Token = "0x1700059D")]
    public Color Color
    {
        [Token(Token = "0x6000D58")]
        [Address(RVA = "0x121F870", Offset = "0x121E270", VA = "0x18121F870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D58 token=0x6000D58 RVA=0x121F870"); }
    }

    [Token(Token = "0x1700059E")]
    public Shader Shader
    {
        [Token(Token = "0x6000D59")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000D59 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700059F")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6000D5A")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000D5A nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x6000D5B")]
    [Address(RVA = "0x4B2D0F0", Offset = "0x4B2BAF0", VA = "0x184B2D0F0", Slot = "5")]
    protected override Highlight CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D5B token=0x6000D5B RVA=0x4B2D0F0");
    }

    [Token(Token = "0x6000D5C")]
    [Address(RVA = "0x4B2D150", Offset = "0x4B2BB50", VA = "0x184B2D150")]
    public HighlightProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D5C token=0x6000D5C RVA=0x4B2D150");
    }
}
