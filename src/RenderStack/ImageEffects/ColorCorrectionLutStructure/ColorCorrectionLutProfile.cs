// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace ImageEffects.ColorCorrectionLutStructure;

[Token(Token = "0x2000007")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Color Correction LUT")]
public class ColorCorrectionLutProfile : ImageEffectProfile<ColorCorrectionLut>
{
    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture2D _twoDLookupTex;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _lutLerpAmount = 0.6f;

    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Min(0f)]
    private float _gammaCorrection = 0.6f;

    [Token(Token = "0x17000003")]
    public Shader Shader
    {
        [Token(Token = "0x600000D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600000D nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000004")]
    public Texture2D TwoDLookupTex
    {
        [Token(Token = "0x600000E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600000E nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._twoDLookupTex;
        }
    }

    [Token(Token = "0x17000005")]
    public float LutLerpAmount
    {
        [Token(Token = "0x600000F")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x0600000F nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lutLerpAmount;
        }
    }

    [Token(Token = "0x17000006")]
    public float GammaCorrection
    {
        [Token(Token = "0x6000010")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000010 nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gammaCorrection;
        }
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x49EE500", Offset = "0x49ECF00", VA = "0x1849EE500", Slot = "6")]
    protected override ColorCorrectionLut CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000011; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        return new ColorCorrectionLut(this);
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x49EE560", Offset = "0x49ECF60", VA = "0x1849EE560")]
    public ColorCorrectionLutProfile()
    {
        // Reimplemented token=0x06000012; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
    }
}
