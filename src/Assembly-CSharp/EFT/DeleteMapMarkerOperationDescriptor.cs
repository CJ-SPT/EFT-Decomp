// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001A93")]
public sealed class DeleteMapMarkerOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BCD")]
    [FieldOffset(Offset = "0x30")]
    public string MapItemId;

    [Token(Token = "0x4009BCE")]
    [FieldOffset(Offset = "0x38")]
    public int X;

    [Token(Token = "0x4009BCF")]
    [FieldOffset(Offset = "0x3C")]
    public int Y;

    [Token(Token = "0x600AE99")]
    [Address(RVA = "0x7F36D0", Offset = "0x7F20D0", VA = "0x1807F36D0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE99 token=0x600AE99 RVA=0x7F36D0");
    }

    [Token(Token = "0x600AE9A")]
    [Address(RVA = "0x7F3A30", Offset = "0x7F2430", VA = "0x1807F3A30", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE9A token=0x600AE9A RVA=0x7F3A30");
    }

    [Token(Token = "0x600AE9B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DeleteMapMarkerOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AE9B token=0x600AE9B RVA=0x6C2000");
    }
}
