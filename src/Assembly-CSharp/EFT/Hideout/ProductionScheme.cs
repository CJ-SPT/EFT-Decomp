// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002588")]
public sealed class ProductionScheme : BaseHideoutScheme
{
    [Token(Token = "0x400D36C")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("endProduct")]
    public MongoID endProduct;

    [Token(Token = "0x400D36D")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("isEncoded")]
    public bool isEncoded;

    [Token(Token = "0x600EC46")]
    [Address(RVA = "0xD473C0", Offset = "0xD45DC0", VA = "0x180D473C0")]
    public ProductionScheme()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC46 token=0x600EC46 RVA=0xD473C0");
    }
}
