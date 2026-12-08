// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200296D")]
[JsonObject(MemberSerialization.OptIn)]
public abstract class SeasonalPerkData
{
    [Token(Token = "0x400E468")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly MongoID Id;

    [Token(Token = "0x400E469")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("imageUrl")]
    public readonly string IconUrl;

    [Token(Token = "0x400E46A")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("effects", NullValueHandling = NullValueHandling.Ignore)]
    private ISeasonalPerkEffectData[] _effects;

    [Token(Token = "0x17002702")]
    public IEnumerable<ISeasonalPerkEffectData> Effects
    {
        [Token(Token = "0x6010201")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010201 token=0x6010201 RVA=0x78C440"); }
    }

    [Token(Token = "0x6010202")]
    [Address(RVA = "0xEDBE10", Offset = "0xEDA810", VA = "0x180EDBE10")]
    protected SeasonalPerkData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010202 token=0x6010202 RVA=0xEDBE10");
    }
}
