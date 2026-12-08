// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200398A")]
public class KeyCardItem : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Token(Token = "0x4012892")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _name;

    [Token(Token = "0x4012893")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _itemIcon;

    [Token(Token = "0x4012894")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4012895")]
    [FieldOffset(Offset = "0x88")]
    private ItemIcon _realItemIcon;

    [Token(Token = "0x4012896")]
    [FieldOffset(Offset = "0x90")]
    private Action<Item> _onSelected;

    [Token(Token = "0x4012897")]
    [FieldOffset(Offset = "0x98")]
    private Item _currentItem;

    [Token(Token = "0x6015FF4")]
    [Address(RVA = "0x15C1500", Offset = "0x15BFF00", VA = "0x1815C1500")]
    public void SetItem([CanBeNull] Item item, Action<Item> onSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF4 token=0x6015FF4 RVA=0x15C1500");
    }

    [Token(Token = "0x6015FF5")]
    [Address(RVA = "0x15C17F0", Offset = "0x15C01F0", VA = "0x1815C17F0")]
    private void OnIconChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF5 token=0x6015FF5 RVA=0x15C17F0");
    }

    [Token(Token = "0x6015FF6")]
    [Address(RVA = "0x15C1BE0", Offset = "0x15C05E0", VA = "0x1815C1BE0")]
    private void ScaleImage(Vector2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF6 token=0x6015FF6 RVA=0x15C1BE0");
    }

    [Token(Token = "0x6015FF7")]
    [Address(RVA = "0x15C1D80", Offset = "0x15C0780", VA = "0x1815C1D80", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF7 token=0x6015FF7 RVA=0x15C1D80");
    }

    [Token(Token = "0x6015FF8")]
    [Address(RVA = "0x15C1DB0", Offset = "0x15C07B0", VA = "0x1815C1DB0", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF8 token=0x6015FF8 RVA=0x15C1DB0");
    }

    [Token(Token = "0x6015FF9")]
    [Address(RVA = "0x15C1E00", Offset = "0x15C0800", VA = "0x1815C1E00", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FF9 token=0x6015FF9 RVA=0x15C1E00");
    }

    [Token(Token = "0x6015FFA")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public KeyCardItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FFA token=0x6015FFA RVA=0xBD6320");
    }
}
