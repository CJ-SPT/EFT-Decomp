// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AB7")]
public sealed class ToggleOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009C2C")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009C2D")]
    [FieldOffset(Offset = "0x38")]
    public bool Value;

    [Token(Token = "0x600AF0A")]
    [Address(RVA = "0x7FEC20", Offset = "0x7FD620", VA = "0x1807FEC20", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF0A token=0x600AF0A RVA=0x7FEC20");
    }

    [Token(Token = "0x600AF0B")]
    [Address(RVA = "0x7FF0D0", Offset = "0x7FDAD0", VA = "0x1807FF0D0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF0B token=0x600AF0B RVA=0x7FF0D0");
    }

    [Token(Token = "0x600AF0C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ToggleOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF0C token=0x600AF0C RVA=0x6C2000");
    }
}
