// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BB1")]
public sealed class TraderRewardView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4013440")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _traderName;

    [Token(Token = "0x4013441")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _avatar;

    [Token(Token = "0x4013442")]
    [FieldOffset(Offset = "0x80")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x6016B7D")]
    [Address(RVA = "0x16BBAC0", Offset = "0x16BA4C0", VA = "0x1816BBAC0")]
    public void Show(QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B7D token=0x6016B7D RVA=0x16BBAC0");
    }

    [Token(Token = "0x6016B7E")]
    [Address(RVA = "0x16BBEE0", Offset = "0x16BA8E0", VA = "0x1816BBEE0", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B7E token=0x6016B7E RVA=0x16BBEE0");
    }

    [Token(Token = "0x6016B7F")]
    [Address(RVA = "0x16BC080", Offset = "0x16BAA80", VA = "0x1816BC080", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B7F token=0x6016B7F RVA=0x16BC080");
    }

    [Token(Token = "0x6016B80")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TraderRewardView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B80 token=0x6016B80 RVA=0xBD6320");
    }
}
