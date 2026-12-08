// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200427A")]
public sealed class RepeatableQuestTemplate : QuestTemplate
{
    [Token(Token = "0x40157B5")]
    private const string DAILY_QUEST_NAME_PREFIX = "DailyQuestName/";

    [Token(Token = "0x40157B6")]
    [FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private int ExpirationTime__BackingField;

    [Token(Token = "0x17003F18")]
    public override string NameLocaleKey
    {
        [Token(Token = "0x60193F7")]
        [Address(RVA = "0x1A0A670", Offset = "0x1A09070", VA = "0x181A0A670", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193F7 token=0x60193F7 RVA=0x1A0A670"); }
    }

    [Token(Token = "0x17003F19")]
    public int ExpirationTime
    {
        [Token(Token = "0x60193F8")]
        [Address(RVA = "0x729D70", Offset = "0x728770", VA = "0x180729D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060193F8 nativeRVA=0x729D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExpirationTime__BackingField;
        }
        [Token(Token = "0x60193F9")]
        [Address(RVA = "0x729D80", Offset = "0x728780", VA = "0x180729D80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060193F9 nativeRVA=0x729D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExpirationTime__BackingField = value;
        }
    }

    [Token(Token = "0x60193FA")]
    [Address(RVA = "0x1A0A700", Offset = "0x1A09100", VA = "0x181A0A700", Slot = "5")]
    public override Quest CreateNewQuest(
        QuestBook questBook,
        QuestStatusData statusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters,
        bool fromServer,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193FA token=0x60193FA RVA=0x1A0A700");
    }

    [Token(Token = "0x60193FB")]
    [Address(RVA = "0x1A08B00", Offset = "0x1A07500", VA = "0x181A08B00")]
    public RepeatableQuestTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193FB token=0x60193FB RVA=0x1A08B00");
    }
}
