// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x200201D")]
public sealed class TraderAssortment : ExchangeRateDTO
{
    [Token(Token = "0x400BAA8")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("items")]
    public FlatItem[] Items;

    [Token(Token = "0x400BAA9")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("barter_scheme")]
    public Dictionary<string, BarterScheme> BarterScheme;

    [Token(Token = "0x400BAAA")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("loyal_level_items")]
    public Dictionary<string, int> LoyaltyLevelItems;

    [Token(Token = "0x400BAAB")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("nextResupply")]
    public int NextResupply;

    [Token(Token = "0x600CF96")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TraderAssortment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF96 token=0x600CF96 RVA=0x6C2000");
    }
}
