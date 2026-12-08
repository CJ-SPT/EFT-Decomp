// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.EyeBurnStructure;

[Token(Token = "0x2000096")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Eye Burn")]
public class EyeBurnProfile : ImageEffectProfile<EyeBurn>
{
    [Token(Token = "0x4000479")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    public Material _eyeBurnScreenEffect;

    [Token(Token = "0x400047A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material[] _eyeBurnEffectMaterial;

    [Token(Token = "0x400047B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Material[] _eyeBurnTrailMaterial;

    [Token(Token = "0x400047C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector2 _scaleMinMax;

    [Token(Token = "0x400047D")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _eyeBurnMaxTime;

    [Token(Token = "0x400047E")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _trailSpotEvery;

    [Token(Token = "0x400047F")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _trailSpotShift;

    [Token(Token = "0x4000480")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AnimationCurve _trailDecreaseCurve;

    [Token(Token = "0x4000481")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private int _maxTrailLength;

    [Token(Token = "0x4000482")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private AnimationCurve _scaleCoefCurve;

    [Token(Token = "0x170001AF")]
    public Material EyeBurnScreenEffect
    {
        [Token(Token = "0x60003F0")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060003F0 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._eyeBurnScreenEffect;
        }
    }

    [Token(Token = "0x170001B0")]
    public IReadOnlyList<Material> EyeBurnEffectMaterial
    {
        [Token(Token = "0x60003F1")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F1 token=0x60003F1 RVA=0x78C440"); }
    }

    [Token(Token = "0x170001B1")]
    public IReadOnlyList<Material> EyeBurnTrailMaterial
    {
        [Token(Token = "0x60003F2")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F2 token=0x60003F2 RVA=0x72C150"); }
    }

    [Token(Token = "0x170001B2")]
    public Vector2 ScaleMinMax
    {
        [Token(Token = "0x60003F3")]
        [Address(RVA = "0xE83440", Offset = "0xE81E40", VA = "0x180E83440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F3 token=0x60003F3 RVA=0xE83440"); }
    }

    [Token(Token = "0x170001B3")]
    public float TrailSpotEvery
    {
        [Token(Token = "0x60003F4")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x060003F4 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._trailSpotEvery;
        }
    }

    [Token(Token = "0x170001B4")]
    public float EyeBurnMaxTime
    {
        [Token(Token = "0x60003F5")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x060003F5 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._eyeBurnMaxTime;
        }
    }

    [Token(Token = "0x170001B5")]
    public float TrailSpotShift
    {
        [Token(Token = "0x60003F6")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x060003F6 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._trailSpotShift;
        }
    }

    [Token(Token = "0x170001B6")]
    public AnimationCurve ScaleCoefCurve
    {
        [Token(Token = "0x60003F7")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x060003F7 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scaleCoefCurve;
        }
    }

    [Token(Token = "0x170001B7")]
    public int MaxTrailLength
    {
        [Token(Token = "0x60003F8")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        get
        {
            // Reimplemented token=0x060003F8 nativeRVA=0x73A000.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxTrailLength;
        }
    }

    [Token(Token = "0x170001B8")]
    public AnimationCurve TrailDecreaseCurve
    {
        [Token(Token = "0x60003F9")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060003F9 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._trailDecreaseCurve;
        }
    }

    [Token(Token = "0x60003FA")]
    [Address(RVA = "0x4A26C10", Offset = "0x4A25610", VA = "0x184A26C10", Slot = "6")]
    protected override EyeBurn CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FA token=0x60003FA RVA=0x4A26C10");
    }

    [Token(Token = "0x60003FB")]
    [Address(RVA = "0x4A26DF0", Offset = "0x4A257F0", VA = "0x184A26DF0")]
    public EyeBurnProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FB token=0x60003FB RVA=0x4A26DF0");
    }
}
