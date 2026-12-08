// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003D96")]
public sealed class SessionResultExitStatus : EftScreen<SessionResultExitStatus.ExitStatusScreenController, SessionResultExitStatus>
{
    [Token(Token = "0x2003D97")]
    public sealed class ExitStatusScreenController
        : EftScreenManager.EftScreenController<ExitStatusScreenController, SessionResultExitStatus>
    {
        [Token(Token = "0x4013E39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private Action m_OnShowNextScreen;

        [Token(Token = "0x4013E3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Action m_OnGoToMainMenu;

        [Token(Token = "0x4013E3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly Profile ActiveProfile;

        [Token(Token = "0x4013E3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly ESideType PlayerSide;

        [Token(Token = "0x4013E3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public readonly ExitStatus ExitStatus;

        [Token(Token = "0x4013E3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly TimeSpan RaidTime;

        [Token(Token = "0x4013E3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly bool IsOnline;

        [Token(Token = "0x4013E40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly IEftSession Session;

        [Token(Token = "0x4013E41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public readonly PlayerVisualRepresentation LastPlayerState;

        [Token(Token = "0x4013E42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        [CompilerGenerated]
        private Profile LoadedProfile__BackingField;

        [Token(Token = "0x17003B1F")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601767C")]
            [Address(RVA = "0xF0AF30", Offset = "0xF09930", VA = "0x180F0AF30", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601767C token=0x601767C RVA=0xF0AF30"); }
        }

        [Token(Token = "0x17003B20")]
        public Profile LoadedProfile
        {
            [Token(Token = "0x6017681")]
            [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06017681 nativeRVA=0x702D40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LoadedProfile__BackingField;
            }
            [Token(Token = "0x6017682")]
            [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017682 token=0x6017682 RVA=0x722AA0"); }
        }

        [Token(Token = "0x17003B21")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x6017683")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "40")]
            get
            {
                // Reimplemented token=0x06017683 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003B22")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017684")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017684 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003B23")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6017685")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017685 token=0x6017685 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003B24")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017686")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017686 token=0x6017686 RVA=0x90B070"); }
        }

        [Token(Token = "0x140004AE")]
        public event Action OnShowNextScreen
        {
            [Token(Token = "0x601767D")]
            [Address(RVA = "0x17C3880", Offset = "0x17C2280", VA = "0x1817C3880")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601767D token=0x601767D RVA=0x17C3880"); }
            [Token(Token = "0x601767E")]
            [Address(RVA = "0x17C3970", Offset = "0x17C2370", VA = "0x1817C3970")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601767E token=0x601767E RVA=0x17C3970"); }
        }

        [Token(Token = "0x140004AF")]
        public event Action OnGoToMainMenu
        {
            [Token(Token = "0x601767F")]
            [Address(RVA = "0x17C3A60", Offset = "0x17C2460", VA = "0x1817C3A60")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601767F token=0x601767F RVA=0x17C3A60"); }
            [Token(Token = "0x6017680")]
            [Address(RVA = "0x17C3B50", Offset = "0x17C2550", VA = "0x1817C3B50")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017680 token=0x6017680 RVA=0x17C3B50"); }
        }

        [Token(Token = "0x6017687")]
        [Address(RVA = "0x17C3C40", Offset = "0x17C2640", VA = "0x1817C3C40")]
        public ExitStatusScreenController(
            Profile activeProfile,
            PlayerVisualRepresentation lastPlayerState,
            ESideType side,
            ExitStatus exitStatus,
            TimeSpan raidTime,
            IEftSession session,
            bool isOnline
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017687 token=0x6017687 RVA=0x17C3C40");
        }

        [Token(Token = "0x6017688")]
        [Address(RVA = "0x1609C00", Offset = "0x1608600", VA = "0x181609C00")]
        public void ShowNextScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017688 token=0x6017688 RVA=0x1609C00");
        }

        [Token(Token = "0x6017689")]
        [Address(RVA = "0x17C3DC0", Offset = "0x17C27C0", VA = "0x1817C3DC0")]
        public void GoToMainMenu()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017689 token=0x6017689 RVA=0x17C3DC0");
        }

        [Token(Token = "0x601768A")]
        [Address(RVA = "0x17C3E50", Offset = "0x17C2850", VA = "0x1817C3E50")]
        public void OnGotProfile(Profile profile)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601768A token=0x601768A RVA=0x17C3E50");
        }
    }

    [Serializable]
    [Token(Token = "0x2003D98")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013E43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013E44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string> _003C_003E9__29_0;

        [Token(Token = "0x601768B")]
        [Address(RVA = "0x17C3FB0", Offset = "0x17C29B0", VA = "0x1817C3FB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601768B token=0x601768B RVA=0x17C3FB0");
        }

        [Token(Token = "0x601768C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601768C token=0x601768C RVA=0x6C2000");
        }

        [Token(Token = "0x601768D")]
        [Address(RVA = "0x17C4050", Offset = "0x17C2A50", VA = "0x1817C4050")]
        internal string _003CAwake_003Eb__29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601768D token=0x601768D RVA=0x17C4050");
        }
    }

    [Token(Token = "0x2003D99")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x4013E45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication tarkovApplication;

        [Token(Token = "0x4013E46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SessionResultExitStatus _003C_003E4__this;

        [Token(Token = "0x601768E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601768E token=0x601768E RVA=0x6C2000");
        }

        [Token(Token = "0x601768F")]
        [Address(RVA = "0x17C4090", Offset = "0x17C2A90", VA = "0x1817C4090")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601768F token=0x601768F RVA=0x17C4090");
        }
    }

    [Token(Token = "0x4013E1D")]
    private const string WATCH_PROFILE = "WatchProfile";

    [Token(Token = "0x4013E1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4013E1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _mainMenuButton;

    [Token(Token = "0x4013E20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private PlayerLevelPanel _levelPanel;

    [Token(Token = "0x4013E21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private PlayerNamePanel _namePanel;

    [Token(Token = "0x4013E22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private PlayerNamePanel _killerNamePanel;

    [Token(Token = "0x4013E23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CustomTextMeshProUGUI _bodyPartLabel;

    [Token(Token = "0x4013E24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x4013E25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _survivedPanel;

    [Token(Token = "0x4013E26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _leftPanel;

    [Token(Token = "0x4013E27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _missingPanel;

    [Token(Token = "0x4013E28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _killedPanel;

    [Token(Token = "0x4013E29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _runnerPanel;

    [Token(Token = "0x4013E2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private GameObject _warningPanel;

    [Token(Token = "0x4013E2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private CustomTextMeshProUGUI _warningCaption;

    [Token(Token = "0x4013E2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private CustomTextMeshProUGUI _warningDescription;

    [Token(Token = "0x4013E2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private CustomTextMeshProUGUI _raidTime;

    [Token(Token = "0x4013E2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private CustomTextMeshProUGUI _experience;

    [Token(Token = "0x4013E2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private GameObject _loaderExperience;

    [Token(Token = "0x4013E30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private GameObject _loaderAggressor;

    [Token(Token = "0x4013E31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private ReportPanel _reportPanel;

    [Token(Token = "0x4013E32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private ComplementaryButton _showProfileButton;

    [Token(Token = "0x4013E33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private PlayerExperienceIcon _expIcon;

    [Token(Token = "0x4013E34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private IEftSession _session;

    [Token(Token = "0x4013E35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private Profile _activeProfile;

    [Token(Token = "0x4013E36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private ExitStatus _exitStatus;

    [Token(Token = "0x4013E37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x164")]
    private bool _gameOverAggressorReceived;

    [Token(Token = "0x4013E38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private AggressorStats _gameOverAggressor;

    [Token(Token = "0x601766C")]
    [Address(RVA = "0x17C1430", Offset = "0x17BFE30", VA = "0x1817C1430")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601766C token=0x601766C RVA=0x17C1430");
    }

    [Token(Token = "0x601766D")]
    [Address(RVA = "0x17C1670", Offset = "0x17C0070", VA = "0x1817C1670")]
    private void OnNextScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601766D token=0x601766D RVA=0x17C1670");
    }

    [Token(Token = "0x601766E")]
    [Address(RVA = "0x17C16F0", Offset = "0x17C00F0", VA = "0x1817C16F0")]
    private void OnMainMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601766E token=0x601766E RVA=0x17C16F0");
    }

    [Token(Token = "0x601766F")]
    [Address(RVA = "0x17C17D0", Offset = "0x17C01D0", VA = "0x1817C17D0")]
    private void SetButtonsInteractable(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601766F token=0x601766F RVA=0x17C17D0");
    }

    [Token(Token = "0x6017670")]
    [Address(RVA = "0x17C1840", Offset = "0x17C0240", VA = "0x1817C1840", Slot = "25")]
    public override void Show(ExitStatusScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017670 token=0x6017670 RVA=0x17C1840");
    }

    [Token(Token = "0x6017671")]
    [Address(RVA = "0x17C18E0", Offset = "0x17C02E0", VA = "0x1817C18E0")]
    private void Show(
        Profile activeProfile,
        PlayerVisualRepresentation lastPlayerState,
        ESideType side,
        ExitStatus exitStatus,
        TimeSpan raidTime,
        IEftSession session,
        bool isOnline
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017671 token=0x6017671 RVA=0x17C18E0");
    }

    [Token(Token = "0x6017672")]
    [Address(RVA = "0x17C2920", Offset = "0x17C1320", VA = "0x1817C2920")]
    private void ShowAggressor(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017672 token=0x6017672 RVA=0x17C2920");
    }

    [Token(Token = "0x6017673")]
    [Address(RVA = "0x17C3060", Offset = "0x17C1A60", VA = "0x1817C3060")]
    private void ApplyLoadedProfile(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017673 token=0x6017673 RVA=0x17C3060");
    }

    [Token(Token = "0x6017674")]
    [Address(RVA = "0x17C3200", Offset = "0x17C1C00", VA = "0x1817C3200")]
    private void ApplyGameOverSaveStatus(RpcGameOverSaveStatusMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017674 token=0x6017674 RVA=0x17C3200");
    }

    [Token(Token = "0x6017675")]
    [Address(RVA = "0x17C3450", Offset = "0x17C1E50", VA = "0x1817C3450")]
    private void SetupExperienceBonus(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017675 token=0x6017675 RVA=0x17C3450");
    }

    [Token(Token = "0x6017676")]
    [Address(RVA = "0x17C3500", Offset = "0x17C1F00", VA = "0x1817C3500")]
    public void DisableAggressorState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017676 token=0x6017676 RVA=0x17C3500");
    }

    [Token(Token = "0x6017677")]
    [Address(RVA = "0x17C35B0", Offset = "0x17C1FB0", VA = "0x1817C35B0")]
    private void SetExperienceState([Optional] int? experience)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017677 token=0x6017677 RVA=0x17C35B0");
    }

    [Token(Token = "0x6017678")]
    [Address(RVA = "0x17C36A0", Offset = "0x17C20A0", VA = "0x1817C36A0")]
    private void ShowAggressorPlayerProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017678 token=0x6017678 RVA=0x17C36A0");
    }

    [Token(Token = "0x6017679")]
    [Address(RVA = "0x17C37F0", Offset = "0x17C21F0", VA = "0x1817C37F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017679 token=0x6017679 RVA=0x17C37F0");
    }

    [Token(Token = "0x601767A")]
    [Address(RVA = "0x17C3840", Offset = "0x17C2240", VA = "0x1817C3840")]
    public SessionResultExitStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601767A token=0x601767A RVA=0x17C3840");
    }

    [Token(Token = "0x601767B")]
    [Address(RVA = "0x17C36A0", Offset = "0x17C20A0", VA = "0x1817C36A0")]
    [CompilerGenerated]
    private void _003CShowAggressor_003Eb__35_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601767B token=0x601767B RVA=0x17C36A0");
    }
}
