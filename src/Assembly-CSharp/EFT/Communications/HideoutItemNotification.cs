// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Hideout;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x2002410")]
public sealed class HideoutItemNotification : HideoutAreaNotification
{
    [Token(Token = "0x400CCC2")]
    public const string WISHLIST_NOTIFICATION = "Wishlist/Notify/Default{0}";

    [Token(Token = "0x400CCC3")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("templateId")]
    public string TemplateId;

    [Token(Token = "0x400CCC4")]
    [FieldOffset(Offset = "0x60")]
    private EWishlistGroup? _wishlistGroup;

    [Token(Token = "0x170020C6")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3F2")]
        [Address(RVA = "0xCA1670", Offset = "0xCA0070", VA = "0x180CA1670", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3F2 token=0x600E3F2 RVA=0xCA1670"); }
    }

    [Token(Token = "0x170020C7")]
    public override string Description
    {
        [Token(Token = "0x600E3F3")]
        [Address(RVA = "0xCA1750", Offset = "0xCA0150", VA = "0x180CA1750", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3F3 token=0x600E3F3 RVA=0xCA1750"); }
    }

    [Token(Token = "0x600E3F1")]
    [Address(RVA = "0xCA15E0", Offset = "0xC9FFE0", VA = "0x180CA15E0")]
    public HideoutItemNotification(
        EHideoutNotificationType eventType,
        AreaTemplate areaTemplate,
        string templateId,
        EWishlistGroup? wishlistGroup,
        Action onClick
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3F1 token=0x600E3F1 RVA=0xCA15E0");
    }
}
