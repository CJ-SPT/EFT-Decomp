// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20042A7")]
public sealed class QuestNoteLinkCraft : QuestNoteLinkItemBase
{
    [Token(Token = "0x4015835")]
    [FieldOffset(Offset = "0x40")]
    public readonly EAreaType Area;

    [Token(Token = "0x4015836")]
    [FieldOffset(Offset = "0x48")]
    private readonly FlatItem[] _flatItem;

    [Token(Token = "0x17003F24")]
    public override ELinkedItemType Type
    {
        [Token(Token = "0x60194A8")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A8 token=0x60194A8 RVA=0xB5B000"); }
    }

    [Token(Token = "0x60194A9")]
    [Address(RVA = "0x1A16530", Offset = "0x1A14F30", VA = "0x181A16530")]
    [JsonConstructor]
    private QuestNoteLinkCraft(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("area")] EAreaType area,
        [JsonProperty("item")] FlatItem[] item,
        [JsonProperty("quests")] IEnumerable<string> quests
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194A9 token=0x60194A9 RVA=0x1A16530");
    }

    [Token(Token = "0x60194AA")]
    [Address(RVA = "0x1A165D0", Offset = "0x1A14FD0", VA = "0x181A165D0", Slot = "5")]
    protected override Item CreateItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194AA token=0x60194AA RVA=0x1A165D0");
    }
}
