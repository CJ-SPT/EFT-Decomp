// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InputSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A5C")]
public sealed class SeasonsAboutTab : UIInputNode
{
    [Token(Token = "0x2003A5D")]
    private enum EAboutTab
    {
        [Token(Token = "0x4012DAB")]
        SeasonalRewards,

        [Token(Token = "0x4012DAC")]
        AboutSeason,
    }

    [Token(Token = "0x2003A5E")]
    public sealed class SeasonsAboutTabController : UIElementTabController<SeasonsAboutTab>
    {
        [Token(Token = "0x4012DAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly SeasonsHubScreen.SeasonsHubScreenController _context;

        [Token(Token = "0x60164EB")]
        [Address(RVA = "0x1629670", Offset = "0x1628070", VA = "0x181629670")]
        public SeasonsAboutTabController(SeasonsAboutTab content, SeasonsHubScreen.SeasonsHubScreenController context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164EB token=0x60164EB RVA=0x1629670");
        }

        [Token(Token = "0x60164EC")]
        [Address(RVA = "0x1629770", Offset = "0x1628170", VA = "0x181629770", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164EC token=0x60164EC RVA=0x1629770");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A5F")]
    [CompilerGenerated]
    private struct _003CShowWithTab_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x4012DAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012DAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012DB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsAboutTab _003C_003E4__this;

        [Token(Token = "0x4012DB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool splitInFrames;

        [Token(Token = "0x4012DB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public EAboutTab tab;

        [Token(Token = "0x4012DB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4012DB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4012DB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60164ED")]
        [Address(RVA = "0x16297A0", Offset = "0x16281A0", VA = "0x1816297A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164ED token=0x60164ED RVA=0x16297A0");
        }

        [Token(Token = "0x60164EE")]
        [Address(RVA = "0x1629D50", Offset = "0x1628750", VA = "0x181629D50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164EE token=0x60164EE RVA=0x1629D50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A60")]
    [CompilerGenerated]
    private struct _003CTrySwitchTab_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x4012DB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012DB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012DB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsAboutTab _003C_003E4__this;

        [Token(Token = "0x4012DB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EAboutTab tab;

        [Token(Token = "0x4012DBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Tab _003CtargetTab_003E5__2;

        [Token(Token = "0x4012DBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationToken _003CcancellationToken_003E5__3;

        [Token(Token = "0x4012DBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60164EF")]
        [Address(RVA = "0x1629DB0", Offset = "0x16287B0", VA = "0x181629DB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164EF token=0x60164EF RVA=0x1629DB0");
        }

        [Token(Token = "0x60164F0")]
        [Address(RVA = "0x162A220", Offset = "0x1628C20", VA = "0x18162A220", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164F0 token=0x60164F0 RVA=0x162A220");
        }
    }

    [Token(Token = "0x4012D9C")]
    private const string COUNTDOWN_KEY = "Seasons/AboutTab/Countdown{0}";

    [Token(Token = "0x4012D9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [Header("Tabs")]
    [SerializeField]
    private Tab _tabSeasonalRewards;

    [Token(Token = "0x4012D9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Tab _tabAboutSeason;

    [Token(Token = "0x4012D9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [Header("Panels")]
    [SerializeField]
    private SeasonsSeasonRewardsTab _seasonalRewardsTab;

    [Token(Token = "0x4012DA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private SeasonsSeasonInfoTab _aboutSeasonTab;

    [Token(Token = "0x4012DA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [Header("Season header")]
    [SerializeField]
    private TextMeshProUGUI _seasonCountdownLabel;

    [Token(Token = "0x4012DA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private StreamingVideoPlayer _logoVideoPlayer;

    [Token(Token = "0x4012DA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private StreamingVideoPlayer _smokeVideoPlayer;

    [Token(Token = "0x4012DA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly Dictionary<EAboutTab, Tab> _tabDictionary;

    [Token(Token = "0x4012DA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private TabGroup _tabs;

    [Token(Token = "0x4012DA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private SeasonsHubScreen.SeasonsHubScreenController _context;

    [Token(Token = "0x4012DA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private DateTime _seasonEndTimeUtc;

    [Token(Token = "0x4012DA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private DateTime _lastCountdownUpdateUtc;

    [Token(Token = "0x4012DA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private bool _countdownActive;

    [Token(Token = "0x60164DE")]
    [Address(RVA = "0x16275E0", Offset = "0x1625FE0", VA = "0x1816275E0")]
    private void Show(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164DE token=0x60164DE RVA=0x16275E0");
    }

    [Token(Token = "0x60164DF")]
    [Address(RVA = "0x1627A30", Offset = "0x1626430", VA = "0x181627A30")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164DF token=0x60164DF RVA=0x1627A30");
    }

    [Token(Token = "0x60164E0")]
    [Address(RVA = "0x1627C10", Offset = "0x1626610", VA = "0x181627C10")]
    private void SetLogoVideoPlaying(bool playing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E0 token=0x60164E0 RVA=0x1627C10");
    }

    [Token(Token = "0x60164E1")]
    [Address(RVA = "0x1627D50", Offset = "0x1626750", VA = "0x181627D50")]
    private void SetupSeasonCountdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E1 token=0x60164E1 RVA=0x1627D50");
    }

    [Token(Token = "0x60164E2")]
    [Address(RVA = "0x1628140", Offset = "0x1626B40", VA = "0x181628140")]
    private void UpdateSeasonCountdown(DateTime now)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E2 token=0x60164E2 RVA=0x1628140");
    }

    [Token(Token = "0x60164E3")]
    [Address(RVA = "0x1628370", Offset = "0x1626D70", VA = "0x181628370")]
    private void InitializeTabDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E3 token=0x60164E3 RVA=0x1628370");
    }

    [Token(Token = "0x60164E4")]
    [Address(RVA = "0x1628450", Offset = "0x1626E50", VA = "0x181628450")]
    private void InitTabs(out Tab[] tabs, out Tab initialTab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E4 token=0x60164E4 RVA=0x1628450");
    }

    [Token(Token = "0x60164E5")]
    [Address(RVA = "0x1628E00", Offset = "0x1627800", VA = "0x181628E00")]
    private ITabController CreateTabController(EAboutTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E5 token=0x60164E5 RVA=0x1628E00");
    }

    [Token(Token = "0x60164E6")]
    [Address(RVA = "0x16290D0", Offset = "0x1627AD0", VA = "0x1816290D0")]
    [AsyncStateMachine(typeof(_003CShowWithTab_003Ed__24))]
    private Task ShowWithTab(EAboutTab tab, bool splitInFrames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E6 token=0x60164E6 RVA=0x16290D0");
    }

    [Token(Token = "0x60164E7")]
    [Address(RVA = "0x16292B0", Offset = "0x1627CB0", VA = "0x1816292B0")]
    [AsyncStateMachine(typeof(_003CTrySwitchTab_003Ed__25))]
    private Task TrySwitchTab(EAboutTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E7 token=0x60164E7 RVA=0x16292B0");
    }

    [Token(Token = "0x60164E8")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E8 token=0x60164E8 RVA=0x6C36F0");
    }

    [Token(Token = "0x60164E9")]
    [Address(RVA = "0x1629480", Offset = "0x1627E80", VA = "0x181629480", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164E9 token=0x60164E9 RVA=0x1629480");
    }

    [Token(Token = "0x60164EA")]
    [Address(RVA = "0x16295A0", Offset = "0x1627FA0", VA = "0x1816295A0")]
    public SeasonsAboutTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164EA token=0x60164EA RVA=0x16295A0");
    }
}
