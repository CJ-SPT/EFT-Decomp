// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json;

[Token(Token = "0x2000706")]
[JsonConverter(typeof(EnumConverter<EGameMode>))]
public enum EGameMode
{
    [Token(Token = "0x4002A06")]
    [JsonEnumName("regular")]
    Regular,

    [Token(Token = "0x4002A07")]
    [JsonEnumName("pve")]
    Pve,

    [Token(Token = "0x4002A08")]
    [JsonEnumName("pvp-season")]
    PvpSeason,
}
