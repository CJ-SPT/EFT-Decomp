// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UI;
using UnityEngine;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F18")]
public class TemplatedGridsView : ContainedGridsView
{
    [Token(Token = "0x2003F19")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x40146BA")]
        [FieldOffset(Offset = "0x10")]
        public GridView view;

        [Token(Token = "0x40146BB")]
        [FieldOffset(Offset = "0x18")]
        public LocalizedFilterButton button;

        [Token(Token = "0x40146BC")]
        [FieldOffset(Offset = "0x20")]
        public TemplatedGridsView _003C_003E4__this;

        [Token(Token = "0x6018138")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018138 token=0x6018138 RVA=0x6C2000");
        }

        [Token(Token = "0x6018139")]
        [Address(RVA = "0x1883040", Offset = "0x1881A40", VA = "0x181883040")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018139 token=0x6018139 RVA=0x1883040");
        }
    }

    [Token(Token = "0x2003F1A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_1
    {
        [Token(Token = "0x40146BD")]
        [FieldOffset(Offset = "0x10")]
        public SlotView view;

        [Token(Token = "0x40146BE")]
        [FieldOffset(Offset = "0x18")]
        public LocalizedFilterButton button;

        [Token(Token = "0x40146BF")]
        [FieldOffset(Offset = "0x20")]
        public TemplatedGridsView _003C_003E4__this;

        [Token(Token = "0x601813A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601813A token=0x601813A RVA=0x6C2000");
        }

        [Token(Token = "0x601813B")]
        [Address(RVA = "0x18830A0", Offset = "0x1881AA0", VA = "0x1818830A0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601813B token=0x601813B RVA=0x18830A0");
        }
    }

    [Token(Token = "0x40146B1")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GridView[] _presetGridViews;

    [Token(Token = "0x40146B2")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SlotView[] _presetSlotViews;

    [Token(Token = "0x40146B3")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Dictionary<GridView, LocalizedFilterButton> _gridButtons;

    [Token(Token = "0x40146B4")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Dictionary<SlotView, LocalizedFilterButton> _slotButtons;

    [Token(Token = "0x40146B5")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private LocalizedFilterButton _generalSortButton;

    [Token(Token = "0x40146B6")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    public Transform SwitchZoneTabsPosition;

    [Token(Token = "0x40146B7")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    public TMP_Text MaxItemsText;

    [Token(Token = "0x40146B8")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action<IContainer, string> m_OnItemFilter;

    [Token(Token = "0x40146B9")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<string> m_OnAllItemFilter;

    [Token(Token = "0x140004E1")]
    public event Action<IContainer, string> OnItemFilter
    {
        [Token(Token = "0x6018131")]
        [Address(RVA = "0x1881FC0", Offset = "0x18809C0", VA = "0x181881FC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018131 token=0x6018131 RVA=0x1881FC0"); }
        [Token(Token = "0x6018132")]
        [Address(RVA = "0x18820E0", Offset = "0x1880AE0", VA = "0x1818820E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018132 token=0x6018132 RVA=0x18820E0"); }
    }

    [Token(Token = "0x140004E2")]
    public event Action<string> OnAllItemFilter
    {
        [Token(Token = "0x6018133")]
        [Address(RVA = "0x1882200", Offset = "0x1880C00", VA = "0x181882200")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018133 token=0x6018133 RVA=0x1882200"); }
        [Token(Token = "0x6018134")]
        [Address(RVA = "0x1882320", Offset = "0x1880D20", VA = "0x181882320")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018134 token=0x6018134 RVA=0x1882320"); }
    }

    [Token(Token = "0x6018135")]
    [Address(RVA = "0x1882440", Offset = "0x1880E40", VA = "0x181882440", Slot = "19")]
    public override void Show(
        CompoundItem compoundItem,
        ItemContext itemContext,
        ItemController itemController,
        FilterPanel filterPanel,
        ItemUiContext itemUiContext,
        bool magnify = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018135 token=0x6018135 RVA=0x1882440");
    }

    [Token(Token = "0x6018136")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TemplatedGridsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018136 token=0x6018136 RVA=0xBD6320");
    }

    [Token(Token = "0x6018137")]
    [Address(RVA = "0x1882FF0", Offset = "0x18819F0", VA = "0x181882FF0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018137 token=0x6018137 RVA=0x1882FF0");
    }
}
