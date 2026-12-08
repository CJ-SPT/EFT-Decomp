// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x20033FE")]
public sealed class EmbeddedDynamicTraderDialog : DynamicTraderDialog
{
    [Token(Token = "0x17003377")]
    protected override bool CanBeEmpty
    {
        [Token(Token = "0x6013BA5")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06013BA5 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6013BA4")]
    [Address(RVA = "0x1293EB0", Offset = "0x12928B0", VA = "0x181293EB0")]
    public EmbeddedDynamicTraderDialog(TraderDialogTemplate template, IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA4 token=0x6013BA4 RVA=0x1293EB0");
    }
}
