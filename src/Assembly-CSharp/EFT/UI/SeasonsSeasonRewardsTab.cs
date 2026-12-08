// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.SeasonalRewards;
using EFT.UI.Seasons;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A6B")]
public sealed class SeasonsSeasonRewardsTab : UIElement
{
    [Token(Token = "0x2003A6C")]
    public sealed class SeasonsSeasonRewardsTabController : UIElementTabController<SeasonsSeasonRewardsTab>
    {
        [Token(Token = "0x4012DF5")]
        [FieldOffset(Offset = "0x18")]
        private readonly SeasonsHubScreen.SeasonsHubScreenController _context;

        [Token(Token = "0x6016524")]
        [Address(RVA = "0x162EF80", Offset = "0x162D980", VA = "0x18162EF80")]
        public SeasonsSeasonRewardsTabController(SeasonsSeasonRewardsTab content, SeasonsHubScreen.SeasonsHubScreenController context)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016524 token=0x6016524 RVA=0x162EF80");
        }

        [Token(Token = "0x6016525")]
        [Address(RVA = "0x162F080", Offset = "0x162DA80", VA = "0x18162F080", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016525 token=0x6016525 RVA=0x162F080");
        }
    }

    [Serializable]
    [Token(Token = "0x2003A6D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012DF6")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012DF7")]
        [FieldOffset(Offset = "0x8")]
        public static Func<SeasonalReward, bool> _003C_003E9__11_0;

        [Token(Token = "0x6016526")]
        [Address(RVA = "0x162F0B0", Offset = "0x162DAB0", VA = "0x18162F0B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016526 token=0x6016526 RVA=0x162F0B0");
        }

        [Token(Token = "0x6016527")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016527 token=0x6016527 RVA=0x6C2000");
        }

        [Token(Token = "0x6016528")]
        [Address(RVA = "0x162F150", Offset = "0x162DB50", VA = "0x18162F150")]
        internal bool _003CUpdateInfoCaption_003Eb__11_0(SeasonalReward reward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016528 token=0x6016528 RVA=0x162F150");
        }
    }

    [Token(Token = "0x2003A6E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4012DF8")]
        [FieldOffset(Offset = "0x10")]
        public SeasonalReward reward;

        [Token(Token = "0x4012DF9")]
        [FieldOffset(Offset = "0x18")]
        public SeasonsSeasonRewardsTab _003C_003E4__this;

        [Token(Token = "0x6016529")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016529 token=0x6016529 RVA=0x6C2000");
        }

        [Token(Token = "0x601652A")]
        [Address(RVA = "0x162F1A0", Offset = "0x162DBA0", VA = "0x18162F1A0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601652A token=0x601652A RVA=0x162F1A0");
        }
    }

    [Token(Token = "0x4012DEC")]
    private const string NO_REWARDS_INFO_KEY = "SeasonalRewards/Infotext/NoRewards";

    [Token(Token = "0x4012DED")]
    private const string AVAILABLE_REWARDS_INFO_KEY = "SeasonalRewards/Infotext/Available{0}";

    [Token(Token = "0x4012DEE")]
    private const string NOT_SEASONAL_INFO_KEY = "SeasonalRewards/Infotext/NotSeasonal";

    [Token(Token = "0x4012DEF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Color ERROR_TEXT_COLOR;

    [Token(Token = "0x4012DF0")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SeasonRewardsGridView _rewardViewsContainer;

    [Token(Token = "0x4012DF1")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private SeasonalRewardDetailsView _rewardDetails;

    [Token(Token = "0x4012DF2")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _infoCaptionLabel;

    [Token(Token = "0x4012DF3")]
    [FieldOffset(Offset = "0x88")]
    private SeasonsHubScreen.SeasonsHubScreenController _context;

    [Token(Token = "0x4012DF4")]
    [FieldOffset(Offset = "0x90")]
    private SeasonalReward _currentReward;

    [Token(Token = "0x601651E")]
    [Address(RVA = "0x162E080", Offset = "0x162CA80", VA = "0x18162E080")]
    private void Show(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601651E token=0x601651E RVA=0x162E080");
    }

    [Token(Token = "0x601651F")]
    [Address(RVA = "0x162EA50", Offset = "0x162D450", VA = "0x18162EA50")]
    private void UpdateInfoCaption()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601651F token=0x601651F RVA=0x162EA50");
    }

    [Token(Token = "0x6016520")]
    [Address(RVA = "0x162EDA0", Offset = "0x162D7A0", VA = "0x18162EDA0")]
    private void RewardStatusChanged(SeasonalReward _, bool __)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016520 token=0x6016520 RVA=0x162EDA0");
    }

    [Token(Token = "0x6016521")]
    [Address(RVA = "0x162EDB0", Offset = "0x162D7B0", VA = "0x18162EDB0")]
    private void SelectReward(SeasonalReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016521 token=0x6016521 RVA=0x162EDB0");
    }

    [Token(Token = "0x6016522")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SeasonsSeasonRewardsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016522 token=0x6016522 RVA=0xBD6320");
    }

    [Token(Token = "0x6016523")]
    [Address(RVA = "0x162EF30", Offset = "0x162D930", VA = "0x18162EF30")]
    static SeasonsSeasonRewardsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016523 token=0x6016523 RVA=0x162EF30");
    }
}
