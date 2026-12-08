// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B64")]
public class BarterSchemePanel : UIElement
{
    [Token(Token = "0x401328B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DefaultUIButton _autoButton;

    [Token(Token = "0x401328C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProInputField _quantity;

    [Token(Token = "0x401328D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _purchaseCaption;

    [Token(Token = "0x401328E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ItemOnGrid _itemOnDisplay;

    [Token(Token = "0x401328F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _validSchemeWarning;

    [Token(Token = "0x4013290")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _buyRestrictionLabel;

    [Token(Token = "0x4013291")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _buyRestrictionWarning;

    [Token(Token = "0x4013292")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TradingRequisitePanel _requisiteTemplate;

    [Token(Token = "0x4013293")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Transform _requisitesContainer;

    [Token(Token = "0x4013294")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private ScrollRect _mainPart;

    [Token(Token = "0x4013295")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _noItemsSelectedPanel;

    [Token(Token = "0x4013296")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4013297")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private UpdatableToggle _autoFillRequirements;

    [Token(Token = "0x4013298")]
    [FieldOffset(Offset = "0xD8")]
    private UpdatableToggle _autoButtonToggle;

    [Token(Token = "0x4013299")]
    [FieldOffset(Offset = "0xE0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x401329A")]
    [FieldOffset(Offset = "0xE8")]
    private ViewList<Requisite, TradingRequisitePanel> _requisites;

    [Token(Token = "0x401329B")]
    [FieldOffset(Offset = "0xF0")]
    private Assortment _traderAssortment;

    [Token(Token = "0x401329C")]
    [FieldOffset(Offset = "0xF8")]
    private Grid _userStashGrid;

    [Token(Token = "0x401329D")]
    [FieldOffset(Offset = "0x100")]
    private AutoExchange _autoExchange;

    [Token(Token = "0x401329E")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Action m_OnAutoFillChanged;

    [Token(Token = "0x170039C4")]
    [CanBeNull]
    private Item SelectedItem
    {
        [Token(Token = "0x601695F")]
        [Address(RVA = "0x168FA70", Offset = "0x168E470", VA = "0x18168FA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601695F token=0x601695F RVA=0x168FA70"); }
    }

    [Token(Token = "0x170039C5")]
    private bool ShowBuyRestriction
    {
        [Token(Token = "0x6016960")]
        [Address(RVA = "0x168FAA0", Offset = "0x168E4A0", VA = "0x18168FAA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016960 token=0x6016960 RVA=0x168FAA0"); }
    }

    [Token(Token = "0x170039C6")]
    private int BuyRestrictionQuantity
    {
        [Token(Token = "0x6016961")]
        [Address(RVA = "0x168FB10", Offset = "0x168E510", VA = "0x18168FB10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016961 token=0x6016961 RVA=0x168FB10"); }
    }

    [Token(Token = "0x170039C7")]
    private int InputQuantity
    {
        [Token(Token = "0x6016962")]
        [Address(RVA = "0x168FB70", Offset = "0x168E570", VA = "0x18168FB70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016962 token=0x6016962 RVA=0x168FB70"); }
    }

    [Token(Token = "0x170039C8")]
    public bool AutoFillEnabled
    {
        [Token(Token = "0x6016963")]
        [Address(RVA = "0x14B4FA0", Offset = "0x14B39A0", VA = "0x1814B4FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016963 token=0x6016963 RVA=0x14B4FA0"); }
    }

    [Token(Token = "0x14000487")]
    public event Action OnAutoFillChanged
    {
        [Token(Token = "0x6016964")]
        [Address(RVA = "0x168FC60", Offset = "0x168E660", VA = "0x18168FC60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016964 token=0x6016964 RVA=0x168FC60"); }
        [Token(Token = "0x6016965")]
        [Address(RVA = "0x168FD60", Offset = "0x168E760", VA = "0x18168FD60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016965 token=0x6016965 RVA=0x168FD60"); }
    }

    [Token(Token = "0x6016966")]
    [Address(RVA = "0x168FE60", Offset = "0x168E860", VA = "0x18168FE60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016966 token=0x6016966 RVA=0x168FE60");
    }

    [Token(Token = "0x6016967")]
    [Address(RVA = "0x16900A0", Offset = "0x168EAA0", VA = "0x1816900A0")]
    public void Show(Assortment traderAssortment, InventoryController inventoryController, Grid userStashGrid, AutoExchange autoExchange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016967 token=0x6016967 RVA=0x16900A0");
    }

    [Token(Token = "0x6016968")]
    [Address(RVA = "0x1690760", Offset = "0x168F160", VA = "0x181690760")]
    private void UpdateValidDealWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016968 token=0x6016968 RVA=0x1690760");
    }

    [Token(Token = "0x6016969")]
    [Address(RVA = "0x16907F0", Offset = "0x168F1F0", VA = "0x1816907F0")]
    private void SelectedItemChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016969 token=0x6016969 RVA=0x16907F0");
    }

    [Token(Token = "0x601696A")]
    [Address(RVA = "0x1690DF0", Offset = "0x168F7F0", VA = "0x181690DF0")]
    private void ItemExaminedHandler(ExamineItemEventArgs examineArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601696A token=0x601696A RVA=0x1690DF0");
    }

    [Token(Token = "0x601696B")]
    [Address(RVA = "0x1690EA0", Offset = "0x168F8A0", VA = "0x181690EA0")]
    private void ItemEventHandler(EventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601696B token=0x601696B RVA=0x1690EA0");
    }

    [Token(Token = "0x601696C")]
    [Address(RVA = "0x1690F40", Offset = "0x168F940", VA = "0x181690F40")]
    private void UpdateDisplayedItem(Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601696C token=0x601696C RVA=0x1690F40");
    }

    [Token(Token = "0x601696D")]
    [Address(RVA = "0x16911A0", Offset = "0x168FBA0", VA = "0x1816911A0")]
    private void SetBuyRestrictionStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601696D token=0x601696D RVA=0x16911A0");
    }

    [Token(Token = "0x601696E")]
    [Address(RVA = "0x16913F0", Offset = "0x168FDF0", VA = "0x1816913F0")]
    private void SetAutoButtonState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601696E token=0x601696E RVA=0x16913F0");
    }

    [Token(Token = "0x601696F")]
    [Address(RVA = "0x1691510", Offset = "0x168FF10", VA = "0x181691510")]
    private void AutoFill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601696F token=0x601696F RVA=0x1691510");
    }

    [Token(Token = "0x6016970")]
    [Address(RVA = "0x1691920", Offset = "0x1690320", VA = "0x181691920", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016970 token=0x6016970 RVA=0x1691920");
    }

    [Token(Token = "0x6016971")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BarterSchemePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016971 token=0x6016971 RVA=0xBD6320");
    }

    [Token(Token = "0x6016972")]
    [Address(RVA = "0x1691A20", Offset = "0x1690420", VA = "0x181691A20")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__32_0(string x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016972 token=0x6016972 RVA=0x1691A20");
    }

    [Token(Token = "0x6016973")]
    [Address(RVA = "0x1691A60", Offset = "0x1690460", VA = "0x181691A60")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__32_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016973 token=0x6016973 RVA=0x1691A60");
    }

    [Token(Token = "0x6016974")]
    [Address(RVA = "0x1691AF0", Offset = "0x16904F0", VA = "0x181691AF0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__32_2(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016974 token=0x6016974 RVA=0x1691AF0");
    }

    [Token(Token = "0x6016975")]
    [Address(RVA = "0x1691B80", Offset = "0x1690580", VA = "0x181691B80")]
    [CompilerGenerated]
    private void _003CShow_003Eb__33_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016975 token=0x6016975 RVA=0x1691B80");
    }

    [Token(Token = "0x6016976")]
    [Address(RVA = "0x1691D20", Offset = "0x1690720", VA = "0x181691D20")]
    [CompilerGenerated]
    private void _003CShow_003Eb__33_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016976 token=0x6016976 RVA=0x1691D20");
    }

    [Token(Token = "0x6016977")]
    [Address(RVA = "0x1691E30", Offset = "0x1690830", VA = "0x181691E30")]
    [CompilerGenerated]
    private void _003CShow_003Eb__33_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016977 token=0x6016977 RVA=0x1691E30");
    }

    [Token(Token = "0x6016978")]
    [Address(RVA = "0x1691F50", Offset = "0x1690950", VA = "0x181691F50")]
    [CompilerGenerated]
    private void _003CSelectedItemChangedHandler_003Eb__35_0(Requisite anItem, TradingRequisitePanel view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016978 token=0x6016978 RVA=0x1691F50");
    }
}
