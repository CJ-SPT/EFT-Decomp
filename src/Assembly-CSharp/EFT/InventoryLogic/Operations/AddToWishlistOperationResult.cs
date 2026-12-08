// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200313B")]
public sealed class AddToWishlistOperationResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x4010055")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID TemplateId;

    [Token(Token = "0x4010056")]
    [FieldOffset(Offset = "0x28")]
    public readonly EWishlistGroup GroupType;

    [Token(Token = "0x4010057")]
    [FieldOffset(Offset = "0x30")]
    private readonly WishlistManager _manager;

    [Token(Token = "0x6012C06")]
    [Address(RVA = "0x118CED0", Offset = "0x118B8D0", VA = "0x18118CED0")]
    public AddToWishlistOperationResult(WishlistManager manager, MongoID templateId, EWishlistGroup groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C06 token=0x6012C06 RVA=0x118CED0");
    }

    [Token(Token = "0x6012C07")]
    [Address(RVA = "0x118CFA0", Offset = "0x118B9A0", VA = "0x18118CFA0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C07 token=0x6012C07 RVA=0x118CFA0");
    }

    [Token(Token = "0x6012C08")]
    [Address(RVA = "0x118D0E0", Offset = "0x118BAE0", VA = "0x18118D0E0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C08 token=0x6012C08 RVA=0x118D0E0");
    }

    [Token(Token = "0x6012C09")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C09 token=0x6012C09 RVA=0x6C2000");
    }

    [Token(Token = "0x6012C0A")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C0A token=0x6012C0A RVA=0x746A10");
    }
}
