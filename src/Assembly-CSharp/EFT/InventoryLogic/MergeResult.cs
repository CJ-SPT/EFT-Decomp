// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030A4")]
public sealed class MergeResult
    : ISyncOperationResult,
        ISyncOperation,
        IRollable,
        IOperationResult,
        ITransferOrMergeResult,
        IItemOperationResult
{
    [Token(Token = "0x400FEA1")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400FEA2")]
    [FieldOffset(Offset = "0x18")]
    public readonly Item TargetItem;

    [Token(Token = "0x400FEA3")]
    [FieldOffset(Offset = "0x20")]
    private readonly ItemController _itemController;

    [Token(Token = "0x400FEA4")]
    [FieldOffset(Offset = "0x28")]
    private readonly RemoveResult _removeResult;

    [Token(Token = "0x400FEA5")]
    [FieldOffset(Offset = "0x30")]
    private readonly TransferResult _transferResult;

    [Token(Token = "0x17002FC2")]
    public ItemAddress From
    {
        [Token(Token = "0x6012953")]
        [Address(RVA = "0x1169EC0", Offset = "0x11688C0", VA = "0x181169EC0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012953 token=0x6012953 RVA=0x1169EC0"); }
    }

    [Token(Token = "0x17002FC3")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EItem
    {
        [Token(Token = "0x6012954")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "9")]
        get
        {
            // Reimplemented token=0x06012954 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item;
        }
    }

    [Token(Token = "0x17002FC4")]
    private Item EFT_002EInventoryLogic_002EITransferOrMergeResult_002ETargetItem
    {
        [Token(Token = "0x6012955")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06012955 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetItem;
        }
    }

    [Token(Token = "0x17002FC5")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EResultItem
    {
        [Token(Token = "0x6012956")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "10")]
        get
        {
            // Reimplemented token=0x06012956 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetItem;
        }
    }

    [Token(Token = "0x6012957")]
    [Address(RVA = "0x1169EE0", Offset = "0x11688E0", VA = "0x181169EE0")]
    public MergeResult(Item item, Item targetItem, ItemController itemController, TransferResult transferResult, RemoveResult removeResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012957 token=0x6012957 RVA=0x1169EE0");
    }

    [Token(Token = "0x6012958")]
    [Address(RVA = "0x116A080", Offset = "0x1168A80", VA = "0x18116A080", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012958 token=0x6012958 RVA=0x116A080");
    }

    [Token(Token = "0x6012959")]
    [Address(RVA = "0x116A1D0", Offset = "0x1168BD0", VA = "0x18116A1D0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012959 token=0x6012959 RVA=0x116A1D0");
    }

    [Token(Token = "0x601295A")]
    [Address(RVA = "0x116A210", Offset = "0x1168C10", VA = "0x18116A210", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601295A token=0x601295A RVA=0x116A210");
    }

    [Token(Token = "0x601295B")]
    [Address(RVA = "0x116A2B0", Offset = "0x1168CB0", VA = "0x18116A2B0", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601295B token=0x601295B RVA=0x116A2B0");
    }
}
