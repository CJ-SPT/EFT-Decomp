// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CAE")]
public struct AchievementConditionValueChangedData
{
    [Token(Token = "0x400A77D")]
    [FieldOffset(Offset = "0x0")]
    public int QuestId;

    [Token(Token = "0x400A77E")]
    [FieldOffset(Offset = "0x4")]
    public EQuestStatus Status;

    [Token(Token = "0x400A77F")]
    [FieldOffset(Offset = "0x8")]
    public MongoID ConditionId;

    [Token(Token = "0x400A780")]
    [FieldOffset(Offset = "0x20")]
    public double Value;

    [Token(Token = "0x400A781")]
    [FieldOffset(Offset = "0x28")]
    public bool Notify;

    [Token(Token = "0x600BDA4")]
    [Address(RVA = "0x912680", Offset = "0x911080", VA = "0x180912680")]
    public AchievementConditionValueChangedData(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDA4 token=0x600BDA4 RVA=0x912680");
    }
}
