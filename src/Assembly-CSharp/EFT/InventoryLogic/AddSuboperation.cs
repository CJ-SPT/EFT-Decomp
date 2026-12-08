// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003086")]
public sealed class AddSuboperation : IOneItemOperation, IInventoryOperation, ISubOperation
{
    [Token(Token = "0x400FE4A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400FE4B")]
    [FieldOffset(Offset = "0x18")]
    private readonly ItemAddress _to;

    [Token(Token = "0x400FE4C")]
    [FieldOffset(Offset = "0x20")]
    private readonly IInventoryOperation _baseInventoryOperation;

    [Token(Token = "0x17002F7B")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x601289D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x0601289D nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17002F7C")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x601289E")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get
        {
            // Reimplemented token=0x0601289E nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17002F7D")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x601289F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0601289F nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to;
        }
    }

    [Token(Token = "0x17002F7E")]
    private IInventoryOperation EFT_002EInventoryLogic_002EOperations_002EISubOperation_002EBaseInventoryOperation
    {
        [Token(Token = "0x60128A0")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x060128A0 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._baseInventoryOperation;
        }
    }

    [Token(Token = "0x60128A1")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public AddSuboperation(Item item, ItemAddress to, IInventoryOperation baseInventoryOperation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128A1 token=0x60128A1 RVA=0x8E6B80");
    }
}
