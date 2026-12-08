// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003149")]
public sealed class ChangeWishlistItemCategoryOperationResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x401007A")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID TemplateId;

    [Token(Token = "0x401007B")]
    [FieldOffset(Offset = "0x28")]
    public readonly EWishlistGroup GroupType;

    [Token(Token = "0x401007C")]
    [FieldOffset(Offset = "0x30")]
    private readonly WishlistManager _manager;

    [Token(Token = "0x401007D")]
    [FieldOffset(Offset = "0x38")]
    private readonly EWishlistGroup _oldGroupType;

    [Token(Token = "0x6012C27")]
    [Address(RVA = "0x1190A00", Offset = "0x118F400", VA = "0x181190A00")]
    public ChangeWishlistItemCategoryOperationResult(
        WishlistManager manager,
        MongoID templateId,
        EWishlistGroup groupType,
        EWishlistGroup oldGroup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C27 token=0x6012C27 RVA=0x1190A00");
    }

    [Token(Token = "0x6012C28")]
    [Address(RVA = "0x1190AD0", Offset = "0x118F4D0", VA = "0x181190AD0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C28 token=0x6012C28 RVA=0x1190AD0");
    }

    [Token(Token = "0x6012C29")]
    [Address(RVA = "0x1190B50", Offset = "0x118F550", VA = "0x181190B50", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C29 token=0x6012C29 RVA=0x1190B50");
    }

    [Token(Token = "0x6012C2A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C2A token=0x6012C2A RVA=0x6C2000");
    }

    [Token(Token = "0x6012C2B")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C2B token=0x6012C2B RVA=0x746A10");
    }
}
