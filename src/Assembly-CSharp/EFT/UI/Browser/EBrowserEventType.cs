// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.UI.Browser;

[Token(Token = "0x2003F6D")]
public enum EBrowserEventType
{
    [Token(Token = "0x40148FA")]
    Unknown,

    [Token(Token = "0x40148FB")]
    [JsonEnumName("closeShop")]
    CloseShop,

    [Token(Token = "0x40148FC")]
    [JsonEnumName("purchaseByWidgetEvent")]
    PurchaseByWidget,

    [Token(Token = "0x40148FD")]
    [JsonEnumName("needTransactionSign")]
    NeedTransactionSign,

    [Token(Token = "0x40148FE")]
    [JsonEnumName("shopShowLoader")]
    ShowShopPlaceholder,

    [Token(Token = "0x40148FF")]
    [JsonEnumName("shopHideLoader")]
    HideShopPlaceholder,

    [Token(Token = "0x4014900")]
    [JsonEnumName("shopNotification")]
    ShopNotification,

    [Token(Token = "0x4014901")]
    [JsonEnumName("shopReloadAuthEvent")]
    ShopReloadAuth,

    [Token(Token = "0x4014902")]
    [JsonEnumName("finishSoundPreview")]
    FinishSoundPreview,
}
