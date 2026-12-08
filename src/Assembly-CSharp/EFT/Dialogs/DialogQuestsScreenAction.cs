// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003416")]
public sealed class DialogQuestsScreenAction : DialogNotifiedAction
{
    [Token(Token = "0x1700339D")]
    public override bool IsQuitAction
    {
        [Token(Token = "0x6013C15")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x06013C15 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1700339E")]
    public override EActionType Type
    {
        [Token(Token = "0x6013C16")]
        [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C16 token=0x6013C16 RVA=0xDBF4E0"); }
    }

    [Token(Token = "0x6013C17")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public DialogQuestsScreenAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C17 token=0x6013C17 RVA=0x1298800");
    }
}
