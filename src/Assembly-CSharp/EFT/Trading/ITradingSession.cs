// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Customization;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JsonType;

namespace EFT.Trading;

[Token(Token = "0x2002448")]
public interface ITradingSession : IImageLoader
{
    [Token(Token = "0x17002112")]
    IEnumerable<Trader> Traders
    {
        [Token(Token = "0x600E513")]
        get;
    }

    [Token(Token = "0x17002113")]
    IEnumerable<Trader> DisplayableTraders
    {
        [Token(Token = "0x600E514")]
        get;
    }

    [Token(Token = "0x17002114")]
    IEnumerable<Trader> Insurers
    {
        [Token(Token = "0x600E515")]
        get;
    }

    [Token(Token = "0x17002115")]
    IEnumerable<Trader> Repairers
    {
        [Token(Token = "0x600E516")]
        get;
    }

    [Token(Token = "0x17002116")]
    InsuranceCompany InsuranceCompany
    {
        [Token(Token = "0x600E517")]
        get;
    }

    [Token(Token = "0x17002117")]
    Trader Medic
    {
        [Token(Token = "0x600E518")]
        get;
    }

    [Token(Token = "0x600E50C")]
    Task<Result<ECaptchaResult>> RequestCaptcha();

    [Token(Token = "0x600E50D")]
    Task<Result<TraderAssortment>> GetTraderAssortment(string traderId);

    [Token(Token = "0x600E50E")]
    Task<Result<SupplyData>> GetSupplyData(string traderId);

    [Token(Token = "0x600E50F")]
    void ConfirmSell(string traderId, TradingItemReference[] items, int price, Callback onFinished);

    [Token(Token = "0x600E510")]
    Task<IResult> SellAllFromSavage(string playerId, string petId);

    [Token(Token = "0x600E511")]
    void BuyCustomizationWear(string offer, IEnumerable<ItemToHandover> items, Callback onFinished);

    [Token(Token = "0x600E512")]
    Task<IResult> ConfirmPurchase(string traderId, string itemId, int count, int schemeId, TradingItemReference[] items);

    [Token(Token = "0x600E519")]
    Trader GetTrader(string traderId);

    [Token(Token = "0x600E51A")]
    void GetOffers(string traderId, string side, Callback<CustomizationOffer[]> onFinished);

    [Token(Token = "0x600E51B")]
    Task<IResult> RepairItemsByTrader(string traderId, RepairItem repairItem);

    [Token(Token = "0x600E51C")]
    void InsureItems(string[] items, string traderId, Callback callback);

    [Token(Token = "0x600E51D")]
    Task<IResult> ArenaManagerItemsTransfer(ArenaEftTransferItem[] items, string traderId, int transferTax);

    [Token(Token = "0x600E51E")]
    void GetInsurancePrice(string[] traderId, string[] itemIds, Callback<Dictionary<string, Dictionary<string, int>>> callback);
}
