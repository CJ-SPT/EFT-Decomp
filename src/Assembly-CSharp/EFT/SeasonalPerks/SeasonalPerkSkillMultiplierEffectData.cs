// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002948")]
public abstract class SeasonalPerkSkillMultiplierEffectData<TPerkEffect, TPerkEffectData>
    : SeasonalPerkSkillIdsEffectData<TPerkEffect, TPerkEffectData>
    where TPerkEffect : SeasonalPerkEffect<TPerkEffect, TPerkEffectData>
    where TPerkEffectData : SeasonalPerkSkillMultiplierEffectData<TPerkEffect, TPerkEffectData>
{
    [Token(Token = "0x400E445")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("multiplicator")]
    public readonly float Multiplier;

    [Token(Token = "0x60101B9")]
    protected SeasonalPerkSkillMultiplierEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101B9 token=0x60101B9 RVA=unavailable");
    }
}
