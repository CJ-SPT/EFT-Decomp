// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x20035CD")]
public class LootPointTemplate
{
    [Token(Token = "0x40113CB")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public string Id;

    [Token(Token = "0x40113CC")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("systemName")]
    public string Name;

    [Token(Token = "0x40113CD")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("filterInclusive")]
    public string[] FilterInclusive;

    [Token(Token = "0x40113CE")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("filterExclusive")]
    public string[] FilterExclusive;

    [Token(Token = "0x6014A90")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LootPointTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A90 token=0x6014A90 RVA=0x6C2000");
    }
}
