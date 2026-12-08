// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT.Ballistics;
using Il2CppDummyDll;

namespace EFT.NetworkPackets.Serialization;

[Token(Token = "0x2000012")]
public static class ShotInfoSerializationExtensions
{
    [Token(Token = "0x400000A")]
    private const float DAMAGE_EPSILON = 2f / 1024f;

    [Token(Token = "0x400000B")]
    private const float PENETRATION_POWER_EPSILON = 2f / 1024f;

    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0x0")]
    public static readonly LimitedIntSerializationSettings TrajectoryLengthSettings;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0xC")]
    public static readonly LimitedFloatSerializationSettings DamageSerializationSettings;

    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x1C")]
    public static readonly LimitedFloatSerializationSettings StaminaBurnRateSerializationSettings;

    [Token(Token = "0x400000F")]
    [FieldOffset(Offset = "0x2C")]
    public static readonly LimitedFloatSerializationSettings PenetrationPowerSerializationSettings;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x3C")]
    public static readonly LimitedFloatSerializationSettings ArmorDamageSerializationSettings;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x4C")]
    public static readonly LimitedFloatSerializationSettings HitCosSerializationSettings;

    [Token(Token = "0x4000012")]
    [FieldOffset(Offset = "0x60")]
    private static readonly int[] _shotsCountRanges;

    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x68")]
    private static readonly ShotInfo _defaultShotInfo;

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x4872A90", Offset = "0x4871490", VA = "0x184872A90")]
    public static void SerializePrev(this IBitStream stream, ref ShotInfo currentShot, ShotInfo prevShot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x4872A90");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x48734F0", Offset = "0x4871EF0", VA = "0x1848734F0")]
    public static void Serialize(this IBitStream stream, ref OneAndList<ShotInfo> currentShotsForApprovement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x48734F0");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x4873A40", Offset = "0x4872440", VA = "0x184873A40")]
    static ShotInfoSerializationExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x4873A40");
    }
}
