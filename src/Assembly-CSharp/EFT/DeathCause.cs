// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C43")]
[GenerateBinarySerialization]
public sealed class DeathCause
{
    [Token(Token = "0x400A521")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("DamageType")]
    public EDamageType DamageType;

    [Token(Token = "0x400A522")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("Side")]
    public EPlayerSide Side;

    [Token(Token = "0x400A523")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("Role")]
    public WildSpawnType Role;

    [Token(Token = "0x400A524")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("WeaponId")]
    public string WeaponId;

    [Token(Token = "0x600BB47")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DeathCause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB47 token=0x600BB47 RVA=0x6C2000");
    }
}
