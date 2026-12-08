// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200317B")]
public sealed class RemoveFromWishlistOperationResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x40100FC")]
    [FieldOffset(Offset = "0x10")]
    public readonly MongoID TemplateId;

    [Token(Token = "0x40100FD")]
    [FieldOffset(Offset = "0x28")]
    public readonly EWishlistGroup GroupType;

    [Token(Token = "0x40100FE")]
    [FieldOffset(Offset = "0x30")]
    private readonly WishlistManager _manager;

    [Token(Token = "0x6012CE5")]
    [Address(RVA = "0x118CED0", Offset = "0x118B8D0", VA = "0x18118CED0")]
    public RemoveFromWishlistOperationResult(WishlistManager manager, MongoID templateId, EWishlistGroup groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE5 token=0x6012CE5 RVA=0x118CED0");
    }

    [Token(Token = "0x6012CE6")]
    [Address(RVA = "0x119D200", Offset = "0x119BC00", VA = "0x18119D200", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE6 token=0x6012CE6 RVA=0x119D200");
    }

    [Token(Token = "0x6012CE7")]
    [Address(RVA = "0x119D340", Offset = "0x119BD40", VA = "0x18119D340", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE7 token=0x6012CE7 RVA=0x119D340");
    }

    [Token(Token = "0x6012CE8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE8 token=0x6012CE8 RVA=0x6C2000");
    }

    [Token(Token = "0x6012CE9")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE9 token=0x6012CE9 RVA=0x746A10");
    }
}
