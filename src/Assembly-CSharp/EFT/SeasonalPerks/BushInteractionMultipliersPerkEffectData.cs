// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200295E")]
public sealed class BushInteractionMultipliersPerkEffectData
    : SeasonalPerkEffectData<BushInteractionMultipliersPerkEffect, BushInteractionMultipliersPerkEffectData>
{
    [Token(Token = "0x400E44F")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("multiplicatorPrimary")]
    public readonly float MultiplierPrimary;

    [Token(Token = "0x400E450")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("multiplicatorSecondary")]
    public readonly float MultiplierSecondary;

    [Token(Token = "0x60101E4")]
    [Address(RVA = "0xED9530", Offset = "0xED7F30", VA = "0x180ED9530", Slot = "5")]
    public override BushInteractionMultipliersPerkEffect CreateEffect(
        ISeasonalPerk parent,
        SeasonalPerkEffectParametersData effectParameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101E4 token=0x60101E4 RVA=0xED9530");
    }

    [Token(Token = "0x60101E5")]
    [Address(RVA = "0xED95D0", Offset = "0xED7FD0", VA = "0x180ED95D0")]
    public BushInteractionMultipliersPerkEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101E5 token=0x60101E5 RVA=0xED95D0");
    }
}
