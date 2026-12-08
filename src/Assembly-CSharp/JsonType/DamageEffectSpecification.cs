// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001470")]
public sealed class DamageEffectSpecification : ISpecification
{
    [Token(Token = "0x4007C88")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("delay")]
    public float Delay;

    [Token(Token = "0x4007C89")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("duration")]
    public float Duration;

    [Token(Token = "0x4007C8A")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("fadeOut")]
    public float FadeOut;

    [Token(Token = "0x4007C8B")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("cost")]
    public int Cost;

    [Token(Token = "0x4007C8C")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("healthPenaltyMin")]
    public int HealthPenaltyMin;

    [Token(Token = "0x4007C8D")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("healthPenaltyMax")]
    public int HealthPenaltyMax;

    [Token(Token = "0x1700135B")]
    public float Value
    {
        [Token(Token = "0x600836B")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600836B token=0x600836B RVA=0x6C37D0"); }
        [Token(Token = "0x600836C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600836C token=0x600836C RVA=0x6C2000"); }
    }

    [Token(Token = "0x600836D")]
    [Address(RVA = "0x235ECD0", Offset = "0x235D6D0", VA = "0x18235ECD0", Slot = "6")]
    public string GetStringValue(string postfix = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600836D token=0x600836D RVA=0x235ECD0");
    }

    [Token(Token = "0x600836E")]
    [Address(RVA = "0x235EFA0", Offset = "0x235D9A0", VA = "0x18235EFA0", Slot = "7")]
    public string GetFullStringValue(string displayName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600836E token=0x600836E RVA=0x235EFA0");
    }

    [Token(Token = "0x600836F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DamageEffectSpecification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600836F token=0x600836F RVA=0x6C2000");
    }
}
