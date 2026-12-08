// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.Quests;
using EFT.SeasonalRewards;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A2E")]
public sealed class SeasonalRewardConditionView : ConditionProgressView
{
    [Token(Token = "0x4012C71")]
    private const string QUEST_CONDITION_KEY = "SeasonalRewards/ConditionQuest{0}";

    [Token(Token = "0x4012C72")]
    private const string HIDEOUT_AREA_CONDITION_KEY = "SeasonalRewards/ConditionHideoutArea{0}{1}";

    [Token(Token = "0x4012C73")]
    private const string LEVEL_CONDITION_KEY = "SeasonalRewards/ConditionLevel{0}";

    [Token(Token = "0x4012C74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _checkbox;

    [Token(Token = "0x4012C75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Color _readyColor;

    [Token(Token = "0x4012C76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Color _notReadyColor;

    [Token(Token = "0x1700396F")]
    protected override bool HideTargetValueWhenEmpty
    {
        [Token(Token = "0x601640C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "19")]
        get
        {
            // Reimplemented token=0x0601640C nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x601640D")]
    [Address(RVA = "0x1612580", Offset = "0x1610F80", VA = "0x181612580")]
    public void Show(Condition condition, [Optional] SeasonalReward seasonalReward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601640D token=0x601640D RVA=0x1612580");
    }

    [Token(Token = "0x601640E")]
    [Address(RVA = "0x16125D0", Offset = "0x1610FD0", VA = "0x1816125D0", Slot = "21")]
    protected override void OnStateUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601640E token=0x601640E RVA=0x16125D0");
    }

    [Token(Token = "0x601640F")]
    [Address(RVA = "0x1612600", Offset = "0x1611000", VA = "0x181612600", Slot = "22")]
    protected override void GetConditionLocalization(Condition condition, out string typeName, out string nameText, out string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601640F token=0x601640F RVA=0x1612600");
    }

    [Token(Token = "0x6016410")]
    [Address(RVA = "0x1612950", Offset = "0x1611350", VA = "0x181612950", Slot = "23")]
    protected override bool TryGetCurrentValue(ConditionProgressChecker progress, out double count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016410 token=0x6016410 RVA=0x1612950");
    }

    [Token(Token = "0x6016411")]
    [Address(RVA = "0x1612A10", Offset = "0x1611410", VA = "0x181612A10")]
    public SeasonalRewardConditionView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016411 token=0x6016411 RVA=0x1612A10");
    }
}
