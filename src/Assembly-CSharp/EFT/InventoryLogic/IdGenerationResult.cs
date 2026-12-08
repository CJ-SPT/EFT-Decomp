// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030CA")]
public sealed class IdGenerationResult : IOperationResult, IRollable
{
    [Token(Token = "0x400FF18")]
    [FieldOffset(Offset = "0x10")]
    private readonly IDatabaseIdGenerator _idGenerator;

    [Token(Token = "0x6012A03")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public IdGenerationResult(IDatabaseIdGenerator idGenerator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A03 token=0x6012A03 RVA=0x700780");
    }

    [Token(Token = "0x6012A04")]
    [Address(RVA = "0x1172E70", Offset = "0x1171870", VA = "0x181172E70", Slot = "6")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A04 token=0x6012A04 RVA=0x1172E70");
    }

    [Token(Token = "0x6012A05")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A05 token=0x6012A05 RVA=0x6C2000");
    }

    [Token(Token = "0x6012A06")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A06 token=0x6012A06 RVA=0x746A10");
    }
}
