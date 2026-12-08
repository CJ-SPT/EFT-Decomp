// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B4")]
public sealed class FoldResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FECA")]
    [FieldOffset(Offset = "0x10")]
    public readonly FoldableComponent Foldable;

    [Token(Token = "0x400FECB")]
    [FieldOffset(Offset = "0x18")]
    public readonly bool NewValue;

    [Token(Token = "0x400FECC")]
    [FieldOffset(Offset = "0x20")]
    private readonly ResizeResult _resizeResult;

    [Token(Token = "0x6012998")]
    [Address(RVA = "0x116CC00", Offset = "0x116B600", VA = "0x18116CC00")]
    public FoldResult(FoldableComponent foldable, bool newValue, ResizeResult resizeResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012998 token=0x6012998 RVA=0x116CC00");
    }

    [Token(Token = "0x6012999")]
    [Address(RVA = "0x116CCC0", Offset = "0x116B6C0", VA = "0x18116CCC0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012999 token=0x6012999 RVA=0x116CCC0");
    }

    [Token(Token = "0x601299A")]
    [Address(RVA = "0x116CE00", Offset = "0x116B800", VA = "0x18116CE00", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601299A token=0x601299A RVA=0x116CE00");
    }

    [Token(Token = "0x601299B")]
    [Address(RVA = "0x116CEA0", Offset = "0x116B8A0", VA = "0x18116CEA0", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601299B token=0x601299B RVA=0x116CEA0");
    }

    [Token(Token = "0x601299C")]
    [Address(RVA = "0x1167380", Offset = "0x1165D80", VA = "0x181167380", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601299C token=0x601299C RVA=0x1167380");
    }
}
