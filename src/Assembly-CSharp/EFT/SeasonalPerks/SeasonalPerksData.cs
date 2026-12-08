// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200296A")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class SeasonalPerksData
{
    [Token(Token = "0x400E464")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("common", NullValueHandling = NullValueHandling.Ignore)]
    private CommonPerkData[] _commonPerks;

    [Token(Token = "0x400E465")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("personal", NullValueHandling = NullValueHandling.Ignore)]
    private PersonalPerkData[] _personalPerks;

    [Token(Token = "0x170026FF")]
    public IEnumerable<CommonPerkData> CommonPerks
    {
        [Token(Token = "0x60101F6")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101F6 token=0x60101F6 RVA=0x747140"); }
    }

    [Token(Token = "0x17002700")]
    public IEnumerable<PersonalPerkData> PersonalPerks
    {
        [Token(Token = "0x60101F7")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101F7 token=0x60101F7 RVA=0x765DD0"); }
    }

    [Token(Token = "0x60101F8")]
    [Address(RVA = "0xEDB070", Offset = "0xED9A70", VA = "0x180EDB070")]
    public IEnumerable<CommonPerk> CreateCommonPerks(SeasonalPerkEffectParametersData effectParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101F8 token=0x60101F8 RVA=0xEDB070");
    }

    [Token(Token = "0x60101F9")]
    [Address(RVA = "0xEDB220", Offset = "0xED9C20", VA = "0x180EDB220")]
    public IEnumerable<CommonPerk> CreateCommonPerks(
        SeasonalPerkEffectParametersData effectParameters,
        IReadOnlyCollection<MongoID> activePerkIds
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101F9 token=0x60101F9 RVA=0xEDB220");
    }

    [Token(Token = "0x60101FA")]
    [Address(RVA = "0xEDB4D0", Offset = "0xED9ED0", VA = "0x180EDB4D0")]
    public IEnumerable<PersonalPerk> CreatePersonalPerks(SeasonalPerkEffectParametersData effectParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101FA token=0x60101FA RVA=0xEDB4D0");
    }

    [Token(Token = "0x60101FB")]
    [Address(RVA = "0xEDB680", Offset = "0xEDA080", VA = "0x180EDB680")]
    public IEnumerable<PersonalPerk> CreatePersonalPerks(
        SeasonalPerkEffectParametersData effectParameters,
        IReadOnlyCollection<MongoID> activePerkIds
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101FB token=0x60101FB RVA=0xEDB680");
    }

    [Token(Token = "0x60101FC")]
    [Address(RVA = "0xEDB960", Offset = "0xEDA360", VA = "0x180EDB960")]
    public bool TryGetPerk(MongoID perkId, out SeasonalPerkData perkData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101FC token=0x60101FC RVA=0xEDB960");
    }

    [Token(Token = "0x60101FD")]
    [Address(RVA = "0xEDBBB0", Offset = "0xEDA5B0", VA = "0x180EDBBB0")]
    public SeasonalPerksData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060101FD token=0x60101FD RVA=0xEDBBB0");
    }
}
