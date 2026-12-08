// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.VignetteStructure;

[Token(Token = "0x2000031")]
public struct VignetteSettings : IEquatable<VignetteSettings>
{
    [Token(Token = "0x4000110")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000111")]
    [FieldOffset(Offset = "0x4")]
    public float Intensity;

    [Token(Token = "0x4000112")]
    [FieldOffset(Offset = "0x8")]
    public float InnerRadius;

    [Token(Token = "0x4000113")]
    [FieldOffset(Offset = "0xC")]
    public float OuterRadius;

    [Token(Token = "0x4000114")]
    [FieldOffset(Offset = "0x10")]
    public Color Color;

    [Token(Token = "0x6000103")]
    [Address(RVA = "0x49FF060", Offset = "0x49FDA60", VA = "0x1849FF060", Slot = "4")]
    public bool Equals(VignetteSettings other)
    {
        // Reimplemented token=0x06000103; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return Enabled == other.Enabled
            && Intensity.Equals(other.Intensity)
            && InnerRadius.Equals(other.InnerRadius)
            && OuterRadius.Equals(other.OuterRadius)
            && Color.Equals(other.Color);
    }

    [Token(Token = "0x6000104")]
    [Address(RVA = "0x49FF140", Offset = "0x49FDB40", VA = "0x1849FF140")]
    public VignetteSettings(bool enabled, float intensity, float innerRadius, float outerRadius, Color color)
    {
        // Reimplemented token=0x06000104; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        Enabled = enabled;
        Intensity = intensity;
        InnerRadius = innerRadius;
        OuterRadius = outerRadius;
        Color = color;
    }

    [Token(Token = "0x6000105")]
    [Address(RVA = "0x49FF170", Offset = "0x49FDB70", VA = "0x1849FF170")]
    public static void Normalize(ref VignetteSettings value)
    {
        // Reimplemented token=0x06000105; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        value.Intensity = Mathf.Max(0f, value.Intensity);
        if (value.InnerRadius > value.OuterRadius)
        {
            float radius = Mathf.Clamp01((value.InnerRadius + value.OuterRadius) * 0.5f);
            value.InnerRadius = radius;
            value.OuterRadius = radius;
        }
        else
        {
            value.InnerRadius = Mathf.Clamp01(value.InnerRadius);
            value.OuterRadius = Mathf.Clamp01(value.OuterRadius);
        }
        value.Color.r = Mathf.Clamp01(value.Color.r);
        value.Color.g = Mathf.Clamp01(value.Color.g);
        value.Color.b = Mathf.Clamp01(value.Color.b);
        value.Color.a = 1f;
    }
}
