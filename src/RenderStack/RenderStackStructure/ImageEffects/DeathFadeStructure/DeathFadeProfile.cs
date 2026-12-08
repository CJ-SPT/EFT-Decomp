// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DeathFadeStructure;

[Token(Token = "0x20000AA")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Death Fade")]
public class DeathFadeProfile : ImageEffectProfile<DeathFade>
{
    [Token(Token = "0x400055A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _deathFade;

    [Token(Token = "0x400055B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _deathColorFade;

    [Token(Token = "0x400055C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Color _color;

    [Token(Token = "0x400055D")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _closeEyesTime;

    [Token(Token = "0x400055E")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _closeEyesDelay;

    [Token(Token = "0x400055F")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _disableTime;

    [Token(Token = "0x4000560")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AnimationCurve _enableCurve;

    [Token(Token = "0x4000561")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private AnimationCurve _disableCurve;

    [Token(Token = "0x1700020C")]
    public Material DeathFade
    {
        [Token(Token = "0x60004B3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060004B3 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._deathFade;
        }
    }

    [Token(Token = "0x1700020D")]
    public Material DeathColorFade
    {
        [Token(Token = "0x60004B4")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060004B4 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._deathColorFade;
        }
    }

    [Token(Token = "0x1700020E")]
    public Color Color
    {
        [Token(Token = "0x60004B5")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B5 token=0x60004B5 RVA=0xF21D40"); }
    }

    [Token(Token = "0x1700020F")]
    public float CloseEyesTime
    {
        [Token(Token = "0x60004B6")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x060004B6 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._closeEyesTime;
        }
    }

    [Token(Token = "0x17000210")]
    public float CloseEyesDelay
    {
        [Token(Token = "0x60004B7")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x060004B7 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._closeEyesDelay;
        }
    }

    [Token(Token = "0x17000211")]
    public float DisableTime
    {
        [Token(Token = "0x60004B8")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x060004B8 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._disableTime;
        }
    }

    [Token(Token = "0x17000212")]
    public AnimationCurve EnableCurve
    {
        [Token(Token = "0x60004B9")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060004B9 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enableCurve;
        }
    }

    [Token(Token = "0x17000213")]
    public AnimationCurve DisableCurve
    {
        [Token(Token = "0x60004BA")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060004BA nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._disableCurve;
        }
    }

    [Token(Token = "0x60004BB")]
    [Address(RVA = "0x4A9FC10", Offset = "0x4A9E610", VA = "0x184A9FC10", Slot = "6")]
    protected override DeathFade CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004BB token=0x60004BB RVA=0x4A9FC10");
    }

    [Token(Token = "0x60004BC")]
    [Address(RVA = "0x4A9FDF0", Offset = "0x4A9E7F0", VA = "0x184A9FDF0")]
    public DeathFadeProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004BC token=0x60004BC RVA=0x4A9FDF0");
    }
}
