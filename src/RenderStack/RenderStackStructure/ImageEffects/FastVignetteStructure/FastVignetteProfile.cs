// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FastVignetteStructure;

[Token(Token = "0x200008D")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Fast Vignette")]
public class FastVignetteProfile : ImageEffectProfile<FastVignette>
{
    [Token(Token = "0x4000437")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000438")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AnimationCurve _flicker = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Token(Token = "0x4000439")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Vector2 _center = new Vector2(0.5f, 0.5f);

    [Token(Token = "0x400043A")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(-100f, 100f)]
    public float _sharpness = 10f;

    [Token(Token = "0x400043B")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Range(0f, 100f)]
    public float _darkness = 30f;

    [Token(Token = "0x400043C")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    public bool _desaturate;

    [Token(Token = "0x17000191")]
    public Shader Shader
    {
        [Token(Token = "0x60003A8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060003A8 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000192")]
    public AnimationCurve Flicker
    {
        [Token(Token = "0x60003A9")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060003A9 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._flicker;
        }
    }

    [Token(Token = "0x17000193")]
    public Vector2 Center
    {
        [Token(Token = "0x60003AA")]
        [Address(RVA = "0xE83410", Offset = "0xE81E10", VA = "0x180E83410")]
        get
        {
            // Reimplemented token=0x060003AA; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _center;
        }
    }

    [Token(Token = "0x17000194")]
    public float Sharpness
    {
        [Token(Token = "0x60003AB")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x060003AB nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sharpness;
        }
    }

    [Token(Token = "0x17000195")]
    public float Darkness
    {
        [Token(Token = "0x60003AC")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x060003AC nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._darkness;
        }
    }

    [Token(Token = "0x17000196")]
    public bool Desaturate
    {
        [Token(Token = "0x60003AD")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        get
        {
            // Reimplemented token=0x060003AD nativeRVA=0x751BB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._desaturate;
        }
    }

    [Token(Token = "0x60003AE")]
    [Address(RVA = "0x4A22340", Offset = "0x4A20D40", VA = "0x184A22340", Slot = "6")]
    protected override FastVignette CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060003AE; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return new FastVignette(this);
    }

    [Token(Token = "0x60003AF")]
    [Address(RVA = "0x4A22540", Offset = "0x4A20F40", VA = "0x184A22540")]
    public FastVignetteProfile()
    {
        // Reimplemented token=0x060003AF; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
    }
}
