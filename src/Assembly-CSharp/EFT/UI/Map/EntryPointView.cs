// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Map;

[Token(Token = "0x20040DB")]
public sealed class EntryPointView : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Token(Token = "0x40151A9")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x40151AA")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _glow;

    [Token(Token = "0x40151AB")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x40151AC")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CustomTextMeshProUGUI _nameLabel;

    [Token(Token = "0x40151AD")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CustomTextMeshProUGUI _indexLabel;

    [Token(Token = "0x40151AE")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x40151AF")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Color _selectedColor;

    [Token(Token = "0x40151B0")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Color _defaultTextColor;

    [Token(Token = "0x40151B1")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Color _selectedTextColor;

    [Token(Token = "0x40151B2")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Outline _outline;

    [Token(Token = "0x40151B3")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Color _defaultOutlineColor;

    [Token(Token = "0x40151B4")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Color _selectedOutlineColor;

    [Token(Token = "0x40151B5")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Image _iconImage;

    [Token(Token = "0x40151B6")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Image _allowDiableIcon;

    [Token(Token = "0x40151B7")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Sprite _defaultSprite;

    [Token(Token = "0x40151B8")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Sprite _selectedSprite;

    [Token(Token = "0x40151B9")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Sprite _lockedSprite;

    [Token(Token = "0x40151BA")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private GameObject _lockedIcon;

    [Token(Token = "0x40151BB")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Image _textObject;

    [Token(Token = "0x40151BC")]
    [FieldOffset(Offset = "0x138")]
    private readonly Color32 _defaultBackgroundColor;

    [Token(Token = "0x40151BD")]
    [FieldOffset(Offset = "0x13C")]
    private bool _allowSelection;

    [Token(Token = "0x40151BE")]
    [FieldOffset(Offset = "0x140")]
    private EntryPoint _point;

    [Token(Token = "0x40151BF")]
    [FieldOffset(Offset = "0x148")]
    private Action<EntryPoint> _onSelect;

    [Token(Token = "0x40151C0")]
    [FieldOffset(Offset = "0x150")]
    private bool _selected;

    [Token(Token = "0x6018BD2")]
    [Address(RVA = "0x1999AB0", Offset = "0x19984B0", VA = "0x181999AB0")]
    public void Show(
        bool allowSelection,
        EntryPoint entryPoint,
        bool editPositions,
        Action<EntryPoint> onSelect,
        Action<EntryPoint> onDoubleClick
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD2 token=0x6018BD2 RVA=0x1999AB0");
    }

    [Token(Token = "0x6018BD3")]
    [Address(RVA = "0x1999C40", Offset = "0x1998640", VA = "0x181999C40")]
    private void SetInfo(EntryPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD3 token=0x6018BD3 RVA=0x1999C40");
    }

    [Token(Token = "0x6018BD4")]
    [Address(RVA = "0x199A190", Offset = "0x1998B90", VA = "0x18199A190")]
    public void Select()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD4 token=0x6018BD4 RVA=0x199A190");
    }

    [Token(Token = "0x6018BD5")]
    [Address(RVA = "0x199A300", Offset = "0x1998D00", VA = "0x18199A300")]
    public void Deselect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD5 token=0x6018BD5 RVA=0x199A300");
    }

    [Token(Token = "0x6018BD6")]
    [Address(RVA = "0x199A450", Offset = "0x1998E50", VA = "0x18199A450")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD6 token=0x6018BD6 RVA=0x199A450");
    }

    [Token(Token = "0x6018BD7")]
    [Address(RVA = "0x199A920", Offset = "0x1999320", VA = "0x18199A920", Slot = "19")]
    public void OnPointerClick([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD7 token=0x6018BD7 RVA=0x199A920");
    }

    [Token(Token = "0x6018BD8")]
    [Address(RVA = "0x199A980", Offset = "0x1999380", VA = "0x18199A980", Slot = "20")]
    public void OnPointerEnter([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD8 token=0x6018BD8 RVA=0x199A980");
    }

    [Token(Token = "0x6018BD9")]
    [Address(RVA = "0x199A9F0", Offset = "0x19993F0", VA = "0x18199A9F0", Slot = "21")]
    public void OnPointerExit([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD9 token=0x6018BD9 RVA=0x199A9F0");
    }

    [Token(Token = "0x6018BDA")]
    [Address(RVA = "0x199AA60", Offset = "0x1999460", VA = "0x18199AA60")]
    public EntryPointView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BDA token=0x6018BDA RVA=0x199AA60");
    }
}
