// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030A3")]
public sealed class ResizeResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FE9C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400FE9D")]
    [FieldOffset(Offset = "0x18")]
    private readonly ItemAddress _to;

    [Token(Token = "0x400FE9E")]
    [FieldOffset(Offset = "0x20")]
    private readonly ItemManipulator.EResizeAction _resizeAction;

    [Token(Token = "0x400FE9F")]
    [FieldOffset(Offset = "0x28")]
    [CanBeNull]
    private readonly List<Item> _resizedItems;

    [Token(Token = "0x400FEA0")]
    [FieldOffset(Offset = "0x30")]
    private readonly IContainerResizeResult _containerResizeResult;

    [Token(Token = "0x601294E")]
    [Address(RVA = "0x11698C0", Offset = "0x11682C0", VA = "0x1811698C0")]
    public ResizeResult(
        Item item,
        ItemAddress to,
        ItemManipulator.EResizeAction resizeAction,
        [CanBeNull] List<Item> resizedItems,
        IContainerResizeResult containerResizeResult
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601294E token=0x601294E RVA=0x11698C0");
    }

    [Token(Token = "0x601294F")]
    [Address(RVA = "0x1169A20", Offset = "0x1168420", VA = "0x181169A20", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601294F token=0x601294F RVA=0x1169A20");
    }

    [Token(Token = "0x6012950")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012950 token=0x6012950 RVA=0x746A10");
    }

    [Token(Token = "0x6012951")]
    [Address(RVA = "0x1169B80", Offset = "0x1168580", VA = "0x181169B80", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012951 token=0x6012951 RVA=0x1169B80");
    }

    [Token(Token = "0x6012952")]
    [Address(RVA = "0x1169D10", Offset = "0x1168710", VA = "0x181169D10", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012952 token=0x6012952 RVA=0x1169D10");
    }
}
