// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x2003641")]
public static class BallisticsCalculatorConstants
{
    [Token(Token = "0x4011583")]
    public const float PENETRATION_RICOCHET_PENALTY = 0.5f;

    [Token(Token = "0x4011584")]
    public const float DAMAGE_RICOCHET_PENALTY = 0.5f;

    [Token(Token = "0x4011585")]
    public const float CHANCE_RICOCHET_PENALTY = 0.2f;

    [Token(Token = "0x4011586")]
    public const float SPEED_RICOCHET_PENALTY = 0.7f;

    [Token(Token = "0x4011587")]
    public const float PENETRATION_FRAGMENTATION_PENALTY = 0.5f;

    [Token(Token = "0x4011588")]
    public const float DAMAGE_FRAGMENTATION_PENALTY = 0.5f;

    [Token(Token = "0x4011589")]
    public const float CHANCE_FRAGMENTATION_PENALTY = 0.2f;

    [Token(Token = "0x401158A")]
    public const float SPEED_FRAGMENTATION_PENALTY = 0.7f;

    [Token(Token = "0x401158B")]
    public const float CHANCE_PENETRATION_PENALTY = 0.2f;

    [Token(Token = "0x401158C")]
    public const float CHANCE_DEVIATION_PENALTY = 0.08f;

    [Token(Token = "0x401158D")]
    public const float SPEED_PENETRATION_PENALTY = 0.8f;

    [Token(Token = "0x401158E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly string[] STATIC_HITTABLE_LAYERS;

    [Token(Token = "0x401158F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly string[] DYNAMIC_HITTABLE_LAYERS;

    [Token(Token = "0x4011590")]
    [FieldOffset(Offset = "0x10")]
    private static readonly string[] BODY_PARTS_HITTABLE_LAYERS;

    [Token(Token = "0x4011591")]
    [FieldOffset(Offset = "0x18")]
    private static readonly string[] SPIRIT_HITTABLE_LAYERS;

    [Token(Token = "0x4011592")]
    [FieldOffset(Offset = "0x20")]
    public static LayerMask StaticObjectsHitMask;

    [Token(Token = "0x4011593")]
    [FieldOffset(Offset = "0x24")]
    public static LayerMask HitMask;

    [Token(Token = "0x4011594")]
    [FieldOffset(Offset = "0x28")]
    public static LayerMask SpiritHitMask;

    [Token(Token = "0x4011595")]
    [FieldOffset(Offset = "0x2C")]
    public static LayerMask SpiritHitMaskSecondPass;

    [Token(Token = "0x4011596")]
    [FieldOffset(Offset = "0x30")]
    public static LayerMask PlayerLayer;

    [Token(Token = "0x4011597")]
    [FieldOffset(Offset = "0x34")]
    public static LayerMask PlayerSpiritAuraLayer;

    [Token(Token = "0x4011598")]
    [FieldOffset(Offset = "0x38")]
    public static LayerMask PlayerSpiritAuraLayerMask;

    [Token(Token = "0x4011599")]
    [FieldOffset(Offset = "0x3C")]
    public static LayerMask PlayerMask;

    [Token(Token = "0x6014CB3")]
    [Address(RVA = "0x1409230", Offset = "0x1407C30", VA = "0x181409230")]
    private static LayerMask GetHitMask(string[] layers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CB3 token=0x6014CB3 RVA=0x1409230");
    }

    [Token(Token = "0x6014CB4")]
    [Address(RVA = "0x14092A0", Offset = "0x1407CA0", VA = "0x1814092A0")]
    static BallisticsCalculatorConstants()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CB4 token=0x6014CB4 RVA=0x14092A0");
    }

    [Token(Token = "0x6014CB5")]
    [Address(RVA = "0x1409970", Offset = "0x1408370", VA = "0x181409970")]
    public static void Warmup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CB5 token=0x6014CB5 RVA=0x1409970");
    }
}
