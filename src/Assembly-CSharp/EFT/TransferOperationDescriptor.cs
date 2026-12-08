// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AB8")]
public sealed class TransferOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009C2E")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009C2F")]
    [FieldOffset(Offset = "0x38")]
    public string Item1Id;

    [Token(Token = "0x4009C30")]
    [FieldOffset(Offset = "0x40")]
    public int Count;

    [Token(Token = "0x600AF0D")]
    [Address(RVA = "0x7FF150", Offset = "0x7FDB50", VA = "0x1807FF150", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF0D token=0x600AF0D RVA=0x7FF150");
    }

    [Token(Token = "0x600AF0E")]
    [Address(RVA = "0x7FF5D0", Offset = "0x7FDFD0", VA = "0x1807FF5D0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF0E token=0x600AF0E RVA=0x7FF5D0");
    }

    [Token(Token = "0x600AF0F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TransferOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF0F token=0x600AF0F RVA=0x6C2000");
    }
}
