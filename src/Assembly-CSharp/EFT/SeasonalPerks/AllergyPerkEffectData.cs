// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002959")]
public sealed class AllergyPerkEffectData : SeasonalPerkFilteredEffectData<AllergyPerkEffect, AllergyPerkEffectData>
{
    [Token(Token = "0x400E44A")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("randomSlotCount")]
    public readonly int RandomSlotCount;

    [Token(Token = "0x400E44B")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("subEffects", NullValueHandling = NullValueHandling.Ignore)]
    public readonly SeasonalPerkAllergySubEffects SubEffects;

    [Token(Token = "0x60101D9")]
    [Address(RVA = "0xED8F90", Offset = "0xED7990", VA = "0x180ED8F90", Slot = "5")]
    public override AllergyPerkEffect CreateEffect(ISeasonalPerk parent, SeasonalPerkEffectParametersData effectParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101D9 token=0x60101D9 RVA=0xED8F90");
    }

    [Token(Token = "0x60101DA")]
    [Address(RVA = "0xED9010", Offset = "0xED7A10", VA = "0x180ED9010")]
    public AllergyPerkEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101DA token=0x60101DA RVA=0xED9010");
    }
}
