// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003702")]
public class ButtonFeedback
    : InteractableElement,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerClickHandler,
        IPointerDownHandler,
        IPointerUpHandler
{
    [Token(Token = "0x40119D3")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private bool _onPointerEnterSound;

    [Token(Token = "0x40119D4")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private EUISoundType _hoverSound;

    [Token(Token = "0x40119D5")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    protected bool _onPointerClickSound;

    [Token(Token = "0x40119D6")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    protected EUISoundType _clickSound;

    [Token(Token = "0x6015131")]
    [Address(RVA = "0xD56FA0", Offset = "0xD559A0", VA = "0x180D56FA0", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015131 token=0x6015131 RVA=0xD56FA0");
    }

    [Token(Token = "0x6015132")]
    [Address(RVA = "0x128A760", Offset = "0x1289160", VA = "0x18128A760", Slot = "26")]
    protected virtual void PointerEnterHandler(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015132 token=0x6015132 RVA=0x128A760");
    }

    [Token(Token = "0x6015133")]
    [Address(RVA = "0x1465CC0", Offset = "0x14646C0", VA = "0x181465CC0", Slot = "27")]
    protected virtual void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015133 token=0x6015133 RVA=0x1465CC0");
    }

    [Token(Token = "0x6015134")]
    [Address(RVA = "0x117E530", Offset = "0x117CF30", VA = "0x18117E530", Slot = "22")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015134 token=0x6015134 RVA=0x117E530");
    }

    [Token(Token = "0x6015135")]
    [Address(RVA = "0x1465D90", Offset = "0x1464790", VA = "0x181465D90", Slot = "28")]
    protected virtual void PointerExitHandler(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015135 token=0x6015135 RVA=0x1465D90");
    }

    [Token(Token = "0x6015136")]
    [Address(RVA = "0x1465DB0", Offset = "0x14647B0", VA = "0x181465DB0", Slot = "29")]
    protected virtual void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015136 token=0x6015136 RVA=0x1465DB0");
    }

    [Token(Token = "0x6015137")]
    [Address(RVA = "0x1465DE0", Offset = "0x14647E0", VA = "0x181465DE0", Slot = "30")]
    protected virtual void PlayPointerClickSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015137 token=0x6015137 RVA=0x1465DE0");
    }

    [Token(Token = "0x6015138")]
    [Address(RVA = "0x1465EB0", Offset = "0x14648B0", VA = "0x181465EB0", Slot = "31")]
    public virtual void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015138 token=0x6015138 RVA=0x1465EB0");
    }

    [Token(Token = "0x6015139")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015139 token=0x6015139 RVA=0x6C2000");
    }

    [Token(Token = "0x601513A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    public void OnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601513A token=0x601513A RVA=0x6C2000");
    }

    [Token(Token = "0x601513B")]
    [Address(RVA = "0xD95F80", Offset = "0xD94980", VA = "0x180D95F80")]
    public ButtonFeedback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601513B token=0x601513B RVA=0xD95F80");
    }
}
