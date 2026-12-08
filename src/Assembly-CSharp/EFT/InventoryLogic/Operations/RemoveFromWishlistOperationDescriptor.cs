// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200317A")]
public sealed class RemoveFromWishlistOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x40100FA")]
    [FieldOffset(Offset = "0x30")]
    public MongoID TemplateId;

    [Token(Token = "0x40100FB")]
    [FieldOffset(Offset = "0x48")]
    public EWishlistGroup GroupType;

    [Token(Token = "0x6012CE2")]
    [Address(RVA = "0x119CEB0", Offset = "0x119B8B0", VA = "0x18119CEB0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE2 token=0x6012CE2 RVA=0x119CEB0");
    }

    [Token(Token = "0x6012CE3")]
    [Address(RVA = "0x119D0B0", Offset = "0x119BAB0", VA = "0x18119D0B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE3 token=0x6012CE3 RVA=0x119D0B0");
    }

    [Token(Token = "0x6012CE4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RemoveFromWishlistOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE4 token=0x6012CE4 RVA=0x6C2000");
    }
}
