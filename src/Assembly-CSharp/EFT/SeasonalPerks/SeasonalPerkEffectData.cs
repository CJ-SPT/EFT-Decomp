// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002943")]
[JsonObject(MemberSerialization.OptIn)]
public abstract class SeasonalPerkEffectData<TPerkEffect, TPerkEffectData> : ISeasonalPerkEffectData
    where TPerkEffect : SeasonalPerkEffect<TPerkEffect, TPerkEffectData>
    where TPerkEffectData : SeasonalPerkEffectData<TPerkEffect, TPerkEffectData>
{
    [Token(Token = "0x60101B1")]
    public abstract TPerkEffect CreateEffect(ISeasonalPerk parent, SeasonalPerkEffectParametersData effectParameters);

    [Token(Token = "0x60101B2")]
    private ISeasonalPerkEffect EFT_002ESeasonalPerks_002EISeasonalPerkEffectData_002ECreateEffect(
        ISeasonalPerk parent,
        SeasonalPerkEffectParametersData effectParameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101B2 token=0x60101B2 RVA=unavailable");
    }

    [Token(Token = "0x60101B3")]
    protected SeasonalPerkEffectData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101B3 token=0x60101B3 RVA=unavailable");
    }
}
