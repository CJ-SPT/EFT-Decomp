// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.ProfileEditor.UI;

[Token(Token = "0x2002493")]
public sealed class EquipmentItemPanel : UIElement
{
    [Token(Token = "0x2002494")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400CF0B")]
        [FieldOffset(Offset = "0x10")]
        public EquipmentItemPanel _003C_003E4__this;

        [Token(Token = "0x400CF0C")]
        [FieldOffset(Offset = "0x18")]
        public string profileName;

        [Token(Token = "0x400CF0D")]
        [FieldOffset(Offset = "0x20")]
        public Item[] items;

        [Token(Token = "0x400CF0E")]
        [FieldOffset(Offset = "0x28")]
        public Action<Item> onItemSelected;

        [Token(Token = "0x600E6B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6B4 token=0x600E6B4 RVA=0x6C2000");
        }

        [Token(Token = "0x600E6B5")]
        [Address(RVA = "0xCD8870", Offset = "0xCD7270", VA = "0x180CD8870")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6B5 token=0x600E6B5 RVA=0xCD8870");
        }
    }

    [Token(Token = "0x400CF06")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _caption;

    [Token(Token = "0x400CF07")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x400CF08")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _buttonLabel;

    [Token(Token = "0x400CF09")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SimpleEquipmentItemSelector _selector;

    [Token(Token = "0x400CF0A")]
    [FieldOffset(Offset = "0x90")]
    private Item _equipped;

    [Token(Token = "0x600E6B0")]
    [Address(RVA = "0xCD8220", Offset = "0xCD6C20", VA = "0x180CD8220")]
    private static string GetLabel(Item x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6B0 token=0x600E6B0 RVA=0xCD8220");
    }

    [Token(Token = "0x600E6B1")]
    [Address(RVA = "0xCD82F0", Offset = "0xCD6CF0", VA = "0x180CD82F0")]
    public void Show(string profileName, Item equipped, Item[] items, Action<Item> onItemSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6B1 token=0x600E6B1 RVA=0xCD82F0");
    }

    [Token(Token = "0x600E6B2")]
    [Address(RVA = "0xCD86F0", Offset = "0xCD70F0", VA = "0x180CD86F0")]
    public void Equip(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6B2 token=0x600E6B2 RVA=0xCD86F0");
    }

    [Token(Token = "0x600E6B3")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public EquipmentItemPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6B3 token=0x600E6B3 RVA=0xBD6320");
    }
}
