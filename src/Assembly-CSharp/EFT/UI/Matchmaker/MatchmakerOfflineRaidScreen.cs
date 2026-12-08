// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E9B")]
public sealed class MatchmakerOfflineRaidScreen
    : MatchmakerEftScreen<MatchmakerOfflineRaidScreen.OfflineRaidScreenController, MatchmakerOfflineRaidScreen>
{
    [Token(Token = "0x2003E9C")]
    public sealed class OfflineRaidScreenController
        : EftMatchmakerScreenController<OfflineRaidScreenController, MatchmakerOfflineRaidScreen>
    {
        [Token(Token = "0x4014429")]
        [FieldOffset(Offset = "0x78")]
        public readonly ProfileInfo ProfileInfo;

        [Token(Token = "0x401442A")]
        [FieldOffset(Offset = "0x80")]
        public readonly RaidSettings RaidSettings;

        [Token(Token = "0x401442B")]
        [FieldOffset(Offset = "0x88")]
        public readonly RaidSettings OfflineRaidSettings;

        [Token(Token = "0x17003C1C")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017D3E")]
            [Address(RVA = "0xF18CA0", Offset = "0xF176A0", VA = "0x180F18CA0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D3E token=0x6017D3E RVA=0xF18CA0"); }
        }

        [Token(Token = "0x17003C1D")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017D3F")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017D3F nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x6017D40")]
        [Address(RVA = "0x182CBE0", Offset = "0x182B5E0", VA = "0x18182CBE0")]
        public OfflineRaidScreenController(
            ProfileInfo profileInfo,
            ref RaidSettings raidSettings,
            ref RaidSettings offlineRaidSettings,
            MatchmakerPlayersController matchmakerPlayersController,
            EGameMode gameMode
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D40 token=0x6017D40 RVA=0x182CBE0");
        }
    }

    [Token(Token = "0x401441C")]
    private const string TRAINING_BLOCK_SOURCE = "TrainingUnavailable";

    [Token(Token = "0x401441D")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private UpdatableToggle _offlineModeToggle;

    [Token(Token = "0x401441E")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private UiElementBlocker _onlineBlocker;

    [Token(Token = "0x401441F")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private RaidSettingsWindow _raidSettingsWindow;

    [Token(Token = "0x4014420")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private MatchmakerRaidSettingsSummaryView _raidSettingsSummaryView;

    [Token(Token = "0x4014421")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUIButton _changeSettingsButton;

    [Token(Token = "0x4014422")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private DefaultUIButton _nextButtonSpawner;

    [Token(Token = "0x4014423")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private DefaultUIButton _backButtonSpawner;

    [Token(Token = "0x4014424")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private DefaultUIButton _readyButton;

    [Token(Token = "0x4014425")]
    [FieldOffset(Offset = "0xF0")]
    private ProfileInfo _profileInfo;

    [Token(Token = "0x4014426")]
    [FieldOffset(Offset = "0xF8")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x4014427")]
    [FieldOffset(Offset = "0x100")]
    private RaidSettings _offlineRaidSettings;

    [Token(Token = "0x4014428")]
    [FieldOffset(Offset = "0x108")]
    private ProfileBan _onlineBan;

    [Token(Token = "0x6017D2C")]
    [Address(RVA = "0x182B870", Offset = "0x182A270", VA = "0x18182B870")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D2C token=0x6017D2C RVA=0x182B870");
    }

    [Token(Token = "0x6017D2D")]
    [Address(RVA = "0x182BAD0", Offset = "0x182A4D0", VA = "0x18182BAD0", Slot = "25")]
    public override void Show(OfflineRaidScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D2D token=0x6017D2D RVA=0x182BAD0");
    }

    [Token(Token = "0x6017D2E")]
    [Address(RVA = "0x182BB50", Offset = "0x182A550", VA = "0x18182BB50")]
    private void Show(ProfileInfo profileInfo, RaidSettings raidSettings, RaidSettings offlineRaidSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D2E token=0x6017D2E RVA=0x182BB50");
    }

    [Token(Token = "0x6017D2F")]
    [Address(RVA = "0x182BFE0", Offset = "0x182A9E0", VA = "0x18182BFE0")]
    private void OnNextButtonClicked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D2F token=0x6017D2F RVA=0x182BFE0");
    }

    [Token(Token = "0x6017D30")]
    [Address(RVA = "0x182C040", Offset = "0x182AA40", VA = "0x18182C040")]
    private void OnReadyButtonClicked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D30 token=0x6017D30 RVA=0x182C040");
    }

    [Token(Token = "0x6017D31")]
    [Address(RVA = "0x182C0C0", Offset = "0x182AAC0", VA = "0x18182C0C0")]
    private void OnBackButtonClicked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D31 token=0x6017D31 RVA=0x182C0C0");
    }

    [Token(Token = "0x6017D32")]
    [Address(RVA = "0x182C110", Offset = "0x182AB10", VA = "0x18182C110")]
    private void ShowRaidSettingsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D32 token=0x6017D32 RVA=0x182C110");
    }

    [Token(Token = "0x6017D33")]
    [Address(RVA = "0x182C160", Offset = "0x182AB60", VA = "0x18182C160")]
    private void SetRaidMode(bool isToggleOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D33 token=0x6017D33 RVA=0x182C160");
    }

    [Token(Token = "0x6017D34")]
    [Address(RVA = "0x182C220", Offset = "0x182AC20", VA = "0x18182C220")]
    private void CheckCoopGameAvailable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D34 token=0x6017D34 RVA=0x182C220");
    }

    [Token(Token = "0x6017D35")]
    [Address(RVA = "0x182C5C0", Offset = "0x182AFC0", VA = "0x18182C5C0")]
    private void RaidSettingsChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D35 token=0x6017D35 RVA=0x182C5C0");
    }

    [Token(Token = "0x6017D36")]
    [Address(RVA = "0x182C630", Offset = "0x182B030", VA = "0x18182C630")]
    private void SetGameConfiguration(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D36 token=0x6017D36 RVA=0x182C630");
    }

    [Token(Token = "0x6017D37")]
    [Address(RVA = "0x182C710", Offset = "0x182B110", VA = "0x18182C710")]
    private void BanChangedHandler(EBanType banType = EBanType.Online)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D37 token=0x6017D37 RVA=0x182C710");
    }

    [Token(Token = "0x6017D38")]
    [Address(RVA = "0x182C8C0", Offset = "0x182B2C0", VA = "0x18182C8C0")]
    private bool IsTrainingUnavailableForLocation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D38 token=0x6017D38 RVA=0x182C8C0");
    }

    [Token(Token = "0x6017D39")]
    [Address(RVA = "0x182C920", Offset = "0x182B320", VA = "0x18182C920")]
    private bool IsTrainingDisabled(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D39 token=0x6017D39 RVA=0x182C920");
    }

    [Token(Token = "0x6017D3A")]
    [Address(RVA = "0x182C930", Offset = "0x182B330", VA = "0x18182C930", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D3A token=0x6017D3A RVA=0x182C930");
    }

    [Token(Token = "0x6017D3B")]
    [Address(RVA = "0x182CA90", Offset = "0x182B490", VA = "0x18182CA90", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D3B token=0x6017D3B RVA=0x182CA90");
    }

    [Token(Token = "0x6017D3C")]
    [Address(RVA = "0x182CB00", Offset = "0x182B500", VA = "0x18182CB00")]
    public MatchmakerOfflineRaidScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D3C token=0x6017D3C RVA=0x182CB00");
    }

    [Token(Token = "0x6017D3D")]
    [Address(RVA = "0x182CB40", Offset = "0x182B540", VA = "0x18182CB40")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D3D token=0x6017D3D RVA=0x182CB40");
    }
}
