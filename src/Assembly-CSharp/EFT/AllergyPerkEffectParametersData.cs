// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C72")]
[GenerateBinarySerialization]
public sealed class AllergyPerkEffectParametersData
{
    [Token(Token = "0x400A651")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("targetItems", NullValueHandling = NullValueHandling.Ignore)]
    public List<MongoID> TargetItems;

    [Token(Token = "0x600BC5E")]
    [Address(RVA = "0x8FAE60", Offset = "0x8F9860", VA = "0x1808FAE60")]
    public AllergyPerkEffectParametersData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC5E token=0x600BC5E RVA=0x8FAE60");
    }
}
