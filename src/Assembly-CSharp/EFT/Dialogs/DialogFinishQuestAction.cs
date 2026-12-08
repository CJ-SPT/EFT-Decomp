// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x200340F")]
public class DialogFinishQuestAction : DialogQuestAction
{
    [Token(Token = "0x17003390")]
    public override EActionType Type
    {
        [Token(Token = "0x6013BF6")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BF6 token=0x6013BF6 RVA=0xB5B940"); }
    }

    [Token(Token = "0x17003391")]
    public virtual bool Generated
    {
        [Token(Token = "0x6013BF7")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013BF7 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013BF8")]
    [Address(RVA = "0x1299240", Offset = "0x1297C40", VA = "0x181299240", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BF8 token=0x6013BF8 RVA=0x1299240");
    }

    [Token(Token = "0x6013BF9")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public DialogFinishQuestAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BF9 token=0x6013BF9 RVA=0x1298800");
    }
}
