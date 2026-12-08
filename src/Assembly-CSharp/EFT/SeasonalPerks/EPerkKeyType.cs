// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002968")]
[JsonConverter(typeof(EnumConverter<EPerkKeyType>))]
public enum EPerkKeyType : byte
{
	[Token(Token = "0x400E45F")]
	[JsonEnumName("mechanical")]
	Mechanical,
	[Token(Token = "0x400E460")]
	[JsonEnumName("electronic")]
	Electronic
}
