// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B0C")]
public class PocketMapMarker : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Token(Token = "0x40130EB")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x40130EC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CustomTextMeshProUGUI _note;

    [Token(Token = "0x40130ED")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private RectTransform _noteBack;

    [Token(Token = "0x40130EE")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Image _shadow;

    [Token(Token = "0x40130EF")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private SpriteMap _spriteMap;

    [NonSerialized]
    [Token(Token = "0x40130F0")]
    [FieldOffset(Offset = "0x48")]
    public MapMarker Marker;

    [Token(Token = "0x40130F1")]
    [FieldOffset(Offset = "0x50")]
    private PocketMapMarkerManager _manager;

    [Token(Token = "0x60167E8")]
    [Address(RVA = "0x166E180", Offset = "0x166CB80", VA = "0x18166E180")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E8 token=0x60167E8 RVA=0x166E180");
    }

    [Token(Token = "0x60167E9")]
    [Address(RVA = "0x166E1E0", Offset = "0x166CBE0", VA = "0x18166E1E0")]
    public void Init(MapMarker marker, PocketMapMarkerManager manager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167E9 token=0x60167E9 RVA=0x166E1E0");
    }

    [Token(Token = "0x60167EA")]
    [Address(RVA = "0x166E3A0", Offset = "0x166CDA0", VA = "0x18166E3A0")]
    public void ShowNote(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167EA token=0x60167EA RVA=0x166E3A0");
    }

    [Token(Token = "0x60167EB")]
    [Address(RVA = "0x166E410", Offset = "0x166CE10", VA = "0x18166E410", Slot = "4")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167EB token=0x60167EB RVA=0x166E410");
    }

    [Token(Token = "0x60167EC")]
    [Address(RVA = "0x166E4A0", Offset = "0x166CEA0", VA = "0x18166E4A0", Slot = "5")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167EC token=0x60167EC RVA=0x166E4A0");
    }

    [Token(Token = "0x60167ED")]
    [Address(RVA = "0x166E180", Offset = "0x166CB80", VA = "0x18166E180", Slot = "6")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167ED token=0x60167ED RVA=0x166E180");
    }

    [Token(Token = "0x60167EE")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PocketMapMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167EE token=0x60167EE RVA=0x6C3700");
    }
}
