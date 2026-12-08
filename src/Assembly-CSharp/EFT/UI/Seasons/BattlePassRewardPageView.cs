// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.SeasonBP;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FD9")]
public sealed class BattlePassRewardPageView : SeasonRewardPageView<BattlePassReward, BattleBassRewardView>
{
    [Token(Token = "0x4014B87")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private BattleBassRewardView _viewTemplate;

    [Token(Token = "0x17003CD3")]
    protected override BattleBassRewardView ViewTemplate
    {
        [Token(Token = "0x601858A")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "19")]
        get
        {
            // Reimplemented token=0x0601858A nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._viewTemplate;
        }
    }

    [Token(Token = "0x601858B")]
    [Address(RVA = "0x1905030", Offset = "0x1903A30", VA = "0x181905030")]
    public new void Show(IEnumerable<BattlePassReward> rewards, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601858B token=0x601858B RVA=0x1905030");
    }

    [Token(Token = "0x601858C")]
    [Address(RVA = "0x1905090", Offset = "0x1903A90", VA = "0x181905090", Slot = "20")]
    protected override void InitRewardView(BattlePassReward reward, BattleBassRewardView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601858C token=0x601858C RVA=0x1905090");
    }

    [Token(Token = "0x601858D")]
    [Address(RVA = "0x1905100", Offset = "0x1903B00", VA = "0x181905100")]
    public BattlePassRewardPageView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601858D token=0x601858D RVA=0x1905100");
    }
}
