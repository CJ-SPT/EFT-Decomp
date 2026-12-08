// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x200309B")]
public sealed class RemoveResult : IRemoveToNowhereResult, IItemOperationResult, IOperationResult, IRollable, ISyncOperation
{
    [Token(Token = "0x400FE7E")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400FE7F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x400FE80")]
    [FieldOffset(Offset = "0x20")]
    private readonly ItemsCount _itemsCount;

    [Token(Token = "0x400FE81")]
    [FieldOffset(Offset = "0x30")]
    private readonly ItemController _itemController;

    [Token(Token = "0x400FE82")]
    [FieldOffset(Offset = "0x38")]
    private readonly ResizeResult _resizeResult;

    [Token(Token = "0x400FE83")]
    [FieldOffset(Offset = "0x40")]
    private readonly ContainerRemoveResult _removeResult;

    [Token(Token = "0x400FE84")]
    [FieldOffset(Offset = "0x48")]
    [CanBeNull]
    private readonly ChangeVersionResult _changeVersionResult;

    [Token(Token = "0x400FE85")]
    [FieldOffset(Offset = "0x50")]
    private bool _executed;

    [Token(Token = "0x400FE86")]
    [FieldOffset(Offset = "0x51")]
    private bool _finalized;

    [Token(Token = "0x17002FB3")]
    public ItemAddress From
    {
        [Token(Token = "0x601291E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601291E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17002FB4")]
    private ItemsCount EFT_002EInventoryLogic_002EIRemoveToNowhereResult_002EItemsCount
    {
        [Token(Token = "0x601291F")]
        [Address(RVA = "0x1167500", Offset = "0x1165F00", VA = "0x181167500", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601291F token=0x601291F RVA=0x1167500"); }
    }

    [Token(Token = "0x17002FB5")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EItem
    {
        [Token(Token = "0x6012920")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
        get
        {
            // Reimplemented token=0x06012920 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item;
        }
    }

    [Token(Token = "0x17002FB6")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EResultItem
    {
        [Token(Token = "0x6012921")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
        get
        {
            // Reimplemented token=0x06012921 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item;
        }
    }

    [Token(Token = "0x6012922")]
    [Address(RVA = "0x1167510", Offset = "0x1165F10", VA = "0x181167510")]
    public RemoveResult(
        Item item,
        ItemAddress from,
        ItemController itemController,
        ResizeResult resizeResult,
        ContainerRemoveResult removeResult,
        [CanBeNull] ChangeVersionResult changeVersionResult,
        bool executed
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012922 token=0x6012922 RVA=0x1167510");
    }

    [Token(Token = "0x6012923")]
    [Address(RVA = "0x1167800", Offset = "0x1166200", VA = "0x181167800", Slot = "11")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012923 token=0x6012923 RVA=0x1167800");
    }

    [Token(Token = "0x6012924")]
    [Address(RVA = "0x1167AF0", Offset = "0x11664F0", VA = "0x181167AF0", Slot = "10")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012924 token=0x6012924 RVA=0x1167AF0");
    }

    [Token(Token = "0x6012925")]
    [Address(RVA = "0x1167C20", Offset = "0x1166620", VA = "0x181167C20", Slot = "8")]
    public void RaiseEvents(IItemOwner itemController, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012925 token=0x6012925 RVA=0x1167C20");
    }

    [Token(Token = "0x6012926")]
    [Address(RVA = "0x1167D40", Offset = "0x1166740", VA = "0x181167D40", Slot = "9")]
    public bool CanExecute(ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012926 token=0x6012926 RVA=0x1167D40");
    }
}
