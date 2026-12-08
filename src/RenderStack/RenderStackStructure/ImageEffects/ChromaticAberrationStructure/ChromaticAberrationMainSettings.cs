// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ChromaticAberrationStructure;

[Token(Token = "0x20000BF")]
public struct ChromaticAberrationMainSettings : IEquatable<ChromaticAberrationMainSettings>
{
    [Token(Token = "0x40005E5")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x40005E6")]
    [FieldOffset(Offset = "0x4")]
    public float Shift;

    [Token(Token = "0x40005E7")]
    [FieldOffset(Offset = "0x8")]
    public float Width;

    [Token(Token = "0x40005E8")]
    [FieldOffset(Offset = "0xC")]
    public bool Simple;

    [Token(Token = "0x6000535")]
    [Address(RVA = "0x4AA8340", Offset = "0x4AA6D40", VA = "0x184AA8340", Slot = "4")]
    public bool Equals(ChromaticAberrationMainSettings other)
    {
        // Reimplemented token=0x06000535; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        return Enabled == other.Enabled && Shift.Equals(other.Shift) && Width.Equals(other.Width) && Simple == other.Simple;
    }

    [Token(Token = "0x6000536")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void Normalize(ref ChromaticAberrationMainSettings value)
    {
        // Reimplemented token=0x06000536; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
    }
}
