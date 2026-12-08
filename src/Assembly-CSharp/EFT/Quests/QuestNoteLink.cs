// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004251")]
public abstract class QuestNoteLink
{
    [Token(Token = "0x2004252")]
    public enum ELinkedItemType
    {
        [Token(Token = "0x40156CB")]
        Item,

        [Token(Token = "0x40156CC")]
        Craft,

        [Token(Token = "0x40156CD")]
        Offer,
    }

    [Token(Token = "0x40156C8")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID Id;

    [Token(Token = "0x40156C9")]
    [FieldOffset(Offset = "0x28")]
    public readonly IEnumerable<string> Quests;

    [Token(Token = "0x17003EE2")]
    public abstract ELinkedItemType Type
    {
        [Token(Token = "0x601931E")]
        get;
    }

    [Token(Token = "0x601931F")]
    [Address(RVA = "0xA97B00", Offset = "0xA96500", VA = "0x180A97B00")]
    protected QuestNoteLink(MongoID id, IEnumerable<string> quests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601931F token=0x601931F RVA=0xA97B00");
    }
}
