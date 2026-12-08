// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003721")]
public readonly struct CharacterSelectionSlotViewModel
{
    [Token(Token = "0x4011A75")]
    private const string REGULAR_TITLE_KEY = "CharacterSelection/Title/Regular";

    [Token(Token = "0x4011A76")]
    private const string PVE_TITLE_KEY = "CharacterSelection/Title/Pve";

    [Token(Token = "0x4011A77")]
    private const string SEASONAL_TITLE_KEY = "CharacterSelection/Title/Seasonal";

    [Token(Token = "0x4011A78")]
    private const string MODE_TYPE_REGULAR_KEY = "CharacterSelection/ModeType/Regular";

    [Token(Token = "0x4011A79")]
    private const string MODE_TYPE_SEASONAL_KEY = "CharacterSelection/ModeType/Seasonal";

    [Token(Token = "0x4011A7A")]
    private const string REGULAR_DETAILS_KEY = "CharacterSelection/Slot/Regular/Details";

    [Token(Token = "0x4011A7B")]
    private const string PVE_DETAILS_KEY = "CharacterSelection/Slot/Pve/Details";

    [Token(Token = "0x4011A7C")]
    private const string SEASONAL_DETAILS_KEY = "CharacterSelection/Slot/Seasonal/Details";

    [Token(Token = "0x4011A7D")]
    private const string SELECT_ACTION_KEY = "CharacterSelection/Select";

    [Token(Token = "0x4011A7E")]
    private const string UNAVAILABLE_ACTION_KEY = "CharacterSelection/Unavailable";

    [Token(Token = "0x4011A7F")]
    private const string LOCKED_ACTION_KEY = "CharacterSelection/Locked";

    [Token(Token = "0x4011A80")]
    private const string AVAILABLE_FOR_PURCHASE_ACTION_KEY = "CharacterSelection/AvailableForPurchase";

    [Token(Token = "0x4011A81")]
    private const string CURRENT_ACTION_KEY = "CharacterSelection/Current";

    [Token(Token = "0x4011A82")]
    private const string TOOLTIP_CURRENT_PROFILE_KEY = "CharacterSelection/Tooltip/CurrentProfile";

    [Token(Token = "0x4011A83")]
    private const string TOOLTIP_UNAVAILABLE_KEY = "CharacterSelection/Tooltip/Unavailable";

    [Token(Token = "0x4011A84")]
    [FieldOffset(Offset = "0x0")]
    public readonly string ModeTitle;

    [Token(Token = "0x4011A85")]
    [FieldOffset(Offset = "0x8")]
    public readonly string ModeType;

    [Token(Token = "0x4011A86")]
    [FieldOffset(Offset = "0x10")]
    public readonly string CharacterDescription;

    [Token(Token = "0x4011A87")]
    [FieldOffset(Offset = "0x18")]
    public readonly bool ActionAvailable;

    [Token(Token = "0x4011A88")]
    [FieldOffset(Offset = "0x20")]
    public readonly string ActionText;

    [Token(Token = "0x4011A89")]
    [FieldOffset(Offset = "0x28")]
    public readonly string DisabledTooltipKey;

    [Token(Token = "0x4011A8A")]
    [FieldOffset(Offset = "0x30")]
    public readonly bool PurchaseVisible;

    [Token(Token = "0x4011A8B")]
    [FieldOffset(Offset = "0x31")]
    public readonly bool PurchaseAvailable;

    [Token(Token = "0x4011A8C")]
    [FieldOffset(Offset = "0x38")]
    public readonly string PurchaseText;

    [Token(Token = "0x6015201")]
    [Address(RVA = "0x1475D60", Offset = "0x1474760", VA = "0x181475D60")]
    public static CharacterSelectionSlotViewModel Create(
        EGameMode gameMode,
        CharacterSelectionProfileData profileData,
        bool isCurrent,
        ExtensionsSettings extensionsSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015201 token=0x6015201 RVA=0x1475D60");
    }

    [Token(Token = "0x6015202")]
    [Address(RVA = "0x1476200", Offset = "0x1474C00", VA = "0x181476200")]
    private CharacterSelectionSlotViewModel(
        string modeTitle,
        string modeType,
        string characterDescription,
        string actionText,
        bool actionAvailable,
        string disabledTooltipKey,
        bool purchaseVisible,
        bool purchaseAvailable,
        string purchaseText
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015202 token=0x6015202 RVA=0x1476200");
    }

    [Token(Token = "0x6015203")]
    [Address(RVA = "0x1476420", Offset = "0x1474E20", VA = "0x181476420")]
    private static string GetModeTitle(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015203 token=0x6015203 RVA=0x1476420");
    }

    [Token(Token = "0x6015204")]
    [Address(RVA = "0x1476530", Offset = "0x1474F30", VA = "0x181476530")]
    private static string GetCharacterDescription(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015204 token=0x6015204 RVA=0x1476530");
    }

    [Token(Token = "0x6015205")]
    [Address(RVA = "0x1476640", Offset = "0x1475040", VA = "0x181476640")]
    private static string GetModeType(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015205 token=0x6015205 RVA=0x1476640");
    }

    [Token(Token = "0x6015206")]
    [Address(RVA = "0x1476730", Offset = "0x1475130", VA = "0x181476730")]
    private static string GetActionText(CharacterSelectionProfileData profileData, bool isCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015206 token=0x6015206 RVA=0x1476730");
    }

    [Token(Token = "0x6015207")]
    [Address(RVA = "0x1476880", Offset = "0x1475280", VA = "0x181476880")]
    private static string GetDisabledTooltipKey(bool actionAvailable, bool isCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015207 token=0x6015207 RVA=0x1476880");
    }

    [Token(Token = "0x6015208")]
    [Address(RVA = "0x1476900", Offset = "0x1475300", VA = "0x181476900")]
    private static bool CanPurchase(EGameMode gameMode, CharacterSelectionProfileData profileData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015208 token=0x6015208 RVA=0x1476900");
    }
}
