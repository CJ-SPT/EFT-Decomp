// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DesaturateStructure;

[Token(Token = "0x200009F")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Desaturate")]
public class DesaturateProfile : ImageEffectProfile<Desaturate>
{
    [Token(Token = "0x40004DC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40004DD")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture _textureRamp;

    [Token(Token = "0x40004DE")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _rampOffsetR;

    [Token(Token = "0x40004DF")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _rampOffsetG;

    [Token(Token = "0x40004E0")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _rampOffsetB;

    [Token(Token = "0x40004E1")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _weatherDesaturate;

    [Token(Token = "0x40004E2")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _healthDesaturate;

    [Token(Token = "0x40004E3")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _maskDesaturate;

    [Token(Token = "0x40004E4")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Vector2 _minMaxRadius;

    [Token(Token = "0x40004E5")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _radius;

    [Token(Token = "0x40004E6")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _radiusFalloff;

    [Token(Token = "0x170001E3")]
    public Shader Shader
    {
        [Token(Token = "0x6000459")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000459 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170001E4")]
    public Texture TextureRamp
    {
        [Token(Token = "0x600045A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600045A nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._textureRamp;
        }
    }

    [Token(Token = "0x170001E5")]
    public float RampOffsetR
    {
        [Token(Token = "0x600045B")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x0600045B nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rampOffsetR;
        }
    }

    [Token(Token = "0x170001E6")]
    public float RampOffsetG
    {
        [Token(Token = "0x600045C")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x0600045C nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rampOffsetG;
        }
    }

    [Token(Token = "0x170001E7")]
    public float RampOffsetB
    {
        [Token(Token = "0x600045D")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x0600045D nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rampOffsetB;
        }
    }

    [Token(Token = "0x170001E8")]
    public float WeatherDesaturate
    {
        [Token(Token = "0x600045E")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x0600045E nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._weatherDesaturate;
        }
    }

    [Token(Token = "0x170001E9")]
    public float HealthDesaturate
    {
        [Token(Token = "0x600045F")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x0600045F nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._healthDesaturate;
        }
    }

    [Token(Token = "0x170001EA")]
    public float MaskDesaturate
    {
        [Token(Token = "0x6000460")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06000460 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maskDesaturate;
        }
    }

    [Token(Token = "0x170001EB")]
    public Vector2 MinMaxRadius
    {
        [Token(Token = "0x6000461")]
        [Address(RVA = "0xEE3F90", Offset = "0xEE2990", VA = "0x180EE3F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000461 token=0x6000461 RVA=0xEE3F90"); }
    }

    [Token(Token = "0x170001EC")]
    public float Radius
    {
        [Token(Token = "0x6000462")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06000462 nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radius;
        }
    }

    [Token(Token = "0x170001ED")]
    public float RadiusFalloff
    {
        [Token(Token = "0x6000463")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06000463 nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radiusFalloff;
        }
    }

    [Token(Token = "0x6000464")]
    [Address(RVA = "0x4A98CE0", Offset = "0x4A976E0", VA = "0x184A98CE0", Slot = "6")]
    protected override Desaturate CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000464 token=0x6000464 RVA=0x4A98CE0");
    }

    [Token(Token = "0x6000465")]
    [Address(RVA = "0x4A98D50", Offset = "0x4A97750", VA = "0x184A98D50")]
    public DesaturateProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000465 token=0x6000465 RVA=0x4A98D50");
    }
}
