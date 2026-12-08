// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x200240F")]
public sealed class RaidWishlistNotification : Notification
{
    [Token(Token = "0x400CCBF")]
    public const string WISHLIST_NOTIFICATION = "Wishlist/Notify/Default{0}";

    [Token(Token = "0x400CCC0")]
    [FieldOffset(Offset = "0x30")]
    private string _templateId;

    [Token(Token = "0x400CCC1")]
    [FieldOffset(Offset = "0x38")]
    private EWishlistGroup _wishlistGroup;

    [Token(Token = "0x170020C4")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3EE")]
        [Address(RVA = "0xCA13C0", Offset = "0xC9FDC0", VA = "0x180CA13C0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3EE token=0x600E3EE RVA=0xCA13C0"); }
    }

    [Token(Token = "0x170020C5")]
    public override string Description
    {
        [Token(Token = "0x600E3EF")]
        [Address(RVA = "0xCA1460", Offset = "0xC9FE60", VA = "0x180CA1460", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3EF token=0x600E3EF RVA=0xCA1460"); }
    }

    [Token(Token = "0x600E3F0")]
    [Address(RVA = "0xCA1550", Offset = "0xC9FF50", VA = "0x180CA1550")]
    public RaidWishlistNotification(string templateId, EWishlistGroup wishlistGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3F0 token=0x600E3F0 RVA=0xCA1550");
    }
}
