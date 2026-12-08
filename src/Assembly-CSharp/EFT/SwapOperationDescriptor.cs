// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using EFT.BinarySerialization;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AB2")]
public sealed class SwapOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009C21")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009C22")]
    [FieldOffset(Offset = "0x38")]
    public ItemAddressDescriptor To;

    [Token(Token = "0x4009C23")]
    [FieldOffset(Offset = "0x40")]
    public string Item1Id;

    [Token(Token = "0x4009C24")]
    [FieldOffset(Offset = "0x48")]
    public ItemAddressDescriptor To1;

    [Token(Token = "0x4009C25")]
    [FieldOffset(Offset = "0x50")]
    [Nullable]
    public List<DestroyedItem> DestroyedItems;

    [Token(Token = "0x600AEFF")]
    [Address(RVA = "0x7FD810", Offset = "0x7FC210", VA = "0x1807FD810", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEFF token=0x600AEFF RVA=0x7FD810");
    }

    [Token(Token = "0x600AF00")]
    [Address(RVA = "0x7FDE60", Offset = "0x7FC860", VA = "0x1807FDE60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF00 token=0x600AF00 RVA=0x7FDE60");
    }

    [Token(Token = "0x600AF01")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SwapOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF01 token=0x600AF01 RVA=0x6C2000");
    }
}
