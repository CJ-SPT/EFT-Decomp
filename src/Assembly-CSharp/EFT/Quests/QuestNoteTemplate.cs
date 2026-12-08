// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x200424F")]
public sealed class QuestNoteTemplate
{
    [Token(Token = "0x40156C1")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID Id;

    [Token(Token = "0x40156C2")]
    [FieldOffset(Offset = "0x28")]
    public readonly string ChapterId;

    [Token(Token = "0x40156C3")]
    [FieldOffset(Offset = "0x30")]
    public readonly string Locale;

    [Token(Token = "0x40156C4")]
    [FieldOffset(Offset = "0x38")]
    public readonly IEnumerable<QuestNoteLink> Links;

    [Token(Token = "0x6019315")]
    [Address(RVA = "0x19FEC80", Offset = "0x19FD680", VA = "0x1819FEC80")]
    [JsonConstructor]
    private QuestNoteTemplate(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("chapterId")] string chapterId,
        [JsonProperty("links")] QuestNoteLinksData linksData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019315 token=0x6019315 RVA=0x19FEC80");
    }
}
