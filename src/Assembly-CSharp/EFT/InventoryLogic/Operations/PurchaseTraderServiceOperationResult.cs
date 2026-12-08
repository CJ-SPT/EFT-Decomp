// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003169")]
public sealed class PurchaseTraderServiceOperationResult
    : ISyncOperationResult,
        ISyncOperation,
        IRollable,
        IOperationResult,
        IDialogLineActionResult
{
    [Token(Token = "0x40100D8")]
    [FieldOffset(Offset = "0x10")]
    public readonly ETraderServiceType ServiceType;

    [Token(Token = "0x40100D9")]
    [FieldOffset(Offset = "0x18")]
    public readonly string SubServiceId;

    [Token(Token = "0x40100DA")]
    [FieldOffset(Offset = "0x20")]
    public readonly QuestController QuestController;

    [Token(Token = "0x40100DB")]
    [FieldOffset(Offset = "0x28")]
    public readonly InventoryController InventoryController;

    [Token(Token = "0x40100DC")]
    [FieldOffset(Offset = "0x30")]
    private readonly IReadOnlyList<IOperationResult> _operationResults;

    [Token(Token = "0x6012CAC")]
    [Address(RVA = "0x11990C0", Offset = "0x1197AC0", VA = "0x1811990C0")]
    public PurchaseTraderServiceOperationResult(
        ETraderServiceType serviceType,
        string subServiceId,
        QuestController questController,
        InventoryController inventoryController,
        IReadOnlyList<IOperationResult> operationResults
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CAC token=0x6012CAC RVA=0x11990C0");
    }

    [Token(Token = "0x6012CAD")]
    [Address(RVA = "0x1199210", Offset = "0x1197C10", VA = "0x181199210", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CAD token=0x6012CAD RVA=0x1199210");
    }

    [Token(Token = "0x6012CAE")]
    [Address(RVA = "0x1199250", Offset = "0x1197C50", VA = "0x181199250", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CAE token=0x6012CAE RVA=0x1199250");
    }

    [Token(Token = "0x6012CAF")]
    [Address(RVA = "0x11993C0", Offset = "0x1197DC0", VA = "0x1811993C0", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CAF token=0x6012CAF RVA=0x11993C0");
    }

    [Token(Token = "0x6012CB0")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CB0 token=0x6012CB0 RVA=0x746A10");
    }

    [Token(Token = "0x6012CB1")]
    [Address(RVA = "0x1199440", Offset = "0x1197E40", VA = "0x181199440", Slot = "8")]
    public InventoryOperationDescriptor ToDescriptor(IOperationInfo operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CB1 token=0x6012CB1 RVA=0x1199440");
    }

    [Token(Token = "0x6012CB2")]
    [Address(RVA = "0x1199510", Offset = "0x1197F10", VA = "0x181199510", Slot = "9")]
    public Task LoadBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CB2 token=0x6012CB2 RVA=0x1199510");
    }

    [Token(Token = "0x6012CB3")]
    [Address(RVA = "0x11995B0", Offset = "0x1197FB0", VA = "0x1811995B0", Slot = "10")]
    public BaseInventoryCommand GetBaseInventoryCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CB3 token=0x6012CB3 RVA=0x11995B0");
    }
}
