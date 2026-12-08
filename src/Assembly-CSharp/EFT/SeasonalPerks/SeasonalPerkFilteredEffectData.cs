// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002945")]
[JsonObject(MemberSerialization.OptIn)]
public abstract class SeasonalPerkFilteredEffectData<TPerkEffect, TPerkEffectData> : SeasonalPerkEffectData<TPerkEffect, TPerkEffectData>
    where TPerkEffect : SeasonalPerkEffect<TPerkEffect, TPerkEffectData>
    where TPerkEffectData : SeasonalPerkFilteredEffectData<TPerkEffect, TPerkEffectData>
{
    [Token(Token = "0x400E442")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("itemFilter")]
    public readonly SeasonalPerkItemFilter ItemFilter;

    [Token(Token = "0x60101B5")]
    protected SeasonalPerkFilteredEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101B5 token=0x60101B5 RVA=unavailable");
    }
}
