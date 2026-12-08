// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003417")]
public sealed class DialogQuitAction : DialogNotifiedAction
{
    [Token(Token = "0x1700339F")]
    public override bool IsQuitAction
    {
        [Token(Token = "0x6013C18")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x06013C18 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170033A0")]
    public override EActionType Type
    {
        [Token(Token = "0x6013C19")]
        [Address(RVA = "0xC9E750", Offset = "0xC9D150", VA = "0x180C9E750", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C19 token=0x6013C19 RVA=0xC9E750"); }
    }

    [Token(Token = "0x170033A1")]
    public override bool Queued
    {
        [Token(Token = "0x6013C1A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06013C1A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013C1B")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public DialogQuitAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C1B token=0x6013C1B RVA=0x1298800");
    }
}
