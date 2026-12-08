// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E5D")]
public sealed class BattlePassItemTemplate : StackableItemTemplate
{
    [Token(Token = "0x17002C99")]
    public override int DiscardLimit
    {
        [Token(Token = "0x6011D0D")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "7")]
        get
        {
            // Reimplemented token=0x06011D0D nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }
        [Token(Token = "0x6011D0E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D0E token=0x6011D0E RVA=0x6C2000"); }
    }

    [Token(Token = "0x6011D0F")]
    [Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
    public BattlePassItemTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D0F token=0x6011D0F RVA=0x10B9FC0");
    }
}
