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

[Token(Token = "0x2001AA0")]
public sealed class MoveOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BE0")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009BE1")]
    [FieldOffset(Offset = "0x38")]
    public ItemAddressDescriptor From;

    [Token(Token = "0x4009BE2")]
    [FieldOffset(Offset = "0x40")]
    public ItemAddressDescriptor To;

    [Token(Token = "0x4009BE3")]
    [FieldOffset(Offset = "0x48")]
    [Nullable]
    public List<DestroyedItem> DestroyedItems;

    [Token(Token = "0x600AEBC")]
    [Address(RVA = "0x7F6780", Offset = "0x7F5180", VA = "0x1807F6780", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEBC token=0x600AEBC RVA=0x7F6780");
    }

    [Token(Token = "0x600AEBD")]
    [Address(RVA = "0x7F70E0", Offset = "0x7F5AE0", VA = "0x1807F70E0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEBD token=0x600AEBD RVA=0x7F70E0");
    }

    [Token(Token = "0x600AEBE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MoveOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEBE token=0x600AEBE RVA=0x6C2000");
    }
}
