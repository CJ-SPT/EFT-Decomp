// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003085")]
public sealed class RemoveSuboperation : IOneItemOperation, IInventoryOperation, ISubOperation
{
    [Token(Token = "0x400FE47")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400FE48")]
    [FieldOffset(Offset = "0x18")]
    private readonly ItemAddress _from;

    [Token(Token = "0x400FE49")]
    [FieldOffset(Offset = "0x20")]
    private readonly IInventoryOperation _baseInventoryOperation;

    [Token(Token = "0x17002F77")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012898")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x06012898 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17002F78")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012899")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06012899 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x17002F79")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x601289A")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0601289A nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17002F7A")]
    private IInventoryOperation EFT_002EInventoryLogic_002EOperations_002EISubOperation_002EBaseInventoryOperation
    {
        [Token(Token = "0x601289B")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x0601289B nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._baseInventoryOperation;
        }
    }

    [Token(Token = "0x601289C")]
    [Address(RVA = "0x11632C0", Offset = "0x1161CC0", VA = "0x1811632C0")]
    public RemoveSuboperation(Item item, IInventoryOperation baseInventoryOperation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601289C token=0x601289C RVA=0x11632C0");
    }
}
