// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A54")]
public class SeasonsRanksTab : UIInputNode
{
    [Token(Token = "0x2003A55")]
    public sealed class SeasonsRanksTabController : UIElementTabController<SeasonsRanksTab>
    {
        [Token(Token = "0x4012D7A")]
        [FieldOffset(Offset = "0x18")]
        private readonly SeasonsHubScreen.SeasonsHubScreenController _context;

        [Token(Token = "0x60164C9")]
        [Address(RVA = "0x1624CB0", Offset = "0x16236B0", VA = "0x181624CB0")]
        public SeasonsRanksTabController(SeasonsRanksTab content, SeasonsHubScreen.SeasonsHubScreenController context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C9 token=0x60164C9 RVA=0x1624CB0");
        }

        [Token(Token = "0x60164CA")]
        [Address(RVA = "0x1624DB0", Offset = "0x16237B0", VA = "0x181624DB0", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164CA token=0x60164CA RVA=0x1624DB0");
        }
    }

    [Token(Token = "0x4012D71")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private SeasonsRanksSelector _selector;

    [Token(Token = "0x4012D72")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SeasonRankRewardPageView _rewards;

    [Token(Token = "0x4012D73")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _rewardsClaimedObject;

    [Token(Token = "0x4012D74")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _rewardsNotClaimedObject;

    [Token(Token = "0x4012D75")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _noRewardsObject;

    [Token(Token = "0x4012D76")]
    [FieldOffset(Offset = "0xA8")]
    private IEftSession _session;

    [Token(Token = "0x4012D77")]
    [FieldOffset(Offset = "0xB0")]
    private int _maxRank;

    [Token(Token = "0x4012D78")]
    [FieldOffset(Offset = "0xB8")]
    private List<List<SeasonRankReward>> _rewardsData;

    [Token(Token = "0x4012D79")]
    [FieldOffset(Offset = "0xC0")]
    private SeasonsLeaguesTab.SeasonsLeaguesTabContext _context;

    [Token(Token = "0x60164C5")]
    [Address(RVA = "0x1623F50", Offset = "0x1622950", VA = "0x181623F50")]
    public void Show(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C5 token=0x60164C5 RVA=0x1623F50");
    }

    [Token(Token = "0x60164C6")]
    [Address(RVA = "0x1624750", Offset = "0x1623150", VA = "0x181624750")]
    private void RankSelectedHandler(int rank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C6 token=0x60164C6 RVA=0x1624750");
    }

    [Token(Token = "0x60164C7")]
    [Address(RVA = "0x1624AE0", Offset = "0x16234E0", VA = "0x181624AE0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C7 token=0x60164C7 RVA=0x1624AE0");
    }

    [Token(Token = "0x60164C8")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public SeasonsRanksTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C8 token=0x60164C8 RVA=0xDC8C00");
    }
}
