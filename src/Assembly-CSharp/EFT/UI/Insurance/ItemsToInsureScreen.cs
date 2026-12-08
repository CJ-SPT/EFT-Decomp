// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Insurance;

[Token(Token = "0x20040A6")]
[UsedImplicitly]
public sealed class ItemsToInsureScreen : UIElement, IAddHandler, IItemRelatedView, IRemoveHandler, IRefreshHandler
{
    [Token(Token = "0x20040A7")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x401508F")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Item, InsuredItem> _003C0_003E__FindOrCreate;
    }

    [Serializable]
    [Token(Token = "0x20040A8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015090")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015091")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__18_0;

        [Token(Token = "0x4015092")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__18_1;

        [Token(Token = "0x6018AB1")]
        [Address(RVA = "0x197F9F0", Offset = "0x197E3F0", VA = "0x18197F9F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB1 token=0x6018AB1 RVA=0x197F9F0");
        }

        [Token(Token = "0x6018AB2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB2 token=0x6018AB2 RVA=0x6C2000");
        }

        [Token(Token = "0x6018AB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShow_003Eb__18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB3 token=0x6018AB3 RVA=0x6C2000");
        }

        [Token(Token = "0x6018AB4")]
        [Address(RVA = "0x197FA90", Offset = "0x197E490", VA = "0x18197FA90")]
        internal bool _003CShow_003Eb__18_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB4 token=0x6018AB4 RVA=0x197FA90");
        }
    }

    [Token(Token = "0x20040A9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x4015093")]
        [FieldOffset(Offset = "0x10")]
        public ItemsToInsureScreen _003C_003E4__this;

        [Token(Token = "0x4015094")]
        [FieldOffset(Offset = "0x18")]
        public List<InsuredItem> allEquipmentItems;

        [Token(Token = "0x4015095")]
        [FieldOffset(Offset = "0x20")]
        public Action<ItemToInsurePanel> _003C_003E9__4;

        [Token(Token = "0x6018AB5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB5 token=0x6018AB5 RVA=0x6C2000");
        }

        [Token(Token = "0x6018AB6")]
        [Address(RVA = "0x197FB40", Offset = "0x197E540", VA = "0x18197FB40")]
        internal void _003CShow_003Eb__2(InsuredItem[] result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB6 token=0x6018AB6 RVA=0x197FB40");
        }

        [Token(Token = "0x6018AB7")]
        [Address(RVA = "0x197FD60", Offset = "0x197E760", VA = "0x18197FD60")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB7 token=0x6018AB7 RVA=0x197FD60");
        }

