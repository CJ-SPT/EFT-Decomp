// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200309D")]
public abstract class ItemInContainerOperationResult : IOperationResult, IRollable
{
    [Token(Token = "0x400FE91")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400FE92")]
    [FieldOffset(Offset = "0x18")]
    public readonly ItemAddress Address;

    [Token(Token = "0x400FE93")]
    [FieldOffset(Offset = "0x20")]
    private readonly bool _simulated;

    [Token(Token = "0x400FE94")]
    [FieldOffset(Offset = "0x21")]
    private bool _rolledBack;

    [Token(Token = "0x6012935")]
    [Address(RVA = "0x1168F90", Offset = "0x1167990", VA = "0x181168F90")]
    protected ItemInContainerOperationResult(Item item, ItemAddress address, bool simulated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012935 token=0x6012935 RVA=0x1168F90");
    }

    [Token(Token = "0x6012936")]
    [Address(RVA = "0x1169050", Offset = "0x1167A50", VA = "0x181169050", Slot = "6")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012936 token=0x6012936 RVA=0x1169050");
    }

    [Token(Token = "0x6012937")]
    [Address(RVA = "0x1169180", Offset = "0x1167B80", VA = "0x181169180", Slot = "4")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012937 token=0x6012937 RVA=0x1169180");
    }

    [Token(Token = "0x6012938")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012938 token=0x6012938 RVA=0x746A10");
    }

    [Token(Token = "0x6012939")]
    protected abstract void RaiseEventsInternal(IItemOwner controller, CommandStatus status);

    [Token(Token = "0x601293A")]
    protected abstract void RollBackInternal();
}
