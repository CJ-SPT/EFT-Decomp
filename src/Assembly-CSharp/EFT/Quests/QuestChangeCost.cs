// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x200426E")]
public struct QuestChangeCost
{
    [Token(Token = "0x40157A3")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("templateId")]
    public MongoID TemplateId;

    [Token(Token = "0x40157A4")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("count")]
    public int Count;
}
