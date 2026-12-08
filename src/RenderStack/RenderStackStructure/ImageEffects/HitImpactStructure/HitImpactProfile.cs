// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.HitImpactStructure;

[Token(Token = "0x2000075")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Hit Impact")]
public class HitImpactProfile : ImageEffectProfile<HitImpact>
{
    [Token(Token = "0x4000373")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000374")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Color _effectColor;

    [Token(Token = "0x4000375")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Min(0f)]
    private float _fadeInTimer;

    [Token(Token = "0x4000376")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Min(0f)]
    private float _fadeOutTimer;

    [Token(Token = "0x4000377")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _chromaticShiftTarget;

    [Token(Token = "0x4000378")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _bloodScreenAmountTarget;

    [Token(Token = "0x4000379")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _bloodScreenAmountInit;

    [Token(Token = "0x400037A")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _effectWidth;

    [Token(Token = "0x400037B")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _shadePower;

    [Token(Token = "0x400037C")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float _feather;

    [Token(Token = "0x400037D")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _radiusPx;

    [Token(Token = "0x400037E")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private float _insectPx;

    [Token(Token = "0x400037F")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _edgeSmoothWidth;

    [Token(Token = "0x1700013F")]
    public Shader Shader
    {
        [Token(Token = "0x60002FC")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060002FC nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000140")]
    public Color EffectColor
    {
        [Token(Token = "0x60002FD")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FD token=0x60002FD RVA=0xCD24C0"); }
    }

    [Token(Token = "0x17000141")]
    public float FadeInTimer
    {
        [Token(Token = "0x60002FE")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x060002FE nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._fadeInTimer;
        }
    }

    [Token(Token = "0x17000142")]
    public float FadeOutTimer
    {
        [Token(Token = "0x60002FF")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x060002FF nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._fadeOutTimer;
        }
    }

    [Token(Token = "0x17000143")]
    public float ChromaticShiftTarget
    {
        [Token(Token = "0x6000300")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06000300 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._chromaticShiftTarget;
        }
    }

    [Token(Token = "0x17000144")]
    public float BloodScreenAmountTarget
    {
        [Token(Token = "0x6000301")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06000301 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloodScreenAmountTarget;
        }
    }

    [Token(Token = "0x17000145")]
    public float BloodScreenAmountInit
    {
        [Token(Token = "0x6000302")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x06000302 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloodScreenAmountInit;
        }
    }

    [Token(Token = "0x17000146")]
    public float EffectWidth
    {
        [Token(Token = "0x6000303")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x06000303 nativeRVA=0x927B30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._effectWidth;
        }
    }

    [Token(Token = "0x17000147")]
    public float ShadePower
    {
        [Token(Token = "0x6000304")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06000304 nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadePower;
        }
    }

    [Token(Token = "0x17000148")]
    public float Feather
    {
        [Token(Token = "0x6000305")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06000305 nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._feather;
        }
    }

    [Token(Token = "0x17000149")]
    public float RadiusPx
    {
        [Token(Token = "0x6000306")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06000306 nativeRVA=0xBE6AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radiusPx;
        }
    }

    [Token(Token = "0x1700014A")]
    public float InsectPx
    {
        [Token(Token = "0x6000307")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x06000307 nativeRVA=0x78D420.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._insectPx;
        }
    }

    [Token(Token = "0x1700014B")]
    public float EdgeSmoothWidth
    {
        [Token(Token = "0x6000308")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x06000308 nativeRVA=0xBE6AB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._edgeSmoothWidth;
        }
    }

    [Token(Token = "0x6000309")]
    [Address(RVA = "0x4A1A8C0", Offset = "0x4A192C0", VA = "0x184A1A8C0", Slot = "6")]
    protected override HitImpact CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000309 token=0x6000309 RVA=0x4A1A8C0");
    }

    [Token(Token = "0x600030A")]
    [Address(RVA = "0x4A1AA40", Offset = "0x4A19440", VA = "0x184A1AA40")]
    public HitImpactProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030A token=0x600030A RVA=0x4A1AA40");
    }
}
