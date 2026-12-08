// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.MotionBlurStructure;

[Token(Token = "0x200006A")]
public struct MotionBlurSettings : IEquatable<MotionBlurSettings>
{
    [Token(Token = "0x400032D")]
    public const float MaxAmount = 0.92f;

    [Token(Token = "0x400032E")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x400032F")]
    [FieldOffset(Offset = "0x4")]
    public float Amount;

    [Token(Token = "0x60002B2")]
    [Address(RVA = "0x4A17A30", Offset = "0x4A16430", VA = "0x184A17A30", Slot = "4")]
    public bool Equals(MotionBlurSettings other)
    {
        // Reimplemented token=0x060002B2; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        return Enabled == other.Enabled && Amount.Equals(other.Amount);
    }

    [Token(Token = "0x60002B3")]
    [Address(RVA = "0x4A17A70", Offset = "0x4A16470", VA = "0x184A17A70")]
    public static void Normalize(ref MotionBlurSettings value)
    {
        // Reimplemented token=0x060002B3; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        value.Amount = Mathf.Clamp(value.Amount, 0f, MaxAmount);
    }
}
