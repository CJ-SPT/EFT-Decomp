// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A53")]
public sealed class SeasonsRanksSelectorItem
    : UIElement,
        IPointerClickHandler,
        IEventSystemHandler,
        IPointerEnterHandler,
        IPointerExitHandler
{
    [Token(Token = "0x4012D68")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _playerLabel;

    [Token(Token = "0x4012D69")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4012D6A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _title;

    [Token(Token = "0x4012D6B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _iconHoverColor;

    [Token(Token = "0x4012D6C")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _textHoverColor;

    [Token(Token = "0x4012D6D")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Color _iconFadeColor;

    [Token(Token = "0x4012D6E")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Color _textFadeColor;

    [Token(Token = "0x4012D6F")]
    [FieldOffset(Offset = "0xC8")]
    private int _rank;

    [Token(Token = "0x4012D70")]
    [FieldOffset(Offset = "0xD0")]
    private Action<int> _clickAction;

    [Token(Token = "0x60164BE")]
    [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
    public void Init(Action<int> clickAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164BE token=0x60164BE RVA=0x722D80");
    }

    [Token(Token = "0x60164BF")]
    [Address(RVA = "0x1623C20", Offset = "0x1622620", VA = "0x181623C20")]
    public void Show(bool activePlayer, int rank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164BF token=0x60164BF RVA=0x1623C20");
    }

    [Token(Token = "0x60164C0")]
    [Address(RVA = "0x1623D80", Offset = "0x1622780", VA = "0x181623D80", Slot = "19")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C0 token=0x60164C0 RVA=0x1623D80");
    }

    [Token(Token = "0x60164C1")]
    [Address(RVA = "0x1623DB0", Offset = "0x16227B0", VA = "0x181623DB0", Slot = "20")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C1 token=0x60164C1 RVA=0x1623DB0");
    }

    [Token(Token = "0x60164C2")]
    [Address(RVA = "0x1623E30", Offset = "0x1622830", VA = "0x181623E30", Slot = "21")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C2 token=0x60164C2 RVA=0x1623E30");
    }

    [Token(Token = "0x60164C3")]
    [Address(RVA = "0x1623EB0", Offset = "0x16228B0", VA = "0x181623EB0")]
    private void SetHoverState(bool hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C3 token=0x60164C3 RVA=0x1623EB0");
    }

    [Token(Token = "0x60164C4")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SeasonsRanksSelectorItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164C4 token=0x60164C4 RVA=0xBD6320");
    }
}
