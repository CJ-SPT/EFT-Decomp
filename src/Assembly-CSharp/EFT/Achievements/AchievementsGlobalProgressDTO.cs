// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Achievements;

[Token(Token = "0x20042BE")]
public struct AchievementsGlobalProgressDTO
{
	[Token(Token = "0x401588A")]
	[FieldOffset(Offset = "0x0")]
	[JsonProperty("elements")]
	public Dictionary<MongoID, float> Data;
}
