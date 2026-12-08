// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023F8")]
public sealed class NotificationRagfairPurchased : NotificationRagFair
{
    [Token(Token = "0x400CCA1")]
    private const string MULTI_PURCHASES_NOTIFICATION_FORMAT = "You’ve purchased ({0}) offers. Check your stash!";

    [Token(Token = "0x400CCA2")]
    private const string SINGLE_PURCHASE_NOTIFICATION_FORMAT = "ragfair/You’ve purchased the offer ({0}). Check your stash!";

    [Token(Token = "0x400CCA3")]
    private const string WISHLIST_PURCHASE_NOTIFICATION_FORMAT = "Wishlist/Notify/Purchase{0}";

    [Token(Token = "0x400CCA4")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommoditiesToPurchase _purchases;

    [Token(Token = "0x400CCA5")]
    [FieldOffset(Offset = "0x38")]
    private readonly EWishlistGroup? _wishlistGroup;

    [Token(Token = "0x1700209B")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E39E")]
        [Address(RVA = "0xC9ECC0", Offset = "0xC9D6C0", VA = "0x180C9ECC0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E39E token=0x600E39E RVA=0xC9ECC0"); }
    }

    [Token(Token = "0x1700209C")]
    public override string Description
    {
        [Token(Token = "0x600E39F")]
        [Address(RVA = "0xC9ED90", Offset = "0xC9D790", VA = "0x180C9ED90", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E39F token=0x600E39F RVA=0xC9ED90"); }
    }

    [Token(Token = "0x600E3A0")]
    [Address(RVA = "0xC9EFE0", Offset = "0xC9D9E0", VA = "0x180C9EFE0")]
    public NotificationRagfairPurchased(CommoditiesToPurchase purchases, EWishlistGroup? wishlistGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3A0 token=0x600E3A0 RVA=0xC9EFE0");
    }
}
