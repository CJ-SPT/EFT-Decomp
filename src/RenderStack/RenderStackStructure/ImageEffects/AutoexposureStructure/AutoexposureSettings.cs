// NATIVE-BACKED GAME SOURCE. Autoexposure behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-autoexposure-recovery.json; evidence/renderstack-autoexposure-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.AutoexposureStructure;

[Token(Token = "0x20000D4")]
public struct AutoexposureSettings : IEquatable<AutoexposureSettings>
{
    [Token(Token = "0x40006BB")]
    public const float MinTargetGrey = 0.001f;

    [Token(Token = "0x40006BC")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x40006BD")]
    [FieldOffset(Offset = "0x4")]
    public float TargetGrey;

    [Token(Token = "0x40006BE")]
    [FieldOffset(Offset = "0x8")]
    public Vector2 Range;

    [Token(Token = "0x40006BF")]
    [FieldOffset(Offset = "0x10")]
    public float Speed;

    [Token(Token = "0x60005D6")]
    [Address(RVA = "0x4AB0F60", Offset = "0x4AAF960", VA = "0x184AB0F60", Slot = "4")]
    public bool Equals(AutoexposureSettings other)
    {
        // Reimplemented token=0x060005D6; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        return Enabled == other.Enabled && TargetGrey.Equals(other.TargetGrey) && Range.Equals(other.Range) && Speed.Equals(other.Speed);
    }

    [Token(Token = "0x60005D7")]
    [Address(RVA = "0x4AB1000", Offset = "0x4AAFA00", VA = "0x184AB1000")]
    public static void Normalize(ref AutoexposureSettings value)
    {
        // Reimplemented token=0x060005D7; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        value.TargetGrey = Mathf.Clamp(value.TargetGrey, MinTargetGrey, 1f);
        if (value.Range.x > value.Range.y)
        {
            float mean = value.Range.y * 0.5f + value.Range.x * 0.5f;
            value.Range.x = mean;
            value.Range.y = mean;
        }
        value.Speed = Mathf.Max(0f, value.Speed);
    }
}
