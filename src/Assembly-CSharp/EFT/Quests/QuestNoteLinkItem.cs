// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20042A8")]
public sealed class QuestNoteLinkItem : QuestNoteLinkItemBase
{
    [Token(Token = "0x4015837")]
    [FieldOffset(Offset = "0x40")]
    private readonly MongoID _templateID;

    [Token(Token = "0x17003F25")]
    public override ELinkedItemType Type
    {
        [Token(Token = "0x60194AB")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194AB token=0x60194AB RVA=0x6C36F0"); }
    }

    [Token(Token = "0x60194AC")]
    [Address(RVA = "0x1A166A0", Offset = "0x1A150A0", VA = "0x181A166A0")]
    [JsonConstructor]
    private QuestNoteLinkItem(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("templateId")] MongoID templateId,
        [JsonProperty("quests")] IEnumerable<string> quests
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194AC token=0x60194AC RVA=0x1A166A0");
    }

    [Token(Token = "0x60194AD")]
    [Address(RVA = "0x1A16740", Offset = "0x1A15140", VA = "0x181A16740", Slot = "5")]
    protected override Item CreateItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194AD token=0x60194AD RVA=0x1A16740");
    }
}
