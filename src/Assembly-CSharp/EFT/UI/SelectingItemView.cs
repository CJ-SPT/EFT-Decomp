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

[Token(Token = "0x2003888")]
public sealed class SelectingItemView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Token(Token = "0x4012343")]
    private const string NO_ITEM_HEADER = "EMPTY_SLOT";

    [Token(Token = "0x4012344")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _name;

    [Token(Token = "0x4012345")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _details;

    [Token(Token = "0x4012346")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _itemIcon;

    [Token(Token = "0x4012347")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4012348")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _foundInRaid;

    [Token(Token = "0x4012349")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x401234A")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _lockedIcon;

    [Token(Token = "0x401234B")]
    [FieldOffset(Offset = "0xA8")]
    private ItemIcon _realItemIcon;

    [Token(Token = "0x401234C")]
    [FieldOffset(Offset = "0xB0")]
    private Action<Item> _onSelected;

    [Token(Token = "0x401234D")]
    [FieldOffset(Offset = "0xB8")]
    private Item _currentItem;

    [Token(Token = "0x6015A40")]
    [Address(RVA = "0x151FEA0", Offset = "0x151E8A0", VA = "0x18151FEA0")]
    public void SetItem([CanBeNull] Item item, Action<Item> onSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A40 token=0x6015A40 RVA=0x151FEA0");
    }

    [Token(Token = "0x6015A41")]
    [Address(RVA = "0x15202B0", Offset = "0x151ECB0", VA = "0x1815202B0")]
    public void SetDetails(string details)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A41 token=0x6015A41 RVA=0x15202B0");
    }

    [Token(Token = "0x6015A42")]
    [Address(RVA = "0x15202E0", Offset = "0x151ECE0", VA = "0x1815202E0")]
    private void IconChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A42 token=0x6015A42 RVA=0x15202E0");
    }

    [Token(Token = "0x6015A43")]
    [Address(RVA = "0x15206D0", Offset = "0x151F0D0", VA = "0x1815206D0")]
    private void ScaleImage(Vector2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A43 token=0x6015A43 RVA=0x15206D0");
    }

    [Token(Token = "0x6015A44")]
    [Address(RVA = "0x1520870", Offset = "0x151F270", VA = "0x181520870", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A44 token=0x6015A44 RVA=0x1520870");
    }

    [Token(Token = "0x6015A45")]
    [Address(RVA = "0x15208A0", Offset = "0x151F2A0", VA = "0x1815208A0", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A45 token=0x6015A45 RVA=0x15208A0");
    }

    [Token(Token = "0x6015A46")]
    [Address(RVA = "0x15208F0", Offset = "0x151F2F0", VA = "0x1815208F0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A46 token=0x6015A46 RVA=0x15208F0");
    }

    [Token(Token = "0x6015A47")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SelectingItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A47 token=0x6015A47 RVA=0xBD6320");
    }
}
