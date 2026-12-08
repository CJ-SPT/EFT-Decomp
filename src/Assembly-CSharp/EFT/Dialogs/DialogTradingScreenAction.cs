// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x200341E")]
public sealed class DialogTradingScreenAction : DialogNotifiedAction
{
    [Token(Token = "0x170033B3")]
    public override bool IsQuitAction
    {
        [Token(Token = "0x6013C46")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x06013C46 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170033B4")]
    public override EActionType Type
    {
        [Token(Token = "0x6013C47")]
        [Address(RVA = "0xD47590", Offset = "0xD45F90", VA = "0x180D47590", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C47 token=0x6013C47 RVA=0xD47590"); }
    }

    [Token(Token = "0x6013C48")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public DialogTradingScreenAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C48 token=0x6013C48 RVA=0x1298800");
    }
}
