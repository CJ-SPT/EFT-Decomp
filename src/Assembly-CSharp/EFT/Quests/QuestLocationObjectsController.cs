// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Counters;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200425C")]
public abstract class QuestLocationObjectsController : IDisposable
{
    [Token(Token = "0x40156E0")]
    [FieldOffset(Offset = "0x10")]
    protected readonly IPlayer Player;

    [Token(Token = "0x40156E1")]
    [FieldOffset(Offset = "0x18")]
    protected readonly QuestController QuestController;

    [Token(Token = "0x40156E2")]
    [FieldOffset(Offset = "0x20")]
    protected readonly IReadOnlyList<QuestLocationObject> QuestObjects;

    [Token(Token = "0x40156E3")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<Quest> _trackedQuests;

    [Token(Token = "0x40156E4")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<string, List<QuestLocationObject>> _objectsByConditionKey;

    [Token(Token = "0x17003EEF")]
    protected bool IsScav
    {
        [Token(Token = "0x601934F")]
        [Address(RVA = "0x1A01320", Offset = "0x19FFD20", VA = "0x181A01320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601934F token=0x601934F RVA=0x1A01320"); }
    }

    [Token(Token = "0x6019350")]
    [Address(RVA = "0x1A01380", Offset = "0x19FFD80", VA = "0x181A01380")]
    protected QuestLocationObjectsController(
        IPlayer player,
        QuestController questController,
        IReadOnlyList<QuestLocationObject> questObjects
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019350 token=0x6019350 RVA=0x1A01380");
    }

    [Token(Token = "0x6019351")]
    [Address(RVA = "0x1A01640", Offset = "0x1A00040", VA = "0x181A01640", Slot = "5")]
    public virtual void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019351 token=0x6019351 RVA=0x1A01640");
    }

    [Token(Token = "0x6019352")]
    [Address(RVA = "0x1A01930", Offset = "0x1A00330", VA = "0x181A01930")]
    private void OnConditionValueChanged(Quest quest, EQuestStatus status, Condition condition, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019352 token=0x6019352 RVA=0x1A01930");
    }

    [Token(Token = "0x6019353")]
    [Address(RVA = "0x1A01A50", Offset = "0x1A00450", VA = "0x181A01A50")]
    private void OnNewQuestAdded(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019353 token=0x6019353 RVA=0x1A01A50");
    }

    [Token(Token = "0x6019354")]
    [Address(RVA = "0x1A01AA0", Offset = "0x1A004A0", VA = "0x181A01AA0")]
    private void TrackQuest(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019354 token=0x6019354 RVA=0x1A01AA0");
    }

    [Token(Token = "0x6019355")]
    [Address(RVA = "0x1A01B90", Offset = "0x1A00590", VA = "0x181A01B90")]
    private void OnQuestStatusChanged(Quest quest, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019355 token=0x6019355 RVA=0x1A01B90");
    }

    [Token(Token = "0x6019356")]
    protected abstract void ApplyVisibility(QuestLocationObject questLocationObject);

    [Token(Token = "0x6019357")]
    [Address(RVA = "0x1A01BB0", Offset = "0x1A005B0", VA = "0x181A01BB0")]
    private void RefreshByConditionKey(string conditionKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019357 token=0x6019357 RVA=0x1A01BB0");
    }

    [Token(Token = "0x6019358")]
    [Address(RVA = "0x1A01D90", Offset = "0x1A00790", VA = "0x181A01D90")]
    private void RefreshByQuestId(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019358 token=0x6019358 RVA=0x1A01D90");
    }

    [Token(Token = "0x6019359")]
    [Address(RVA = "0x1A02080", Offset = "0x1A00A80", VA = "0x181A02080", Slot = "7")]
    public virtual bool TryCompleteQuestObjectCondition(QuestLocationObject questLocationObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019359 token=0x6019359 RVA=0x1A02080");
    }

    [Token(Token = "0x601935A")]
    [Address(RVA = "0x1A024E0", Offset = "0x1A00EE0", VA = "0x181A024E0")]
    protected bool IsQuestObjectActive(QuestLocationObject questLocationObject, out Quest quest, out Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601935A token=0x601935A RVA=0x1A024E0");
    }

    [Token(Token = "0x601935B")]
    [Address(RVA = "0x1A02910", Offset = "0x1A01310", VA = "0x181A02910")]
    protected bool TryGetQuest(string questTemplateId, out Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601935B token=0x601935B RVA=0x1A02910");
    }

    [Token(Token = "0x601935C")]
    [Address(RVA = "0x1A02BD0", Offset = "0x1A015D0", VA = "0x181A02BD0")]
    protected bool TryGetCondition(QuestLocationObject questLocationObject, Quest quest, out Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601935C token=0x601935C RVA=0x1A02BD0");
    }

    [Token(Token = "0x601935D")]
    [Address(RVA = "0x1A02D80", Offset = "0x1A01780", VA = "0x181A02D80")]
    private void BuildIndexes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601935D token=0x601935D RVA=0x1A02D80");
    }

    [Token(Token = "0x601935E")]
    [Address(RVA = "0x1A030D0", Offset = "0x1A01AD0", VA = "0x181A030D0")]
    private static void AddToIndex(Dictionary<string, List<QuestLocationObject>> index, string key, QuestLocationObject questLocationObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601935E token=0x601935E RVA=0x1A030D0");
    }

    [Token(Token = "0x601935F")]
    [Address(RVA = "0x1A03250", Offset = "0x1A01C50", VA = "0x181A03250")]
    protected bool IsSearchAndDestroyTargetCompleted(Quest quest, ConditionSearchAndDestroy condition, string targetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601935F token=0x601935F RVA=0x1A03250");
    }

    [Token(Token = "0x6019360")]
    [Address(RVA = "0x1A03430", Offset = "0x1A01E30", VA = "0x181A03430")]
    protected bool TrySetSearchAndDestroyTargetCompleted(Quest quest, ConditionSearchAndDestroy condition, string targetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019360 token=0x6019360 RVA=0x1A03430");
    }

    [Token(Token = "0x6019361")]
    [Address(RVA = "0x1A03720", Offset = "0x1A02120", VA = "0x181A03720")]
    private CountersCollection GetSearchAndDestroyCountersCollection(ConditionSearchAndDestroy condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019361 token=0x6019361 RVA=0x1A03720");
    }

    [Token(Token = "0x6019362")]
    [Address(RVA = "0x1A037B0", Offset = "0x1A021B0", VA = "0x181A037B0")]
    private static bool ContainsSearchAndDestroyTarget(ConditionSearchAndDestroy condition, string targetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019362 token=0x6019362 RVA=0x1A037B0");
    }

    [Token(Token = "0x6019363")]
    [Address(RVA = "0x1A03890", Offset = "0x1A02290", VA = "0x181A03890")]
    private static string GetConditionKey(string questTemplateId, string conditionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019363 token=0x6019363 RVA=0x1A03890");
    }

    [Token(Token = "0x6019364")]
    [Address(RVA = "0x1A03910", Offset = "0x1A02310", VA = "0x181A03910", Slot = "8")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019364 token=0x6019364 RVA=0x1A03910");
    }
}
