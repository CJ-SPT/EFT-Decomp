// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.Dialogs;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030CB")]
public sealed class SetDialogProgressResult : ISyncOperationResult, ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FF19")]
    [FieldOffset(Offset = "0x10")]
    public readonly ProgressDialogData DialogData;

    [Token(Token = "0x400FF1A")]
    [FieldOffset(Offset = "0x18")]
    public readonly MongoID? EmbeddedDialogId;

    [Token(Token = "0x400FF1B")]
    [FieldOffset(Offset = "0x38")]
    public readonly IDialogLineActionResult ActionResult;

    [Token(Token = "0x400FF1C")]
    [FieldOffset(Offset = "0x40")]
    public readonly bool Queued;

    [Token(Token = "0x400FF1D")]
    [FieldOffset(Offset = "0x48")]
    private readonly BaseTraderDialogController _dialogController;

    [Token(Token = "0x6012A07")]
    [Address(RVA = "0x1172EC0", Offset = "0x11718C0", VA = "0x181172EC0")]
    public SetDialogProgressResult(
        BaseTraderDialogController dialogController,
        ProgressDialogData dialogData,
        MongoID? embeddedDialogId,
        IDialogLineActionResult actionResult,
        bool queued
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A07 token=0x6012A07 RVA=0x1172EC0");
    }

    [Token(Token = "0x6012A08")]
    [Address(RVA = "0x1173030", Offset = "0x1171A30", VA = "0x181173030", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A08 token=0x6012A08 RVA=0x1173030");
    }

    [Token(Token = "0x6012A09")]
    [Address(RVA = "0x1173150", Offset = "0x1171B50", VA = "0x181173150", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A09 token=0x6012A09 RVA=0x1173150");
    }

    [Token(Token = "0x6012A0A")]
    [Address(RVA = "0x11731E0", Offset = "0x1171BE0", VA = "0x1811731E0", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A0A token=0x6012A0A RVA=0x11731E0");
    }

    [Token(Token = "0x6012A0B")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A0B token=0x6012A0B RVA=0x746A10");
    }
}
