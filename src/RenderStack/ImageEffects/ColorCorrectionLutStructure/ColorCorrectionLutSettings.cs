// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ImageEffects.ColorCorrectionLutStructure;

[Token(Token = "0x2000008")]
public struct ColorCorrectionLutSettings : IEquatable<ColorCorrectionLutSettings>
{
    [Token(Token = "0x400000F")]
    public const float GammaExponentMin = 0f;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x4")]
    public float GammaExponent;

    [Token(Token = "0x4000012")]
    [FieldOffset(Offset = "0x8")]
    public float LutAmount;

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x49EE5B0", Offset = "0x49ECFB0", VA = "0x1849EE5B0", Slot = "4")]
    public bool Equals(ColorCorrectionLutSettings other)
    {
        // Reimplemented token=0x06000013; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        return Enabled == other.Enabled && GammaExponent.Equals(other.GammaExponent) && LutAmount.Equals(other.LutAmount);
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x49EE620", Offset = "0x49ED020", VA = "0x1849EE620")]
    public static void Normalize(ref ColorCorrectionLutSettings value)
    {
        // Reimplemented token=0x06000014; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        value.GammaExponent = Mathf.Max(value.GammaExponent, GammaExponentMin);
        value.LutAmount = Mathf.Clamp01(value.LutAmount);
    }
}
