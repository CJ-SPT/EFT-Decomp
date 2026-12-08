// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002925")]
public abstract class SeasonalPassivePerkEffect<TEffect, TEffectTemplate>
    : SeasonalPerkEffect<TEffect, TEffectTemplate>,
        IPassiveSeasonalPerkEffect,
        ISeasonalPerkEffect
    where TEffect : SeasonalPassivePerkEffect<TEffect, TEffectTemplate>
    where TEffectTemplate : SeasonalPerkEffectData<TEffect, TEffectTemplate>
{
    [Token(Token = "0x6010179")]
    protected SeasonalPassivePerkEffect(TEffectTemplate template, ISeasonalPerk parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010179 token=0x6010179 RVA=unavailable");
    }
}
