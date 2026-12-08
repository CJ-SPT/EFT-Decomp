// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003CCC")]
public sealed class PlayerEquipmentWindowContext : DialogWindowContext
{
    [Token(Token = "0x4013A38")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private string AccountId__BackingField;

    [Token(Token = "0x17003AA6")]
    public string AccountId
    {
        [Token(Token = "0x60171CA")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060171CA nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AccountId__BackingField;
        }
        [Token(Token = "0x60171CB")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171CB token=0x60171CB RVA=0x7226F0"); }
    }

    [Token(Token = "0x60171CC")]
    [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
    public void Init(string accountId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171CC token=0x60171CC RVA=0x7226F0");
    }

    [Token(Token = "0x60171CD")]
    [Address(RVA = "0x142A4A0", Offset = "0x1428EA0", VA = "0x18142A4A0")]
    public PlayerEquipmentWindowContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171CD token=0x60171CD RVA=0x142A4A0");
    }
}
