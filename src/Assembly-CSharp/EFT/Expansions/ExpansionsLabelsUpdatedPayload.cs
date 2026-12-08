// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Expansions;

[Token(Token = "0x2002363")]
public sealed class ExpansionsLabelsUpdatedPayload
{
    [Token(Token = "0x400CAEB")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("newOffers")]
    public int NewOffersCount;

    [Token(Token = "0x400CAEC")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("freeOffers")]
    public int FreeOffersCount;

    [Token(Token = "0x400CAED")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("saleOffers")]
    public int SaleOffersCount;

    [Token(Token = "0x600E19B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExpansionsLabelsUpdatedPayload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E19B token=0x600E19B RVA=0x6C2000");
    }
}
