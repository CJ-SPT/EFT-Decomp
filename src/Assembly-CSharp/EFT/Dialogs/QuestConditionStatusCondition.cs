// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200342C")]
public sealed class QuestConditionStatusCondition : DialogCondition
{
    [Token(Token = "0x4010AEF")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string QuestId__BackingField;

    [Token(Token = "0x4010AF0")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private MongoID ConditionId__BackingField;

    [Token(Token = "0x4010AF1")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsDone__BackingField;

    [Token(Token = "0x170033D0")]
    [JsonProperty("QuestId")]
    public string QuestId
    {
        [Token(Token = "0x6013C96")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C96 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestId__BackingField;
        }
        [Token(Token = "0x6013C97")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C97 token=0x6013C97 RVA=0x700780"); }
    }

    [Token(Token = "0x170033D1")]
    [JsonProperty("ConditionId")]
    public MongoID ConditionId
    {
        [Token(Token = "0x6013C98")]
        [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C98 token=0x6013C98 RVA=0x760320"); }
        [Token(Token = "0x6013C99")]
        [Address(RVA = "0x760340", Offset = "0x75ED40", VA = "0x180760340")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C99 token=0x6013C99 RVA=0x760340"); }
    }

    [Token(Token = "0x170033D2")]
    [JsonProperty("Status")]
    public bool IsDone
    {
        [Token(Token = "0x6013C9A")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C9A nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDone__BackingField;
        }
        [Token(Token = "0x6013C9B")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013C9B nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDone__BackingField = value;
        }
    }

    [Token(Token = "0x170033D3")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013C9C")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C9C token=0x6013C9C RVA=0xB5B940"); }
    }

    [Token(Token = "0x6013C94")]
    [Address(RVA = "0x129C280", Offset = "0x129AC80", VA = "0x18129C280")]
    public QuestConditionStatusCondition(string questId, MongoID conditionId, bool isDone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C94 token=0x6013C94 RVA=0x129C280");
    }

    [Token(Token = "0x6013C95")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QuestConditionStatusCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C95 token=0x6013C95 RVA=0x6C2000");
    }

    [Token(Token = "0x6013C9D")]
    [Address(RVA = "0x129C350", Offset = "0x129AD50", VA = "0x18129C350", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C9D token=0x6013C9D RVA=0x129C350");
    }

    [Token(Token = "0x6013C9E")]
    [Address(RVA = "0x129C670", Offset = "0x129B070", VA = "0x18129C670", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C9E token=0x6013C9E RVA=0x129C670");
    }
}
