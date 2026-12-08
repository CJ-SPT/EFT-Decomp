// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002606")]
public sealed class CircleOfCultistsPanel : UIElement
{
    [Token(Token = "0x2002607")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400D5A5")]
        [FieldOffset(Offset = "0x10")]
        public ItemSelectionCell selector;

        [Token(Token = "0x400D5A6")]
        [FieldOffset(Offset = "0x18")]
        public CircleOfCultistsPanel _003C_003E4__this;

        [Token(Token = "0x600EEF5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF5 token=0x600EEF5 RVA=0x6C2000");
        }

        [Token(Token = "0x600EEF6")]
        [Address(RVA = "0xD78110", Offset = "0xD76B10", VA = "0x180D78110")]
        internal bool _003CShow_003Eb__0(Item itemToTest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF6 token=0x600EEF6 RVA=0xD78110");
        }

        [Token(Token = "0x600EEF7")]
        [Address(RVA = "0xD78140", Offset = "0xD76B40", VA = "0x180D78140")]
        internal void _003CShow_003Eb__1(Item selectedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF7 token=0x600EEF7 RVA=0xD78140");
        }

        [Token(Token = "0x600EEF8")]
        [Address(RVA = "0xD78170", Offset = "0xD76B70", VA = "0x180D78170")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF8 token=0x600EEF8 RVA=0xD78170");
        }
    }

    [Token(Token = "0x400D59F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Transform _root;

    [Token(Token = "0x400D5A0")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ItemSelectionCell _itemSelectionsTemplate;

    [Token(Token = "0x400D5A1")]
    [FieldOffset(Offset = "0x80")]
    private AreaData _areaData;

    [Token(Token = "0x400D5A2")]
    [FieldOffset(Offset = "0x88")]
    private CircleOfCultistsBehaviour _cultistsBehaviour;

    [Token(Token = "0x400D5A3")]
    [FieldOffset(Offset = "0x90")]
    private ItemSelectionCell[] _selectionCells;

    [Token(Token = "0x400D5A4")]
    [FieldOffset(Offset = "0x98")]
    private readonly Dictionary<ItemSelectionCell, Item> _selectedItems;

    [Token(Token = "0x600EEF1")]
    [Address(RVA = "0xD77200", Offset = "0xD75C00", VA = "0x180D77200")]
    public void Show(InventoryController inventoryController, AreaData areaData, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF1 token=0x600EEF1 RVA=0xD77200");
    }

    [Token(Token = "0x600EEF2")]
    [Address(RVA = "0xD77A80", Offset = "0xD76480", VA = "0x180D77A80")]
    private bool CanSelect(ItemSelectionCell itemView, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF2 token=0x600EEF2 RVA=0xD77A80");
    }

    [Token(Token = "0x600EEF3")]
    [Address(RVA = "0xD77D40", Offset = "0xD76740", VA = "0x180D77D40")]
    private void OnItemSelectionChanged(ItemSelectionCell sender, Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF3 token=0x600EEF3 RVA=0xD77D40");
    }

    [Token(Token = "0x600EEF4")]
    [Address(RVA = "0xD78040", Offset = "0xD76A40", VA = "0x180D78040")]
    public CircleOfCultistsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEF4 token=0x600EEF4 RVA=0xD78040");
    }
}
