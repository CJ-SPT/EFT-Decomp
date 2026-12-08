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

[Token(Token = "0x2001AB6")]
public sealed class ThrowOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009C29")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009C2A")]
    [FieldOffset(Offset = "0x38")]
    public bool DownDirection;

    [Token(Token = "0x4009C2B")]
    [FieldOffset(Offset = "0x40")]
    [Nullable]
    public List<DestroyedItem> DestroyedItems;

    [Token(Token = "0x600AF07")]
    [Address(RVA = "0x7FE6C0", Offset = "0x7FD0C0", VA = "0x1807FE6C0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF07 token=0x600AF07 RVA=0x7FE6C0");
    }

    [Token(Token = "0x600AF08")]
    [Address(RVA = "0x7FEB20", Offset = "0x7FD520", VA = "0x1807FEB20", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF08 token=0x600AF08 RVA=0x7FEB20");
    }

    [Token(Token = "0x600AF09")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ThrowOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF09 token=0x600AF09 RVA=0x6C2000");
    }
}
