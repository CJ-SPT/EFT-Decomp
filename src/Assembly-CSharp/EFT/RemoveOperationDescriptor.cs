// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AA2")]
public sealed class RemoveOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BE8")]
    [FieldOffset(Offset = "0x30")]
    public MongoID ItemId;

    [Token(Token = "0x600AEC2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RemoveOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC2 token=0x600AEC2 RVA=0x6C2000");
    }

    [Token(Token = "0x600AEC3")]
    [Address(RVA = "0x7F7EE0", Offset = "0x7F68E0", VA = "0x1807F7EE0")]
    public RemoveOperationDescriptor(IPossibleDestroyOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC3 token=0x600AEC3 RVA=0x7F7EE0");
    }

    [Token(Token = "0x600AEC4")]
    [Address(RVA = "0x7F8000", Offset = "0x7F6A00", VA = "0x1807F8000")]
    public RemoveOperationDescriptor(RemoveOperation removeOperation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC4 token=0x600AEC4 RVA=0x7F8000");
    }

    [Token(Token = "0x600AEC5")]
    [Address(RVA = "0x7F8110", Offset = "0x7F6B10", VA = "0x1807F8110", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC5 token=0x600AEC5 RVA=0x7F8110");
    }

    [Token(Token = "0x600AEC6")]
    [Address(RVA = "0x7F8480", Offset = "0x7F6E80", VA = "0x1807F8480", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEC6 token=0x600AEC6 RVA=0x7F8480");
    }
}
