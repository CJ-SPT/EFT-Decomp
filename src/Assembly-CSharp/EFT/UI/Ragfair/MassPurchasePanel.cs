// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004058")]
public sealed class MassPurchasePanel : UIElement
{
    [Serializable]
    [Token(Token = "0x2004059")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014E79")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014E7A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<Offer, int>, IExchangeable> _003C_003E9__8_1;

        [Token(Token = "0x4014E7B")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<Offer, int>, int> _003C_003E9__8_2;

        [Token(Token = "0x60188B2")]
        [Address(RVA = "0x194CC50", Offset = "0x194B650", VA = "0x18194CC50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188B2 token=0x60188B2 RVA=0x194CC50");
        }

        [Token(Token = "0x60188B3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188B3 token=0x60188B3 RVA=0x6C2000");
        }

        [Token(Token = "0x60188B4")]
        [Address(RVA = "0x194CCF0", Offset = "0x194B6F0", VA = "0x18194CCF0")]
        internal IExchangeable _003CAwake_003Eb__8_1(KeyValuePair<Offer, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188B4 token=0x60188B4 RVA=0x194CCF0");
        }

        [Token(Token = "0x60188B5")]
        [Address(RVA = "0x194CD30", Offset = "0x194B730", VA = "0x18194CD30")]
        internal int _003CAwake_003Eb__8_2(KeyValuePair<Offer, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188B5 token=0x60188B5 RVA=0x194CD30");
        }
    }

    [Token(Token = "0x4014E71")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DefaultUIButton _purchaseButtonSpawner;

    [Token(Token = "0x4014E72")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _totalPriceLabel;

    [Token(Token = "0x4014E73")]
    [FieldOffset(Offset = "0x80")]
    private Dictionary<string, int> _includedItems;

    [Token(Token = "0x4014E74")]
    [FieldOffset(Offset = "0x88")]
    private Dictionary<string, int> _itemsCache;

    [Token(Token = "0x4014E75")]
    [FieldOffset(Offset = "0x90")]
    private Dictionary<Offer, int> _pickedItems;

    [Token(Token = "0x4014E76")]
    [FieldOffset(Offset = "0x98")]
    private RagFair _ragfair;

    [Token(Token = "0x4014E77")]
    [FieldOffset(Offset = "0xA0")]
    private Action<bool, Dictionary<IExchangeable, int>> _onPurchaseButtonClicked;

    [Token(Token = "0x4014E78")]
    [FieldOffset(Offset = "0xA8")]
    private HashSet<Offer> _selectedOffers;

    [Token(Token = "0x60188A3")]
    [Address(RVA = "0x194ACA0", Offset = "0x19496A0", VA = "0x18194ACA0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A3 token=0x60188A3 RVA=0x194ACA0");
    }

    [Token(Token = "0x60188A4")]
    [Address(RVA = "0x194AD50", Offset = "0x1949750", VA = "0x18194AD50")]
    private void PickOffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A4 token=0x60188A4 RVA=0x194AD50");
    }

    [Token(Token = "0x60188A5")]
    [Address(RVA = "0x194B4E0", Offset = "0x1949EE0", VA = "0x18194B4E0")]
    public void Show(
        Dictionary<string, int> includedItems,
        RagFair ragfair,
        Action<bool, Dictionary<IExchangeable, int>> onPurchaseButtonClicked
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A5 token=0x60188A5 RVA=0x194B4E0");
    }

    [Token(Token = "0x60188A6")]
    [Address(RVA = "0x194BA30", Offset = "0x194A430", VA = "0x18194BA30")]
    private void OnFilteredOffersChangedHandler(EViewListType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A6 token=0x60188A6 RVA=0x194BA30");
    }

    [Token(Token = "0x60188A7")]
    [Address(RVA = "0x194BC50", Offset = "0x194A650", VA = "0x18194BC50")]
    private void OnOfferSelectedHandler(Offer offer, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A7 token=0x60188A7 RVA=0x194BC50");
    }

    [Token(Token = "0x60188A8")]
    [Address(RVA = "0x194BD00", Offset = "0x194A700", VA = "0x18194BD00")]
    private void OnSelectedOffersClearedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A8 token=0x60188A8 RVA=0x194BD00");
    }

    [Token(Token = "0x60188A9")]
    [Address(RVA = "0x194BE20", Offset = "0x194A820", VA = "0x18194BE20")]
    private void UpdateOffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188A9 token=0x60188A9 RVA=0x194BE20");
    }

    [Token(Token = "0x60188AA")]
    [Address(RVA = "0x194C140", Offset = "0x194AB40", VA = "0x18194C140")]
    private bool IsAnyOfferAvailable(IEnumerable<Offer> offers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188AA token=0x60188AA RVA=0x194C140");
    }

    [Token(Token = "0x60188AB")]
    [Address(RVA = "0x194C2C0", Offset = "0x194ACC0", VA = "0x18194C2C0")]
    private bool IsOfferAvailable(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188AB token=0x60188AB RVA=0x194C2C0");
    }

    [Token(Token = "0x60188AC")]
    [Address(RVA = "0x194C490", Offset = "0x194AE90", VA = "0x18194C490", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188AC token=0x60188AC RVA=0x194C490");
    }

    [Token(Token = "0x60188AD")]
    [Address(RVA = "0x194C5D0", Offset = "0x194AFD0", VA = "0x18194C5D0")]
    public MassPurchasePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188AD token=0x60188AD RVA=0x194C5D0");
    }

    [Token(Token = "0x60188AE")]
    [Address(RVA = "0x194C750", Offset = "0x194B150", VA = "0x18194C750")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188AE token=0x60188AE RVA=0x194C750");
    }

    [Token(Token = "0x60188AF")]
    [Address(RVA = "0x194CA20", Offset = "0x194B420", VA = "0x18194CA20")]
    [CompilerGenerated]
    private void _003CShow_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188AF token=0x60188AF RVA=0x194CA20");
    }

    [Token(Token = "0x60188B0")]
    [Address(RVA = "0x194CB80", Offset = "0x194B580", VA = "0x18194CB80")]
    [CompilerGenerated]
    private void _003CShow_003Eb__10_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188B0 token=0x60188B0 RVA=0x194CB80");
    }

    [Token(Token = "0x60188B1")]
    [Address(RVA = "0x194CC20", Offset = "0x194B620", VA = "0x18194CC20")]
    [CompilerGenerated]
    private bool _003COnFilteredOffersChangedHandler_003Eb__11_0(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060188B1 token=0x60188B1 RVA=0x194CC20");
    }
}
