// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.UI.Utilities.LightScroller;
using Il2CppDummyDll;
using TMPro;
using UI.Seasons;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A35")]
public class SeasonsLeaderboardTab : UIElement
{
    [Token(Token = "0x2003A36")]
    public sealed class SeasonsLeaderboardTabController : UIElementTabController<SeasonsLeaderboardTab>
    {
        [Token(Token = "0x4012CB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly SeasonsHubScreen.SeasonsHubScreenController _context;

        [Token(Token = "0x6016436")]
        [Address(RVA = "0x1617EE0", Offset = "0x16168E0", VA = "0x181617EE0")]
        public SeasonsLeaderboardTabController(SeasonsLeaderboardTab content, SeasonsHubScreen.SeasonsHubScreenController context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016436 token=0x6016436 RVA=0x1617EE0");
        }

        [Token(Token = "0x6016437")]
        [Address(RVA = "0x1617FE0", Offset = "0x16169E0", VA = "0x181617FE0", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016437 token=0x6016437 RVA=0x1617FE0");
        }
    }

    [Token(Token = "0x2003A37")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x4012CB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string aid;

        [Token(Token = "0x4012CBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SeasonsLeaderboardTab _003C_003E4__this;

        [Token(Token = "0x4012CBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsLeaderboardInfo.LeaderboardPlayerInfo ownerItem;

        [Token(Token = "0x4012CBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SeasonsLeaderboardInfo leaderboardInfo;

        [Token(Token = "0x6016438")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016438 token=0x6016438 RVA=0x6C2000");
        }

        [Token(Token = "0x6016439")]
        [Address(RVA = "0x926FA0", Offset = "0x9259A0", VA = "0x180926FA0")]
        internal bool _003CShowLeaderboard_003Eb__0(SeasonsLeaderboardInfo.LeaderboardPlayerInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016439 token=0x6016439 RVA=0x926FA0");
        }

        [Token(Token = "0x601643A")]
        [Address(RVA = "0x1618010", Offset = "0x1616A10", VA = "0x181618010")]
        internal SeasonsLeaderboardView _003CShowLeaderboard_003Eg__ViewFactory_007C1(
            SeasonsLeaderboardInfo.LeaderboardPlayerInfo playerData
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601643A token=0x601643A RVA=0x1618010");
        }

        [Token(Token = "0x601643B")]
        [Address(RVA = "0x1618030", Offset = "0x1616A30", VA = "0x181618030")]
        internal void _003CShowLeaderboard_003Eg__ShowAction_007C2(
            SeasonsLeaderboardInfo.LeaderboardPlayerInfo playerData,
            SeasonsLeaderboardView view
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601643B token=0x601643B RVA=0x1618030");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A38")]
    [CompilerGenerated]
    private struct _003CShowAsync_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x4012CBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012CBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012CBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsHubScreen.SeasonsHubScreenController context;

        [Token(Token = "0x4012CC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SeasonsLeaderboardTab _003C_003E4__this;

        [Token(Token = "0x4012CC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<SeasonsLeaderboardInfo> _003C_003Eu__1;

        [Token(Token = "0x601643C")]
        [Address(RVA = "0x1618220", Offset = "0x1616C20", VA = "0x181618220", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601643C token=0x601643C RVA=0x1618220");
        }

        [Token(Token = "0x601643D")]
        [Address(RVA = "0x1618550", Offset = "0x1616F50", VA = "0x181618550", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601643D token=0x601643D RVA=0x1618550");
        }
    }

    [Token(Token = "0x4012C9E")]
    public const string ONLY_IN_PVP_SEASON = "Seasons/Ranks/Leaderboard/OnlyPvpSeasons";

    [Token(Token = "0x4012C9F")]
    public const string NOT_LOADED = "Seasons/Ranks/Leaderboard/GoToRaid";

    [Token(Token = "0x4012CA0")]
    private const int REQUEST_DELAY = 10;

    [Token(Token = "0x4012CA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private LightScroller _lightScroll;

    [Token(Token = "0x4012CA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Scrollbar _scroll;

    [Token(Token = "0x4012CA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private SeasonsLeaderboardView _viewTemplate;

    [Token(Token = "0x4012CA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _rankImage;

    [Token(Token = "0x4012CA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _currRankLabel;

    [Token(Token = "0x4012CA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _totalExpLabel;

    [Token(Token = "0x4012CA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TMP_Text _placeLabel;

    [Token(Token = "0x4012CA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TMP_Text _ruleUpLabel;

    [Token(Token = "0x4012CA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TMP_Text _ruleStayLabel;

    [Token(Token = "0x4012CAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TMP_Text _ruleDownLabel;

    [Token(Token = "0x4012CAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _rulesRoot;

    [Token(Token = "0x4012CAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _ruleUpRoot;

    [Token(Token = "0x4012CAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _ruleStayRoot;

    [Token(Token = "0x4012CAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _ruleDownRoot;

    [Token(Token = "0x4012CAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _loadingState;

    [Token(Token = "0x4012CB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _activeState;

    [Token(Token = "0x4012CB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _disabledState;

    [Token(Token = "0x4012CB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [FormerlySerializedAs("_overlayBannerRoot")]
    [SerializeField]
    private GameObject _pendingPanel;

    [Token(Token = "0x4012CB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TMP_Text _disabledLabel;

    [Token(Token = "0x4012CB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private int _itemsCount;

    [Token(Token = "0x4012CB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Task<OtherPlayerProfileScreen.OtherPlayerProfileScreenController> _inspectScreenLoading;

    [Token(Token = "0x4012CB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private CancellationTokenSource _inspectProfileCancellation;

    [Token(Token = "0x4012CB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private SeasonsLeaguesTab.SeasonsLeaguesTabContext _leaguesContext;

    [Token(Token = "0x6016429")]
    [Address(RVA = "0x1615D60", Offset = "0x1614760", VA = "0x181615D60")]
    public void Show(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016429 token=0x6016429 RVA=0x1615D60");
    }

    [Token(Token = "0x601642A")]
    [Address(RVA = "0x1615FD0", Offset = "0x16149D0", VA = "0x181615FD0")]
    [AsyncStateMachine(typeof(_003CShowAsync_003Ed__28))]
    private Task ShowAsync(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601642A token=0x601642A RVA=0x1615FD0");
    }

    [Token(Token = "0x601642B")]
    [Address(RVA = "0x16161D0", Offset = "0x1614BD0", VA = "0x1816161D0")]
    private void ShowSync(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601642B token=0x601642B RVA=0x16161D0");
    }

    [Token(Token = "0x601642C")]
    [Address(RVA = "0x1616600", Offset = "0x1615000", VA = "0x181616600")]
    private static bool HasLiveCohort(SeasonsLeaderboardInfo leaderboardInfo, string aid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601642C token=0x601642C RVA=0x1616600");
    }

    [Token(Token = "0x601642D")]
    [Address(RVA = "0x16167C0", Offset = "0x16151C0", VA = "0x1816167C0")]
    private void ShowLeaderboard(SeasonsLeaderboardInfo leaderboardInfo, SeasonsRanksPlayerState rankState, string aid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601642D token=0x601642D RVA=0x16167C0");
    }

    [Token(Token = "0x601642E")]
    [Address(RVA = "0x1617670", Offset = "0x1616070", VA = "0x181617670")]
    private void ScrollHandler(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601642E token=0x601642E RVA=0x1617670");
    }

    [Token(Token = "0x601642F")]
    [Address(RVA = "0x16176E0", Offset = "0x16160E0", VA = "0x1816176E0")]
    private void ShowDisabledState(string reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601642F token=0x601642F RVA=0x16176E0");
    }

    [Token(Token = "0x6016430")]
    [Address(RVA = "0x1617840", Offset = "0x1616240", VA = "0x181617840")]
    private void ShowPendingState(SeasonsRanksPlayerState rankState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016430 token=0x6016430 RVA=0x1617840");
    }

    [Token(Token = "0x6016431")]
    [Address(RVA = "0x16179D0", Offset = "0x16163D0", VA = "0x1816179D0")]
    private void InspectAction(string aid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016431 token=0x6016431 RVA=0x16179D0");
    }

    [Token(Token = "0x6016432")]
    [Address(RVA = "0x1617C50", Offset = "0x1616650", VA = "0x181617C50")]
    private void ShowRank(int rank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016432 token=0x6016432 RVA=0x1617C50");
    }

    [Token(Token = "0x6016433")]
    [Address(RVA = "0x1617D10", Offset = "0x1616710", VA = "0x181617D10")]
    private void ShowElement(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016433 token=0x6016433 RVA=0x1617D10");
    }

    [Token(Token = "0x6016434")]
    [Address(RVA = "0x1617D70", Offset = "0x1616770", VA = "0x181617D70", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016434 token=0x6016434 RVA=0x1617D70");
    }

    [Token(Token = "0x6016435")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SeasonsLeaderboardTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016435 token=0x6016435 RVA=0xBD6320");
    }
}
