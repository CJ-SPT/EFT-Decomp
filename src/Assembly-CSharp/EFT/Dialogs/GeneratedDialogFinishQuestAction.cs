// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003420")]
public sealed class GeneratedDialogFinishQuestAction : DialogFinishQuestAction
{
    [Token(Token = "0x170033B8")]
    public override bool Generated
    {
        [Token(Token = "0x6013C50")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013C50 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6013C51")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public GeneratedDialogFinishQuestAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C51 token=0x6013C51 RVA=0x1298800");
    }

    [Token(Token = "0x6013C52")]
    [Address(RVA = "0x1298810", Offset = "0x1297210", VA = "0x181298810")]
    public GeneratedDialogFinishQuestAction(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C52 token=0x6013C52 RVA=0x1298810");
    }
}
