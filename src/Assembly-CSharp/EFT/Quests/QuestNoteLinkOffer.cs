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

[Token(Token = "0x20042A9")]
public sealed class QuestNoteLinkOffer : QuestNoteLinkItemBase
{
    [Token(Token = "0x4015838")]
    [FieldOffset(Offset = "0x40")]
    public readonly MongoID TraderId;

    [Token(Token = "0x4015839")]
    [FieldOffset(Offset = "0x58")]
    private readonly FlatItem[] _flatItem;

    [Token(Token = "0x17003F26")]
    public override ELinkedItemType Type
    {
        [Token(Token = "0x60194AE")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194AE token=0x60194AE RVA=0x90B070"); }
    }

    [Token(Token = "0x60194AF")]
    [Address(RVA = "0x1A168C0", Offset = "0x1A152C0", VA = "0x181A168C0")]
    [JsonConstructor]
    private QuestNoteLinkOffer(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("traderId")] MongoID traderId,
        [JsonProperty("item")] FlatItem[] item,
        [JsonProperty("quests")] IEnumerable<string> quests
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194AF token=0x60194AF RVA=0x1A168C0");
    }

    [Token(Token = "0x60194B0")]
    [Address(RVA = "0x1A169D0", Offset = "0x1A153D0", VA = "0x181A169D0", Slot = "5")]
    protected override Item CreateItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B0 token=0x60194B0 RVA=0x1A169D0");
    }
}
