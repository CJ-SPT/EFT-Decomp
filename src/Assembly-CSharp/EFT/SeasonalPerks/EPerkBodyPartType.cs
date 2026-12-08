// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002967")]
[JsonConverter(typeof(EnumConverter<EPerkBodyPartType>))]
public enum EPerkBodyPartType : byte
{
    [Token(Token = "0x400E45C")]
    [JsonEnumName("arms")]
    Arms,

    [Token(Token = "0x400E45D")]
    [JsonEnumName("legs")]
    Legs,
}
