// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001435")]
[GenerateBinarySerialization]
public sealed class InsuredProfileItems
{
    [Token(Token = "0x4007ADE")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("tid")]
    public string TraderId;

    [Token(Token = "0x4007ADF")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("itemId")]
    public string ItemId;

    [Token(Token = "0x60082FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InsuredProfileItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082FF token=0x60082FF RVA=0x6C2000");
    }
}
