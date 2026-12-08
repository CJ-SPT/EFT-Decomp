// NATIVE-BACKED GAME SOURCE. Classic and Fast Bloom; original reviewed leaves retained.
// Evidence: evidence/renderstack-bloom-pair-recovery.json; evidence/renderstack-bloom-pair-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.BloomStructure;

[Token(Token = "0x20000C6")]
public struct BloomSettings : IEquatable<BloomSettings>
{
    [Token(Token = "0x4000608")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000609")]
    [FieldOffset(Offset = "0x4")]
    public float Intensity;

    [Token(Token = "0x400060A")]
    [FieldOffset(Offset = "0x8")]
    public float Threshold;

    [Token(Token = "0x400060B")]
    [FieldOffset(Offset = "0xC")]
    public float Spread;

    [Token(Token = "0x400060C")]
    [FieldOffset(Offset = "0x10")]
    public float ThresholdMax;

    [Token(Token = "0x6000553")]
    [Address(RVA = "0x4AAA0E0", Offset = "0x4AA8AE0", VA = "0x184AAA0E0", Slot = "4")]
    public bool Equals(BloomSettings other)
    {
        // Reimplemented token=0x06000553; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        return Enabled == other.Enabled
            && Intensity.Equals(other.Intensity)
            && Threshold.Equals(other.Threshold)
            && Spread.Equals(other.Spread)
            && ThresholdMax.Equals(other.ThresholdMax);
    }

    [Token(Token = "0x6000554")]
    [Address(RVA = "0x4AAA1C0", Offset = "0x4AA8BC0", VA = "0x184AAA1C0")]
    public static void Normalize(ref BloomSettings value)
    {
        // Reimplemented token=0x06000554; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        value.Intensity = Mathf.Max(0f, value.Intensity);
        value.Threshold = Mathf.Clamp(value.Threshold, 0f, value.ThresholdMax);
        value.Spread = Mathf.Max(0f, value.Spread);
    }
}
