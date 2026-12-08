// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033E3")]
[JsonConverter(typeof(EnumConverter<EDialogEntryPoint>))]
public enum EDialogEntryPoint
{
    [Token(Token = "0x4010A11")]
    [JsonEnumName("InLobby")]
    InLobby,

    [Token(Token = "0x4010A12")]
    [JsonEnumName("InRaid")]
    InRaid,

    [Token(Token = "0x4010A13")]
    [JsonEnumName("ViaRadio")]
    ViaRadio,

    [Token(Token = "0x4010A14")]
    [JsonEnumName("ViaNotebook")]
    ViaNotebook,
}
