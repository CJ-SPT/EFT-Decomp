// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C71")]
[GenerateBinarySerialization]
public sealed class SeasonalPerkEffectParametersData
{
    [Token(Token = "0x400A650")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("allergy", NullValueHandling = NullValueHandling.Ignore)]
    public Dictionary<MongoID, AllergyPerkEffectParametersData> Allergy;

    [Token(Token = "0x600BC5D")]
    [Address(RVA = "0x8FADA0", Offset = "0x8F97A0", VA = "0x1808FADA0")]
    public SeasonalPerkEffectParametersData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC5D token=0x600BC5D RVA=0x8FADA0");
    }
}
