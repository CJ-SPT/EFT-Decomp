// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Insurance;

[Token(Token = "0x20040A3")]
public sealed class ItemToInsurePanel : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Token(Token = "0x20040A4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x401507E")]
        [FieldOffset(Offset = "0x10")]
        public ItemToInsurePanel _003C_003E4__this;

        [Token(Token = "0x401507F")]
        [FieldOffset(Offset = "0x18")]
        public ItemToInsurePanel panelTemplate;

        [Token(Token = "0x4015080")]
        [FieldOffset(Offset = "0x20")]
        public ItemsToInsureScreen insureScreen;

        [Token(Token = "0x6018A9B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A9B token=0x6018A9B RVA=0x6C2000");
        }

        [Token(Token = "0x6018A9C")]
        [Address(RVA = "0x197DAA0", Offset = "0x197C4A0", VA = "0x18197DAA0")]
        internal void _003CShow_003Eb__0(InsuredItem child, ItemToInsurePanel view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A9C token=0x6018A9C RVA=0x197DAA0");
        }
    }

    [Token(Token = "0x20040A5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x4015081")]
        [FieldOffset(Offset = "0x10")]
        public InsurePrices selectedInsurer;

        [Token(Token = "0x6018A9D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A9D token=0x6018A9D RVA=0x6C2000");
        }

        [Token(Token = "0x6018A9E")]
        [Address(RVA = "0x197DCB0", Offset = "0x197C6B0", VA = "0x18197DCB0")]
        internal int _003CUpdatePrice_003Eb__0(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A9E token=0x6018A9E RVA=0x197DCB0");
        }
    }

    [Token(Token = "0x401506E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _itemNameLabel;

    [Token(Token = "0x401506F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _itemPriceLabel;

    [Token(Token = "0x4015070")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4015071")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x4015072")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _selectedColor;

    [Token(Token = "0x4015073")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TradeItemType _itemType;

    [Token(Token = "0x4015074")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _childItemSpace;

    [Token(Token = "0x4015075")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4015076")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _itemsToInsureCount;

    [Token(Token = "0x4015077")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private InsurerParametersPanel _insurerParametersPanel;

    [Token(Token = "0x4015078")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private RectTransform _childContainer;

    [Token(Token = "0x4015079")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private SwitchableParamsButton _dropdownButton;

    [Token(Token = "0x401507A")]
    [FieldOffset(Offset = "0xE0")]
    private BindableViewList<InsuredItem, ItemToInsurePanel> _viewList;

    [Token(Token = "0x401507B")]
    [FieldOffset(Offset = "0xE8")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x401507C")]
    [FieldOffset(Offset = "0xF0")]
    private bool _expandedList;

    [Token(Token = "0x401507D")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private InsuredItem InsuredItem__BackingField;

    [Token(Token = "0x17003D8F")]
    private InsuredItem InsuredItem
    {
        [Token(Token = "0x6018A88")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018A88 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InsuredItem__BackingField;
        }
        [Token(Token = "0x6018A89")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A89 token=0x6018A89 RVA=0x722FB0"); }
    }

    [Token(Token = "0x17003D90")]
    private InsuranceCompany.PriceData OverallPrice
    {
        [Token(Token = "0x6018A8A")]
        [Address(RVA = "0x197C430", Offset = "0x197AE30", VA = "0x18197C430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A8A token=0x6018A8A RVA=0x197C430"); }
    }

    [Token(Token = "0x6018A8B")]
    [Address(RVA = "0x197C470", Offset = "0x197AE70", VA = "0x18197C470")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A8B token=0x6018A8B RVA=0x197C470");
    }

    [Token(Token = "0x6018A8C")]
    [Address(RVA = "0x197C520", Offset = "0x197AF20", VA = "0x18197C520")]
    public void Show(
        InsuredItem insuredItem,
        EItemType itemType,
        InsuranceCompany insurance,
        ItemToInsurePanel panelTemplate,
        ItemsToInsureScreen insureScreen
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A8C token=0x6018A8C RVA=0x197C520");
    }

    [Token(Token = "0x6018A8D")]
    [Address(RVA = "0x197CAE0", Offset = "0x197B4E0", VA = "0x18197CAE0")]
    private void OnTraderChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A8D token=0x6018A8D RVA=0x197CAE0");
    }

    [Token(Token = "0x6018A8E")]
    [Address(RVA = "0x197CB90", Offset = "0x197B590", VA = "0x18197CB90")]
    private void SetChildContainerStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A8E token=0x6018A8E RVA=0x197CB90");
    }

    [Token(Token = "0x6018A8F")]
    [Address(RVA = "0x197CC00", Offset = "0x197B600", VA = "0x18197CC00")]
    private void SetCountParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A8F token=0x6018A8F RVA=0x197CC00");
    }

    [Token(Token = "0x6018A90")]
    [Address(RVA = "0x197CDA0", Offset = "0x197B7A0", VA = "0x18197CDA0")]
    public void UpdateInsuranceItemsPrices(IEnumerable<InsuredItem> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A90 token=0x6018A90 RVA=0x197CDA0");
    }

    [Token(Token = "0x6018A91")]
    [Address(RVA = "0x197CE80", Offset = "0x197B880", VA = "0x18197CE80")]
    public void SetAsChild(ItemToInsurePanel child, int parentsLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A91 token=0x6018A91 RVA=0x197CE80");
    }

    [Token(Token = "0x6018A92")]
    [Address(RVA = "0x197D260", Offset = "0x197BC60", VA = "0x18197D260")]
    private void UpdatePrice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A92 token=0x6018A92 RVA=0x197D260");
    }

    [Token(Token = "0x6018A93")]
    [Address(RVA = "0x197D470", Offset = "0x197BE70", VA = "0x18197D470")]
    private void UpdatePrice(int price, int childPrice)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A93 token=0x6018A93 RVA=0x197D470");
    }

    [Token(Token = "0x6018A94")]
    [Address(RVA = "0x197D760", Offset = "0x197C160", VA = "0x18197D760", Slot = "19")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A94 token=0x6018A94 RVA=0x197D760");
    }

    [Token(Token = "0x6018A95")]
    [Address(RVA = "0x197D7B0", Offset = "0x197C1B0", VA = "0x18197D7B0", Slot = "20")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A95 token=0x6018A95 RVA=0x197D7B0");
    }

    [Token(Token = "0x6018A96")]
    [Address(RVA = "0x197D800", Offset = "0x197C200", VA = "0x18197D800", Slot = "21")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A96 token=0x6018A96 RVA=0x197D800");
    }

    [Token(Token = "0x6018A97")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ItemToInsurePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A97 token=0x6018A97 RVA=0xBD6320");
    }

    [Token(Token = "0x6018A98")]
    [Address(RVA = "0x197D850", Offset = "0x197C250", VA = "0x18197D850")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__21_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A98 token=0x6018A98 RVA=0x197D850");
    }

    [Token(Token = "0x6018A99")]
    [Address(RVA = "0x197D8B0", Offset = "0x197C2B0", VA = "0x18197D8B0")]
    [CompilerGenerated]
    private void _003COnTraderChangedHandler_003Eb__23_0(ItemToInsurePanel arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A99 token=0x6018A99 RVA=0x197D8B0");
    }

    [Token(Token = "0x6018A9A")]
    [Address(RVA = "0x197D8F0", Offset = "0x197C2F0", VA = "0x18197D8F0")]
    [CompilerGenerated]
    private void _003CUpdateInsuranceItemsPrices_003Eb__26_0(InsuredItem[] insuredItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A9A token=0x6018A9A RVA=0x197D8F0");
    }
}
