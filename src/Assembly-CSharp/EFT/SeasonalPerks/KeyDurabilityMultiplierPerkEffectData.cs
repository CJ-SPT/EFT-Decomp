// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200295C")]
public sealed class KeyDurabilityMultiplierPerkEffectData
    : SeasonalPerkMultiplierEffectData<KeyDurabilityMultiplierPerkEffect, KeyDurabilityMultiplierPerkEffectData>
{
    [Token(Token = "0x400E44C")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("keyTypes", ItemConverterType = typeof(EnumConverter<EPerkKeyType>), NullValueHandling = NullValueHandling.Ignore)]
    private readonly EPerkKeyType[] _keyTypes;

    [Token(Token = "0x170026FD")]
    public IEnumerable<EPerkKeyType> KeyTypes
    {
        [Token(Token = "0x60101DF")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101DF token=0x60101DF RVA=0x765DD0"); }
    }

    [Token(Token = "0x60101E0")]
    [Address(RVA = "0xED9280", Offset = "0xED7C80", VA = "0x180ED9280", Slot = "5")]
    public override KeyDurabilityMultiplierPerkEffect CreateEffect(ISeasonalPerk parent, SeasonalPerkEffectParametersData effectParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101E0 token=0x60101E0 RVA=0xED9280");
    }

    [Token(Token = "0x60101E1")]
    [Address(RVA = "0xED9320", Offset = "0xED7D20", VA = "0x180ED9320")]
    public KeyDurabilityMultiplierPerkEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101E1 token=0x60101E1 RVA=0xED9320");
    }
}
