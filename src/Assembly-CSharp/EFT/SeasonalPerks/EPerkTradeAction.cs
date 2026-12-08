// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002966")]
[JsonConverter(typeof(EnumConverter<EPerkTradeAction>))]
public enum EPerkTradeAction : byte
{
    [Token(Token = "0x400E456")]
    [JsonEnumName("buy")]
    Buy,

    [Token(Token = "0x400E457")]
    [JsonEnumName("sell")]
    Sell,

    [Token(Token = "0x400E458")]
    [JsonEnumName("repair")]
    Repair,

    [Token(Token = "0x400E459")]
    [JsonEnumName("insurance")]
    Insurance,

    [Token(Token = "0x400E45A")]
    [JsonEnumName("treatment")]
    Treatment,
}
