// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using EFT.InventoryLogic;
using EFT.UI.Settings;
using Il2CppDummyDll;

namespace EFT.Settings.Game;

[Token(Token = "0x20022B3")]
public sealed class GameSettingsGroup : SettingsGroup<GameSettingsGroup>
{
    [Token(Token = "0x20022B4")]
    public enum EItemQuickUseMode
    {
        [Token(Token = "0x400C79F")]
        Disabled,

        [Token(Token = "0x400C7A0")]
        InRaidOnly,

        [Token(Token = "0x400C7A1")]
        InRaidAndInLobby,
    }

    [Token(Token = "0x20022B5")]
    public enum EPriorityWindowMode
    {
        [Token(Token = "0x400C7A3")]
        Disabled,

        [Token(Token = "0x400C7A4")]
        Auto,

        [Token(Token = "0x400C7A5")]
        Manual,
    }

    [Token(Token = "0x20022B6")]
    public enum EAutoVaultingUseMode
    {
        [Token(Token = "0x400C7A7")]
        Automatic,

        [Token(Token = "0x400C7A8")]
        Hotkey,
    }

    [Token(Token = "0x20022B7")]
    public enum EQuestItemNotificationMode
    {
        [Token(Token = "0x400C7AA")]
        Disabled,

        [Token(Token = "0x400C7AB")]
        Enabled,
    }

    [Token(Token = "0x20022B8")]
    public enum EQuestItemSearchMode
    {
        [Token(Token = "0x400C7AD")]
        Enabled,

        [Token(Token = "0x400C7AE")]
        Disabled,
    }

    [Token(Token = "0x20022B9")]
    public enum EContinuousHealMode
    {
        [Token(Token = "0x400C7B0")]
        Disabled,

        [Token(Token = "0x400C7B1")]
        Enabled,
    }

    [Token(Token = "0x20022BA")]
    public enum EWishlistNotificationsType
    {
        [Token(Token = "0x400C7B3")]
        Disabled,

        [Token(Token = "0x400C7B4")]
        RaidOnly,

        [Token(Token = "0x400C7B5")]
        MenuOnly,

        [Token(Token = "0x400C7B6")]
        All,
    }

    [Token(Token = "0x20022BB")]
    public enum EAutoAddToWishlist
    {
        [Token(Token = "0x400C7B8")]
        Disabled,

        [Token(Token = "0x400C7B9")]
        Recipes,

        [Token(Token = "0x400C7BA")]
        Zones,

        [Token(Token = "0x400C7BB")]
        AllHideout,
    }

    [Token(Token = "0x20022BC")]
    public enum ETacticalInputMode
    {
        [Token(Token = "0x400C7BD")]
        Press,

        [Token(Token = "0x400C7BE")]
        Hold,
    }

