// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D4")]
public sealed class BackendQuestConditionStatusConditionData : BackendDialogNodeConditionData
{
    [Token(Token = "0x40109DD")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string QuestId__BackingField;

    [Token(Token = "0x40109DE")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private MongoID ConditionId__BackingField;

    [Token(Token = "0x40109DF")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsDone__BackingField;

    [Token(Token = "0x17003322")]
    [JsonProperty("questId")]
    public string QuestId
    {
        [Token(Token = "0x6013A80")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A80 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestId__BackingField;
        }
        [Token(Token = "0x6013A81")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A81 token=0x6013A81 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003323")]
    [JsonProperty("conditionId")]
    public MongoID ConditionId
    {
        [Token(Token = "0x6013A82")]
        [Address(RVA = "0xCC4090", Offset = "0xCC2A90", VA = "0x180CC4090")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A82 token=0x6013A82 RVA=0xCC4090"); }
        [Token(Token = "0x6013A83")]
        [Address(RVA = "0x1283D50", Offset = "0x1282750", VA = "0x181283D50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A83 token=0x6013A83 RVA=0x1283D50"); }
    }

    [Token(Token = "0x17003324")]
    [JsonProperty("status")]
    public bool IsDone
    {
        [Token(Token = "0x6013A84")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A84 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDone__BackingField;
        }
        [Token(Token = "0x6013A85")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013A85 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDone__BackingField = value;
        }
    }

    [Token(Token = "0x17003325")]
    public override EConditionType Type
    {
        [Token(Token = "0x6013A86")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A86 token=0x6013A86 RVA=0x90B070"); }
    }

    [Token(Token = "0x6013A87")]
    [Address(RVA = "0x1283DC0", Offset = "0x12827C0", VA = "0x181283DC0", Slot = "5")]
    public override DialogCondition ToDialogCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A87 token=0x6013A87 RVA=0x1283DC0");
    }

    [Token(Token = "0x6013A88")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendQuestConditionStatusConditionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A88 token=0x6013A88 RVA=0x6C2000");
    }
}
