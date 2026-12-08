// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001A9F")]
public sealed class MergeOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BDE")]
    [FieldOffset(Offset = "0x30")]
    public string ItemId;

    [Token(Token = "0x4009BDF")]
    [FieldOffset(Offset = "0x38")]
    public string Item1Id;

    [Token(Token = "0x600AEB9")]
    [Address(RVA = "0x7F6200", Offset = "0x7F4C00", VA = "0x1807F6200", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEB9 token=0x600AEB9 RVA=0x7F6200");
    }

    [Token(Token = "0x600AEBA")]
    [Address(RVA = "0x7F6670", Offset = "0x7F5070", VA = "0x1807F6670", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEBA token=0x600AEBA RVA=0x7F6670");
    }

    [Token(Token = "0x600AEBB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MergeOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEBB token=0x600AEBB RVA=0x6C2000");
    }
}
