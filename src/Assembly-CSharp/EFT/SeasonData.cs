// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20017D9")]
public sealed class SeasonData
{
    [Token(Token = "0x4008EED")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public MongoID Id;

    [Token(Token = "0x4008EEE")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("startTs")]
    public int StartTimestamp;

    [Token(Token = "0x4008EEF")]
    [FieldOffset(Offset = "0x2C")]
    [JsonProperty("endTs")]
    public int EndTimestamp;

    [Token(Token = "0x4008EF0")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("seasonalRewards")]
    public SeasonalRewardTemplate[] SeasonalRewards;

    [Token(Token = "0x6009958")]
    [Address(RVA = "0x252D090", Offset = "0x252BA90", VA = "0x18252D090")]
    public SeasonData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009958 token=0x6009958 RVA=0x252D090");
    }
}
