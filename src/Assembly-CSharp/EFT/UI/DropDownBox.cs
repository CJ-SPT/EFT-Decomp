// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C5F")]
[UsedImplicitly]
public class DropDownBox : BaseDropDownBox, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler
{
    [Token(Token = "0x401382D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TextMeshProUGUI _currentValueText;

    [Token(Token = "0x401382E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x401382F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4013830")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Color _highlightedColor;

    [Token(Token = "0x4013831")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private LayoutElement _scrollRectLayoutElement;

    [Token(Token = "0x4013832")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private RectTransform _scrollBar;

    [Token(Token = "0x4013833")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Image _buttonOpen;

    [Token(Token = "0x4013834")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Image _buttonClosed;

    [Token(Token = "0x4013835")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private float _maxVisibleHeight;

    [Token(Token = "0x4013836")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    private Vector3 _currentPosition;

    [Token(Token = "0x4013837")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private RectTransform _overlayLayer;

    [Token(Token = "0x4013838")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private readonly Color _defaultColor;

    [Token(Token = "0x6016F2D")]
    [Address(RVA = "0x1745800", Offset = "0x1744200", VA = "0x181745800", Slot = "24")]
    public override void Show(IEnumerable<string> values, [Optional] Func<int, bool> validator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F2D token=0x6016F2D RVA=0x1745800");
    }

    [Token(Token = "0x6016F2E")]
    [Address(RVA = "0x1745A40", Offset = "0x1744440", VA = "0x181745A40", Slot = "25")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F2E token=0x6016F2E RVA=0x1745A40");
    }

    [Token(Token = "0x6016F2F")]
    [Address(RVA = "0x1745D40", Offset = "0x1744740", VA = "0x181745D40", Slot = "26")]
    protected override void HoverDropDownEventHandler(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F2F token=0x6016F2F RVA=0x1745D40");
    }

    [Token(Token = "0x6016F30")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    protected virtual void PointerDownHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F30 token=0x6016F30 RVA=0x6C2000");
    }

    [Token(Token = "0x6016F31")]
    [Address(RVA = "0x1745DB0", Offset = "0x17447B0", VA = "0x181745DB0", Slot = "28")]
    protected override void SetPanelState(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F31 token=0x6016F31 RVA=0x1745DB0");
    }

    [Token(Token = "0x6016F32")]
    [Address(RVA = "0x1745F60", Offset = "0x1744960", VA = "0x181745F60")]
    private void UpdateDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F32 token=0x6016F32 RVA=0x1745F60");
    }

    [Token(Token = "0x6016F33")]
    [Address(RVA = "0x17462A0", Offset = "0x1744CA0", VA = "0x1817462A0", Slot = "30")]
    protected override void OnMenuStateChanged(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F33 token=0x6016F33 RVA=0x17462A0");
    }

    [Token(Token = "0x6016F34")]
    [Address(RVA = "0x1746460", Offset = "0x1744E60", VA = "0x181746460", Slot = "29")]
    protected override void SetTextInternal(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F34 token=0x6016F34 RVA=0x1746460");
    }

    [Token(Token = "0x6016F35")]
    [Address(RVA = "0x17464C0", Offset = "0x1744EC0", VA = "0x1817464C0")]
    public void SetAsSpecific(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F35 token=0x6016F35 RVA=0x17464C0");
    }

    [Token(Token = "0x6016F36")]
    [Address(RVA = "0x1746560", Offset = "0x1744F60", VA = "0x181746560", Slot = "27")]
    public override void SetSpriteAsset(TMP_SpriteAsset asset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F36 token=0x6016F36 RVA=0x1746560");
    }

    [Token(Token = "0x6016F37")]
    [Address(RVA = "0x1746630", Offset = "0x1745030", VA = "0x181746630")]
    private void UpdateOpenPanelLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F37 token=0x6016F37 RVA=0x1746630");
    }

    [Token(Token = "0x6016F38")]
    [Address(RVA = "0x17467E0", Offset = "0x17451E0", VA = "0x1817467E0", Slot = "31")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F38 token=0x6016F38 RVA=0x17467E0");
    }

    [Token(Token = "0x6016F39")]
    [Address(RVA = "0xD960E0", Offset = "0xD94AE0", VA = "0x180D960E0", Slot = "32")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F39 token=0x6016F39 RVA=0xD960E0");
    }

    [Token(Token = "0x6016F3A")]
    [Address(RVA = "0x1746820", Offset = "0x1745220", VA = "0x181746820")]
    public DropDownBox()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F3A token=0x6016F3A RVA=0x1746820");
    }

    [Token(Token = "0x6016F3B")]
    [Address(RVA = "0x1746840", Offset = "0x1745240", VA = "0x181746840")]
    [CompilerGenerated]
    private void _003CShow_003Eb__12_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F3B token=0x6016F3B RVA=0x1746840");
    }
}
