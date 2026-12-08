// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Trading;

[Serializable]
[Token(Token = "0x200242D")]
public struct TradingItemReference
{
    [Token(Token = "0x400CD23")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("Item")]
    public Item Item;

    [Token(Token = "0x400CD24")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("Count")]
    public int Count;

    [Token(Token = "0x400CD25")]
    [FieldOffset(Offset = "0xC")]
    [JsonProperty("SchemeId")]
    public int SchemeId;
}
