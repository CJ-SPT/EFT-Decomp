// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200301C")]
public class ItemComponent : IItemComponent
{
    [Token(Token = "0x400FCA9")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x17002F2D")]
    public virtual bool Serialized
    {
        [Token(Token = "0x60125A8")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x060125A8 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60125A9")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected ItemComponent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060125A9 token=0x60125A9 RVA=0x700780");
    }
}
