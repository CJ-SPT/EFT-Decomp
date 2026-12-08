// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003686")]
public sealed class MessageWindowContext : BaseWindowContext<bool>
{
    [Token(Token = "0x401173D")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private DefaultUIButton PrimaryButton__BackingField;

    [Token(Token = "0x170036CC")]
    public DefaultUIButton PrimaryButton
    {
        [Token(Token = "0x6014E0E")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014E0E nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrimaryButton__BackingField;
        }
        [Token(Token = "0x6014E0F")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E0F token=0x6014E0F RVA=0x7226F0"); }
    }

    [Token(Token = "0x6014E10")]
    [Address(RVA = "0x142B7D0", Offset = "0x142A1D0", VA = "0x18142B7D0")]
    public MessageWindowContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E10 token=0x6014E10 RVA=0x142B7D0");
    }
}
