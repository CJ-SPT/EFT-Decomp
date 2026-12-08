// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x200201E")]
public sealed class SupplyData : IBasePriceSource
{
    [Token(Token = "0x400BAAC")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("supplyNextTime")]
    public int SupplyNextTime;

    [Token(Token = "0x400BAAD")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("prices")]
    public Dictionary<string, double> MarketPrices;

    [Token(Token = "0x400BAAE")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("currencyCourses")]
    public Dictionary<string, double> CurrencyCourses;

    [Token(Token = "0x600CF97")]
    [Address(RVA = "0xB076E0", Offset = "0xB060E0", VA = "0x180B076E0", Slot = "4")]
    public double GetBasePrice(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF97 token=0x600CF97 RVA=0xB076E0");
    }

    [Token(Token = "0x600CF98")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SupplyData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF98 token=0x600CF98 RVA=0x6C2000");
    }
}
