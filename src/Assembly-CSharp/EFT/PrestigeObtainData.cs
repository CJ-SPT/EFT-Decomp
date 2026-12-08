// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2001F40")]
public sealed class PrestigeObtainData
{
    [Token(Token = "0x400B6E8")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public MongoID ItemId;

    [Token(Token = "0x400B6E9")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("location")]
    public LocationInGrid LocationInGrid;

    [Token(Token = "0x600CA5B")]
    [Address(RVA = "0xA97B00", Offset = "0xA96500", VA = "0x180A97B00")]
    public PrestigeObtainData(MongoID itemId, LocationInGrid locationInGrid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA5B token=0x600CA5B RVA=0xA97B00");
    }
}
