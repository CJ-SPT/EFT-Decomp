// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2001766")]
public sealed class TripwiresGlobalSettings
{
    [Token(Token = "0x4008C02")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("ShotSqrDistance")]
    public float ShotSqrDistance;

    [Token(Token = "0x4008C03")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("InteractionSqrDistance")]
    public float InteractionSqrDistance;

    [Token(Token = "0x4008C04")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("MaxHeightDifference")]
    public float MaxHeightDifference;

    [Token(Token = "0x4008C05")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("MinLength")]
    public float MinLength;

    [Token(Token = "0x4008C06")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("MaxLength")]
    public float MaxLength;

    [Token(Token = "0x4008C07")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("MaxPreviewLength")]
    public float MaxPreviewLength;

    [Token(Token = "0x4008C08")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("MaxTripwireToPlayerDistance")]
    public double MaxTripwireToPlayerDistance;

    [Token(Token = "0x4008C09")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("CollisionCapsuleRadius")]
    public float CollisionCapsuleRadius;

    [Token(Token = "0x4008C0A")]
    [FieldOffset(Offset = "0x34")]
    [JsonProperty("CollisionCapsuleCheckCoef")]
    public float CollisionCapsuleCheckCoef;

    [Token(Token = "0x4008C0B")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("GroundDotProductTolerance")]
    public double GroundDotProductTolerance;

    [Token(Token = "0x4008C0C")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("DefuseTimeSeconds")]
    public float DefuseTimeSeconds;

    [Token(Token = "0x4008C0D")]
    [FieldOffset(Offset = "0x44")]
    [JsonProperty("MultitoolDefuseTimeSeconds")]
    public float MultitoolDefuseTimeSeconds;

    [Token(Token = "0x4008C0E")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("InertSeconds")]
    public int InertSeconds;

    [Token(Token = "0x4008C0F")]
    [FieldOffset(Offset = "0x4C")]
    [JsonProperty("DestroyedSeconds")]
    public int DestroyedSeconds;

    [Token(Token = "0x600983C")]
    [Address(RVA = "0x25255F0", Offset = "0x2523FF0", VA = "0x1825255F0")]
    public TripwiresGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600983C token=0x600983C RVA=0x25255F0");
    }
}
