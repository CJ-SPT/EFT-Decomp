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
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A56")]
public sealed class SeasonsLeaguesTab : UIElement
{
    [Token(Token = "0x2003A57")]
    public class SeasonsLeaguesTabContext
    {
        [Token(Token = "0x4012D86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ELeaguesTab InitialTab;

        [Token(Token = "0x4012D87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public int? SelectedRank;

        [Token(Token = "0x4012D88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float? LeaguesScrollValue;

        [Token(Token = "0x60164D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SeasonsLeaguesTabContext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D6 token=0x60164D6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003A58")]
    public enum ELeaguesTab
    {
        [Token(Token = "0x4012D8A")]
        Leaderboard,

        [Token(Token = "0x4012D8B")]
        Ranks,
    }

    [Token(Token = "0x2003A59")]
    public sealed class SeasonsLeaguesTabController : UIElementTabController<SeasonsLeaguesTab>
    {
        [Token(Token = "0x4012D8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly SeasonsHubScreen.SeasonsHubScreenController _context;

        [Token(Token = "0x17003987")]
        public SeasonsLeaguesTabContext LeaguesContext
        {
            [Token(Token = "0x60164D7")]
            [Address(RVA = "0x1618010", Offset = "0x1616A10", VA = "0x181618010")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D7 token=0x60164D7 RVA=0x1618010"); }
        }

        [Token(Token = "0x60164D8")]
        [Address(RVA = "0x16269D0", Offset = "0x16253D0", VA = "0x1816269D0")]
        public SeasonsLeaguesTabController(SeasonsLeaguesTab content, SeasonsHubScreen.SeasonsHubScreenController context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D8 token=0x60164D8 RVA=0x16269D0");
        }

        [Token(Token = "0x60164D9")]
        [Address(RVA = "0x1626AD0", Offset = "0x16254D0", VA = "0x181626AD0", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D9 token=0x60164D9 RVA=0x1626AD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A5A")]
    [CompilerGenerated]
    private struct _003CShowWithTab_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x4012D8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012D8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012D8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsLeaguesTab _003C_003E4__this;

        [Token(Token = "0x4012D90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool splitInFrames;

        [Token(Token = "0x4012D91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public ELeaguesTab tab;

        [Token(Token = "0x4012D92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4012D93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4012D94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60164DA")]
        [Address(RVA = "0x1626B00", Offset = "0x1625500", VA = "0x181626B00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164DA token=0x60164DA RVA=0x1626B00");
        }

        [Token(Token = "0x60164DB")]
        [Address(RVA = "0x16270B0", Offset = "0x1625AB0", VA = "0x1816270B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164DB token=0x60164DB RVA=0x16270B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A5B")]
    [CompilerGenerated]
    private struct _003CTrySwitchTab_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4012D95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012D96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012D97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsLeaguesTab _003C_003E4__this;

        [Token(Token = "0x4012D98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELeaguesTab tab;

        [Token(Token = "0x4012D99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Tab _003CtargetTab_003E5__2;

        [Token(Token = "0x4012D9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationToken _003CcancellationToken_003E5__3;

        [Token(Token = "0x4012D9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60164DC")]
        [Address(RVA = "0x1627110", Offset = "0x1625B10", VA = "0x181627110", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164DC token=0x60164DC RVA=0x1627110");
        }

        [Token(Token = "0x60164DD")]
        [Address(RVA = "0x1627580", Offset = "0x1625F80", VA = "0x181627580", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164DD token=0x60164DD RVA=0x1627580");
        }
    }

    [Token(Token = "0x4012D7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [Header("Tabs")]
    [SerializeField]
    private Tab _tabLeaderBoard;

    [Token(Token = "0x4012D7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Tab _tabRanks;

    [Token(Token = "0x4012D7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [Header("Panels")]
    [SerializeField]
    private SeasonsLeaderboardTab _leaderboardPanel;

    [Token(Token = "0x4012D7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SeasonsRanksTab _ranksPanel;

    [Token(Token = "0x4012D7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _timerPanel;

    [Token(Token = "0x4012D80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Button _infoButton;

    [Token(Token = "0x4012D81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _timerRoot;

    [Token(Token = "0x4012D82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private readonly Dictionary<ELeaguesTab, Tab> _tabDictionary;

    [Token(Token = "0x4012D83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private TabGroup _tabs;

    [Token(Token = "0x4012D84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private SeasonsHubScreen.SeasonsHubScreenController _context;

    [Token(Token = "0x4012D85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private DateTime _leagueEndTime;

    [Token(Token = "0x60164CB")]
    [Address(RVA = "0x1624DE0", Offset = "0x16237E0", VA = "0x181624DE0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164CB token=0x60164CB RVA=0x1624DE0");
    }

    [Token(Token = "0x60164CC")]
    [Address(RVA = "0x1624E90", Offset = "0x1623890", VA = "0x181624E90")]
    private void Show(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164CC token=0x60164CC RVA=0x1624E90");
    }

    [Token(Token = "0x60164CD")]
    [Address(RVA = "0x16255B0", Offset = "0x1623FB0", VA = "0x1816255B0")]
    private void InitializeTabDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164CD token=0x60164CD RVA=0x16255B0");
    }

    [Token(Token = "0x60164CE")]
    [Address(RVA = "0x1625690", Offset = "0x1624090", VA = "0x181625690")]
    private void InitTabs(out Tab[] tabs, out Tab initialTab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164CE token=0x60164CE RVA=0x1625690");
    }

    [Token(Token = "0x60164CF")]
    [Address(RVA = "0x1625F80", Offset = "0x1624980", VA = "0x181625F80")]
    private void ShowTutorial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164CF token=0x60164CF RVA=0x1625F80");
    }

    [Token(Token = "0x60164D0")]
    [Address(RVA = "0x1626020", Offset = "0x1624A20", VA = "0x181626020")]
    private ITabController CreateTabController(ELeaguesTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D0 token=0x60164D0 RVA=0x1626020");
    }

    [Token(Token = "0x60164D1")]
    [Address(RVA = "0x16262F0", Offset = "0x1624CF0", VA = "0x1816262F0")]
    [AsyncStateMachine(typeof(_003CShowWithTab_003Ed__20))]
    private Task ShowWithTab(ELeaguesTab tab, bool splitInFrames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D1 token=0x60164D1 RVA=0x16262F0");
    }

    [Token(Token = "0x60164D2")]
    [Address(RVA = "0x16264D0", Offset = "0x1624ED0", VA = "0x1816264D0")]
    [AsyncStateMachine(typeof(_003CTrySwitchTab_003Ed__21))]
    private Task TrySwitchTab(ELeaguesTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D2 token=0x60164D2 RVA=0x16264D0");
    }

    [Token(Token = "0x60164D3")]
    [Address(RVA = "0x16266A0", Offset = "0x16250A0", VA = "0x1816266A0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D3 token=0x60164D3 RVA=0x16266A0");
    }

    [Token(Token = "0x60164D4")]
    [Address(RVA = "0x16267F0", Offset = "0x16251F0", VA = "0x1816267F0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D4 token=0x60164D4 RVA=0x16267F0");
    }

    [Token(Token = "0x60164D5")]
    [Address(RVA = "0x1626900", Offset = "0x1625300", VA = "0x181626900")]
    public SeasonsLeaguesTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164D5 token=0x60164D5 RVA=0x1626900");
    }
}
