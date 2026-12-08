// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace ImageEffects.ColorCorrectionCurvesStructure;

[Token(Token = "0x200000B")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Color Correction Curves")]
public class ColorCorrectionCurvesProfile : ImageEffectProfile<ColorCorrectionCurves>
{
    [Token(Token = "0x400001D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AnimationCurve _redChannel;

    [Token(Token = "0x400001E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AnimationCurve _greenChannel;

    [Token(Token = "0x400001F")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _blueChannel;

    [Token(Token = "0x4000020")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _saturation = 1f;

    [Token(Token = "0x4000021")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Shader _simpleColorCorrectionCurvesShader;

    [Token(Token = "0x1700000A")]
    public AnimationCurve RedChannel
    {
        [Token(Token = "0x6000020")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000020 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._redChannel;
        }
    }

    [Token(Token = "0x1700000B")]
    public AnimationCurve GreenChannel
    {
        [Token(Token = "0x6000021")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000021 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._greenChannel;
        }
    }

    [Token(Token = "0x1700000C")]
    public AnimationCurve BlueChannel
    {
        [Token(Token = "0x6000022")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000022 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blueChannel;
        }
    }

    [Token(Token = "0x1700000D")]
    public float Saturation
    {
        [Token(Token = "0x6000023")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000023 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._saturation;
        }
    }

    [Token(Token = "0x1700000E")]
    public Shader SimpleColorCorrectionCurvesShader
    {
        [Token(Token = "0x6000024")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000024 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._simpleColorCorrectionCurvesShader;
        }
    }

    [Token(Token = "0x6000025")]
    [Address(RVA = "0x49EFAB0", Offset = "0x49EE4B0", VA = "0x1849EFAB0", Slot = "6")]
    protected override ColorCorrectionCurves CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000025; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        return new ColorCorrectionCurves(context, this);
    }

    [Token(Token = "0x6000026")]
    [Address(RVA = "0x49EFB20", Offset = "0x49EE520", VA = "0x1849EFB20")]
    public ColorCorrectionCurvesProfile()
    {
        // Reimplemented token=0x06000026; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
    }
}
