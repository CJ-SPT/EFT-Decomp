// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.SharpenStructure;

[Token(Token = "0x2000054")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Sharpen")]
public class SharpenProfile : ImageEffectProfile<Sharpen>
{
    [Token(Token = "0x400024D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400024E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 5f)]
    private float _strength = 0.6f;

    [Token(Token = "0x400024F")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _clamp = 0.05f;

    [Token(Token = "0x170000C1")]
    public Shader Shader
    {
        [Token(Token = "0x60001D5")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060001D5 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170000C2")]
    public float Strength
    {
        [Token(Token = "0x60001D6")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060001D6 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strength;
        }
    }

    [Token(Token = "0x170000C3")]
    public float Clamp
    {
        [Token(Token = "0x60001D7")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060001D7 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._clamp;
        }
    }

    [Token(Token = "0x60001D8")]
    [Address(RVA = "0x4A0DC60", Offset = "0x4A0C660", VA = "0x184A0DC60", Slot = "6")]
    protected override Sharpen CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060001D8; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return new Sharpen(context, this);
    }

    [Token(Token = "0x60001D9")]
    [Address(RVA = "0x4A0DCD0", Offset = "0x4A0C6D0", VA = "0x184A0DCD0")]
    public SharpenProfile()
    {
        // Reimplemented token=0x060001D9; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
    }
}
