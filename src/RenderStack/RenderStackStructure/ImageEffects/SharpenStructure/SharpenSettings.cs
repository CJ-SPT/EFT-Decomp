// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.SharpenStructure;

[Token(Token = "0x2000055")]
public struct SharpenSettings : IEquatable<SharpenSettings>
{
    [Token(Token = "0x4000250")]
    public const float MaxStrength = 5f;

    [Token(Token = "0x4000251")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000252")]
    [FieldOffset(Offset = "0x4")]
    public float Strength;

    [Token(Token = "0x4000253")]
    [FieldOffset(Offset = "0x8")]
    public float Clamp;

    [Token(Token = "0x60001DA")]
    [Address(RVA = "0x49EE5B0", Offset = "0x49ECFB0", VA = "0x1849EE5B0", Slot = "4")]
    public bool Equals(SharpenSettings other)
    {
        // Reimplemented token=0x060001DA; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return Enabled == other.Enabled && Strength.Equals(other.Strength) && Clamp.Equals(other.Clamp);
    }

    [Token(Token = "0x60001DB")]
    [Address(RVA = "0x4A0DD20", Offset = "0x4A0C720", VA = "0x184A0DD20")]
    public SharpenSettings(bool enabled, float strength, float clamp)
    {
        // Reimplemented token=0x060001DB; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        Enabled = enabled;
        Strength = strength;
        Clamp = clamp;
    }

    [Token(Token = "0x60001DC")]
    [Address(RVA = "0x4A0DD30", Offset = "0x4A0C730", VA = "0x184A0DD30")]
    public static void Normalize(ref SharpenSettings value)
    {
        // Reimplemented token=0x060001DC; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        value.Strength = Mathf.Clamp(value.Strength, 0f, MaxStrength);
        value.Clamp = Mathf.Clamp01(value.Clamp);
    }
}
