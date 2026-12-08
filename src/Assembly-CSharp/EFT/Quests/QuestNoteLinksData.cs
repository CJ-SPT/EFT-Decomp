// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20042AA")]
public sealed class QuestNoteLinksData : QuestNoteLinksDataBase
{
    [Token(Token = "0x60194B1")]
    [Address(RVA = "0x1A16AA0", Offset = "0x1A154A0", VA = "0x181A16AA0")]
    [JsonConstructor]
    private QuestNoteLinksData(
        [JsonProperty("items")] IEnumerable<QuestNoteLinkItem> items,
        [JsonProperty("offers")] IEnumerable<QuestNoteLinkOffer> offers,
        [JsonProperty("crafts")] IEnumerable<QuestNoteLinkCraft> crafts
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B1 token=0x60194B1 RVA=0x1A16AA0");
    }
}
