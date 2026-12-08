// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Prestige;
using EFT.SeasonalRewards;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FAB")]
public abstract class SeasonalRewardView<TReward>
    : UIElement,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerClickHandler,
        IPointerDownHandler,
        IPointerUpHandler
    where TReward : ISeasonalReward
{
    [Token(Token = "0x4014A6C")]
    [FieldOffset(Offset = "0x0")]
    private readonly BindableEvent _onSelected;

    [Token(Token = "0x4014A6D")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x4014A6E")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Button _previewButton;

    [Token(Token = "0x4014A6F")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Button _playSoundButton;

    [Token(Token = "0x4014A70")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Button _playAnimationButton;

    [Token(Token = "0x4014A71")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TradingOfferTooltipArea _barterInfoButton;

    [Token(Token = "0x4014A72")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private HoverTooltipArea _craftInfoButton;

    [Token(Token = "0x4014A73")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private List<GameObject> _selectedStateObjects;

    [Token(Token = "0x4014A74")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private List<GameObject> _normalStateObjects;

    [Token(Token = "0x4014A75")]
    [FieldOffset(Offset = "0x0")]
    private RewardDetailsActionState _rewardActions;

    [Token(Token = "0x4014A76")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private TReward Reward__BackingField;

    [Token(Token = "0x17003CC3")]
    public IBindableEvent OnSelected
    {
        [Token(Token = "0x60184A6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184A6 token=0x60184A6 RVA=unavailable"); }
    }

    [Token(Token = "0x17003CC4")]
    protected TReward Reward
    {
        [Token(Token = "0x60184A7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184A7 token=0x60184A7 RVA=unavailable"); }
        [Token(Token = "0x60184A8")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184A8 token=0x60184A8 RVA=unavailable"); }
    }

    [Token(Token = "0x60184A9")]
    protected void Show(TReward reward, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184A9 token=0x60184A9 RVA=unavailable");
    }

    [Token(Token = "0x60184AA")]
    private void SetupActionButtons(PrestigeReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184AA token=0x60184AA RVA=unavailable");
    }

    [Token(Token = "0x60184AB")]
    protected virtual void OnPointerEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184AB token=0x60184AB RVA=unavailable");
    }

    [Token(Token = "0x60184AC")]
    protected virtual void OnPointerExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184AC token=0x60184AC RVA=unavailable");
    }

    [Token(Token = "0x60184AD")]
    protected virtual void OnPointerClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184AD token=0x60184AD RVA=unavailable");
    }

    [Token(Token = "0x60184AE")]
    protected virtual void OnPointerDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184AE token=0x60184AE RVA=unavailable");
    }

    [Token(Token = "0x60184AF")]
    protected virtual void OnPointerUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184AF token=0x60184AF RVA=unavailable");
    }

    [Token(Token = "0x60184B0")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B0 token=0x60184B0 RVA=unavailable");
    }

    [Token(Token = "0x60184B1")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B1 token=0x60184B1 RVA=unavailable");
    }

    [Token(Token = "0x60184B2")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B2 token=0x60184B2 RVA=unavailable");
    }

    [Token(Token = "0x60184B3")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B3 token=0x60184B3 RVA=unavailable");
    }

    [Token(Token = "0x60184B4")]
    private void UnityEngine_002EEventSystems_002EIPointerUpHandler_002EOnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B4 token=0x60184B4 RVA=unavailable");
    }

    [Token(Token = "0x60184B5")]
    public void SetState(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B5 token=0x60184B5 RVA=unavailable");
    }

    [Token(Token = "0x60184B6")]
    protected SeasonalRewardView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B6 token=0x60184B6 RVA=unavailable");
    }
}
