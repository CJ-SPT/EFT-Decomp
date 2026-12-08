// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ChromaticAberrationStructure;

[Token(Token = "0x20000BE")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Chromatic Aberration Main")]
public class ChromaticAberrationMainProfile : ImageEffectProfile<ChromaticAberrationMain>
{
    [Token(Token = "0x40005E0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40005E1")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 0.03f)]
    private float _shift = 0.01f;

    [Token(Token = "0x40005E2")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _width = 0.01f;

    [Token(Token = "0x40005E3")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(1f, 6f)]
    private int _aniso = 3;

    [Token(Token = "0x40005E4")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool _simple;

    [Token(Token = "0x1700023D")]
    public Shader Shader
    {
        [Token(Token = "0x600052E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600052E nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700023E")]
    public int Aniso
    {
        [Token(Token = "0x600052F")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x0600052F nativeRVA=0x871A70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._aniso;
        }
    }

    [Token(Token = "0x1700023F")]
    public bool Simple
    {
        [Token(Token = "0x6000530")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
        get
        {
            // Reimplemented token=0x06000530 nativeRVA=0xBD7B00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._simple;
        }
    }

    [Token(Token = "0x17000240")]
    public float Shift
    {
        [Token(Token = "0x6000531")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06000531 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shift;
        }
    }

    [Token(Token = "0x17000241")]
    public float Width
    {
        [Token(Token = "0x6000532")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000532 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._width;
        }
    }

    [Token(Token = "0x6000533")]
    [Address(RVA = "0x4AA8280", Offset = "0x4AA6C80", VA = "0x184AA8280", Slot = "6")]
    protected override ChromaticAberrationMain CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000533; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return new ChromaticAberrationMain(this);
    }

    [Token(Token = "0x6000534")]
    [Address(RVA = "0x4AA82E0", Offset = "0x4AA6CE0", VA = "0x184AA82E0")]
    public ChromaticAberrationMainProfile()
    {
        // Reimplemented token=0x06000534; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
    }
}
