// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030C9")]
public sealed class ApplySortItemsPositionResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FF14")]
    [FieldOffset(Offset = "0x10")]
    private readonly CompoundItem _sortedItem;

    [Token(Token = "0x400FF15")]
    [FieldOffset(Offset = "0x18")]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x400FF16")]
    [FieldOffset(Offset = "0x20")]
    private readonly IEnumerable<ContainerRemoveResult> _removeResults;

    [Token(Token = "0x400FF17")]
    [FieldOffset(Offset = "0x28")]
    private readonly IEnumerable<GridAddResult> _addResults;

    [Token(Token = "0x17002FDB")]
    public IEnumerable<GridAddResult> SortResults
    {
        [Token(Token = "0x60129FD")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060129FD nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._addResults;
        }
    }

    [Token(Token = "0x60129FE")]
    [Address(RVA = "0x11726C0", Offset = "0x11710C0", VA = "0x1811726C0")]
    public ApplySortItemsPositionResult(
        CompoundItem sortedItem,
        IEnumerable<ContainerRemoveResult> removeResults,
        IEnumerable<GridAddResult> addResults,
        InventoryController inventoryController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129FE token=0x60129FE RVA=0x11726C0");
    }

    [Token(Token = "0x60129FF")]
    [Address(RVA = "0x1172810", Offset = "0x1171210", VA = "0x181172810", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129FF token=0x60129FF RVA=0x1172810");
    }

    [Token(Token = "0x6012A00")]
    [Address(RVA = "0x1172950", Offset = "0x1171350", VA = "0x181172950", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A00 token=0x6012A00 RVA=0x1172950");
    }

    [Token(Token = "0x6012A01")]
    [Address(RVA = "0x11729B0", Offset = "0x11713B0", VA = "0x1811729B0", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A01 token=0x6012A01 RVA=0x11729B0");
    }

    [Token(Token = "0x6012A02")]
    [Address(RVA = "0x1172E30", Offset = "0x1171830", VA = "0x181172E30", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A02 token=0x6012A02 RVA=0x1172E30");
    }
}
