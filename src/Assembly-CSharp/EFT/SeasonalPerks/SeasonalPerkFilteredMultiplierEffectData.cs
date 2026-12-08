// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002946")]
public abstract class SeasonalPerkFilteredMultiplierEffectData<TPerkEffect, TPerkEffectData>
    : SeasonalPerkFilteredEffectData<TPerkEffect, TPerkEffectData>
    where TPerkEffect : SeasonalPerkEffect<TPerkEffect, TPerkEffectData>
    where TPerkEffectData : SeasonalPerkFilteredMultiplierEffectData<TPerkEffect, TPerkEffectData>
{
    [Token(Token = "0x400E443")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("multiplicator")]
    public readonly float Multiplier;

    [Token(Token = "0x60101B6")]
    protected SeasonalPerkFilteredMultiplierEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101B6 token=0x60101B6 RVA=unavailable");
    }
}
