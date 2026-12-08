// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Serializable]
[Token(Token = "0x2004240")]
public class AutoStartQuestsDTO
{
    [Token(Token = "0x4015677")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("quests")]
    public QuestTemplate[] templates;

    [Token(Token = "0x4015678")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("deletedQuestItems")]
    public MongoID[] deletedQuestItems;

    [Token(Token = "0x60192C6")]
    [Address(RVA = "0x19F3F70", Offset = "0x19F2970", VA = "0x1819F3F70")]
    public AutoStartQuestsDTO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192C6 token=0x60192C6 RVA=0x19F3F70");
    }
}
