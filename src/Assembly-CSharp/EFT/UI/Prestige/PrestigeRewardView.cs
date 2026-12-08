// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using EFT.Prestige;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Prestige;

[Token(Token = "0x2003DF3")]
[UsedImplicitly]
public class PrestigeRewardView : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x4014011")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _sizeContainer;

    [Token(Token = "0x4014012")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4014013")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _rewardType;

    [Token(Token = "0x4014014")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _rewardName;

    [Token(Token = "0x4014015")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _highlight;

    [Token(Token = "0x4014016")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _background_1;

    [Token(Token = "0x4014017")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _background_2;

    [Token(Token = "0x4014018")]
    [FieldOffset(Offset = "0xA8")]
    private PrestigeReward _reward;

    [Token(Token = "0x4014019")]
    [FieldOffset(Offset = "0xB0")]
    private readonly BindableEvent _onClick;

    [Token(Token = "0x401401A")]
    [FieldOffset(Offset = "0xB8")]
    private readonly BindableState<bool> _selectionState;

    [Token(Token = "0x17003B85")]
    public IBindableEvent OnClick
    {
        [Token(Token = "0x6017889")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017889 token=0x6017889 RVA=0x722BC0"); }
    }

    [Token(Token = "0x601788A")]
    [Address(RVA = "0x17DCAF0", Offset = "0x17DB4F0", VA = "0x1817DCAF0")]
    public void Show(PrestigeReward reward, IImageLoader session, GridLayoutGroup layoutGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601788A token=0x601788A RVA=0x17DCAF0");
    }

    [Token(Token = "0x601788B")]
    [Address(RVA = "0x17DCF70", Offset = "0x17DB970", VA = "0x1817DCF70", Slot = "20")]
    protected virtual bool TryOverrideName(PrestigeReward reward, out string newName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601788B token=0x601788B RVA=0x17DCF70");
    }

    [Token(Token = "0x601788C")]
    [Address(RVA = "0x17DCF70", Offset = "0x17DB970", VA = "0x1817DCF70", Slot = "21")]
    protected virtual bool TryOverrideRewardType(PrestigeReward reward, out string newName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601788C token=0x601788C RVA=0x17DCF70");
    }

    [Token(Token = "0x601788D")]
    [Address(RVA = "0x17DCFD0", Offset = "0x17DB9D0", VA = "0x1817DCFD0")]
    public void SetCurrentReward(PrestigeReward currentReward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601788D token=0x601788D RVA=0x17DCFD0");
    }

    [Token(Token = "0x601788E")]
    [Address(RVA = "0x17DD010", Offset = "0x17DBA10", VA = "0x1817DD010")]
    private void SelectionStateHandler(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601788E token=0x601788E RVA=0x17DD010");
    }

    [Token(Token = "0x601788F")]
    [Address(RVA = "0x17DD040", Offset = "0x17DBA40", VA = "0x1817DD040", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601788F token=0x601788F RVA=0x17DD040");
    }

    [Token(Token = "0x6017890")]
    [Address(RVA = "0x17DD080", Offset = "0x17DBA80", VA = "0x1817DD080")]
    public PrestigeRewardView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017890 token=0x6017890 RVA=0x17DD080");
    }
}
