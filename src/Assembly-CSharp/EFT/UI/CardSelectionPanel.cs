// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003989")]
public sealed class CardSelectionPanel : UIElement
{
    [Token(Token = "0x4012886")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _selectedItemIcon;

    [Token(Token = "0x4012887")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Sprite _emptyIcon;

    [Token(Token = "0x4012888")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _noCardTooltip;

    [Token(Token = "0x4012889")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Button _dropdownButton;

    [Token(Token = "0x401288A")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _closeButtonIcon;

    [Token(Token = "0x401288B")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Sprite _openButtonIcon;

    [Token(Token = "0x401288C")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x401288D")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private KeyCardItem _cardItemPrefab;

    [Token(Token = "0x401288E")]
    [FieldOffset(Offset = "0xB0")]
    private Item _currentCard;

    [Token(Token = "0x401288F")]
    [FieldOffset(Offset = "0xB8")]
    private Action<Item> _cardSelected;

    [Token(Token = "0x4012890")]
    [FieldOffset(Offset = "0xC0")]
    private bool _menuOpen;

    [Token(Token = "0x4012891")]
    [FieldOffset(Offset = "0xC8")]
    private ItemIcon _realItemIcon;

    [Token(Token = "0x6015FE9")]
    [Address(RVA = "0x15C0880", Offset = "0x15BF280", VA = "0x1815C0880")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FE9 token=0x6015FE9 RVA=0x15C0880");
    }

    [Token(Token = "0x6015FEA")]
    [Address(RVA = "0x15C0930", Offset = "0x15BF330", VA = "0x1815C0930")]
    public void Show(Item currentSelectedCard, Item[] availableCards, Action<Item> cardSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FEA token=0x6015FEA RVA=0x15C0930");
    }

    [Token(Token = "0x6015FEB")]
    [Address(RVA = "0x15C0BC0", Offset = "0x15BF5C0", VA = "0x1815C0BC0")]
    private void OnCardSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FEB token=0x6015FEB RVA=0x15C0BC0");
    }

    [Token(Token = "0x6015FEC")]
    [Address(RVA = "0x15C0C70", Offset = "0x15BF670", VA = "0x1815C0C70")]
    private void SetItemIcon(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FEC token=0x6015FEC RVA=0x15C0C70");
    }

    [Token(Token = "0x6015FED")]
    [Address(RVA = "0x15C0E10", Offset = "0x15BF810", VA = "0x1815C0E10")]
    private void IconChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FED token=0x6015FED RVA=0x15C0E10");
    }

    [Token(Token = "0x6015FEE")]
    [Address(RVA = "0x15C1200", Offset = "0x15BFC00", VA = "0x1815C1200")]
    private void ScaleImage(Vector2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FEE token=0x6015FEE RVA=0x15C1200");
    }

    [Token(Token = "0x6015FEF")]
    [Address(RVA = "0x15C13A0", Offset = "0x15BFDA0", VA = "0x1815C13A0")]
    private void DropdownButtonClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FEF token=0x6015FEF RVA=0x15C13A0");
    }

    [Token(Token = "0x6015FF0")]
    [Address(RVA = "0x15C13C0", Offset = "0x15BFDC0", VA = "0x1815C13C0")]
    private void SetDropdownOpenStatus(bool isOpen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF0 token=0x6015FF0 RVA=0x15C13C0");
    }

    [Token(Token = "0x6015FF1")]
    [Address(RVA = "0x15C1440", Offset = "0x15BFE40", VA = "0x1815C1440")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF1 token=0x6015FF1 RVA=0x15C1440");
    }

    [Token(Token = "0x6015FF2")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public CardSelectionPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF2 token=0x6015FF2 RVA=0xBD6320");
    }

    [Token(Token = "0x6015FF3")]
    [Address(RVA = "0x15C1450", Offset = "0x15BFE50", VA = "0x1815C1450")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_0(Item item, KeyCardItem view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF3 token=0x6015FF3 RVA=0x15C1450");
    }
}
