// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using UnityEngine;

namespace ImageEffects.ColorCorrectionCurvesStructure;

[Token(Token = "0x200000C")]
public struct ColorCorrectionCurvesSettings : IEquatable<ColorCorrectionCurvesSettings>
{
    [Token(Token = "0x4000022")]
    public const float MaxSaturation = 2f;

    [Token(Token = "0x4000023")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000024")]
    [FieldOffset(Offset = "0x8")]
    public RgbCurves Curves;

    [Token(Token = "0x4000025")]
    [FieldOffset(Offset = "0x20")]
    public float Saturation;

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x49EFB70", Offset = "0x49EE570", VA = "0x1849EFB70", Slot = "4")]
    public bool Equals(ColorCorrectionCurvesSettings other)
    {
        // Reimplemented token=0x06000027; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        return Enabled == other.Enabled && Curves.Equals(other.Curves) && Saturation.Equals(other.Saturation);
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x49EFBF0", Offset = "0x49EE5F0", VA = "0x1849EFBF0")]
    public static void Normalize(ref ColorCorrectionCurvesSettings value)
    {
        // Reimplemented token=0x06000028; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        value.Saturation = Mathf.Clamp(value.Saturation, 0f, MaxSaturation);
    }
}
