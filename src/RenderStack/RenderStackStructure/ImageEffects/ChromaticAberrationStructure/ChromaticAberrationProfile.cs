// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ChromaticAberrationStructure;

[Token(Token = "0x20000C0")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Chromatic Aberration")]
public class ChromaticAberrationProfile : ImageEffectProfile<ChromaticAberration>
{
    [Token(Token = "0x40005E9")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40005EA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 0.03f)]
    private float _shift = 0.01f;

    [Token(Token = "0x40005EB")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(1f, 6f)]
    private int _aniso = 3;

    [Token(Token = "0x40005EC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _simple;

    [Token(Token = "0x17000242")]
    public Shader Shader
    {
        [Token(Token = "0x6000537")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000537 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000243")]
    public int Aniso
    {
        [Token(Token = "0x6000538")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        get
        {
            // Reimplemented token=0x06000538 nativeRVA=0x70EAD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._aniso;
        }
    }

    [Token(Token = "0x17000244")]
    public bool Simple
    {
        [Token(Token = "0x6000539")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get
        {
            // Reimplemented token=0x06000539 nativeRVA=0x73CB70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._simple;
        }
    }

    [Token(Token = "0x17000245")]
    public float Shift
    {
        [Token(Token = "0x600053A")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x0600053A nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shift;
        }
    }

    [Token(Token = "0x600053B")]
    [Address(RVA = "0x4AA83B0", Offset = "0x4AA6DB0", VA = "0x184AA83B0", Slot = "6")]
    protected override ChromaticAberration CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x0600053B; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return new ChromaticAberration(context, this);
    }

    [Token(Token = "0x600053C")]
    [Address(RVA = "0x4AA8420", Offset = "0x4AA6E20", VA = "0x184AA8420")]
    public ChromaticAberrationProfile()
    {
        // Reimplemented token=0x0600053C; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
    }
}
