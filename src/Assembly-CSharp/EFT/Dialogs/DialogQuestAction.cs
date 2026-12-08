// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003413")]
public abstract class DialogQuestAction : DialogNotifiedAction
{
    [Token(Token = "0x4010AC6")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private string QuestId__BackingField;

    [Token(Token = "0x17003399")]
    [JsonProperty("questId")]
    public string QuestId
    {
        [Token(Token = "0x6013C0C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C0C nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestId__BackingField;
        }
        [Token(Token = "0x6013C0D")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C0D token=0x6013C0D RVA=0x72C160"); }
    }

    [Token(Token = "0x1700339A")]
    public override bool Queued
    {
        [Token(Token = "0x6013C0E")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06013C0E nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013C0F")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    protected DialogQuestAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C0F token=0x6013C0F RVA=0x1298800");
    }
}
