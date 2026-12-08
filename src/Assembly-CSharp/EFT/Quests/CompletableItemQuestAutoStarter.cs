// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200416A")]
public abstract class CompletableItemQuestAutoStarter : IQuestAutoStarter
{
    [Token(Token = "0x401543E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<QuestTemplate> m_OnQuestAutoStartCondition;

    [Token(Token = "0x401543F")]
    [FieldOffset(Offset = "0x18")]
    private readonly Profile _profile;

    [Token(Token = "0x4015440")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly Func<string, bool> CanAutoStartQuest__BackingField;

    [Token(Token = "0x17003E30")]
    protected Func<string, bool> CanAutoStartQuest
    {
        [Token(Token = "0x6018ED9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018ED9 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanAutoStartQuest__BackingField;
        }
    }

    [Token(Token = "0x1400050F")]
    public event Action<QuestTemplate> OnQuestAutoStartCondition
    {
        [Token(Token = "0x6018ED7")]
        [Address(RVA = "0x19CF030", Offset = "0x19CDA30", VA = "0x1819CF030", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ED7 token=0x6018ED7 RVA=0x19CF030"); }
        [Token(Token = "0x6018ED8")]
        [Address(RVA = "0x19CF140", Offset = "0x19CDB40", VA = "0x1819CF140", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ED8 token=0x6018ED8 RVA=0x19CF140"); }
    }

    [Token(Token = "0x6018EDA")]
    [Address(RVA = "0x19CF250", Offset = "0x19CDC50", VA = "0x1819CF250")]
    public CompletableItemQuestAutoStarter(Profile profile, Func<string, bool> canAutoStartQuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EDA token=0x6018EDA RVA=0x19CF250");
    }

    [Token(Token = "0x6018EDB")]
    [Address(RVA = "0x19CF300", Offset = "0x19CDD00", VA = "0x1819CF300", Slot = "6")]
    public void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EDB token=0x6018EDB RVA=0x19CF300");
    }

    [Token(Token = "0x6018EDC")]
    [Address(RVA = "0x19CF390", Offset = "0x19CDD90", VA = "0x1819CF390", Slot = "7")]
    public void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EDC token=0x6018EDC RVA=0x19CF390");
    }

    [Token(Token = "0x6018EDD")]
    [Address(RVA = "0x8E3730", Offset = "0x8E2130", VA = "0x1808E3730")]
    protected void RaiseAutoStartEvent(QuestTemplate questTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EDD token=0x6018EDD RVA=0x8E3730");
    }

    [Token(Token = "0x6018EDE")]
    protected abstract void CompletableItemProgressChange(MongoID itemId, bool completed);
}
