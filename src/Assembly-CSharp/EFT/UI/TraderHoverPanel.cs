// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BFF")]
public class TraderHoverPanel : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Token(Token = "0x401362C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _buttonImage;

    [Token(Token = "0x401362D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x401362E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _selectedColor;

    [Token(Token = "0x401362F")]
    [FieldOffset(Offset = "0x98")]
    [Space]
    [SerializeField]
    private Image _standingIcon;

    [Token(Token = "0x4013630")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _timeIcon;

    [Token(Token = "0x4013631")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Color _defaultIconColor;

    [Token(Token = "0x4013632")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Color _selectedIconColor;

    [Token(Token = "0x4013633")]
    [FieldOffset(Offset = "0xC8")]
    [Space]
    [SerializeField]
    private Color _defaultTextColor;

    [Token(Token = "0x4013634")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CustomTextMeshProUGUI[] _labels;

    [Token(Token = "0x4013635")]
    [FieldOffset(Offset = "0xE0")]
    private readonly Dictionary<CustomTextMeshProUGUI, Color> _colors;

    [Token(Token = "0x4013636")]
    [FieldOffset(Offset = "0xE8")]
    private Action _onClick;

    [Token(Token = "0x6016D3B")]
    [Address(RVA = "0x16E5EF0", Offset = "0x16E48F0", VA = "0x1816E5EF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D3B token=0x6016D3B RVA=0x16E5EF0");
    }

    [Token(Token = "0x6016D3C")]
    [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
    public void Show(Action onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D3C token=0x6016D3C RVA=0x722ED0");
    }

    [Token(Token = "0x6016D3D")]
    [Address(RVA = "0x16E6000", Offset = "0x16E4A00", VA = "0x1816E6000", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D3D token=0x6016D3D RVA=0x16E6000");
    }

    [Token(Token = "0x6016D3E")]
    [Address(RVA = "0x16E6250", Offset = "0x16E4C50", VA = "0x1816E6250", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D3E token=0x6016D3E RVA=0x16E6250");
    }

    [Token(Token = "0x6016D3F")]
    [Address(RVA = "0x16E64B0", Offset = "0x16E4EB0", VA = "0x1816E64B0", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D3F token=0x6016D3F RVA=0x16E64B0");
    }

    [Token(Token = "0x6016D40")]
    [Address(RVA = "0x16E6550", Offset = "0x16E4F50", VA = "0x1816E6550", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D40 token=0x6016D40 RVA=0x16E6550");
    }

    [Token(Token = "0x6016D41")]
    [Address(RVA = "0x16E6620", Offset = "0x16E5020", VA = "0x1816E6620")]
    public TraderHoverPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D41 token=0x6016D41 RVA=0x16E6620");
    }
}
