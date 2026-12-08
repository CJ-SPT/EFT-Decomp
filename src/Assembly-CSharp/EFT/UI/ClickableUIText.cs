// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003CE1")]
[RequireComponent(typeof(TextMeshProUGUI))]
public sealed class ClickableUIText
    : MonoBehaviour,
        IPointerClickHandler,
        IEventSystemHandler,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerUpHandler,
        IPointerDownHandler
{
    [Token(Token = "0x4013A9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TextMeshProUGUI _textMessage;

    [Token(Token = "0x4013AA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private ECursorType _previousCursorState;

    [Token(Token = "0x4013AA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Action<string> _onLinkClicked;

    [Token(Token = "0x4013AA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Action<PointerEventData> _onMouseClicked;

    [Token(Token = "0x6017276")]
    [Address(RVA = "0x17763C0", Offset = "0x1774DC0", VA = "0x1817763C0")]
    public void SetText(
        string message,
        [Optional] [CanBeNull] Action<PointerEventData> onMouseClicked,
        [Optional] [CanBeNull] Action<string> onLinkClicked
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017276 token=0x6017276 RVA=0x17763C0");
    }

    [Token(Token = "0x6017277")]
    [Address(RVA = "0x17764B0", Offset = "0x1774EB0", VA = "0x1817764B0", Slot = "4")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017277 token=0x6017277 RVA=0x17764B0");
    }

    [Token(Token = "0x6017278")]
    [Address(RVA = "0x1776520", Offset = "0x1774F20", VA = "0x181776520", Slot = "5")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017278 token=0x6017278 RVA=0x1776520");
    }

    [Token(Token = "0x6017279")]
    [Address(RVA = "0x1776590", Offset = "0x1774F90", VA = "0x181776590", Slot = "6")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017279 token=0x6017279 RVA=0x1776590");
    }

    [Token(Token = "0x601727A")]
    [Address(RVA = "0x17765A0", Offset = "0x1774FA0", VA = "0x1817765A0")]
    private string ClickableLink(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601727A token=0x601727A RVA=0x17765A0");
    }

    [Token(Token = "0x601727B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601727B token=0x601727B RVA=0x6C2000");
    }

    [Token(Token = "0x601727C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void OnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601727C token=0x601727C RVA=0x6C2000");
    }

    [Token(Token = "0x601727D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ClickableUIText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601727D token=0x601727D RVA=0x6C3700");
    }
}
