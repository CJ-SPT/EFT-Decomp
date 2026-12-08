// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B07")]
public sealed class DropdownItemSelector : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x2003B08")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40130E2")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x60167E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E1 token=0x60167E1 RVA=0x6C2000");
        }

        [Token(Token = "0x60167E2")]
        [Address(RVA = "0x166DB50", Offset = "0x166C550", VA = "0x18166DB50")]
        internal bool _003CSelectItem_003Eb__0(ItemView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E2 token=0x60167E2 RVA=0x166DB50");
        }
    }

    [Token(Token = "0x2003B09")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x40130E3")]
        [FieldOffset(Offset = "0x10")]
        public ItemView itemView;

        [Token(Token = "0x60167E3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E3 token=0x60167E3 RVA=0x6C2000");
        }

        [Token(Token = "0x60167E4")]
        [Address(RVA = "0x89FA60", Offset = "0x89E460", VA = "0x18089FA60")]
        internal void _003CCreateDropdownItemView_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E4 token=0x60167E4 RVA=0x89FA60");
        }
    }

    [Token(Token = "0x40130DB")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _container;

    [Token(Token = "0x40130DC")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _containerForFirstMap;

    [Token(Token = "0x40130DD")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Toggle _toggle;

    [Token(Token = "0x40130DE")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ScrollRect _scrollRect;

    [Token(Token = "0x40130DF")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Scrollbar _scrollbar;

    [Token(Token = "0x40130E0")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<ItemView> _itemsCollection;

    [Token(Token = "0x40130E1")]
    [FieldOffset(Offset = "0xA0")]
    private ItemView _selectedItem;

    [Token(Token = "0x60167D5")]
    [Address(RVA = "0x166C330", Offset = "0x166AD30", VA = "0x18166C330")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167D5 token=0x60167D5 RVA=0x166C330");
    }

    [Token(Token = "0x60167D6")]
    [Address(RVA = "0x166C3F0", Offset = "0x166ADF0", VA = "0x18166C3F0")]
    public void Init(IEnumerable<Item> items, InventoryController inventoryController, SelectableItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167D6 token=0x60167D6 RVA=0x166C3F0");
    }

    [Token(Token = "0x60167D7")]
    [Address(RVA = "0x166C7C0", Offset = "0x166B1C0", VA = "0x18166C7C0")]
    private ItemView CreateDropdownItemView(
        SelectableItemContext sourceContext,
        Item item,
        ItemController itemController,
        Transform container
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167D7 token=0x60167D7 RVA=0x166C7C0");
    }

    [Token(Token = "0x60167D8")]
    [Address(RVA = "0x166CBF0", Offset = "0x166B5F0", VA = "0x18166CBF0")]
    public void SelectItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167D8 token=0x60167D8 RVA=0x166CBF0");
    }

    [Token(Token = "0x60167D9")]
    [Address(RVA = "0x166D1A0", Offset = "0x166BBA0", VA = "0x18166D1A0")]
    private void OnShowMenuButton(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167D9 token=0x60167D9 RVA=0x166D1A0");
    }

    [Token(Token = "0x60167DA")]
    [Address(RVA = "0x166D1C0", Offset = "0x166BBC0", VA = "0x18166D1C0")]
    private void ShowMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167DA token=0x60167DA RVA=0x166D1C0");
    }

    [Token(Token = "0x60167DB")]
    [Address(RVA = "0x166D4B0", Offset = "0x166BEB0", VA = "0x18166D4B0")]
    private void HideMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167DB token=0x60167DB RVA=0x166D4B0");
    }

    [Token(Token = "0x60167DC")]
    [Address(RVA = "0x166D7A0", Offset = "0x166C1A0", VA = "0x18166D7A0", Slot = "19")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167DC token=0x60167DC RVA=0x166D7A0");
    }

    [Token(Token = "0x60167DD")]
    [Address(RVA = "0x166D820", Offset = "0x166C220", VA = "0x18166D820", Slot = "20")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167DD token=0x60167DD RVA=0x166D820");
    }

    [Token(Token = "0x60167DE")]
    [Address(RVA = "0x166D860", Offset = "0x166C260", VA = "0x18166D860")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167DE token=0x60167DE RVA=0x166D860");
    }

    [Token(Token = "0x60167DF")]
    [Address(RVA = "0x166DA30", Offset = "0x166C430", VA = "0x18166DA30", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167DF token=0x60167DF RVA=0x166DA30");
    }

    [Token(Token = "0x60167E0")]
    [Address(RVA = "0x166DA80", Offset = "0x166C480", VA = "0x18166DA80")]
    public DropdownItemSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E0 token=0x60167E0 RVA=0x166DA80");
    }
}
