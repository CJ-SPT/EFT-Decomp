// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Quests;

[Token(Token = "0x2004223")]
public sealed class MainQuest : Quest
{
    [Token(Token = "0x4015608")]
    [FieldOffset(Offset = "0x98")]
    private QuestChapter _chapter;

    [Token(Token = "0x4015609")]
    [FieldOffset(Offset = "0xA0")]
    private readonly QuestBook _questBook;

    [Token(Token = "0x17003EB6")]
    public QuestChapter Chapter
    {
        [Token(Token = "0x6019217")]
        [Address(RVA = "0x19E7F70", Offset = "0x19E6970", VA = "0x1819E7F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019217 token=0x6019217 RVA=0x19E7F70"); }
    }

    [Token(Token = "0x17003EB7")]
    public override string Name
    {
        [Token(Token = "0x601921A")]
        [Address(RVA = "0x19E8440", Offset = "0x19E6E40", VA = "0x1819E8440", Slot = "40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601921A token=0x601921A RVA=0x19E8440"); }
    }

    [Token(Token = "0x6019216")]
    [Address(RVA = "0x19E7E70", Offset = "0x19E6870", VA = "0x1819E7E70")]
    public MainQuest(
        QuestBook questBook,
        QuestTemplate template,
        QuestStatusData statusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters,
        bool fromServer,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019216 token=0x6019216 RVA=0x19E7E70");
    }

    [Token(Token = "0x6019218")]
    [Address(RVA = "0x19E8200", Offset = "0x19E6C00", VA = "0x1819E8200", Slot = "36")]
    public override bool IsConditionDone(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019218 token=0x6019218 RVA=0x19E8200");
    }

    [Token(Token = "0x6019219")]
    [Address(RVA = "0x19E8250", Offset = "0x19E6C50", VA = "0x1819E8250", Slot = "37")]
    public override bool TryGetStatusNote(EQuestStatus status, out MongoID noteId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019219 token=0x6019219 RVA=0x19E8250");
    }

    [Token(Token = "0x601921B")]
    [Address(RVA = "0x19E84A0", Offset = "0x19E6EA0", VA = "0x1819E84A0")]
    public void SetIconSprite(Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601921B token=0x601921B RVA=0x19E84A0");
    }
}
