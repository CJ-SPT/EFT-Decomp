// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AB5")]
public sealed class TagOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009C26")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009C27")]
    [FieldOffset(Offset = "0x38")]
    public string TagName;

    [Token(Token = "0x4009C28")]
    [FieldOffset(Offset = "0x40")]
    public int TagColor;

    [Token(Token = "0x600AF04")]
    [Address(RVA = "0x7FE090", Offset = "0x7FCA90", VA = "0x1807FE090", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF04 token=0x600AF04 RVA=0x7FE090");
    }

    [Token(Token = "0x600AF05")]
    [Address(RVA = "0x7FE4B0", Offset = "0x7FCEB0", VA = "0x1807FE4B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF05 token=0x600AF05 RVA=0x7FE4B0");
    }

    [Token(Token = "0x600AF06")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TagOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF06 token=0x600AF06 RVA=0x6C2000");
    }
}
