// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002924")]
public abstract class SeasonalPerkEffect<TEffect, TEffectTemplate> : ISeasonalPerkEffect
    where TEffect : SeasonalPerkEffect<TEffect, TEffectTemplate>
    where TEffectTemplate : SeasonalPerkEffectData<TEffect, TEffectTemplate>
{
    [Token(Token = "0x400E43C")]
    [FieldOffset(Offset = "0x0")]
    public readonly TEffectTemplate Template;

    [Token(Token = "0x400E43D")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly ISeasonalPerk Parent__BackingField;

    [Token(Token = "0x170026F9")]
    public ISeasonalPerk Parent
    {
        [Token(Token = "0x6010174")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010174 token=0x6010174 RVA=unavailable"); }
    }

    [Token(Token = "0x6010175")]
    public abstract bool TryApply(PerkRuntimeState state);

    [Token(Token = "0x6010176")]
    protected SeasonalPerkEffect(TEffectTemplate template, ISeasonalPerk parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010176 token=0x6010176 RVA=unavailable");
    }

    [Token(Token = "0x6010177")]
    protected static bool ApplyNumericMultiplier(PerkRuntimeState state, EPerkRuntimeStatId valueId, float multiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010177 token=0x6010177 RVA=unavailable");
    }

    [Token(Token = "0x6010178")]
    protected static bool ApplyBoolValue(PerkRuntimeState state, EPerkRuntimeStatId valueId, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010178 token=0x6010178 RVA=unavailable");
    }
}
