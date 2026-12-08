// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003090")]
public sealed class DestroyedMainItemIndicatorResult : IDestroyResult, IOperationResult, IRollable
{
    [Token(Token = "0x400FE4E")]
    [FieldOffset(Offset = "0x10")]
    private readonly ItemsCount _itemToDestroy;

    [Token(Token = "0x400FE4F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x400FE50")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly IEnumerable<ItemsCount> ItemsToDestroy__BackingField;

    [Token(Token = "0x17002F8D")]
    public ItemAddress From
    {
        [Token(Token = "0x60128BD")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060128BD nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17002F8E")]
    public ItemAddress To
    {
        [Token(Token = "0x60128BE")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
        get
        {
            // Reimplemented token=0x060128BE nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17002F8F")]
    public bool ItemsDestroyRequired
    {
        [Token(Token = "0x60128BF")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x060128BF nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002F90")]
    public bool DestroysMainItem
    {
        [Token(Token = "0x60128C0")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x060128C0 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002F91")]
    public IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x60128C1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060128C1 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemsToDestroy__BackingField;
        }
    }

    [Token(Token = "0x60128C2")]
    [Address(RVA = "0x1163C50", Offset = "0x1162650", VA = "0x181163C50")]
    public DestroyedMainItemIndicatorResult(Item item, ItemAddress from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128C2 token=0x60128C2 RVA=0x1163C50");
    }

    [Token(Token = "0x60128C3")]
    [Address(RVA = "0x1163E20", Offset = "0x1162820", VA = "0x181163E20", Slot = "7")]
    public bool Contains(Item item, out ItemsCount numberToDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128C3 token=0x60128C3 RVA=0x1163E20");
    }

    [Token(Token = "0x60128C4")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128C4 token=0x60128C4 RVA=0x746A10");
    }

    [Token(Token = "0x60128C5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128C5 token=0x60128C5 RVA=0x6C2000");
    }

    [Token(Token = "0x60128C6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128C6 token=0x60128C6 RVA=0x6C2000");
    }
}
