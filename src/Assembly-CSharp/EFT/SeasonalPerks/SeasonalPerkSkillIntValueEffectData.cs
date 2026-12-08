// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002949")]
public abstract class SeasonalPerkSkillIntValueEffectData<TPerkEffect, TPerkEffectData>
    : SeasonalPerkSkillIdsEffectData<TPerkEffect, TPerkEffectData>
    where TPerkEffect : SeasonalPerkEffect<TPerkEffect, TPerkEffectData>
    where TPerkEffectData : SeasonalPerkSkillIntValueEffectData<TPerkEffect, TPerkEffectData>
{
    [Token(Token = "0x400E446")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("intValue")]
    public readonly int IntValue;

    [Token(Token = "0x60101BA")]
    protected SeasonalPerkSkillIntValueEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101BA token=0x60101BA RVA=unavailable");
    }
}
