// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200291F")]
public abstract class SeasonalPerk<TTemplate> : ISeasonalPerk
    where TTemplate : SeasonalPerkData
{
    [Token(Token = "0x400E437")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly TTemplate Template__BackingField;

    [Token(Token = "0x400E438")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly MongoID Id__BackingField;

    [Token(Token = "0x400E439")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<ISeasonalPerkEffect> _effects;

    [Token(Token = "0x170026ED")]
    public TTemplate Template
    {
        [Token(Token = "0x6010164")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010164 token=0x6010164 RVA=unavailable"); }
    }

    [Token(Token = "0x170026EE")]
    public MongoID Id
    {
        [Token(Token = "0x6010165")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010165 token=0x6010165 RVA=unavailable"); }
    }

    [Token(Token = "0x170026EF")]
    public abstract bool IsCommon
    {
        [Token(Token = "0x6010166")]
        get;
    }

    [Token(Token = "0x170026F0")]
    public IEnumerable<ISeasonalPerkEffect> Effects
    {
        [Token(Token = "0x6010167")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010167 token=0x6010167 RVA=unavailable"); }
    }

    [Token(Token = "0x170026F1")]
    public string NameLocalizationKey
    {
        [Token(Token = "0x6010168")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010168 token=0x6010168 RVA=unavailable"); }
    }

    [Token(Token = "0x170026F2")]
    public string DescriptionLocalizationKey
    {
        [Token(Token = "0x6010169")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010169 token=0x6010169 RVA=unavailable"); }
    }

    [Token(Token = "0x170026F3")]
    private SeasonalPerkData EFT_002ESeasonalPerks_002EISeasonalPerk_002ETemplate
    {
        [Token(Token = "0x601016B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601016B token=0x601016B RVA=unavailable"); }
    }

    [Token(Token = "0x601016A")]
    protected SeasonalPerk(TTemplate template, SeasonalPerkEffectParametersData effectParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601016A token=0x601016A RVA=unavailable");
    }
}
