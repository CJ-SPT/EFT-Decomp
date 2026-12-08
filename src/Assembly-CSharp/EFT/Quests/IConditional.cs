// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004221")]
public interface IConditional
{
    [Token(Token = "0x17003EAD")]
    string Id
    {
        [Token(Token = "0x60191FD")]
        get;
    }

    [Token(Token = "0x17003EAE")]
    ConditionsDict Conditions
    {
        [Token(Token = "0x60191FE")]
        get;
    }

    [Token(Token = "0x17003EAF")]
    ConditionCounterManager ConditionCountersManager
    {
        [Token(Token = "0x60191FF")]
        get;
    }

    [Token(Token = "0x17003EB0")]
    Dictionary<Condition, ConditionProgressChecker> ProgressCheckers
    {
        [Token(Token = "0x6019200")]
        get;
    }

    [Token(Token = "0x17003EB1")]
    CompletedConditionsCollection CompletedConditions
    {
        [Token(Token = "0x6019201")]
        get;
    }

    [Token(Token = "0x17003EB2")]
    EQuestStatus QuestStatus
    {
        [Token(Token = "0x6019202")]
        get;
    }

    [Token(Token = "0x17003EB3")]
    EQuestStatus[] CurrentStatusTransitions
    {
        [Token(Token = "0x6019203")]
        get;
    }

    [Token(Token = "0x17003EB4")]
    ETaskPlayerSide PlayerSide
    {
        [Token(Token = "0x6019204")]
        get;
    }

    [Token(Token = "0x17003EB5")]
    bool InstantComplete
    {
        [Token(Token = "0x6019205")]
        get;
    }

    [Token(Token = "0x6019206")]
    bool IsDone();

    [Token(Token = "0x6019207")]
    void SetStatus(EQuestStatus status, bool notify, bool fromServer);

    [Token(Token = "0x6019208")]
    void CheckForStatusChange(bool fromServer, bool canFail, bool notify = true);

    [Token(Token = "0x6019209")]
    bool CheckVisibilityStatus(Condition condition);

    [Token(Token = "0x601920A")]
    void DisconnectConditions();

    [Token(Token = "0x601920B")]
    Condition GetCondition(MongoID conditionId);

    [Token(Token = "0x601920C")]
    Condition GetVisibilityCondition(MongoID conditionId);

    [Token(Token = "0x601920D")]
    bool IsConditionDone(Condition condition);
}
