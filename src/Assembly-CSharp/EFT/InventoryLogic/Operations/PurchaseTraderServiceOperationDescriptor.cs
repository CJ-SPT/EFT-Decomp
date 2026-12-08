// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200316A")]
public sealed class PurchaseTraderServiceOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x40100DD")]
    [FieldOffset(Offset = "0x30")]
    public ETraderServiceType ServiceType;

    [Token(Token = "0x40100DE")]
    [FieldOffset(Offset = "0x38")]
    [Nullable]
    public string SubServiceId;

    [Token(Token = "0x6012CB4")]
    [Address(RVA = "0x1199640", Offset = "0x1198040", VA = "0x181199640", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CB4 token=0x6012CB4 RVA=0x1199640");
    }

    [Token(Token = "0x6012CB5")]
    [Address(RVA = "0x1199A50", Offset = "0x1198450", VA = "0x181199A50", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CB5 token=0x6012CB5 RVA=0x1199A50");
    }

    [Token(Token = "0x6012CB6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PurchaseTraderServiceOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CB6 token=0x6012CB6 RVA=0x6C2000");
    }
}
