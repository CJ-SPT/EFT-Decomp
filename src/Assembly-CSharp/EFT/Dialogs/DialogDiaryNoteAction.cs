// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200340E")]
public sealed class DialogDiaryNoteAction : DialogQuestAction
{
    [Token(Token = "0x4010AC1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private string NoteId__BackingField;

    [Token(Token = "0x1700338E")]
    [JsonProperty("value")]
    public string NoteId
    {
        [Token(Token = "0x6013BF2")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BF2 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoteId__BackingField;
        }
        [Token(Token = "0x6013BF3")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BF3 token=0x6013BF3 RVA=0x7397B0"); }
    }

    [Token(Token = "0x1700338F")]
    public override EActionType Type
    {
        [Token(Token = "0x6013BF4")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BF4 token=0x6013BF4 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6013BF5")]
    [Address(RVA = "0x1299130", Offset = "0x1297B30", VA = "0x181299130")]
    public DialogDiaryNoteAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BF5 token=0x6013BF5 RVA=0x1299130");
    }
}
