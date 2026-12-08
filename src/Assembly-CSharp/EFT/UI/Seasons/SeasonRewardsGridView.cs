// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.SeasonalRewards;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FF1")]
public sealed class SeasonRewardsGridView : SeasonRewardPageView<SeasonalReward, SeasonalRewardTileView>
{
    [Token(Token = "0x4014BF7")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SeasonalRewardTileView _viewTemplate;

    [Token(Token = "0x4014BF8")]
    [FieldOffset(Offset = "0xA8")]
    private SeasonsHubScreen.SeasonsHubScreenController _context;

    [Token(Token = "0x17003CE3")]
    protected override SeasonalRewardTileView ViewTemplate
    {
        [Token(Token = "0x60185E8")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "19")]
        get
        {
            // Reimplemented token=0x060185E8 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._viewTemplate;
        }
    }

    [Token(Token = "0x60185E9")]
    [Address(RVA = "0x190CB50", Offset = "0x190B550", VA = "0x18190CB50")]
    public void Show(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185E9 token=0x60185E9 RVA=0x190CB50");
    }

    [Token(Token = "0x60185EA")]
    [Address(RVA = "0x190CC10", Offset = "0x190B610", VA = "0x18190CC10", Slot = "20")]
    protected override void InitRewardView(SeasonalReward reward, SeasonalRewardTileView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185EA token=0x60185EA RVA=0x190CC10");
    }

    [Token(Token = "0x60185EB")]
    [Address(RVA = "0x190CC40", Offset = "0x190B640", VA = "0x18190CC40")]
    public SeasonRewardsGridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185EB token=0x60185EB RVA=0x190CC40");
    }
}
