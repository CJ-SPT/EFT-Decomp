// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C6A")]
[GenerateBinarySerialization]
public sealed class DamageStatsDescriptor
{
    [Token(Token = "0x400A62F")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Amount")]
    public float Amount;

    [Token(Token = "0x400A630")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("Type")]
    public EDamageType Type;

    [Token(Token = "0x400A631")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("SourceId")]
    public string SourceId;

    [Token(Token = "0x400A632")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("OverDamageFrom")]
    public EBodyPart? OverDamageFrom;

    [Token(Token = "0x400A633")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("Blunt")]
    public bool Blunt;

    [Token(Token = "0x400A634")]
    [FieldOffset(Offset = "0x2C")]
    [JsonProperty("ImpactsCount")]
    public float ImpactsCount;

    [Token(Token = "0x600BC52")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DamageStatsDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC52 token=0x600BC52 RVA=0x6C2000");
    }

    [Token(Token = "0x600BC53")]
    [Address(RVA = "0x8F9510", Offset = "0x8F7F10", VA = "0x1808F9510")]
    public DamageStatsDescriptor(DamageStats damageStats)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC53 token=0x600BC53 RVA=0x8F9510");
    }
}
