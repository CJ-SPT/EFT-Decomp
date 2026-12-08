// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003099")]
public sealed class DiscardResult : ISyncOperationResult, ISyncOperation, IRollable, IOperationResult, IItemOperationResult
{
    [Token(Token = "0x400FE78")]
    [FieldOffset(Offset = "0x10")]
    private readonly RemoveResult _removeResult;

    [Token(Token = "0x400FE79")]
    [FieldOffset(Offset = "0x18")]
    [CanBeNull]
    private readonly List<UnbindResult> _unbindResults;

    [Token(Token = "0x400FE7A")]
    [FieldOffset(Offset = "0x20")]
    [CanBeNull]
    private readonly List<SetTagResult> _setTagResults;

    [Token(Token = "0x400FE7B")]
    [FieldOffset(Offset = "0x28")]
    private readonly ItemController _itemController;

    [Token(Token = "0x17002FB0")]
    public Item Item
    {
        [Token(Token = "0x6012911")]
        [Address(RVA = "0xC93B80", Offset = "0xC92580", VA = "0x180C93B80", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012911 token=0x6012911 RVA=0xC93B80"); }
    }

    [Token(Token = "0x17002FB1")]
    public ItemAddress From
    {
        [Token(Token = "0x6012912")]
        [Address(RVA = "0xC93BA0", Offset = "0xC925A0", VA = "0x180C93BA0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012912 token=0x6012912 RVA=0xC93BA0"); }
    }

    [Token(Token = "0x17002FB2")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EResultItem
    {
        [Token(Token = "0x6012913")]
        [Address(RVA = "0xC93B80", Offset = "0xC92580", VA = "0x180C93B80", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012913 token=0x6012913 RVA=0xC93B80"); }
    }

    [Token(Token = "0x6012914")]
    [Address(RVA = "0x11669C0", Offset = "0x11653C0", VA = "0x1811669C0")]
    public DiscardResult(
        RemoveResult removeResult,
        ItemController itemController,
        [CanBeNull] List<UnbindResult> unbindResults,
        [CanBeNull] List<SetTagResult> setTagResults
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012914 token=0x6012914 RVA=0x11669C0");
    }

    [Token(Token = "0x6012915")]
    [Address(RVA = "0x1166B10", Offset = "0x1165510", VA = "0x181166B10", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012915 token=0x6012915 RVA=0x1166B10");
    }

    [Token(Token = "0x6012916")]
    [Address(RVA = "0x1166CA0", Offset = "0x11656A0", VA = "0x181166CA0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012916 token=0x6012916 RVA=0x1166CA0");
    }

    [Token(Token = "0x6012917")]
    [Address(RVA = "0x1166FF0", Offset = "0x11659F0", VA = "0x181166FF0", Slot = "6")]
    public void RaiseEvents(IItemOwner itemController, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012917 token=0x6012917 RVA=0x1166FF0");
    }

    [Token(Token = "0x6012918")]
    [Address(RVA = "0x1167380", Offset = "0x1165D80", VA = "0x181167380", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012918 token=0x6012918 RVA=0x1167380");
    }
}
