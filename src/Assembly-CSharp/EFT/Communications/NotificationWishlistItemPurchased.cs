// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023FA")]
public sealed class NotificationWishlistItemPurchased : Notification
{
    [Token(Token = "0x400CCA8")]
    private const string WISHLIST_PURCHASE_NOTIFICATION_FORMAT = "Wishlist/Notify/Purchase{0}";

    [Token(Token = "0x400CCA9")]
    [FieldOffset(Offset = "0x30")]
    private readonly EWishlistGroup _groupType;

    [Token(Token = "0x400CCAA")]
    [FieldOffset(Offset = "0x38")]
    private readonly Item _item;

    [Token(Token = "0x1700209F")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3A5")]
        [Address(RVA = "0xC9F430", Offset = "0xC9DE30", VA = "0x180C9F430", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3A5 token=0x600E3A5 RVA=0xC9F430"); }
    }

    [Token(Token = "0x170020A0")]
    public override string Description
    {
        [Token(Token = "0x600E3A6")]
        [Address(RVA = "0xC9F4D0", Offset = "0xC9DED0", VA = "0x180C9F4D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3A6 token=0x600E3A6 RVA=0xC9F4D0"); }
    }

    [Token(Token = "0x600E3A7")]
    [Address(RVA = "0xC9F5C0", Offset = "0xC9DFC0", VA = "0x180C9F5C0")]
    public NotificationWishlistItemPurchased(Item item, EWishlistGroup groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3A7 token=0x600E3A7 RVA=0xC9F5C0");
    }
}
