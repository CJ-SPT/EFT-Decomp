// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace ImageEffects.BcgStructure;

[Token(Token = "0x200000F")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Brightness Contrast Gamma")]
public class BrightnessContrastGammaProfile : ImageEffectProfile<BrightnessContrastGamma>
{
    [Token(Token = "0x400002C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400002D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(-100f, 100f)]
    private float _brightness;

    [Token(Token = "0x400002E")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(-100f, 100f)]
    private float _contrast;

    [Token(Token = "0x400002F")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _redCoeff = 0.5f;

    [Token(Token = "0x4000030")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _greenCoeff = 0.5f;

    [Token(Token = "0x4000031")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _blueCoeff = 0.5f;

    [Token(Token = "0x4000032")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Range(0.1f, 9.9f)]
    private float _gamma = 1f;

    [Token(Token = "0x17000011")]
    public Shader Shader
    {
        [Token(Token = "0x6000030")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000030 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000012")]
    public float Brightness
    {
        [Token(Token = "0x6000031")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06000031 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._brightness;
        }
    }

    [Token(Token = "0x17000013")]
    public float Contrast
    {
        [Token(Token = "0x6000032")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000032 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._contrast;
        }
    }

    [Token(Token = "0x17000014")]
    public float RedCoeff
    {
        [Token(Token = "0x6000033")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000033 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._redCoeff;
        }
    }

    [Token(Token = "0x17000015")]
    public float GreenCoeff
    {
        [Token(Token = "0x6000034")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000034 nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._greenCoeff;
        }
    }

    [Token(Token = "0x17000016")]
    public float BlueCoeff
    {
        [Token(Token = "0x6000035")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000035 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blueCoeff;
        }
    }

    [Token(Token = "0x17000017")]
    public float Gamma
    {
        [Token(Token = "0x6000036")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x06000036 nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gamma;
        }
    }

    [Token(Token = "0x6000037")]
    [Address(RVA = "0x49F0670", Offset = "0x49EF070", VA = "0x1849F0670", Slot = "6")]
    protected override BrightnessContrastGamma CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000037; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        return new BrightnessContrastGamma(context, this);
    }

    [Token(Token = "0x6000038")]
    [Address(RVA = "0x49F06E0", Offset = "0x49EF0E0", VA = "0x1849F06E0")]
    public BrightnessContrastGammaProfile()
    {
        // Reimplemented token=0x06000038; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
    }
}
