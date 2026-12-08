// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Text;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C0B")]
public class TraderTooltip : MonoBehaviour
{
    [Token(Token = "0x401367E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private CustomTextMeshProUGUI _nickname;

    [Token(Token = "0x401367F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CustomTextMeshProUGUI _location;

    [Token(Token = "0x4013680")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private CustomTextMeshProUGUI _description;

    [Token(Token = "0x4013681")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private CustomTextMeshProUGUI _loyaltyLevel;

    [Token(Token = "0x4013682")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private CustomTextMeshProUGUI _standing;

    [Token(Token = "0x4013683")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private CustomTextMeshProUGUI _moneySpent;

    [Token(Token = "0x4013684")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private GameObject _nextLevelContainer;

    [Token(Token = "0x4013685")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private CustomTextMeshProUGUI _standingRequired;

    [Token(Token = "0x4013686")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private CustomTextMeshProUGUI _moneySpentRequired;

    [Token(Token = "0x4013687")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private CustomTextMeshProUGUI _playerLevelRequired;

    [Token(Token = "0x4013688")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _perkPriceLabel;

    [Token(Token = "0x4013689")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _standingMet;

    [Token(Token = "0x401368A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _moneySpentMet;

    [Token(Token = "0x401368B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _playerLevelMet;

    [Token(Token = "0x401368C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _detailsPanel;

    [Token(Token = "0x401368D")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _lockedPanel;

    [Token(Token = "0x401368E")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _lockedText;

    [Token(Token = "0x401368F")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _separator;

    [Token(Token = "0x4013690")]
    private const string TRADER_IS_LOCKED = "traders/trader_is_locked";

    [Token(Token = "0x4013691")]
    private const string TRADER_PRICE_BUY_UP = "Perks/BuyUpMultiplier{0}";

    [Token(Token = "0x4013692")]
    private const string TRADER_PRICE_BUY_DOWN = "Perks/BuyDownMultiplier{0}";

    [Token(Token = "0x4013693")]
    private const string TRADER_PRICE_SELL_UP = "Perks/SellUpMultiplier{0}";

    [Token(Token = "0x4013694")]
    private const string TRADER_PRICE_SELL_DOWN = "Perks/SellDownMultiplier{0}";

    [Token(Token = "0x4013695")]
    private const string NEUTRAL_COLOR = "#747b7e";

    [Token(Token = "0x4013696")]
    private const string GOOD_COLOR = "#54c1ff";

    [Token(Token = "0x4013697")]
    private const string BAD_COLOR = "#c40000";

    [Token(Token = "0x6016D90")]
    [Address(RVA = "0x16EC1F0", Offset = "0x16EABF0", VA = "0x1816EC1F0")]
    public void Show(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D90 token=0x6016D90 RVA=0x16EC1F0");
    }

    [Token(Token = "0x6016D91")]
    [Address(RVA = "0x16ECCB0", Offset = "0x16EB6B0", VA = "0x1816ECCB0")]
    private void FillPerkPrices(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D91 token=0x6016D91 RVA=0x16ECCB0");
    }

    [Token(Token = "0x6016D92")]
    [Address(RVA = "0x16ECF20", Offset = "0x16EB920", VA = "0x1816ECF20")]
    private static void AppendPriceLine(StringBuilder builder, float multiplier, string upText, string downText, bool positiveIsGood)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D92 token=0x6016D92 RVA=0x16ECF20");
    }

    [Token(Token = "0x6016D93")]
    [Address(RVA = "0x16ED170", Offset = "0x16EBB70", VA = "0x1816ED170")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D93 token=0x6016D93 RVA=0x16ED170");
    }

    [Token(Token = "0x6016D94")]
    [Address(RVA = "0x16ED1F0", Offset = "0x16EBBF0", VA = "0x1816ED1F0")]
    private void SetPosition(Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D94 token=0x6016D94 RVA=0x16ED1F0");
    }

    [Token(Token = "0x6016D95")]
    [Address(RVA = "0xBD95E0", Offset = "0xBD7FE0", VA = "0x180BD95E0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D95 token=0x6016D95 RVA=0xBD95E0");
    }

    [Token(Token = "0x6016D96")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TraderTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D96 token=0x6016D96 RVA=0x6C3700");
    }
}
