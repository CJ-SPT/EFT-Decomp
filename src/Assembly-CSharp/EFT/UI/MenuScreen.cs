// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Expansions;
using EFT.InputSystem;
using EFT.SeasonalRewards;
using EFT.SeasonBP;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200398E")]
public sealed class MenuScreen : EftScreen<MenuScreen.MainMenuBaseScreenController, MenuScreen>
{
    [Token(Token = "0x200398F")]
    public abstract class MainMenuBaseScreenController : EftScreenManager.EftScreenController<MainMenuBaseScreenController, MenuScreen>
    {
        [Token(Token = "0x40128C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly MatchmakerPlayersController Matchmaker;

        [Token(Token = "0x40128C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly GameModeDescriptor ModeDescriptor;

        [Token(Token = "0x40128CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly Profile Profile;

        [Token(Token = "0x40128CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly ExpansionsPlayerInfo ExpansionsPlayerInfo;

        [Token(Token = "0x40128CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly SeasonalRewardControllerClient SeasonalRewardController;

        [Token(Token = "0x40128CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private Action<EMenuType, bool> m_OnMenuItemSelected;

        [Token(Token = "0x17003903")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016021")]
            [Address(RVA = "0xD47590", Offset = "0xD45F90", VA = "0x180D47590", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016021 token=0x6016021 RVA=0xD47590"); }
        }

        [Token(Token = "0x17003904")]
        protected override EShadingStateSwitcher ShadingType
        {
            [Token(Token = "0x6016022")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "41")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016022 token=0x6016022 RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17003905")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x6016023")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "40")]
            get
            {
                // Reimplemented token=0x06016023 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003906")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6016024")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06016024 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003907")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016025")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016025 token=0x6016025 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003908")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x6016026")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016026 token=0x6016026 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003909")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6016027")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016027 token=0x6016027 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700390A")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x6016028")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016028 token=0x6016028 RVA=0xB5B000"); }
        }

        [Token(Token = "0x1700390B")]
        protected override EStateSwitcher CameraBlur
        {
            [Token(Token = "0x6016029")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "46")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016029 token=0x6016029 RVA=0x90B070"); }
        }

        [Token(Token = "0x14000469")]
        public event Action<EMenuType, bool> OnMenuItemSelected
        {
            [Token(Token = "0x601601F")]
            [Address(RVA = "0x15C4A60", Offset = "0x15C3460", VA = "0x1815C4A60")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601601F token=0x601601F RVA=0x15C4A60"); }
            [Token(Token = "0x6016020")]
            [Address(RVA = "0x15C4B80", Offset = "0x15C3580", VA = "0x1815C4B80")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016020 token=0x6016020 RVA=0x15C4B80"); }
        }

        [Token(Token = "0x601602A")]
        [Address(RVA = "0x15C4CA0", Offset = "0x15C36A0", VA = "0x1815C4CA0")]
        protected MainMenuBaseScreenController(
            [Optional] Profile profile,
            [Optional] MatchmakerPlayersController matchmaker,
            [Optional] ExpansionsPlayerInfo expansionsPlayerInfo,
            [Optional] GameModeDescriptor modeDescriptor,
            [Optional] SeasonalRewardControllerClient seasonalRewardController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601602A token=0x601602A RVA=0x15C4CA0");
        }

        [Token(Token = "0x601602B")]
        [Address(RVA = "0x15C4E90", Offset = "0x15C3890", VA = "0x1815C4E90", Slot = "36")]
        protected override void ShowAction(MenuScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601602B token=0x601602B RVA=0x15C4E90");
        }

        [Token(Token = "0x601602C")]
        [Address(RVA = "0x15C4F80", Offset = "0x15C3980", VA = "0x1815C4F80")]
        public void SelectMenuItem(EMenuType itemType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601602C token=0x601602C RVA=0x15C4F80");
        }
    }

    [Token(Token = "0x2003990")]
    public sealed class MainMenuScreenController : MainMenuBaseScreenController
    {
        [Token(Token = "0x1700390C")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x601602E")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601602E token=0x601602E RVA=0xB5B000"); }
        }

        [Token(Token = "0x601602D")]
        [Address(RVA = "0x15C4FA0", Offset = "0x15C39A0", VA = "0x1815C4FA0")]
        public MainMenuScreenController(
            Profile profile,
            MatchmakerPlayersController matchmaker,
            ExpansionsPlayerInfo expansionsPlayerInfo,
            GameModeDescriptor modeDescriptor,
            SeasonalRewardControllerClient seasonalRewardController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601602D token=0x601602D RVA=0x15C4FA0");
        }

        [Token(Token = "0x601602F")]
        [Address(RVA = "0x15C4FB0", Offset = "0x15C39B0", VA = "0x1815C4FB0", Slot = "36")]
        protected override void ShowAction(MenuScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601602F token=0x601602F RVA=0x15C4FB0");
        }
    }

    [Token(Token = "0x2003991")]
    public sealed class MainMenuReconnectScreenController : MainMenuBaseScreenController
    {
        [Token(Token = "0x1700390D")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6016030")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016030 token=0x6016030 RVA=0x90B070"); }
        }

        [Token(Token = "0x6016031")]
        [Address(RVA = "0x15C50A0", Offset = "0x15C3AA0", VA = "0x1815C50A0", Slot = "36")]
        protected override void ShowAction(MenuScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016031 token=0x6016031 RVA=0x15C50A0");
        }

        [Token(Token = "0x6016032")]
        [Address(RVA = "0x15C50D0", Offset = "0x15C3AD0", VA = "0x1815C50D0")]
        public MainMenuReconnectScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016032 token=0x6016032 RVA=0x15C50D0");
        }
    }

    [Token(Token = "0x2003992")]
    public sealed class RaidMainMenuScreenController : MainMenuBaseScreenController
    {
        [Token(Token = "0x40128CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        [CompilerGenerated]
        private Action m_OnLeave;

        [Token(Token = "0x1700390E")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x6016035")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016035 token=0x6016035 RVA=0xB5B000"); }
        }

        [Token(Token = "0x1700390F")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6016036")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016036 token=0x6016036 RVA=0x90B070"); }
        }

        [Token(Token = "0x1400046A")]
        public event Action OnLeave
        {
            [Token(Token = "0x6016033")]
            [Address(RVA = "0x15C5100", Offset = "0x15C3B00", VA = "0x1815C5100")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016033 token=0x6016033 RVA=0x15C5100"); }
            [Token(Token = "0x6016034")]
            [Address(RVA = "0x15C5200", Offset = "0x15C3C00", VA = "0x1815C5200")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016034 token=0x6016034 RVA=0x15C5200"); }
        }

        [Token(Token = "0x6016037")]
        [Address(RVA = "0x15C5300", Offset = "0x15C3D00", VA = "0x1815C5300", Slot = "36")]
        protected override void ShowAction(MenuScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016037 token=0x6016037 RVA=0x15C5300");
        }

        [Token(Token = "0x6016038")]
        [Address(RVA = "0x1488860", Offset = "0x1487260", VA = "0x181488860")]
        public void Leave()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016038 token=0x6016038 RVA=0x1488860");
        }

        [Token(Token = "0x6016039")]
        [Address(RVA = "0x15C50D0", Offset = "0x15C3AD0", VA = "0x1815C50D0")]
        public RaidMainMenuScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016039 token=0x6016039 RVA=0x15C50D0");
        }
    }

    [Token(Token = "0x2003993")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x40128CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MenuScreen _003C_003E4__this;

        [Token(Token = "0x40128D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Profile profile;

        [Token(Token = "0x40128D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonalRewardController seasonalRewardController;

        [Token(Token = "0x40128D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action<BattlePassReward> _003C_003E9__3;

        [Token(Token = "0x601603A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601603A token=0x601603A RVA=0x6C2000");
        }

        [Token(Token = "0x601603B")]
        [Address(RVA = "0x15C5440", Offset = "0x15C3E40", VA = "0x1815C5440")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601603B token=0x601603B RVA=0x15C5440");
        }

        [Token(Token = "0x601603C")]
        [Address(RVA = "0x15C5630", Offset = "0x15C4030", VA = "0x1815C5630")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601603C token=0x601603C RVA=0x15C5630");
        }

        [Token(Token = "0x601603D")]
        [Address(RVA = "0x15C56F0", Offset = "0x15C40F0", VA = "0x1815C56F0")]
        internal void _003CShow_003Eb__3(BattlePassReward _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601603D token=0x601603D RVA=0x15C56F0");
        }

        [Token(Token = "0x601603E")]
        [Address(RVA = "0x15C56F0", Offset = "0x15C40F0", VA = "0x1815C56F0")]
        internal void _003CShow_003Eb__2(MongoID _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601603E token=0x601603E RVA=0x15C56F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003994")]
    [CompilerGenerated]
    private struct _003CRunMemoryCleanup_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x40128D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40128D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40128D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601603F")]
        [Address(RVA = "0x15C5750", Offset = "0x15C4150", VA = "0x1815C5750", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601603F token=0x601603F RVA=0x15C5750");
        }

        [Token(Token = "0x6016040")]
        [Address(RVA = "0x15C5AA0", Offset = "0x15C44A0", VA = "0x1815C5AA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016040 token=0x6016040 RVA=0x15C5AA0");
        }
    }

    [Token(Token = "0x40128B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _playButton;

    [Token(Token = "0x40128B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _playerButton;

    [Token(Token = "0x40128B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _tradeButton;

    [Token(Token = "0x40128BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _exitButton;

    [Token(Token = "0x40128BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _disconnectButton;

    [Token(Token = "0x40128BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _hideoutButton;

    [Token(Token = "0x40128BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Button _logoutButton;

    [Token(Token = "0x40128BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private ChangeGameModeButton _changeGameModeButton;

    [Token(Token = "0x40128BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private ExpansionsHeroButton _expansionsHeroButton;

    [Token(Token = "0x40128C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private SeasonWidget _seasonWidget;

    [Token(Token = "0x40128C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private DefaultUIButton _hideScreenButton;

    [Token(Token = "0x40128C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _warningGameObject;

    [Token(Token = "0x40128C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private bool _reconnectAvailable;

    [Token(Token = "0x40128C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private EnvironmentUI _environment;

    [Token(Token = "0x40128C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private bool _inGameScreenStatus;

    [Token(Token = "0x40128C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private MatchmakerPlayersController _matchmaker;

    [Token(Token = "0x40128C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private GameModeDescriptor _modeDescriptor;

    [Token(Token = "0x6016005")]
    [Address(RVA = "0x15C2CA0", Offset = "0x15C16A0", VA = "0x1815C2CA0")]
    private void ChangeToReconnectionAvailable(bool reconnectAvailable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016005 token=0x6016005 RVA=0x15C2CA0");
    }

    [Token(Token = "0x6016006")]
    [Address(RVA = "0x15C2DF0", Offset = "0x15C17F0", VA = "0x1815C2DF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016006 token=0x6016006 RVA=0x15C2DF0");
    }

    [Token(Token = "0x6016007")]
    [Address(RVA = "0x15C3180", Offset = "0x15C1B80", VA = "0x1815C3180", Slot = "25")]
    public override void Show(MainMenuBaseScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016007 token=0x6016007 RVA=0x15C3180");
    }

    [Token(Token = "0x6016008")]
    [Address(RVA = "0x15C31C0", Offset = "0x15C1BC0", VA = "0x1815C31C0")]
    private void Show(
        MatchmakerPlayersController matchmaker,
        ExpansionsPlayerInfo expansionsInfo,
        GameModeDescriptor modeDescriptor,
        Profile profile,
        SeasonalRewardController seasonalRewardController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016008 token=0x6016008 RVA=0x15C31C0");
    }

    [Token(Token = "0x6016009")]
    [Address(RVA = "0x15C3F00", Offset = "0x15C2900", VA = "0x1815C3F00")]
    private void RefreshSeasonWidget(Profile profile, SeasonalRewardController seasonalRewardController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016009 token=0x6016009 RVA=0x15C3F00");
    }

    [Token(Token = "0x601600A")]
    [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
    public void Init(EnvironmentUI environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601600A token=0x601600A RVA=0x723090");
    }

    [Token(Token = "0x601600B")]
    [Address(RVA = "0x15C3F50", Offset = "0x15C2950", VA = "0x1815C3F50")]
    [AsyncStateMachine(typeof(_003CRunMemoryCleanup_003Ed__27))]
    private Task RunMemoryCleanup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601600B token=0x601600B RVA=0x15C3F50");
    }

    [Token(Token = "0x601600C")]
    [Address(RVA = "0x15C4090", Offset = "0x15C2A90", VA = "0x1815C4090")]
    private void OnMatchingTypeUpdate(EMatchingType matchingType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601600C token=0x601600C RVA=0x15C4090");
    }

    [Token(Token = "0x601600D")]
    [Address(RVA = "0x15C4160", Offset = "0x15C2B60", VA = "0x1815C4160")]
    private void ShowInRaid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601600D token=0x601600D RVA=0x15C4160");
    }

    [Token(Token = "0x601600E")]
    [Address(RVA = "0x15C4280", Offset = "0x15C2C80", VA = "0x1815C4280")]
    private void Click(EMenuType menuType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601600E token=0x601600E RVA=0x15C4280");
    }

    [Token(Token = "0x601600F")]
    [Address(RVA = "0x15C42C0", Offset = "0x15C2CC0", VA = "0x1815C42C0")]
    private void HandleChangeGameModeButtonClick(HeroActionButton<EGameMode>.EHeroButtonAvailableState intent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601600F token=0x601600F RVA=0x15C42C0");
    }

    [Token(Token = "0x6016010")]
    [Address(RVA = "0x15C4310", Offset = "0x15C2D10", VA = "0x1815C4310")]
    private void HandleSeasonWidgetClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016010 token=0x6016010 RVA=0x15C4310");
    }

    [Token(Token = "0x6016011")]
    [Address(RVA = "0x15C4360", Offset = "0x15C2D60", VA = "0x1815C4360")]
    private void HandleExpansionsButtonClick(HeroActionButton<bool>.EHeroButtonAvailableState intent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016011 token=0x6016011 RVA=0x15C4360");
    }

    [Token(Token = "0x6016012")]
    [Address(RVA = "0x15C4430", Offset = "0x15C2E30", VA = "0x1815C4430")]
    private void ChangeScreenInGameStatus(bool minimized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016012 token=0x6016012 RVA=0x15C4430");
    }

    [Token(Token = "0x6016013")]
    [Address(RVA = "0x15C4600", Offset = "0x15C3000", VA = "0x1815C4600", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016013 token=0x6016013 RVA=0x15C4600");
    }

    [Token(Token = "0x6016014")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016014 token=0x6016014 RVA=0x142C8A0");
    }

    [Token(Token = "0x6016015")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016015 token=0x6016015 RVA=0x90B070");
    }

    [Token(Token = "0x6016016")]
    [Address(RVA = "0x15C4770", Offset = "0x15C3170", VA = "0x1815C4770")]
    public MenuScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016016 token=0x6016016 RVA=0x15C4770");
    }

    [Token(Token = "0x6016017")]
    [Address(RVA = "0x15C47B0", Offset = "0x15C31B0", VA = "0x1815C47B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016017 token=0x6016017 RVA=0x15C47B0");
    }

    [Token(Token = "0x6016018")]
    [Address(RVA = "0x15C4800", Offset = "0x15C3200", VA = "0x1815C4800")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016018 token=0x6016018 RVA=0x15C4800");
    }

    [Token(Token = "0x6016019")]
    [Address(RVA = "0x15C4850", Offset = "0x15C3250", VA = "0x1815C4850")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016019 token=0x6016019 RVA=0x15C4850");
    }

    [Token(Token = "0x601601A")]
    [Address(RVA = "0x15C48D0", Offset = "0x15C32D0", VA = "0x1815C48D0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601601A token=0x601601A RVA=0x15C48D0");
    }

    [Token(Token = "0x601601B")]
    [Address(RVA = "0x15C4920", Offset = "0x15C3320", VA = "0x1815C4920")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601601B token=0x601601B RVA=0x15C4920");
    }

    [Token(Token = "0x601601C")]
    [Address(RVA = "0x15C4970", Offset = "0x15C3370", VA = "0x1815C4970")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601601C token=0x601601C RVA=0x15C4970");
    }

    [Token(Token = "0x601601D")]
    [Address(RVA = "0x15C49C0", Offset = "0x15C33C0", VA = "0x1815C49C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_6()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601601D token=0x601601D RVA=0x15C49C0");
    }

    [Token(Token = "0x601601E")]
    [Address(RVA = "0x15C4A10", Offset = "0x15C3410", VA = "0x1815C4A10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__22_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601601E token=0x601601E RVA=0x15C4A10");
    }
}
