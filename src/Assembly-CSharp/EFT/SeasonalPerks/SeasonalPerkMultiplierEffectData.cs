// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002944")]
[JsonObject(MemberSerialization.OptIn)]
public abstract class SeasonalPerkMultiplierEffectData<TPerkEffect, TPerkEffectData> : SeasonalPerkEffectData<TPerkEffect, TPerkEffectData>
    where TPerkEffect : SeasonalPerkEffect<TPerkEffect, TPerkEffectData>
    where TPerkEffectData : SeasonalPerkMultiplierEffectData<TPerkEffect, TPerkEffectData>
{
    [Token(Token = "0x400E441")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("multiplicator")]
    public readonly float Multiplier;

    [Token(Token = "0x60101B4")]
    protected SeasonalPerkMultiplierEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101B4 token=0x60101B4 RVA=unavailable");
    }
}
