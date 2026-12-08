// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x2004192")]
[JsonConverter(typeof(EnumConverter<ECompareMethod>))]
public enum ECompareMethod
{
    [Token(Token = "0x40154A0")]
    [JsonEnumName(">=")]
    MoreOrEqual,

    [Token(Token = "0x40154A1")]
    [JsonEnumName("==")]
    Equal,

    [Token(Token = "0x40154A2")]
    [JsonEnumName("!=")]
    NotEqual,

    [Token(Token = "0x40154A3")]
    [JsonEnumName(">")]
    More,

    [Token(Token = "0x40154A4")]
    [JsonEnumName("<")]
    Less,

    [Token(Token = "0x40154A5")]
    [JsonEnumName("<=")]
    LessOrEqual,
}
