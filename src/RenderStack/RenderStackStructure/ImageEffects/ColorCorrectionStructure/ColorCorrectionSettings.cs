// REIMPLEMENTED GAME SOURCE. Native-backed color grading; prior reviewed leaves retained.
// Evidence: evidence/renderstack-color-grading-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Token(Token = "0x20000B7")]
public struct ColorCorrectionSettings : IEquatable<ColorCorrectionSettings>
{
    [Token(Token = "0x40005B4")]
    public const float MinBrightness = -1f;

    [Token(Token = "0x40005B5")]
    public const float MaxBrightness = 1f;

    [Token(Token = "0x40005B6")]
    public const float MaxContrast = 2f;

    [Token(Token = "0x40005B7")]
    public const float MinGamma = 0.1f;

    [Token(Token = "0x40005B8")]
    public const float MaxGamma = 5f;

    [Token(Token = "0x40005B9")]
    public const float MaxSaturation = 2f;

    [Token(Token = "0x40005BA")]
    public const float MinTemperature = -100f;

    [Token(Token = "0x40005BB")]
    public const float MaxTemperature = 100f;

    [Token(Token = "0x40005BC")]
    public const float MinTint = -100f;

    [Token(Token = "0x40005BD")]
    public const float MaxTint = 100f;

    [Token(Token = "0x40005BE")]
    public const float MinHueShift = -180f;

    [Token(Token = "0x40005BF")]
    public const float MaxHueShift = 180f;

    [Token(Token = "0x40005C0")]
    public const float MinWheel = -1f;

    [Token(Token = "0x40005C1")]
    public const float MaxWheel = 1f;

    [Token(Token = "0x40005C2")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x40005C3")]
    [FieldOffset(Offset = "0x4")]
    public ECorrectionMode Mode;

    [Token(Token = "0x40005C4")]
    [FieldOffset(Offset = "0x8")]
    public Texture2D Lut;

    [Token(Token = "0x40005C5")]
    [FieldOffset(Offset = "0x10")]
    public RgbCurves Curves;

    [Token(Token = "0x40005C6")]
    [FieldOffset(Offset = "0x28")]
    public float Brightness;

    [Token(Token = "0x40005C7")]
    [FieldOffset(Offset = "0x2C")]
    public float Contrast;

    [Token(Token = "0x40005C8")]
    [FieldOffset(Offset = "0x30")]
    public float Gamma;

    [Token(Token = "0x40005C9")]
    [FieldOffset(Offset = "0x34")]
    public float Saturation;

    [Token(Token = "0x40005CA")]
    [FieldOffset(Offset = "0x38")]
    public float Temperature;

    [Token(Token = "0x40005CB")]
    [FieldOffset(Offset = "0x3C")]
    public float Tint;

    [Token(Token = "0x40005CC")]
    [FieldOffset(Offset = "0x40")]
    public float HueShift;

    [Token(Token = "0x40005CD")]
    [FieldOffset(Offset = "0x44")]
    public Color ColorFilter;

    [Token(Token = "0x40005CE")]
    [FieldOffset(Offset = "0x54")]
    public Vector4 Lift;

    [Token(Token = "0x40005CF")]
    [FieldOffset(Offset = "0x64")]
    public Vector4 GammaWheel;

    [Token(Token = "0x40005D0")]
    [FieldOffset(Offset = "0x74")]
    public Vector4 Gain;

    [Token(Token = "0x6000509")]
    [Address(RVA = "0x4AA62D0", Offset = "0x4AA4CD0", VA = "0x184AA62D0", Slot = "4")]
    public bool Equals(ColorCorrectionSettings other)
    {
        // Reimplemented token=0x06000509; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        return Enabled == other.Enabled
            && Mode == other.Mode
            && ReferenceEquals(Lut, other.Lut)
            && Curves.Equals(other.Curves)
            && Brightness.Equals(other.Brightness)
            && Contrast.Equals(other.Contrast)
            && Gamma.Equals(other.Gamma)
            && Saturation.Equals(other.Saturation)
            && Temperature.Equals(other.Temperature)
            && Tint.Equals(other.Tint)
            && HueShift.Equals(other.HueShift)
            && ColorFilter.Equals(other.ColorFilter)
            && Lift.Equals(other.Lift)
            && GammaWheel.Equals(other.GammaWheel)
            && Gain.Equals(other.Gain);
    }

    [Token(Token = "0x600050A")]
    [Address(RVA = "0x4AA6730", Offset = "0x4AA5130", VA = "0x184AA6730")]
    public static void Normalize(ref ColorCorrectionSettings value)
    {
        // Reimplemented token=0x0600050A; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        if (value.Mode == ECorrectionMode.Lut2D && !value.Lut)
        {
            throw new InvalidOperationException("Color correction LUT is missing");
        }
        value.Brightness = Mathf.Clamp(value.Brightness, MinBrightness, MaxBrightness);
        value.Contrast = Mathf.Clamp(value.Contrast, 0f, MaxContrast);
        value.Gamma = Mathf.Clamp(value.Gamma, MinGamma, MaxGamma);
        value.Saturation = Mathf.Clamp(value.Saturation, 0f, MaxSaturation);
        value.Temperature = Mathf.Clamp(value.Temperature, MinTemperature, MaxTemperature);
        value.Tint = Mathf.Clamp(value.Tint, MinTint, MaxTint);
        value.HueShift = Mathf.Clamp(value.HueShift, MinHueShift, MaxHueShift);
        value.Lift = ClampWheel(value.Lift);
        value.GammaWheel = ClampWheel(value.GammaWheel);
        value.Gain = ClampWheel(value.Gain);
    }

    [Token(Token = "0x600050B")]
    [Address(RVA = "0x4AA6AF0", Offset = "0x4AA54F0", VA = "0x184AA6AF0")]
    private static Vector4 ClampWheel(Vector4 value)
    {
        // Reimplemented token=0x0600050B; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        return new Vector4(
            Mathf.Clamp(value.x, MinWheel, MaxWheel),
            Mathf.Clamp(value.y, MinWheel, MaxWheel),
            Mathf.Clamp(value.z, MinWheel, MaxWheel),
            Mathf.Clamp(value.w, MinWheel, MaxWheel)
        );
    }
}
