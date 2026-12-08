// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using PlayerIcons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C0D")]
public sealed class TradingPlayerPanel : UIElement
{
    [Token(Token = "0x401369B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _level;

    [Token(Token = "0x401369C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _levelIcon;

    [Token(Token = "0x401369D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _nickname;

    [Token(Token = "0x401369E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private DisplayMoneyPanelTMPText _moneyCountPanel;

    [Token(Token = "0x401369F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _nextRankPanel;

    [Token(Token = "0x40136A0")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RankPanel _currentRank;

    [Token(Token = "0x40136A1")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RankPanel _nextRank;

    [Token(Token = "0x40136A2")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _currentLevel;

    [Token(Token = "0x40136A3")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomTextMeshProUGUI _nextLevel;

    [Token(Token = "0x40136A4")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _currentStanding;

    [Token(Token = "0x40136A5")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CustomTextMeshProUGUI _nextStanding;

    [Token(Token = "0x40136A6")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CustomTextMeshProUGUI _currentMoney;

    [Token(Token = "0x40136A7")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CustomTextMeshProUGUI _nextMoney;

    [Token(Token = "0x40136A8")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private PlayerIconImage _playerIconImage;

    [Token(Token = "0x40136A9")]
    private const string GoodColor = "#54c1ff";

    [Token(Token = "0x40136AA")]
    private const string BadColor = "#c40000";

    [Token(Token = "0x6016D98")]
    [Address(RVA = "0x16ED3C0", Offset = "0x16EBDC0", VA = "0x1816ED3C0")]
    public static MoneyString GetMoneyTuple(Dictionary<ECurrencyType, int> moneySums)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D98 token=0x6016D98 RVA=0x16ED3C0");
    }

    [Token(Token = "0x6016D99")]
    [Address(RVA = "0x16ED710", Offset = "0x16EC110", VA = "0x1816ED710")]
    public void Set(Profile profile, Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D99 token=0x6016D99 RVA=0x16ED710");
    }

    [Token(Token = "0x6016D9A")]
    [Address(RVA = "0x16ED950", Offset = "0x16EC350", VA = "0x1816ED950")]
    public void UpdateStats(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D9A token=0x6016D9A RVA=0x16ED950");
    }

    [Token(Token = "0x6016D9B")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TradingPlayerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D9B token=0x6016D9B RVA=0xBD6320");
    }
}
