// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200313A")]
public sealed class AddToWishlistOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4010053")]
    [FieldOffset(Offset = "0x30")]
    public MongoID TemplateId;

    [Token(Token = "0x4010054")]
    [FieldOffset(Offset = "0x48")]
    public EWishlistGroup GroupType;

    [Token(Token = "0x6012C03")]
    [Address(RVA = "0x118CB70", Offset = "0x118B570", VA = "0x18118CB70", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C03 token=0x6012C03 RVA=0x118CB70");
    }

    [Token(Token = "0x6012C04")]
    [Address(RVA = "0x118CD80", Offset = "0x118B780", VA = "0x18118CD80", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C04 token=0x6012C04 RVA=0x118CD80");
    }

    [Token(Token = "0x6012C05")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AddToWishlistOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C05 token=0x6012C05 RVA=0x6C2000");
    }
}
