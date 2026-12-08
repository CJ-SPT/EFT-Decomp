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

[Token(Token = "0x2003B99")]
public sealed class QuestRewardView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x40133C0")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _questName;

    [Token(Token = "0x40133C1")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _rewardTypeName;

    [Token(Token = "0x40133C2")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x40133C3")]
    [FieldOffset(Offset = "0x88")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x6016AC8")]
    [Address(RVA = "0x16AA720", Offset = "0x16A9120", VA = "0x1816AA720")]
    public void Show(QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AC8 token=0x6016AC8 RVA=0x16AA720");
    }

    [Token(Token = "0x6016AC9")]
    [Address(RVA = "0x16AAB70", Offset = "0x16A9570", VA = "0x1816AAB70", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AC9 token=0x6016AC9 RVA=0x16AAB70");
    }

    [Token(Token = "0x6016ACA")]
    [Address(RVA = "0x16AAD10", Offset = "0x16A9710", VA = "0x1816AAD10", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ACA token=0x6016ACA RVA=0x16AAD10");
    }

    [Token(Token = "0x6016ACB")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public QuestRewardView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ACB token=0x6016ACB RVA=0xBD6320");
    }
}
