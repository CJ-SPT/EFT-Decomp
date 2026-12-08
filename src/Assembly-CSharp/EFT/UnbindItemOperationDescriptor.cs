// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AB9")]
public sealed class UnbindItemOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009C31")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009C32")]
    [FieldOffset(Offset = "0x38")]
    public EBoundItem Index;

    [Token(Token = "0x600AF10")]
    [Address(RVA = "0x7FF7E0", Offset = "0x7FE1E0", VA = "0x1807FF7E0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF10 token=0x600AF10 RVA=0x7FF7E0");
    }

    [Token(Token = "0x600AF11")]
    [Address(RVA = "0x7FFB20", Offset = "0x7FE520", VA = "0x1807FFB20", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF11 token=0x600AF11 RVA=0x7FFB20");
    }

    [Token(Token = "0x600AF12")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UnbindItemOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF12 token=0x600AF12 RVA=0x6C2000");
    }
}
