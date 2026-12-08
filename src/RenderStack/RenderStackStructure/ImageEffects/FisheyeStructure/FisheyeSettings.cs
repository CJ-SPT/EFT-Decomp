// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FisheyeStructure;

[Token(Token = "0x2000087")]
public struct FisheyeSettings : IEquatable<FisheyeSettings>
{
    [Token(Token = "0x400041D")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x400041E")]
    [FieldOffset(Offset = "0x4")]
    public float Intensity;

    [Token(Token = "0x400041F")]
    [FieldOffset(Offset = "0x8")]
    public float StrengthX;

    [Token(Token = "0x4000420")]
    [FieldOffset(Offset = "0xC")]
    public float StrengthY;

    [Token(Token = "0x6000388")]
    [Address(RVA = "0x49F0740", Offset = "0x49EF140", VA = "0x1849F0740", Slot = "4")]
    public bool Equals(FisheyeSettings other)
    {
        // Reimplemented token=0x06000388; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        return Enabled == other.Enabled
            && Intensity.Equals(other.Intensity)
            && StrengthX.Equals(other.StrengthX)
            && StrengthY.Equals(other.StrengthY);
    }

    [Token(Token = "0x6000389")]
    [Address(RVA = "0x4A21280", Offset = "0x4A1FC80", VA = "0x184A21280")]
    public static void Normalize(ref FisheyeSettings value)
    {
        // Reimplemented token=0x06000389; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        value.Intensity = Mathf.Clamp01(value.Intensity);
        value.StrengthX = Mathf.Max(0f, value.StrengthX);
        value.StrengthY = Mathf.Max(0f, value.StrengthY);
    }
}
