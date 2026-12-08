// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200296E")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class SeasonalPerkItemFilter
{
    [Token(Token = "0x400E46B")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("include", NullValueHandling = NullValueHandling.Ignore)]
    private SeasonalPerkItemFilterRule[] _include;

    [Token(Token = "0x400E46C")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("exclude", NullValueHandling = NullValueHandling.Ignore)]
    private SeasonalPerkItemFilterRule[] _exclude;

    [Token(Token = "0x400E46D")]
    [FieldOffset(Offset = "0x20")]
    private bool? _hasRules;

    [Token(Token = "0x17002703")]
    public IReadOnlyCollection<SeasonalPerkItemFilterRule> Include
    {
        [Token(Token = "0x6010203")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010203 token=0x6010203 RVA=0x747140"); }
    }

    [Token(Token = "0x17002704")]
    public IReadOnlyCollection<SeasonalPerkItemFilterRule> Exclude
    {
        [Token(Token = "0x6010204")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010204 token=0x6010204 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17002705")]
    public bool HasRules
    {
        [Token(Token = "0x6010205")]
        [Address(RVA = "0xEDBF50", Offset = "0xEDA950", VA = "0x180EDBF50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010205 token=0x6010205 RVA=0xEDBF50"); }
    }

    [Token(Token = "0x6010206")]
    [Address(RVA = "0xEDC000", Offset = "0xEDAA00", VA = "0x180EDC000")]
    public SeasonalPerkItemFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010206 token=0x6010206 RVA=0xEDC000");
    }
}
