// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E5C")]
public sealed class BattlePassItem : StackableItem
{
    [Token(Token = "0x17002C97")]
    public override bool Undiscardable
    {
        [Token(Token = "0x6011D0A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "22")]
        get
        {
            // Reimplemented token=0x06011D0A nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002C98")]
    public override int? DiscardLimit
    {
        [Token(Token = "0x6011D0B")]
        [Address(RVA = "0x10BA290", Offset = "0x10B8C90", VA = "0x1810BA290", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D0B token=0x6011D0B RVA=0x10BA290"); }
    }

    [Token(Token = "0x6011D0C")]
    [Address(RVA = "0x10BA2D0", Offset = "0x10B8CD0", VA = "0x1810BA2D0")]
    public BattlePassItem(string id, BattlePassItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D0C token=0x6011D0C RVA=0x10BA2D0");
    }
}
