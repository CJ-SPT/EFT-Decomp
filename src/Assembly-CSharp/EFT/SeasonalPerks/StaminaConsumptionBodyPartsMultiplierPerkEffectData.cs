// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002962")]
public sealed class StaminaConsumptionBodyPartsMultiplierPerkEffectData
    : SeasonalPerkBodyPartsEffectData<StaminaConsumptionBodyPartsMultiplierPerkEffect, StaminaConsumptionBodyPartsMultiplierPerkEffectData>
{
    [Token(Token = "0x400E452")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("multiplicator")]
    public readonly float Multiplier;

    [Token(Token = "0x60101EC")]
    [Address(RVA = "0xED9920", Offset = "0xED8320", VA = "0x180ED9920", Slot = "5")]
    public override StaminaConsumptionBodyPartsMultiplierPerkEffect CreateEffect(
        ISeasonalPerk parent,
        SeasonalPerkEffectParametersData effectParameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101EC token=0x60101EC RVA=0xED9920");
    }

    [Token(Token = "0x60101ED")]
    [Address(RVA = "0xED99C0", Offset = "0xED83C0", VA = "0x180ED99C0")]
    public StaminaConsumptionBodyPartsMultiplierPerkEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101ED token=0x60101ED RVA=0xED99C0");
    }
}