        [Token(Token = "0x6018AB8")]
        [Address(RVA = "0x197FEC0", Offset = "0x197E8C0", VA = "0x18197FEC0")]
        internal void _003CShow_003Eb__4(ItemToInsurePanel arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB8 token=0x6018AB8 RVA=0x197FEC0");
        }
    }

    [Token(Token = "0x4015082")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<bool> m_OnInsuranceAvailableChanged;

    [Token(Token = "0x4015083")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ComplexStashPanel _itemsPanel;

    [Token(Token = "0x4015084")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ItemToInsurePanel _itemToInsurePanel;

    [Token(Token = "0x4015085")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _itemsToInsureContainer;

    [Token(Token = "0x4015086")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private ScrollRect _scrollRect;

    [Token(Token = "0x4015087")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _itemsToInsureCount;

    [Token(Token = "0x4015088")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private InsurerParametersPanel _insurerParametersPanel;

    [Token(Token = "0x4015089")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _insureAllButton;

    [Token(Token = "0x401508A")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private UpdatableToggle _insureAllToggle;

    [NonSerialized]
    [Token(Token = "0x401508B")]
    [FieldOffset(Offset = "0xB8")]
    public BindableEvent OnTraderChanged;

    [Token(Token = "0x401508C")]
    [FieldOffset(Offset = "0xC0")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x401508D")]
    [FieldOffset(Offset = "0xC8")]
    private InventoryController _controller;

    [Token(Token = "0x401508E")]
    [FieldOffset(Offset = "0xD0")]
    private BindableViewList<InsuredItem, ItemToInsurePanel> _viewList;

    [Token(Token = "0x17003D91")]
    private InsuranceCompany.PriceData OverallPrice
    {
        [Token(Token = "0x6018AA1")]
        [Address(RVA = "0x197DF40", Offset = "0x197C940", VA = "0x18197DF40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA1 token=0x6018AA1 RVA=0x197DF40"); }
    }

    [Token(Token = "0x140004FF")]
    public event Action<bool> OnInsuranceAvailableChanged
    {
        [Token(Token = "0x6018A9F")]
        [Address(RVA = "0x197DD20", Offset = "0x197C720", VA = "0x18197DD20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A9F token=0x6018A9F RVA=0x197DD20"); }
        [Token(Token = "0x6018AA0")]
        [Address(RVA = "0x197DE30", Offset = "0x197C830", VA = "0x18197DE30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA0 token=0x6018AA0 RVA=0x197DE30"); }
    }

    [Token(Token = "0x6018AA2")]
    [Address(RVA = "0x197DF80", Offset = "0x197C980", VA = "0x18197DF80")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA2 token=0x6018AA2 RVA=0x197DF80");
    }

    [Token(Token = "0x6018AA3")]
    [Address(RVA = "0x197E1F0", Offset = "0x197CBF0", VA = "0x18197E1F0")]
    public void Show(
        Profile profile,
        InventoryController controller,
        InventoryEquipment equipment,
        InsuranceCompany insurance,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA3 token=0x6018AA3 RVA=0x197E1F0");
    }

    [Token(Token = "0x6018AA4")]
    [Address(RVA = "0x197EBD0", Offset = "0x197D5D0", VA = "0x18197EBD0")]
    private void CreateItemsToInsureList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA4 token=0x6018AA4 RVA=0x197EBD0");
    }

    [Token(Token = "0x6018AA5")]
    [Address(RVA = "0x197ED60", Offset = "0x197D760", VA = "0x18197ED60", Slot = "19")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA5 token=0x6018AA5 RVA=0x197ED60");
    }

    [Token(Token = "0x6018AA6")]
    [Address(RVA = "0x197ED60", Offset = "0x197D760", VA = "0x18197ED60", Slot = "20")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA6 token=0x6018AA6 RVA=0x197ED60");
    }

    [Token(Token = "0x6018AA7")]
    [Address(RVA = "0x197EDB0", Offset = "0x197D7B0", VA = "0x18197EDB0")]
    private void OnItemUncoveredHandler(InsuredItem obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA7 token=0x6018AA7 RVA=0x197EDB0");
    }

    [Token(Token = "0x6018AA8")]
    [Address(RVA = "0x197EF50", Offset = "0x197D950", VA = "0x18197EF50", Slot = "21")]
    private void EFT_002EIRefreshHandler_002EOnRefreshItem(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA8 token=0x6018AA8 RVA=0x197EF50");
    }

    [Token(Token = "0x6018AA9")]
    [Address(RVA = "0x197EFF0", Offset = "0x197D9F0", VA = "0x18197EFF0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AA9 token=0x6018AA9 RVA=0x197EFF0");
    }

    [Token(Token = "0x6018AAA")]
    [Address(RVA = "0x197F080", Offset = "0x197DA80", VA = "0x18197F080", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AAA token=0x6018AAA RVA=0x197F080");
    }

    [Token(Token = "0x6018AAB")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ItemsToInsureScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AAB token=0x6018AAB RVA=0xBD6320");
    }

    [Token(Token = "0x6018AAC")]
    [Address(RVA = "0x197F2A0", Offset = "0x197DCA0", VA = "0x18197F2A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AAC token=0x6018AAC RVA=0x197F2A0");
    }

    [Token(Token = "0x6018AAD")]
    [Address(RVA = "0x197F720", Offset = "0x197E120", VA = "0x18197F720")]
    [CompilerGenerated]
    private bool _003CAwake_003Eb__17_3(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AAD token=0x6018AAD RVA=0x197F720");
    }

    [Token(Token = "0x6018AAE")]
    [Address(RVA = "0x197F8A0", Offset = "0x197E2A0", VA = "0x18197F8A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AAE token=0x6018AAE RVA=0x197F8A0");
    }

    [Token(Token = "0x6018AAF")]
    [Address(RVA = "0xD31960", Offset = "0xD30360", VA = "0x180D31960")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_2(bool available)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AAF token=0x6018AAF RVA=0xD31960");
    }

    [Token(Token = "0x6018AB0")]
    [Address(RVA = "0x197F8E0", Offset = "0x197E2E0", VA = "0x18197F8E0")]
    [CompilerGenerated]
    private void _003CCreateItemsToInsureList_003Eb__19_0(InsuredItem item, ItemToInsurePanel view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AB0 token=0x6018AB0 RVA=0x197F8E0");
    }
}
