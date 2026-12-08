// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002936")]
public sealed class AllergyPerkEffect : SeasonalPerkEffect<AllergyPerkEffect, AllergyPerkEffectData>
{
    [Token(Token = "0x400E43E")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<SeasonalPerkSubEffect> _enabledSubEffects;

    [Token(Token = "0x400E43F")]
    [FieldOffset(Offset = "0x28")]
    public readonly IReadOnlyCollection<MongoID> TargetItems;

    [Token(Token = "0x400E440")]
    [FieldOffset(Offset = "0x30")]
    public readonly bool HasEnabledClientSubEffects;

    [Token(Token = "0x170026FA")]
    public IEnumerable<SeasonalPerkSubEffect> EnabledSubEffects
    {
        [Token(Token = "0x6010199")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010199 token=0x6010199 RVA=0x710A10"); }
    }

    [Token(Token = "0x601019A")]
    [Address(RVA = "0xED6CB0", Offset = "0xED56B0", VA = "0x180ED6CB0")]
    public AllergyPerkEffect(AllergyPerkEffectData template, ISeasonalPerk parent, SeasonalPerkEffectParametersData effectParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601019A token=0x601019A RVA=0xED6CB0");
    }

    [Token(Token = "0x601019B")]
    [Address(RVA = "0xED72D0", Offset = "0xED5CD0", VA = "0x180ED72D0", Slot = "6")]
    public override bool TryApply(PerkRuntimeState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601019B token=0x601019B RVA=0xED72D0");
    }
}
