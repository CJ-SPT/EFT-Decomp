// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002961")]
public sealed class StaminaRestoreBodyPartsMultiplierPerkEffectData
    : SeasonalPerkBodyPartsEffectData<StaminaRestoreBodyPartsMultiplierPerkEffect, StaminaRestoreBodyPartsMultiplierPerkEffectData>
{
    [Token(Token = "0x400E451")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("multiplicator")]
    public readonly float Multiplier;

    [Token(Token = "0x60101EA")]
    [Address(RVA = "0xED9830", Offset = "0xED8230", VA = "0x180ED9830", Slot = "5")]
    public override StaminaRestoreBodyPartsMultiplierPerkEffect CreateEffect(
        ISeasonalPerk parent,
        SeasonalPerkEffectParametersData effectParameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101EA token=0x60101EA RVA=0xED9830");
    }

    [Token(Token = "0x60101EB")]
    [Address(RVA = "0xED98D0", Offset = "0xED82D0", VA = "0x180ED98D0")]
    public StaminaRestoreBodyPartsMultiplierPerkEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101EB token=0x60101EB RVA=0xED98D0");
    }
}
