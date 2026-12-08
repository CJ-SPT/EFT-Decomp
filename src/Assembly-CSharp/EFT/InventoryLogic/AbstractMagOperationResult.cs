// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030AC")]
public abstract class AbstractMagOperationResult : IMagOperationResult, IOperationResult, IRollable, ISyncOperationResult, ISyncOperation
{
    [Token(Token = "0x400FEA6")]
    [FieldOffset(Offset = "0x10")]
    private readonly ISyncOperationResult _syncOperationResult;

    [Token(Token = "0x17002FC7")]
    public IOperationResult OperationResult
    {
        [Token(Token = "0x6012963")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012963 token=0x6012963 RVA=0x747140"); }
    }

    [Token(Token = "0x6012964")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected AbstractMagOperationResult(ISyncOperationResult operationResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012964 token=0x6012964 RVA=0x700780");
    }

    [Token(Token = "0x6012965")]
    [Address(RVA = "0x116A330", Offset = "0x1168D30", VA = "0x18116A330", Slot = "8")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012965 token=0x6012965 RVA=0x116A330");
    }

    [Token(Token = "0x6012966")]
    [Address(RVA = "0x116A3A0", Offset = "0x1168DA0", VA = "0x18116A3A0", Slot = "7")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012966 token=0x6012966 RVA=0x116A3A0");
    }

    [Token(Token = "0x6012967")]
    [Address(RVA = "0x116A3F0", Offset = "0x1168DF0", VA = "0x18116A3F0", Slot = "5")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012967 token=0x6012967 RVA=0x116A3F0");
    }

    [Token(Token = "0x6012968")]
    [Address(RVA = "0x116A460", Offset = "0x1168E60", VA = "0x18116A460", Slot = "6")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012968 token=0x6012968 RVA=0x116A460");
    }
}
