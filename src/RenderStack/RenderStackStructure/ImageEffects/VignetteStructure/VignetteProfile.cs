// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.VignetteStructure;

[Token(Token = "0x2000030")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Vignette")]
public class VignetteProfile : ImageEffectProfile<Vignette>
{
    [Token(Token = "0x400010B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400010C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _start;

    [Token(Token = "0x400010D")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _end;

    [Token(Token = "0x400010E")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _strength;

    [Token(Token = "0x400010F")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Color _color;

    [Token(Token = "0x17000064")]
    public Shader Shader
    {
        [Token(Token = "0x60000FC")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060000FC nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000065")]
    public float Start
    {
        [Token(Token = "0x60000FD")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060000FD nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._start;
        }
    }

    [Token(Token = "0x17000066")]
    public float End
    {
        [Token(Token = "0x60000FE")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060000FE nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._end;
        }
    }

    [Token(Token = "0x17000067")]
    public float Strength
    {
        [Token(Token = "0x60000FF")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060000FF nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strength;
        }
    }

    [Token(Token = "0x17000068")]
    public Color Color
    {
        [Token(Token = "0x6000100")]
        [Address(RVA = "0x3E9A000", Offset = "0x3E98A00", VA = "0x183E9A000")]
        get
        {
            // Reimplemented token=0x06000100; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _color;
        }
    }

    [Token(Token = "0x6000101")]
    [Address(RVA = "0x49FEFB0", Offset = "0x49FD9B0", VA = "0x1849FEFB0", Slot = "6")]
    protected override Vignette CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000101; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return new Vignette(context, this);
    }

    [Token(Token = "0x6000102")]
    [Address(RVA = "0x49FF020", Offset = "0x49FDA20", VA = "0x1849FF020")]
    public VignetteProfile()
    {
        // Reimplemented token=0x06000102; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
    }
}
