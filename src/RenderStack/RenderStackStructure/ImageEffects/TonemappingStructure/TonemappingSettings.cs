// NATIVE-BACKED GAME SOURCE. Tone-mapping and curve behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-tone-mapping-recovery.json; evidence/renderstack-tone-mapping-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TonemappingStructure;

[Token(Token = "0x200004C")]
public struct TonemappingSettings : IEquatable<TonemappingSettings>
{
    [Token(Token = "0x4000209")]
    public const float MinShadowPivot = 0.001f;

    [Token(Token = "0x400020A")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x400020B")]
    [FieldOffset(Offset = "0x4")]
    public float ShadowPivot;

    [Token(Token = "0x400020C")]
    [FieldOffset(Offset = "0x8")]
    public float ShadowContrast;

    [Token(Token = "0x400020D")]
    [FieldOffset(Offset = "0xC")]
    public float ShadowBalance;

    [Token(Token = "0x600019C")]
    [Address(RVA = "0x49F0740", Offset = "0x49EF140", VA = "0x1849F0740", Slot = "4")]
    public bool Equals(TonemappingSettings other)
    {
        // Reimplemented token=0x0600019C; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        return Enabled == other.Enabled
            && ShadowPivot.Equals(other.ShadowPivot)
            && ShadowContrast.Equals(other.ShadowContrast)
            && ShadowBalance.Equals(other.ShadowBalance);
    }

    [Token(Token = "0x600019D")]
    [Address(RVA = "0x4A0B620", Offset = "0x4A0A020", VA = "0x184A0B620")]
    public static void Normalize(ref TonemappingSettings value)
    {
        // Reimplemented token=0x0600019D; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        value.ShadowPivot = Mathf.Clamp(value.ShadowPivot, MinShadowPivot, 1f);
        value.ShadowContrast = Mathf.Max(0f, value.ShadowContrast);
        value.ShadowBalance = Mathf.Clamp01(value.ShadowBalance);
    }
}
