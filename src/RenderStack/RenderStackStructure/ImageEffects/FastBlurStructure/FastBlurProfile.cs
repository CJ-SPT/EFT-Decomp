// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FastBlurStructure;

[Token(Token = "0x2000090")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Fast Blur")]
public class FastBlurProfile : ImageEffectProfile<FastBlur>
{
    [Token(Token = "0x4000450")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _value;

    [Token(Token = "0x4000451")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4000452")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Dimensions _upsampleTexDimension = Dimensions._512;

    [Token(Token = "0x4000453")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Dimensions _downsampleTexDimension = Dimensions._256;

    [Token(Token = "0x4000454")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(1f, 8f)]
    private int _blurCount = 4;

    [Token(Token = "0x4000455")]
    [FieldOffset(Offset = "0x44")]
    [Header("Hit")]
    [SerializeField]
    private float _hitTime = 0.5f;

    [Token(Token = "0x4000456")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AnimationCurve _hitCurve;

    [Token(Token = "0x4000457")]
    [FieldOffset(Offset = "0x50")]
    [Header("Death")]
    [SerializeField]
    private float _deathTime = 1.5f;

    [Token(Token = "0x4000458")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AnimationCurve _deathCurve;

    [Token(Token = "0x17000198")]
    public float Value
    {
        [Token(Token = "0x60003BB")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x060003BB nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000199")]
    public Material Material
    {
        [Token(Token = "0x60003BC")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060003BC nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x1700019A")]
    public Dimensions UpsampleTexDimension
    {
        [Token(Token = "0x60003BD")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x060003BD nativeRVA=0x871A70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._upsampleTexDimension;
        }
    }

    [Token(Token = "0x1700019B")]
    public Dimensions DownsampleTexDimension
    {
        [Token(Token = "0x60003BE")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get
        {
            // Reimplemented token=0x060003BE nativeRVA=0x871A80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsampleTexDimension;
        }
    }

    [Token(Token = "0x1700019C")]
    public int BlurCount
    {
        [Token(Token = "0x60003BF")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x060003BF nativeRVA=0x759E00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurCount;
        }
    }

    [Token(Token = "0x1700019D")]
    public float HitTime
    {
        [Token(Token = "0x60003C0")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x060003C0 nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hitTime;
        }
    }

    [Token(Token = "0x1700019E")]
    public AnimationCurve HitCurve
    {
        [Token(Token = "0x60003C1")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060003C1 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hitCurve;
        }
    }

    [Token(Token = "0x1700019F")]
    public float DeathTime
    {
        [Token(Token = "0x60003C2")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x060003C2 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._deathTime;
        }
    }

    [Token(Token = "0x170001A0")]
    public AnimationCurve DeathCurve
    {
        [Token(Token = "0x60003C3")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060003C3 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._deathCurve;
        }
    }

    [Token(Token = "0x60003C4")]
    [Address(RVA = "0x4A23590", Offset = "0x4A21F90", VA = "0x184A23590", Slot = "6")]
    protected override FastBlur CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060003C4; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        return new FastBlur(this);
    }

    [Token(Token = "0x60003C5")]
    [Address(RVA = "0x4A23720", Offset = "0x4A22120", VA = "0x184A23720")]
    public FastBlurProfile()
    {
        // Reimplemented token=0x060003C5; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
    }
}
