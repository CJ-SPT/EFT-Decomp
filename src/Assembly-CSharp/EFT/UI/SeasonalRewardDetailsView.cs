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
using Comfort.Common;
using EFT.Prestige;
using EFT.SeasonalRewards;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A2F")]
public sealed class SeasonalRewardDetailsView : UIElement
{
    [Token(Token = "0x2003A30")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x4012C8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SeasonalReward reward;

        [Token(Token = "0x4012C8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SeasonalRewardDetailsView _003C_003E4__this;

        [Token(Token = "0x601641C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601641C token=0x601641C RVA=0x6C2000");
        }

        [Token(Token = "0x601641D")]
        [Address(RVA = "0x1614CB0", Offset = "0x16136B0", VA = "0x181614CB0")]
        internal void _003CShow_003Eb__0(MongoID rewardId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601641D token=0x601641D RVA=0x1614CB0");
        }
    }

    [Token(Token = "0x2003A31")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4012C90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SeasonalRewardConditionView conditionView;

        [Token(Token = "0x4012C91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SeasonalRewardDetailsView _003C_003E4__this;

        [Token(Token = "0x601641E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601641E token=0x601641E RVA=0x6C2000");
        }

        [Token(Token = "0x601641F")]
        [Address(RVA = "0x1614DB0", Offset = "0x16137B0", VA = "0x181614DB0")]
        internal void _003CShowConditions_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601641F token=0x601641F RVA=0x1614DB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A32")]
    [CompilerGenerated]
    private struct _003CObtainRewardAsync_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x4012C92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012C93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012C94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonalRewardDetailsView _003C_003E4__this;

        [Token(Token = "0x4012C95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4012C96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6016420")]
        [Address(RVA = "0x1614E30", Offset = "0x1613830", VA = "0x181614E30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016420 token=0x6016420 RVA=0x1614E30");
        }

        [Token(Token = "0x6016421")]
        [Address(RVA = "0x1615390", Offset = "0x1613D90", VA = "0x181615390", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016421 token=0x6016421 RVA=0x1615390");
        }
    }

    [Token(Token = "0x4012C77")]
    private const string UNAVAILABLE_KEY = "Seasons/Hub/SeasonalRewards/Unavailable";

    [Token(Token = "0x4012C78")]
    private const string OBTAIN_KEY = "Seasons/Hub/SeasonalRewards/Obtain";

    [Token(Token = "0x4012C79")]
    private const string CLAIMED_KEY = "Seasons/Hub/SeasonalRewards/Claimed";

    [Token(Token = "0x4012C7A")]
    private const string NOT_SEASONAL_KEY = "Seasons/Hub/SeasonalRewards/NotSeasonal";

    [Token(Token = "0x4012C7B")]
    private const string TRADE_OFFER_CONDITION_KEY = "Seasons/Hub/TradeOfferCondition";

    [Token(Token = "0x4012C7C")]
    private const string TRADER_LOYALTY_REQUIRED_TOOLTIP_KEY = "Seasons/Hub/TraderLoyaltyRequiredTooltip";

    [Token(Token = "0x4012C7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [Header("Labels")]
    [SerializeField]
    private NetworkImageView _image;

    [Token(Token = "0x4012C7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _rewardType;

    [Token(Token = "0x4012C7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _rewardName;

    [Token(Token = "0x4012C80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4012C81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [Header("Buttons")]
    [SerializeField]
    private DefaultUiButtonNewStyle _obtainButton;

    [Token(Token = "0x4012C82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Button _infoButton;

    [Token(Token = "0x4012C83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Button _soundButton;

    [Token(Token = "0x4012C84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _playButton;

    [Token(Token = "0x4012C85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TradingOfferTooltipArea _tradingOfferTooltipArea;

    [Token(Token = "0x4012C86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [Header("Conditions")]
    [SerializeField]
    private SeasonalRewardConditionView _conditionViewTemplate;

    [Token(Token = "0x4012C87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Transform _conditionsContainer;

    [Token(Token = "0x4012C88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [Header("Sound")]
    [SerializeField]
    private EUISoundType _rewardSound;

    [Token(Token = "0x4012C89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private readonly Queue<SeasonalRewardConditionView> _conditionViewsPool;

    [Token(Token = "0x4012C8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private SeasonalReward _reward;

    [Token(Token = "0x4012C8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private SeasonsHubScreen.SeasonsHubScreenController _context;

    [Token(Token = "0x4012C8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private SeasonalRewardControllerClient _seasonalRewardController;

    [Token(Token = "0x4012C8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private RewardDetailsActionState _rewardActions;

    [Token(Token = "0x6016412")]
    [Address(RVA = "0x1612B20", Offset = "0x1611520", VA = "0x181612B20")]
    public void Show(SeasonalReward reward, SeasonsHubScreen.SeasonsHubScreenController context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016412 token=0x6016412 RVA=0x1612B20");
    }

    [Token(Token = "0x6016413")]
    [Address(RVA = "0x1612FE0", Offset = "0x16119E0", VA = "0x181612FE0")]
    private void ShowHeader(SeasonalReward reward, PrestigeReward firstReward, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016413 token=0x6016413 RVA=0x1612FE0");
    }

    [Token(Token = "0x6016414")]
    [Address(RVA = "0x1613660", Offset = "0x1612060", VA = "0x181613660")]
    private void SetupActionButtons(PrestigeReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016414 token=0x6016414 RVA=0x1613660");
    }

    [Token(Token = "0x6016415")]
    [Address(RVA = "0x1613B20", Offset = "0x1612520", VA = "0x181613B20")]
    private void ShowImage(SeasonalReward reward, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016415 token=0x6016415 RVA=0x1613B20");
    }

    [Token(Token = "0x6016416")]
    [Address(RVA = "0x1613DD0", Offset = "0x16127D0", VA = "0x181613DD0")]
    private void ShowConditions(SeasonalReward seasonalReward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016416 token=0x6016416 RVA=0x1613DD0");
    }

    [Token(Token = "0x6016417")]
    [Address(RVA = "0x16142D0", Offset = "0x1612CD0", VA = "0x1816142D0")]
    private void UpdateObtainButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016417 token=0x6016417 RVA=0x16142D0");
    }

    [Token(Token = "0x6016418")]
    [Address(RVA = "0x16146E0", Offset = "0x16130E0", VA = "0x1816146E0")]
    private void ObtainRewardHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016418 token=0x6016418 RVA=0x16146E0");
    }

    [Token(Token = "0x6016419")]
    [Address(RVA = "0x1614920", Offset = "0x1613320", VA = "0x181614920")]
    [AsyncStateMachine(typeof(_003CObtainRewardAsync_003Ed__30))]
    private Task ObtainRewardAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016419 token=0x6016419 RVA=0x1614920");
    }

    [Token(Token = "0x601641A")]
    [Address(RVA = "0x1614AD0", Offset = "0x16134D0", VA = "0x181614AD0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601641A token=0x601641A RVA=0x1614AD0");
    }

    [Token(Token = "0x601641B")]
    [Address(RVA = "0x1614BD0", Offset = "0x16135D0", VA = "0x181614BD0")]
    public SeasonalRewardDetailsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601641B token=0x601641B RVA=0x1614BD0");
    }
}
