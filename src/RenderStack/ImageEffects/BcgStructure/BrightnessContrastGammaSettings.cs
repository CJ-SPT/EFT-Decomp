// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ImageEffects.BcgStructure;

[Token(Token = "0x2000010")]
public struct BrightnessContrastGammaSettings : IEquatable<BrightnessContrastGammaSettings>
{
    [Token(Token = "0x4000033")]
    public const float MinBrightness = -100f;

    [Token(Token = "0x4000034")]
    public const float MaxBrightness = 100f;

    [Token(Token = "0x4000035")]
    public const float MinContrast = -100f;

    [Token(Token = "0x4000036")]
    public const float MaxContrast = 100f;

    [Token(Token = "0x4000037")]
    public const float MinGamma = 0.1f;

    [Token(Token = "0x4000038")]
    public const float MaxGamma = 9.9f;

    [Token(Token = "0x4000039")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x400003A")]
    [FieldOffset(Offset = "0x4")]
    public float Brightness;

    [Token(Token = "0x400003B")]
    [FieldOffset(Offset = "0x8")]
    public float Contrast;

    [Token(Token = "0x400003C")]
    [FieldOffset(Offset = "0xC")]
    public float Gamma;

    [Token(Token = "0x6000039")]
    [Address(RVA = "0x49F0740", Offset = "0x49EF140", VA = "0x1849F0740", Slot = "4")]
    public bool Equals(BrightnessContrastGammaSettings other)
    {
        // Reimplemented token=0x06000039; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        return Enabled == other.Enabled
            && Brightness.Equals(other.Brightness)
            && Contrast.Equals(other.Contrast)
            && Gamma.Equals(other.Gamma);
    }

    [Token(Token = "0x600003A")]
    [Address(RVA = "0x49F07E0", Offset = "0x49EF1E0", VA = "0x1849F07E0")]
    public static void Normalize(ref BrightnessContrastGammaSettings value)
    {
        // Reimplemented token=0x0600003A; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        value.Brightness = Mathf.Clamp(value.Brightness, MinBrightness, MaxBrightness);
        value.Contrast = Mathf.Clamp(value.Contrast, MinContrast, MaxContrast);
        value.Gamma = Mathf.Clamp(value.Gamma, MinGamma, MaxGamma);
    }
}
