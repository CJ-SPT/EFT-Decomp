// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004253")]
public abstract class QuestNoteLinkItemBase : QuestNoteLink
{
    [Token(Token = "0x40156CE")]
    [FieldOffset(Offset = "0x30")]
    private Item _item;

    [Token(Token = "0x40156CF")]
    [FieldOffset(Offset = "0x38")]
    private ItemController _controller;

    [Token(Token = "0x17003EE3")]
    public Item Item
    {
        [Token(Token = "0x6019320")]
        [Address(RVA = "0x19FF190", Offset = "0x19FDB90", VA = "0x1819FF190")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019320 token=0x6019320 RVA=0x19FF190"); }
    }

    [Token(Token = "0x17003EE4")]
    public ItemController Controller
    {
        [Token(Token = "0x6019321")]
        [Address(RVA = "0x19FF1B0", Offset = "0x19FDBB0", VA = "0x1819FF1B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019321 token=0x6019321 RVA=0x19FF1B0"); }
    }

    [Token(Token = "0x6019322")]
    [Address(RVA = "0xA97B00", Offset = "0xA96500", VA = "0x180A97B00")]
    protected QuestNoteLinkItemBase(MongoID id, IEnumerable<string> quests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019322 token=0x6019322 RVA=0xA97B00");
    }

    [Token(Token = "0x6019323")]
    [Address(RVA = "0x19FF1D0", Offset = "0x19FDBD0", VA = "0x1819FF1D0")]
    private void CreateItemAndController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019323 token=0x6019323 RVA=0x19FF1D0");
    }

    [Token(Token = "0x6019324")]
    protected abstract Item CreateItem();
}
