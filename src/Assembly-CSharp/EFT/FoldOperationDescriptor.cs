// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001A9B")]
public sealed class FoldOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BDB")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009BDC")]
    [FieldOffset(Offset = "0x38")]
    public bool Value;

    [Token(Token = "0x600AEB1")]
    [Address(RVA = "0x7F5740", Offset = "0x7F4140", VA = "0x1807F5740", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEB1 token=0x600AEB1 RVA=0x7F5740");
    }

    [Token(Token = "0x600AEB2")]
    [Address(RVA = "0x7F5E80", Offset = "0x7F4880", VA = "0x1807F5E80", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEB2 token=0x600AEB2 RVA=0x7F5E80");
    }

    [Token(Token = "0x600AEB3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FoldOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEB3 token=0x600AEB3 RVA=0x6C2000");
    }
}