    [Serializable]
    [Token(Token = "0x20022BD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C7BF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C7C0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<int, int> _003C_003E9__41_0;

        [Token(Token = "0x400C7C1")]
        [FieldOffset(Offset = "0x10")]
        public static Func<float, float> _003C_003E9__41_1;

        [Token(Token = "0x400C7C2")]
        [FieldOffset(Offset = "0x18")]
        public static Func<int, int> _003C_003E9__41_2;

        [Token(Token = "0x600DEA0")]
        [Address(RVA = "0xC51260", Offset = "0xC4FC60", VA = "0x180C51260")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA0 token=0x600DEA0 RVA=0xC51260");
        }

        [Token(Token = "0x600DEA1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA1 token=0x600DEA1 RVA=0x6C2000");
        }

        [Token(Token = "0x600DEA2")]
        [Address(RVA = "0xC51300", Offset = "0xC4FD00", VA = "0x180C51300")]
        internal int _003C_002Ector_003Eb__41_0(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA2 token=0x600DEA2 RVA=0xC51300");
        }

        [Token(Token = "0x600DEA3")]
        [Address(RVA = "0xC51320", Offset = "0xC4FD20", VA = "0x180C51320")]
        internal float _003C_002Ector_003Eb__41_1(float x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA3 token=0x600DEA3 RVA=0xC51320");
        }

        [Token(Token = "0x600DEA4")]
        [Address(RVA = "0xC51340", Offset = "0xC4FD40", VA = "0x180C51340")]
        internal int _003C_002Ector_003Eb__41_2(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEA4 token=0x600DEA4 RVA=0xC51340");
        }
    }

    [Token(Token = "0x400C77E")]
    public const int MIN_FIELD_OF_VIEW = 50;

    [Token(Token = "0x400C77F")]
    public const int MAX_FIELD_OF_VIEW = 75;

    [Token(Token = "0x400C780")]
    [FieldOffset(Offset = "0x18")]
    public readonly GameSetting<string> Language;

    [Token(Token = "0x400C781")]
    [FieldOffset(Offset = "0x20")]
    public readonly GameSetting<EMemberCategory> SelectedMemberCategory;

    [Token(Token = "0x400C782")]
    [FieldOffset(Offset = "0x28")]
    public readonly GameSetting<EVisibilityMode> QuickSlotsVisibility;

    [Token(Token = "0x400C783")]
    [FieldOffset(Offset = "0x30")]
    public readonly GameSetting<EVisibilityMode> StaminaVisibility;

    [Token(Token = "0x400C784")]
    [FieldOffset(Offset = "0x38")]
    public readonly GameSetting<EVisibilityMode> HealthVisibility;

    [Token(Token = "0x400C785")]
    [FieldOffset(Offset = "0x40")]
    public readonly GameSetting<EHealthColorScheme> HealthColor;

    [Token(Token = "0x400C786")]
    [FieldOffset(Offset = "0x48")]
    public readonly GameSetting<ENotificationTransportType> NotificationTransportType;

    [Token(Token = "0x400C787")]
    [FieldOffset(Offset = "0x50")]
    public readonly GameSetting<SenderHelper.EConnectionType> ConnectionType;

    [Token(Token = "0x400C788")]
    [FieldOffset(Offset = "0x58")]
    public readonly GameSetting<EHighlightScope> HighlightScope;

    [Token(Token = "0x400C789")]
    [FieldOffset(Offset = "0x60")]
    public readonly GameSetting<int> FieldOfView;

    [Token(Token = "0x400C78A")]
    [FieldOffset(Offset = "0x68")]
    public readonly GameSetting<float> HeadBobbing;

    [Token(Token = "0x400C78B")]
    [FieldOffset(Offset = "0x70")]
    public readonly GameSetting<bool> AutoEmptyWorkingSet;

    [Token(Token = "0x400C78C")]
    [FieldOffset(Offset = "0x78")]
    public readonly GameSetting<bool> SetAffinityToLogicalCores;

    [Token(Token = "0x400C78D")]
    [FieldOffset(Offset = "0x80")]
    public readonly GameSetting<bool> EnableHideoutPreload;

    [Token(Token = "0x400C78E")]
    [FieldOffset(Offset = "0x88")]
    public readonly GameSetting<bool> StreamerModeEnabled;

    [Token(Token = "0x400C78F")]
    [FieldOffset(Offset = "0x90")]
    public readonly GameSetting<bool> BlockGroupInvites;

    [Token(Token = "0x400C790")]
    [FieldOffset(Offset = "0x98")]
    public readonly GameSetting<EItemQuickUseMode> ItemQuickUseMode;

    [Token(Token = "0x400C791")]
    [FieldOffset(Offset = "0xA0")]
    public readonly GameSetting<EPriorityWindowMode> PriorityWindowMode;

    [Token(Token = "0x400C792")]
    [FieldOffset(Offset = "0xA8")]
    public readonly GameSetting<EAutoVaultingUseMode> AutoVaultingMode;

    [Token(Token = "0x400C793")]
    [FieldOffset(Offset = "0xB0")]
    public readonly GameSetting<EContinuousHealMode> ContinuousHealMode;

    [Token(Token = "0x400C794")]
    [FieldOffset(Offset = "0xB8")]
    public readonly GameSetting<EQuestItemNotificationMode> QuestItemNotificationMode;

    [Token(Token = "0x400C795")]
    [FieldOffset(Offset = "0xC0")]
    public readonly GameSetting<EQuestItemSearchMode> QuestItemSearchMode;

    [Token(Token = "0x400C796")]
    [FieldOffset(Offset = "0xC8")]
    public readonly GameSetting<EWishlistNotificationsType> WishlistNotificationsType;

    [Token(Token = "0x400C797")]
    [FieldOffset(Offset = "0xD0")]
    public readonly GameSetting<EAutoAddToWishlist> AutoAddToWishlist;

    [Token(Token = "0x400C798")]
    [FieldOffset(Offset = "0xD8")]
    public readonly GameSetting<bool> MalfunctionVisability;

    [Token(Token = "0x400C799")]
    [FieldOffset(Offset = "0xE0")]
    public readonly GameSetting<bool> TradingIntermediateScreen;

    [Token(Token = "0x400C79A")]
    [FieldOffset(Offset = "0xE8")]
    public readonly GameSetting<bool> SpectatingEnable;

    [Token(Token = "0x400C79B")]
    [FieldOffset(Offset = "0xF0")]
    public readonly GameSetting<int> RagfairLinesCount;

    [Token(Token = "0x400C79C")]
    [FieldOffset(Offset = "0xF8")]
    public readonly GameSetting<EEnvironmentUIType> EnvironmentUiType;

    [Token(Token = "0x400C79D")]
    [FieldOffset(Offset = "0x100")]
    public readonly GameSetting<ETacticalInputMode> TacticalInputMode;

    [Token(Token = "0x600DE9E")]
    [Address(RVA = "0xC4FCA0", Offset = "0xC4E6A0", VA = "0x180C4FCA0")]
    public GameSettingsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE9E token=0x600DE9E RVA=0xC4FCA0");
    }

    [Token(Token = "0x600DE9F")]
    [Address(RVA = "0xC511D0", Offset = "0xC4FBD0", VA = "0x180C511D0", Slot = "4")]
    public override GameSettingsGroup Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DE9F token=0x600DE9F RVA=0xC511D0");
    }
}
