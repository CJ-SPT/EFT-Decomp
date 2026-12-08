// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.SeasonalRewards;
using EFT.SeasonBP;
using EFT.UI.Screens;
using EFT.UI.Seasons;
using Il2CppDummyDll;
using UI.Seasons;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A61")]
public sealed class SeasonsHubScreen : EftScreen<SeasonsHubScreen.SeasonsHubScreenController, SeasonsHubScreen>
{
    [Token(Token = "0x2003A62")]
    public enum EHubTab
    {
        [Token(Token = "0x4012DC8")]
        BattlePass,

        [Token(Token = "0x4012DC9")]
        AboutSeason,

        [Token(Token = "0x4012DCA")]
        Leagues,
    }

    [Token(Token = "0x2003A63")]
    public sealed class SeasonsHubScreenController : EftScreenManager.EftScreenController<SeasonsHubScreenController, SeasonsHubScreen>
    {
        [Token(Token = "0x4012DCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private readonly IEftSession Session__BackingField;

        [Token(Token = "0x4012DCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private readonly SeasonalRewardControllerClient SeasonalRewardController__BackingField;

        [Token(Token = "0x4012DCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private ActiveSeasonResponse _seasonalRewards;

        [Token(Token = "0x4012DCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly BattlePassController BattlePassController;

        [Token(Token = "0x4012DCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public EHubTab InitialTab;

        [Token(Token = "0x4012DD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public SeasonsLeaguesTab.SeasonsLeaguesTabContext LeaguesContext;

        [Token(Token = "0x17003988")]
        public IEftSession Session
        {
            [Token(Token = "0x60164FD")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060164FD nativeRVA=0x722750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Session__BackingField;
            }
        }

        [Token(Token = "0x17003989")]
        public SeasonalRewardControllerClient SeasonalRewardController
        {
            [Token(Token = "0x60164FE")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060164FE nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SeasonalRewardController__BackingField;
            }
        }

        [Token(Token = "0x1700398A")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60164FF")]
            [Address(RVA = "0xF0A660", Offset = "0xF09060", VA = "0x180F0A660", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164FF token=0x60164FF RVA=0xF0A660"); }
        }

        [Token(Token = "0x1700398B")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016500")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016500 token=0x6016500 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700398C")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6016501")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016501 token=0x6016501 RVA=0x90B070"); }
        }

        [Token(Token = "0x6016502")]
        [Address(RVA = "0x162C740", Offset = "0x162B140", VA = "0x18162C740")]
        public SeasonsHubScreenController(IEftSession session, [Optional] SeasonalRewardControllerClient seasonalRewardController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016502 token=0x6016502 RVA=0x162C740");
        }

        [Token(Token = "0x6016503")]
        [Address(RVA = "0x162C9E0", Offset = "0x162B3E0", VA = "0x18162C9E0")]
        public SeasonData GetSeasonalRewards()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016503 token=0x6016503 RVA=0x162C9E0");
        }

        [Token(Token = "0x6016504")]
        [Address(RVA = "0x162CAD0", Offset = "0x162B4D0", VA = "0x18162CAD0")]
        public SeasonalReward GetSeasonalReward(SeasonalRewardTemplate reward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016504 token=0x6016504 RVA=0x162CAD0");
        }

        [Token(Token = "0x6016505")]
        [Address(RVA = "0x162CBD0", Offset = "0x162B5D0", VA = "0x18162CBD0")]
        public SeasonsLeaderboardInfo GetLeaderboardData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016505 token=0x6016505 RVA=0x162CBD0");
        }

        [Token(Token = "0x6016506")]
        [Address(RVA = "0x162CC20", Offset = "0x162B620", VA = "0x18162CC20")]
        public SeasonsRanksPlayerState GetPlayerState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016506 token=0x6016506 RVA=0x162CC20");
        }
    }

    [Token(Token = "0x2003A64")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4012DD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Tab tab;

        [Token(Token = "0x4012DD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SeasonsHubScreen _003C_003E4__this;

        [Token(Token = "0x6016507")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016507 token=0x6016507 RVA=0x6C2000");
        }

        [Token(Token = "0x6016508")]
        [Address(RVA = "0x162CCB0", Offset = "0x162B6B0", VA = "0x18162CCB0")]
        internal void _003CInitTabs_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016508 token=0x6016508 RVA=0x162CCB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A65")]
    [CompilerGenerated]
    private struct _003CShowWithTab_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4012DD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012DD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012DD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsHubScreen _003C_003E4__this;

        [Token(Token = "0x4012DD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool splitInFrames;

        [Token(Token = "0x4012DD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public EHubTab tab;

        [Token(Token = "0x4012DD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4012DD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4012DDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6016509")]
        [Address(RVA = "0x162CD50", Offset = "0x162B750", VA = "0x18162CD50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016509 token=0x6016509 RVA=0x162CD50");
        }

        [Token(Token = "0x601650A")]
        [Address(RVA = "0x162D300", Offset = "0x162BD00", VA = "0x18162D300", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601650A token=0x601650A RVA=0x162D300");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A66")]
    [CompilerGenerated]
    private struct _003CTrySwitchTab_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4012DDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012DDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012DDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsHubScreen _003C_003E4__this;

        [Token(Token = "0x4012DDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EHubTab tab;

        [Token(Token = "0x4012DDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Tab _003CtargetTab_003E5__2;

        [Token(Token = "0x4012DE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationToken _003CcancellationToken_003E5__3;

        [Token(Token = "0x4012DE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x601650B")]
        [Address(RVA = "0x162D360", Offset = "0x162BD60", VA = "0x18162D360", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601650B token=0x601650B RVA=0x162D360");
        }

        [Token(Token = "0x601650C")]
        [Address(RVA = "0x162D7D0", Offset = "0x162C1D0", VA = "0x18162D7D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601650C token=0x601650C RVA=0x162D7D0");
        }
    }

    [Token(Token = "0x4012DBD")]
    private const string LEAGUES_DISABLED_KEY = "Seasonal/LeaguesDisabled";

    [Token(Token = "0x4012DBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012DBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [Header("Tabs")]
    [SerializeField]
    private Tab _tabBattlePass;

    [Token(Token = "0x4012DC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Tab _tabAboutSeason;

    [Token(Token = "0x4012DC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Tab _tabLeagues;

    [Token(Token = "0x4012DC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [Header("Panels")]
    [SerializeField]
    private SeasonsAboutTab _aboutSeasonTab;

    [Token(Token = "0x4012DC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private SeasonsLeaguesTab _leaguesTab;

    [Token(Token = "0x4012DC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private BattlePassPanel _battlePassTab;

    [Token(Token = "0x4012DC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private readonly Dictionary<EHubTab, Tab> _tabDictionary;

    [Token(Token = "0x4012DC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private TabGroup _tabs;

    [Token(Token = "0x60164F1")]
    [Address(RVA = "0x162A280", Offset = "0x1628C80", VA = "0x18162A280", Slot = "25")]
    public override void Show(SeasonsHubScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F1 token=0x60164F1 RVA=0x162A280");
    }

    [Token(Token = "0x60164F2")]
    [Address(RVA = "0x162A970", Offset = "0x1629370", VA = "0x18162A970")]
    private void InitializeTabDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F2 token=0x60164F2 RVA=0x162A970");
    }

    [Token(Token = "0x60164F3")]
    [Address(RVA = "0x162AA90", Offset = "0x1629490", VA = "0x18162AA90")]
    private void InitTabs(out Tab[] tabs, out Tab initialTab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F3 token=0x60164F3 RVA=0x162AA90");
    }

    [Token(Token = "0x60164F4")]
    [Address(RVA = "0x162B5D0", Offset = "0x1629FD0", VA = "0x18162B5D0")]
    private void TabOnSelectionChangedHandler(Tab tab, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F4 token=0x60164F4 RVA=0x162B5D0");
    }

    [Token(Token = "0x60164F5")]
    [Address(RVA = "0x162B950", Offset = "0x162A350", VA = "0x18162B950")]
    private bool TryGetInitialTab(out Tab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F5 token=0x60164F5 RVA=0x162B950");
    }

    [Token(Token = "0x60164F6")]
    [Address(RVA = "0x162BBD0", Offset = "0x162A5D0", VA = "0x18162BBD0")]
    private ITabController CreateTabController(EHubTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F6 token=0x60164F6 RVA=0x162BBD0");
    }

    [Token(Token = "0x60164F7")]
    [Address(RVA = "0x162C020", Offset = "0x162AA20", VA = "0x18162C020")]
    [AsyncStateMachine(typeof(_003CShowWithTab_003Ed__18))]
    private Task ShowWithTab(EHubTab tab, bool splitInFrames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F7 token=0x60164F7 RVA=0x162C020");
    }

    [Token(Token = "0x60164F8")]
    [Address(RVA = "0x162C200", Offset = "0x162AC00", VA = "0x18162C200")]
    [AsyncStateMachine(typeof(_003CTrySwitchTab_003Ed__19))]
    private Task TrySwitchTab(EHubTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F8 token=0x60164F8 RVA=0x162C200");
    }

    [Token(Token = "0x60164F9")]
    [Address(RVA = "0x162C3D0", Offset = "0x162ADD0", VA = "0x18162C3D0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F9 token=0x60164F9 RVA=0x162C3D0");
    }

    [Token(Token = "0x60164FA")]
    [Address(RVA = "0x162C500", Offset = "0x162AF00", VA = "0x18162C500")]
    private void CloseScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164FA token=0x60164FA RVA=0x162C500");
    }

    [Token(Token = "0x60164FB")]
    [Address(RVA = "0x162C550", Offset = "0x162AF50", VA = "0x18162C550", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164FB token=0x60164FB RVA=0x162C550");
    }

    [Token(Token = "0x60164FC")]
    [Address(RVA = "0x162C660", Offset = "0x162B060", VA = "0x18162C660")]
    public SeasonsHubScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164FC token=0x60164FC RVA=0x162C660");
    }
}
