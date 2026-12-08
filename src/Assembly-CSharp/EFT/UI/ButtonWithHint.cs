// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003705")]
public class ButtonWithHint : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x40119DB")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x40119DC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TextMeshProUGUI _label;

    [Token(Token = "0x40119DD")]
    [FieldOffset(Offset = "0x30")]
    private Action _onClick;

    [Token(Token = "0x6015143")]
    [Address(RVA = "0x1466160", Offset = "0x1464B60", VA = "0x181466160")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015143 token=0x6015143 RVA=0x1466160");
    }

    [Token(Token = "0x6015144")]
    [Address(RVA = "0x1466210", Offset = "0x1464C10", VA = "0x181466210")]
    public void Show(Action onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015144 token=0x6015144 RVA=0x1466210");
    }

    [Token(Token = "0x6015145")]
    [Address(RVA = "0x1466350", Offset = "0x1464D50", VA = "0x181466350", Slot = "4")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015145 token=0x6015145 RVA=0x1466350");
    }

    [Token(Token = "0x6015146")]
    [Address(RVA = "0x1466380", Offset = "0x1464D80", VA = "0x181466380", Slot = "5")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015146 token=0x6015146 RVA=0x1466380");
    }

    [Token(Token = "0x6015147")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ButtonWithHint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015147 token=0x6015147 RVA=0x6C3700");
    }

    [Token(Token = "0x6015148")]
    [Address(RVA = "0xCA0860", Offset = "0xC9F260", VA = "0x180CA0860")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__3_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015148 token=0x6015148 RVA=0xCA0860");
    }
}
