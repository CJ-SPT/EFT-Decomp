// NATIVE-BACKED GAME SOURCE. Ultimate Bloom; original reviewed leaves retained.
// Evidence: evidence/renderstack-ultimate-bloom-recovery.json; evidence/renderstack-ultimate-bloom-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.UltimateBloomStructure;

[Token(Token = "0x200003F")]
public struct UltimateBloomSettings : IEquatable<UltimateBloomSettings>
{
    [Token(Token = "0x40001AE")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x40001AF")]
    [FieldOffset(Offset = "0x4")]
    public float Intensity;

    [Token(Token = "0x40001B0")]
    [FieldOffset(Offset = "0x8")]
    public float Threshold;

    [Token(Token = "0x40001B1")]
    [FieldOffset(Offset = "0xC")]
    public Color Tint;

    [Token(Token = "0x40001B2")]
    [FieldOffset(Offset = "0x1C")]
    public bool AnamorphicEnabled;

    [Token(Token = "0x40001B3")]
    [FieldOffset(Offset = "0x20")]
    public float AnamorphicIntensity;

    [Token(Token = "0x40001B4")]
    [FieldOffset(Offset = "0x24")]
    public AnamorphicDirection Direction;

    [Token(Token = "0x40001B5")]
    [FieldOffset(Offset = "0x28")]
    public float Stretch;

    [Token(Token = "0x40001B6")]
    [FieldOffset(Offset = "0x2C")]
    public float DirtIntensity;

    [Token(Token = "0x40001B7")]
    [FieldOffset(Offset = "0x30")]
    public float DirtLightIntensity;

    [Token(Token = "0x600015E")]
    [Address(RVA = "0x4A05E00", Offset = "0x4A04800", VA = "0x184A05E00", Slot = "4")]
    public bool Equals(UltimateBloomSettings other)
    {
        // Reimplemented token=0x0600015E; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        return Enabled == other.Enabled
            && Intensity.Equals(other.Intensity)
            && Threshold.Equals(other.Threshold)
            && Tint.Equals(other.Tint)
            && AnamorphicEnabled == other.AnamorphicEnabled
            && AnamorphicIntensity.Equals(other.AnamorphicIntensity)
            && Direction == other.Direction
            && Stretch.Equals(other.Stretch)
            && DirtIntensity.Equals(other.DirtIntensity)
            && DirtLightIntensity.Equals(other.DirtLightIntensity);
    }

    [Token(Token = "0x600015F")]
    [Address(RVA = "0x4A06030", Offset = "0x4A04A30", VA = "0x184A06030")]
    public static void Normalize(ref UltimateBloomSettings value)
    {
        // Reimplemented token=0x0600015F; native variants in evidence/renderstack-ultimate-bloom-native.json.
        // Evidence: evidence/renderstack-ultimate-bloom-recovery.json.
        value.Intensity = Mathf.Max(0f, value.Intensity);
        value.Threshold = Mathf.Max(0f, value.Threshold);
        value.Tint.r = Mathf.Max(0f, value.Tint.r);
        value.Tint.g = Mathf.Max(0f, value.Tint.g);
        value.Tint.b = Mathf.Max(0f, value.Tint.b);
        value.Tint.a = 1f;
        value.AnamorphicIntensity = Mathf.Max(0f, value.AnamorphicIntensity);
        value.Stretch = Mathf.Max(0f, value.Stretch);
        value.DirtIntensity = Mathf.Max(value.DirtIntensity, 0f);
        value.DirtLightIntensity = Mathf.Max(value.DirtLightIntensity, 0f);
    }
}
