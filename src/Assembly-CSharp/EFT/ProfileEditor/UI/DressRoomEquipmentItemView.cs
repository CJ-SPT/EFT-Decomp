// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.ProfileEditor.UI;

[Token(Token = "0x2002491")]
internal sealed class DressRoomEquipmentItemView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x2002492")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x400CF03")]
        [FieldOffset(Offset = "0x10")]
        public Action onItemSelected;

        [Token(Token = "0x400CF04")]
        [FieldOffset(Offset = "0x18")]
        public DressRoomEquipmentItemView _003C_003E4__this;

        [Token(Token = "0x400CF05")]
        [FieldOffset(Offset = "0x20")]
        public ItemIcon itemIcon;

        [Token(Token = "0x600E6AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6AD token=0x600E6AD RVA=0x6C2000");
        }

        [Token(Token = "0x600E6AE")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6AE token=0x600E6AE RVA=0x8F63A0");
        }

        [Token(Token = "0x600E6AF")]
        [Address(RVA = "0xCD80E0", Offset = "0xCD6AE0", VA = "0x180CD80E0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6AF token=0x600E6AF RVA=0xCD80E0");
        }
    }

    [Token(Token = "0x400CEFE")]
    private const float TOOLTIP_DELAY = 0.6f;

    [Token(Token = "0x400CEFF")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x400CF00")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x400CF01")]
    [FieldOffset(Offset = "0x80")]
    private string _tooltip;

    [Token(Token = "0x400CF02")]
    [FieldOffset(Offset = "0x88")]
    private bool _equipped;

    [Token(Token = "0x600E6A7")]
    [Address(RVA = "0xCD7A80", Offset = "0xCD6480", VA = "0x180CD7A80")]
    public void Show(Item item, Action onItemSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A7 token=0x600E6A7 RVA=0xCD7A80");
    }

    [Token(Token = "0x600E6A8")]
    [Address(RVA = "0xCD7DE0", Offset = "0xCD67E0", VA = "0x180CD7DE0")]
    public void SetEquipped(bool equipped)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A8 token=0x600E6A8 RVA=0xCD7DE0");
    }

    [Token(Token = "0x600E6A9")]
    [Address(RVA = "0xCD7DF0", Offset = "0xCD67F0", VA = "0x180CD7DF0", Slot = "19")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A9 token=0x600E6A9 RVA=0xCD7DF0");
    }

    [Token(Token = "0x600E6AA")]
    [Address(RVA = "0xCD7EA0", Offset = "0xCD68A0", VA = "0x180CD7EA0", Slot = "20")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6AA token=0x600E6AA RVA=0xCD7EA0");
    }

    [Token(Token = "0x600E6AB")]
    [Address(RVA = "0xCD8020", Offset = "0xCD6A20", VA = "0x180CD8020")]
    private void Highlight(bool hover = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6AB token=0x600E6AB RVA=0xCD8020");
    }

    [Token(Token = "0x600E6AC")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DressRoomEquipmentItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6AC token=0x600E6AC RVA=0xBD6320");
    }
}
