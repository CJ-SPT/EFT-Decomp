// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ChromaticAberrationStructure;

[Token(Token = "0x20000C1")]
public struct ChromaticAberrationSettings : IEquatable<ChromaticAberrationSettings>
{
    [Token(Token = "0x40005ED")]
    public const float MaxShift = 0.03f;

    [Token(Token = "0x40005EE")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x40005EF")]
    [FieldOffset(Offset = "0x4")]
    public float Shift;

    [Token(Token = "0x600053D")]
    [Address(RVA = "0x4A17A30", Offset = "0x4A16430", VA = "0x184A17A30", Slot = "4")]
    public bool Equals(ChromaticAberrationSettings other)
    {
        // Reimplemented token=0x0600053D; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return Enabled == other.Enabled && Shift.Equals(other.Shift);
    }

    [Token(Token = "0x600053E")]
    [Address(RVA = "0x4AA8470", Offset = "0x4AA6E70", VA = "0x184AA8470")]
    public static void Normalize(ref ChromaticAberrationSettings value)
    {
        // Reimplemented token=0x0600053E; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        value.Shift = Mathf.Clamp(value.Shift, 0f, MaxShift);
    }
}
