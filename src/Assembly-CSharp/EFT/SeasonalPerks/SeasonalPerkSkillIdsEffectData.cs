// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002947")]
public abstract class SeasonalPerkSkillIdsEffectData<TPerkEffect, TPerkEffectData> : SeasonalPerkEffectData<TPerkEffect, TPerkEffectData>
    where TPerkEffect : SeasonalPerkEffect<TPerkEffect, TPerkEffectData>
    where TPerkEffectData : SeasonalPerkSkillIdsEffectData<TPerkEffect, TPerkEffectData>
{
    [Token(Token = "0x400E444")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("skillIds", ItemConverterType = typeof(EnumConverter<ESkillId>))]
    private ESkillId[] _skillIds;

    [Token(Token = "0x170026FB")]
    public IReadOnlyCollection<ESkillId> SkillIds
    {
        [Token(Token = "0x60101B7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101B7 token=0x60101B7 RVA=unavailable"); }
    }

    [Token(Token = "0x60101B8")]
    protected SeasonalPerkSkillIdsEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101B8 token=0x60101B8 RVA=unavailable");
    }
}
