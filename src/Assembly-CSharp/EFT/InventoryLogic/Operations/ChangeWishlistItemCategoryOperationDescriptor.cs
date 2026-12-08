// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003148")]
public sealed class ChangeWishlistItemCategoryOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4010078")]
    [FieldOffset(Offset = "0x30")]
    public MongoID TemplateId;

    [Token(Token = "0x4010079")]
    [FieldOffset(Offset = "0x48")]
    public EWishlistGroup GroupType;

    [Token(Token = "0x6012C24")]
    [Address(RVA = "0x11906A0", Offset = "0x118F0A0", VA = "0x1811906A0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C24 token=0x6012C24 RVA=0x11906A0");
    }

    [Token(Token = "0x6012C25")]
    [Address(RVA = "0x11908B0", Offset = "0x118F2B0", VA = "0x1811908B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C25 token=0x6012C25 RVA=0x11908B0");
    }

    [Token(Token = "0x6012C26")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChangeWishlistItemCategoryOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C26 token=0x6012C26 RVA=0x6C2000");
    }
}
