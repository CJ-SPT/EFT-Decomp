// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B1")]
public sealed class TransferResult
    : ITransferOrMergeResult,
        IItemOperationResult,
        IOperationResult,
        IRollable,
        ISyncOperationResult,
        ISyncOperation
{
    [Token(Token = "0x400FEB3")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400FEB4")]
    [FieldOffset(Offset = "0x18")]
    public readonly int Count;

    [Token(Token = "0x400FEB5")]
    [FieldOffset(Offset = "0x20")]
    public readonly Item TargetItem;

    [Token(Token = "0x400FEB6")]
    [FieldOffset(Offset = "0x28")]
    private readonly IDestroyResult _destroyResult;

    [Token(Token = "0x400FEB7")]
    [FieldOffset(Offset = "0x30")]
    private readonly ItemController _itemController;

    [Token(Token = "0x400FEB8")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x17002FCF")]
    public ItemAddress From
    {
        [Token(Token = "0x601297F")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601297F nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17002FD0")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EItem
    {
        [Token(Token = "0x6012980")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
        get
        {
            // Reimplemented token=0x06012980 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item;
        }
    }

    [Token(Token = "0x17002FD1")]
    private Item EFT_002EInventoryLogic_002EITransferOrMergeResult_002ETargetItem
    {
        [Token(Token = "0x6012981")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06012981 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetItem;
        }
    }

    [Token(Token = "0x17002FD2")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EResultItem
    {
        [Token(Token = "0x6012982")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06012982 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetItem;
        }
    }

    [Token(Token = "0x6012983")]
    [Address(RVA = "0x116B7B0", Offset = "0x116A1B0", VA = "0x18116B7B0")]
    public TransferResult(Item item, int count, Item targetItem, IDestroyResult destroyResult, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012983 token=0x6012983 RVA=0x116B7B0");
    }

    [Token(Token = "0x6012984")]
    [Address(RVA = "0x116B980", Offset = "0x116A380", VA = "0x18116B980", Slot = "11")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012984 token=0x6012984 RVA=0x116B980");
    }

    [Token(Token = "0x6012985")]
    [Address(RVA = "0x116BAF0", Offset = "0x116A4F0", VA = "0x18116BAF0")]
    public OperationResult<TransferResult> ExecuteWithNewCount(int count, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012985 token=0x6012985 RVA=0x116BAF0");
    }

    [Token(Token = "0x6012986")]
    [Address(RVA = "0x116BBB0", Offset = "0x116A5B0", VA = "0x18116BBB0", Slot = "10")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012986 token=0x6012986 RVA=0x116BBB0");
    }

    [Token(Token = "0x6012987")]
    [Address(RVA = "0x116BC20", Offset = "0x116A620", VA = "0x18116BC20", Slot = "8")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012987 token=0x6012987 RVA=0x116BC20");
    }

    [Token(Token = "0x6012988")]
    [Address(RVA = "0x116BC70", Offset = "0x116A670", VA = "0x18116BC70", Slot = "9")]
    public bool CanExecute(ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012988 token=0x6012988 RVA=0x116BC70");
    }
}
