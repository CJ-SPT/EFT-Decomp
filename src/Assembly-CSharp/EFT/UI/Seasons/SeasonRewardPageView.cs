// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.SeasonalRewards;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FEF")]
public abstract class SeasonRewardPageView<TReward, TRewardView> : UIElement
    where TReward : ISeasonalReward
    where TRewardView : SeasonalRewardView<TReward>
{
    [Token(Token = "0x2003FF0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4014BF5")]
        [FieldOffset(Offset = "0x0")]
        public SeasonRewardPageView<TReward, TRewardView> _003C_003E4__this;

        [Token(Token = "0x4014BF6")]
        [FieldOffset(Offset = "0x0")]
        public TReward reward;

        [Token(Token = "0x60185E6")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185E6 token=0x60185E6 RVA=unavailable");
        }

        [Token(Token = "0x60185E7")]
        internal void _003CShowReward_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185E7 token=0x60185E7 RVA=unavailable");
        }
    }

    [Token(Token = "0x4014BEF")]
    [FieldOffset(Offset = "0x0")]
    private readonly BindableEvent<TReward> _onRewardSelected;

    [Token(Token = "0x4014BF0")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private RectTransform[,] _viewContainers;

    [Token(Token = "0x4014BF1")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private RectTransform _poolContainer;

    [Token(Token = "0x4014BF2")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private IImageLoader ImageLoader__BackingField;

    [Token(Token = "0x4014BF3")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<TReward, TRewardView> _views;

    [Token(Token = "0x4014BF4")]
    [FieldOffset(Offset = "0x0")]
    private UiElementPool<TRewardView> _viewPool;

    [Token(Token = "0x17003CDF")]
    public IBindableEvent<TReward> OnRewardSelected
    {
        [Token(Token = "0x60185DB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185DB token=0x60185DB RVA=unavailable"); }
    }

    [Token(Token = "0x17003CE0")]
    protected IImageLoader ImageLoader
    {
        [Token(Token = "0x60185DC")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185DC token=0x60185DC RVA=unavailable"); }
        [Token(Token = "0x60185DD")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185DD token=0x60185DD RVA=unavailable"); }
    }

    [Token(Token = "0x17003CE1")]
    protected abstract TRewardView ViewTemplate
    {
        [Token(Token = "0x60185DE")]
        get;
    }

    [Token(Token = "0x17003CE2")]
    protected Vector2Int Size
    {
        [Token(Token = "0x60185DF")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185DF token=0x60185DF RVA=unavailable"); }
    }

    [Token(Token = "0x60185E0")]
    protected void Show(IEnumerable<TReward> rewards, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185E0 token=0x60185E0 RVA=unavailable");
    }

    [Token(Token = "0x60185E1")]
    public void SetSelection(TReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185E1 token=0x60185E1 RVA=unavailable");
    }

    [Token(Token = "0x60185E2")]
    protected void ShowReward(TReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185E2 token=0x60185E2 RVA=unavailable");
    }

    [Token(Token = "0x60185E3")]
    protected void SetContainerActive(int x, int y, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185E3 token=0x60185E3 RVA=unavailable");
    }

    [Token(Token = "0x60185E4")]
    protected abstract void InitRewardView(TReward reward, TRewardView view);

    [Token(Token = "0x60185E5")]
    protected SeasonRewardPageView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185E5 token=0x60185E5 RVA=unavailable");
    }
}
