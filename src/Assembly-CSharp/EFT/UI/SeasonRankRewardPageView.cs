// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.UI.Seasons;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A40")]
public sealed class SeasonRankRewardPageView : SeasonRewardPageView<SeasonRankReward, SeasonRankRewardView>
{
    [Token(Token = "0x4012CF6")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SeasonRankRewardView _viewTemplate;

    [Token(Token = "0x1700397D")]
    protected override SeasonRankRewardView ViewTemplate
    {
        [Token(Token = "0x6016469")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "19")]
        get
        {
            // Reimplemented token=0x06016469 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._viewTemplate;
        }
    }

    [Token(Token = "0x601646A")]
    [Address(RVA = "0x161AF50", Offset = "0x1619950", VA = "0x18161AF50")]
    public void Show(IList<SeasonRankReward> rewards, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601646A token=0x601646A RVA=0x161AF50");
    }

    [Token(Token = "0x601646B")]
    [Address(RVA = "0x161AFC0", Offset = "0x16199C0", VA = "0x18161AFC0")]
    private void UpdateSize(IList<SeasonRankReward> rewards)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601646B token=0x601646B RVA=0x161AFC0");
    }

    [Token(Token = "0x601646C")]
    [Address(RVA = "0x161B470", Offset = "0x1619E70", VA = "0x18161B470", Slot = "20")]
    protected override void InitRewardView(SeasonRankReward reward, SeasonRankRewardView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601646C token=0x601646C RVA=0x161B470");
    }

    [Token(Token = "0x601646D")]
    [Address(RVA = "0x161B4E0", Offset = "0x1619EE0", VA = "0x18161B4E0")]
    public SeasonRankRewardPageView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601646D token=0x601646D RVA=0x161B4E0");
    }
}
