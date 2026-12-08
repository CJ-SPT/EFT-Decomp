// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200308F")]
public sealed class CombinedOperationResult : ISyncOperationResult, ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FE4D")]
    [FieldOffset(Offset = "0x10")]
    private readonly ISyncOperationResult[] _operationResults;

    [Token(Token = "0x60128B8")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public CombinedOperationResult(params ISyncOperationResult[] operationResults)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128B8 token=0x60128B8 RVA=0x700780");
    }

    [Token(Token = "0x60128B9")]
    [Address(RVA = "0x11637C0", Offset = "0x11621C0", VA = "0x1811637C0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128B9 token=0x60128B9 RVA=0x11637C0");
    }

    [Token(Token = "0x60128BA")]
    [Address(RVA = "0x1163800", Offset = "0x1162200", VA = "0x181163800", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128BA token=0x60128BA RVA=0x1163800");
    }

    [Token(Token = "0x60128BB")]
    [Address(RVA = "0x1163A80", Offset = "0x1162480", VA = "0x181163A80", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128BB token=0x60128BB RVA=0x1163A80");
    }

    [Token(Token = "0x60128BC")]
    [Address(RVA = "0x1163BB0", Offset = "0x11625B0", VA = "0x181163BB0", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128BC token=0x60128BC RVA=0x1163BB0");
    }
}
