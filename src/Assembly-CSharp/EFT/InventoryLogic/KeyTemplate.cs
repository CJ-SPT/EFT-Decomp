// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EC2")]
public class KeyTemplate : ItemTemplate, IKeyComponentTemplate
{
    [Token(Token = "0x400F842")]
    [FieldOffset(Offset = "0x148")]
    public int MaximumNumberOfUsage;

    [Token(Token = "0x17002D2C")]
    private int EFT_002EInventoryLogic_002EIKeyComponentTemplate_002EMaximumNumberOfUsage
    {
        [Token(Token = "0x6011F5D")]
        [Address(RVA = "0x729DF0", Offset = "0x7287F0", VA = "0x180729DF0", Slot = "13")]
        get
        {
            // Reimplemented token=0x06011F5D nativeRVA=0x729DF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaximumNumberOfUsage;
        }
    }

    [Token(Token = "0x17002D2D")]
    private string EFT_002EInventoryLogic_002EIKeyComponentTemplate_002EKeyId
    {
        [Token(Token = "0x6011F5E")]
        [Address(RVA = "0x10DD280", Offset = "0x10DBC80", VA = "0x1810DD280", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F5E token=0x6011F5E RVA=0x10DD280"); }
    }

    [Token(Token = "0x6011F5F")]
    [Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
    public KeyTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F5F token=0x6011F5F RVA=0x10B9FC0");
    }
}
