// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using EFT.SeasonBP;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031C0")]
public abstract class BattlePassOperationResult : ISyncOperation, IRollable, IMultipleItemsOperation, IInventoryOperation, IOperationResult
{
    [Token(Token = "0x40101D6")]
    [FieldOffset(Offset = "0x10")]
    public readonly BattlePassController BattlePassController;

    [Token(Token = "0x40101D7")]
    [FieldOffset(Offset = "0x18")]
    public readonly BattlePass BattlePass;

    [Token(Token = "0x40101D8")]
    [FieldOffset(Offset = "0x20")]
    public readonly IReadOnlyDictionary<BattlePassItem, int> ItemsToHandover;

    [Token(Token = "0x40101D9")]
    [FieldOffset(Offset = "0x28")]
    private readonly IEnumerable<IRemoveToNowhereResult> _removeResults;

    [Token(Token = "0x17003098")]
    public IEnumerable<Item> Items
    {
        [Token(Token = "0x6012DF5")]
        [Address(RVA = "0x11B0F30", Offset = "0x11AF930", VA = "0x1811B0F30", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DF5 token=0x6012DF5 RVA=0x11B0F30"); }
    }

    [Token(Token = "0x6012DF6")]
    [Address(RVA = "0x11B0F80", Offset = "0x11AF980", VA = "0x1811B0F80")]
    protected BattlePassOperationResult(
        BattlePassController battlePassController,
        BattlePass battlePass,
        [CanBeNull] IEnumerable<IRemoveToNowhereResult> removeResults
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DF6 token=0x6012DF6 RVA=0x11B0F80");
    }

    [Token(Token = "0x6012DF7")]
    [Address(RVA = "0x11B1530", Offset = "0x11AFF30", VA = "0x1811B1530", Slot = "8")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DF7 token=0x6012DF7 RVA=0x11B1530");
    }

    [Token(Token = "0x6012DF8")]
    protected abstract OperationResult ExecuteInternal();

    [Token(Token = "0x6012DF9")]
    [Address(RVA = "0x11B1700", Offset = "0x11B0100", VA = "0x1811B1700", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DF9 token=0x6012DF9 RVA=0x11B1700");
    }

    [Token(Token = "0x6012DFA")]
    [Address(RVA = "0x11B1730", Offset = "0x11B0130", VA = "0x1811B1730", Slot = "10")]
    public virtual void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DFA token=0x6012DFA RVA=0x11B1730");
    }

    [Token(Token = "0x6012DFB")]
    [Address(RVA = "0x11B19D0", Offset = "0x11B03D0", VA = "0x1811B19D0", Slot = "11")]
    public virtual void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DFB token=0x6012DFB RVA=0x11B19D0");
    }
}
