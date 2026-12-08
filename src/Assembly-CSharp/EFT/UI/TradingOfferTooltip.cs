// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C19")]
public sealed class TradingOfferTooltip : Tooltip
{
    [Token(Token = "0x40136DD")]
    private const string GOOD_COLOR = "#83C5A9";

    [Token(Token = "0x40136DE")]
    private const string BAD_COLOR = "#D42929";

    [Token(Token = "0x40136DF")]
    private const string REQUIRED_KEY = "TradingOffer/Required";

    [Token(Token = "0x40136E0")]
    private const string CURRENT_KEY = "TradingOffer/YourLevel";

    [Token(Token = "0x40136E1")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _avatar;

    [Token(Token = "0x40136E2")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TMP_Text _traderName;

    [Token(Token = "0x40136E3")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TMP_Text _loyaltyLevelTitle;

    [Token(Token = "0x40136E4")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TMP_Text _requiredLabel;

    [Token(Token = "0x40136E5")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TMP_Text _currentLabel;

    [Token(Token = "0x40136E6")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private RankPanel _requiredRank;

    [Token(Token = "0x40136E7")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private RankPanel _currentRank;

    [Token(Token = "0x6016DDE")]
    [Address(RVA = "0x16F21A0", Offset = "0x16F0BA0", VA = "0x1816F21A0")]
    public void Show(QuestReward reward, Profile profile, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DDE token=0x6016DDE RVA=0x16F21A0");
    }

    [Token(Token = "0x6016DDF")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TradingOfferTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016DDF token=0x6016DDF RVA=0xBD6320");
    }
}
