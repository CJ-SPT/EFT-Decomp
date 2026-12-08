// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033E4")]
[JsonConverter(typeof(EnumConverter<EDialogSide>))]
public enum EDialogSide
{
	[Token(Token = "0x4010A16")]
	[JsonEnumName("Player")]
	Player,
	[Token(Token = "0x4010A17")]
	[JsonEnumName("Npc")]
	Npc
}
