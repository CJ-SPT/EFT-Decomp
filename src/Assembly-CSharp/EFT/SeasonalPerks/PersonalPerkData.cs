// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200296C")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class PersonalPerkData : SeasonalPerkData
{
    [Token(Token = "0x400E466")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("points")]
    public readonly int Points;

    [Token(Token = "0x400E467")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("mutuallyExclusiveSeasonalPerkIds", NullValueHandling = NullValueHandling.Ignore)]
    private MongoID[] _mutuallyExclusiveWith;

    [Token(Token = "0x17002701")]
    public IEnumerable<MongoID> MutuallyExclusiveWith
    {
        [Token(Token = "0x60101FF")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101FF token=0x60101FF RVA=0x7397A0"); }
    }

    [Token(Token = "0x6010200")]
    [Address(RVA = "0xEDBD40", Offset = "0xEDA740", VA = "0x180EDBD40")]
    public PersonalPerkData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010200 token=0x6010200 RVA=0xEDBD40");
    }
}
