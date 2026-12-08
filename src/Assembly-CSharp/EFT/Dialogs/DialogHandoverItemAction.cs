// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003410")]
public sealed class DialogHandoverItemAction : DialogQuestConditionAction
{
    [Token(Token = "0x4010AC2")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool PartialHandover__BackingField;

    [Token(Token = "0x17003392")]
    public override EActionType Type
    {
        [Token(Token = "0x6013BFC")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BFC token=0x6013BFC RVA=0x90B070"); }
    }

    [Token(Token = "0x17003393")]
    [JsonProperty("partialHandover")]
    public bool PartialHandover
    {
        [Token(Token = "0x6013BFD")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BFD nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PartialHandover__BackingField;
        }
        [Token(Token = "0x6013BFE")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013BFE nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PartialHandover__BackingField = value;
        }
    }

    [Token(Token = "0x6013BFA")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public DialogHandoverItemAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BFA token=0x6013BFA RVA=0x1298800");
    }

    [Token(Token = "0x6013BFB")]
    [Address(RVA = "0x1299470", Offset = "0x1297E70", VA = "0x181299470")]
    public DialogHandoverItemAction(string questId, MongoID? conditionId, bool partialHandover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BFB token=0x6013BFB RVA=0x1299470");
    }

    [Token(Token = "0x6013BFF")]
    [Address(RVA = "0x1299580", Offset = "0x1297F80", VA = "0x181299580", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BFF token=0x6013BFF RVA=0x1299580");
    }
}
