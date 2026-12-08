// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001A8F")]
public sealed class ApplyKeyOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BC4")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009BC5")]
    [FieldOffset(Offset = "0x38")]
    public string TargetItemId;

    [Token(Token = "0x600AE8D")]
    [Address(RVA = "0x7F2320", Offset = "0x7F0D20", VA = "0x1807F2320", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE8D token=0x600AE8D RVA=0x7F2320");
    }

    [Token(Token = "0x600AE8E")]
    [Address(RVA = "0x7F2950", Offset = "0x7F1350", VA = "0x1807F2950", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE8E token=0x600AE8E RVA=0x7F2950");
    }

    [Token(Token = "0x600AE8F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ApplyKeyOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE8F token=0x600AE8F RVA=0x6C2000");
    }
}
