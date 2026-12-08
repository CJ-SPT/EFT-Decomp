// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.VintageStructure;

[Token(Token = "0x200002D")]
public struct VintageSettings : IEquatable<VintageSettings>
{
    [Token(Token = "0x4000101")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000102")]
    [FieldOffset(Offset = "0x8")]
    public Texture2D LookupTexture;

    [Token(Token = "0x4000103")]
    [FieldOffset(Offset = "0x10")]
    public float Amount;

    [Token(Token = "0x60000F2")]
    [Address(RVA = "0x49FE330", Offset = "0x49FCD30", VA = "0x1849FE330", Slot = "4")]
    public bool Equals(VintageSettings other)
    {
        // Reimplemented token=0x060000F2; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        return Enabled == other.Enabled && ReferenceEquals(LookupTexture, other.LookupTexture) && Amount.Equals(other.Amount);
    }

    [Token(Token = "0x60000F3")]
    [Address(RVA = "0x49FE390", Offset = "0x49FCD90", VA = "0x1849FE390")]
    public VintageSettings(bool enabled, Texture2D lookupTexture, float amount)
    {
        // Reimplemented token=0x060000F3; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        Enabled = enabled;
        LookupTexture = lookupTexture;
        Amount = amount;
    }

    [Token(Token = "0x60000F4")]
    [Address(RVA = "0x49FE3F0", Offset = "0x49FCDF0", VA = "0x1849FE3F0")]
    public static void Normalize(ref VintageSettings value)
    {
        // Reimplemented token=0x060000F4; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        if (value.Enabled && !value.LookupTexture)
        {
            throw new InvalidOperationException("Vintage LUT is missing");
        }
        value.Amount = Mathf.Clamp01(value.Amount);
    }
}
