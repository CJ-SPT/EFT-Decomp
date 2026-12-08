// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B98")]
[UsedImplicitly]
public sealed class QuestRewardList : UIElement
{
    [Token(Token = "0x40133B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _title;

    [Token(Token = "0x40133B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _info;

    [Token(Token = "0x40133B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ItemWideView _itemPrefab;

    [Token(Token = "0x40133B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private StatView _statPrefab;

    [Token(Token = "0x40133B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CommonHorizontalRewardView _commonHorizontalRewardView;

    [Token(Token = "0x40133BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TraderRewardView _traderRewardView;

    [Token(Token = "0x40133BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private StashRowsRewardView _stashRowsViewTemplate;

    [Token(Token = "0x40133BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _unknownPrefab;

    [Token(Token = "0x40133BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private QuestRewardView _questRewardView;

    [Token(Token = "0x40133BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomizationOfferRewardView _customizationOfferRewardView;

    [Token(Token = "0x40133BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x6016AC4")]
    [Address(RVA = "0x16A9EC0", Offset = "0x16A88C0", VA = "0x1816A9EC0")]
    public void Init(string title, IEnumerable<QuestReward> rewards, bool showUnknown, bool isStartRewards, [Optional] string infoText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AC4 token=0x6016AC4 RVA=0x16A9EC0");
    }

    [Token(Token = "0x6016AC5")]
    [Address(RVA = "0x16AA1F0", Offset = "0x16A8BF0", VA = "0x1816AA1F0")]
    private void SetupHeader(string title, string infoText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AC5 token=0x6016AC5 RVA=0x16AA1F0");
    }

    [Token(Token = "0x6016AC6")]
    [Address(RVA = "0x16AA340", Offset = "0x16A8D40", VA = "0x1816AA340")]
    private void AddRewardView(QuestReward reward, bool showUnknown, bool isStartRewards)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AC6 token=0x6016AC6 RVA=0x16AA340");
    }

    [Token(Token = "0x6016AC7")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public QuestRewardList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AC7 token=0x6016AC7 RVA=0xBD6320");
    }
}
