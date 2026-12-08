// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20021EF")]
public struct WelcomePageData
{
    [Token(Token = "0x400C35F")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("titleLocaleKey")]
    public string titleLocaleKey;

    [Token(Token = "0x400C360")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("timeLocaleKey")]
    public string timeLocaleKey;

    [Token(Token = "0x400C361")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("descriptionLocaleKey")]
    public string descriptionLocaleKey;
}
