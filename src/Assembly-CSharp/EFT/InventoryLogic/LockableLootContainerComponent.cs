// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D92")]
public class LockableLootContainerComponent : ItemComponent
{
    [Token(Token = "0x400F51C")]
    [FieldOffset(Offset = "0x18")]
    private readonly LootableContainer LootableContainer;

    [Token(Token = "0x17002B8A")]
    public bool IsLocked
    {
        [Token(Token = "0x6011987")]
        [Address(RVA = "0x10702F0", Offset = "0x106ECF0", VA = "0x1810702F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011987 token=0x6011987 RVA=0x10702F0"); }
    }

    [Token(Token = "0x17002B8B")]
    public override bool Serialized
    {
        [Token(Token = "0x6011988")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x06011988 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6011989")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public LockableLootContainerComponent(Item item, LootableContainer lootableContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011989 token=0x6011989 RVA=0x6FF8D0");
    }
}
