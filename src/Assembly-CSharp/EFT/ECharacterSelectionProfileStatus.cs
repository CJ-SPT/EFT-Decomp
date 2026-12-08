// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20021D2")]
[JsonConverter(typeof(EnumConverter<ECharacterSelectionProfileStatus>))]
public enum ECharacterSelectionProfileStatus
{
    [Token(Token = "0x400C2EF")]
    [JsonEnumName("locked")]
    Locked,

    [Token(Token = "0x400C2F0")]
    [JsonEnumName("empty")]
    Empty,

    [Token(Token = "0x400C2F1")]
    [JsonEnumName("available")]
    Available,

    [Token(Token = "0x400C2F2")]
    [JsonEnumName("in_raid")]
    InRaid,

    [Token(Token = "0x400C2F3")]
    [JsonEnumName("available_for_purchase")]
    AvailableForPurchase,
}
