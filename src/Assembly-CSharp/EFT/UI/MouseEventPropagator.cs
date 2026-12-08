// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003C69")]
[UsedImplicitly]
[DisallowMultipleComponent]
public class MouseEventPropagator
    : MonoBehaviour,
        IPointerClickHandler,
        IEventSystemHandler,
        IPointerUpHandler,
        IPointerDownHandler,
        IPointerEnterHandler,
        IPointerExitHandler,
        IDragHandler,
        IBeginDragHandler,
        IEndDragHandler,
        IPointerMoveHandler,
        IScrollHandler
{
    [Token(Token = "0x401384F")]
    [FieldOffset(Offset = "0x20")]
    private readonly BindableEvent<PointerEventData> _onClick;

    [Token(Token = "0x4013850")]
    [FieldOffset(Offset = "0x28")]
    private readonly BindableEvent<PointerEventData> _onPointerUp;

    [Token(Token = "0x4013851")]
    [FieldOffset(Offset = "0x30")]
    private readonly BindableEvent<PointerEventData> _onPointerDown;

    [Token(Token = "0x4013852")]
    [FieldOffset(Offset = "0x38")]
    private readonly BindableEvent<PointerEventData> _onPointerEnter;

    [Token(Token = "0x4013853")]
    [FieldOffset(Offset = "0x40")]
    private readonly BindableEvent<PointerEventData> _onPointerExit;

    [Token(Token = "0x4013854")]
    [FieldOffset(Offset = "0x48")]
    private readonly BindableEvent<PointerEventData> _onDrag;

    [Token(Token = "0x4013855")]
    [FieldOffset(Offset = "0x50")]
    private readonly BindableEvent<PointerEventData> _onBeginDrag;

    [Token(Token = "0x4013856")]
    [FieldOffset(Offset = "0x58")]
    private readonly BindableEvent<PointerEventData> _onEndDrag;

    [Token(Token = "0x4013857")]
    [FieldOffset(Offset = "0x60")]
    private readonly BindableEvent<PointerEventData> _onPointerMove;

    [Token(Token = "0x4013858")]
    [FieldOffset(Offset = "0x68")]
    private readonly BindableEvent<PointerEventData> _onScroll;

    [Token(Token = "0x17003A60")]
    public IBindableEvent<PointerEventData> OnClick
    {
        [Token(Token = "0x6016F73")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F73 token=0x6016F73 RVA=0x710A10"); }
    }

    [Token(Token = "0x17003A61")]
    public IBindableEvent<PointerEventData> OnPointerUp
    {
        [Token(Token = "0x6016F75")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F75 token=0x6016F75 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17003A62")]
    public IBindableEvent<PointerEventData> OnPointerDown
    {
        [Token(Token = "0x6016F77")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F77 token=0x6016F77 RVA=0x78C440"); }
    }

    [Token(Token = "0x17003A63")]
    public IBindableEvent<PointerEventData> OnPointerEnter
    {
        [Token(Token = "0x6016F79")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F79 token=0x6016F79 RVA=0x72C150"); }
    }

    [Token(Token = "0x17003A64")]
    public IBindableEvent<PointerEventData> OnPointerExit
    {
        [Token(Token = "0x6016F7B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F7B token=0x6016F7B RVA=0x7397A0"); }
    }

    [Token(Token = "0x17003A65")]
    public IBindableEvent<PointerEventData> OnDrag
    {
        [Token(Token = "0x6016F7D")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F7D token=0x6016F7D RVA=0x718780"); }
    }

    [Token(Token = "0x17003A66")]
    public IBindableEvent<PointerEventData> OnBeginDrag
    {
        [Token(Token = "0x6016F7F")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F7F token=0x6016F7F RVA=0x7226E0"); }
    }

    [Token(Token = "0x17003A67")]
    public IBindableEvent<PointerEventData> OnEndDrag
    {
        [Token(Token = "0x6016F81")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F81 token=0x6016F81 RVA=0x722750"); }
    }

    [Token(Token = "0x17003A68")]
    public IBindableEvent<PointerEventData> OnPointerMove
    {
        [Token(Token = "0x6016F83")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F83 token=0x6016F83 RVA=0x7227C0"); }
    }

    [Token(Token = "0x17003A69")]
    public IBindableEvent<PointerEventData> OnScroll
    {
        [Token(Token = "0x6016F85")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F85 token=0x6016F85 RVA=0x722830"); }
    }

    [Token(Token = "0x6016F74")]
    [Address(RVA = "0x1748530", Offset = "0x1746F30", VA = "0x181748530", Slot = "4")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F74 token=0x6016F74 RVA=0x1748530");
    }

    [Token(Token = "0x6016F76")]
    [Address(RVA = "0x1748630", Offset = "0x1747030", VA = "0x181748630", Slot = "5")]
    private void UnityEngine_002EEventSystems_002EIPointerUpHandler_002EOnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F76 token=0x6016F76 RVA=0x1748630");
    }

    [Token(Token = "0x6016F78")]
    [Address(RVA = "0x1748730", Offset = "0x1747130", VA = "0x181748730", Slot = "6")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F78 token=0x6016F78 RVA=0x1748730");
    }

    [Token(Token = "0x6016F7A")]
    [Address(RVA = "0x1748830", Offset = "0x1747230", VA = "0x181748830", Slot = "7")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F7A token=0x6016F7A RVA=0x1748830");
    }

    [Token(Token = "0x6016F7C")]
    [Address(RVA = "0x1748930", Offset = "0x1747330", VA = "0x181748930", Slot = "8")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F7C token=0x6016F7C RVA=0x1748930");
    }

    [Token(Token = "0x6016F7E")]
    [Address(RVA = "0x1748A30", Offset = "0x1747430", VA = "0x181748A30", Slot = "9")]
    private void UnityEngine_002EEventSystems_002EIDragHandler_002EOnDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F7E token=0x6016F7E RVA=0x1748A30");
    }

    [Token(Token = "0x6016F80")]
    [Address(RVA = "0x1748B30", Offset = "0x1747530", VA = "0x181748B30", Slot = "10")]
    private void UnityEngine_002EEventSystems_002EIBeginDragHandler_002EOnBeginDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F80 token=0x6016F80 RVA=0x1748B30");
    }

    [Token(Token = "0x6016F82")]
    [Address(RVA = "0x1748C30", Offset = "0x1747630", VA = "0x181748C30", Slot = "11")]
    private void UnityEngine_002EEventSystems_002EIEndDragHandler_002EOnEndDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F82 token=0x6016F82 RVA=0x1748C30");
    }

    [Token(Token = "0x6016F84")]
    [Address(RVA = "0x1748D30", Offset = "0x1747730", VA = "0x181748D30", Slot = "12")]
    private void UnityEngine_002EEventSystems_002EIPointerMoveHandler_002EOnPointerMove(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F84 token=0x6016F84 RVA=0x1748D30");
    }

    [Token(Token = "0x6016F86")]
    [Address(RVA = "0x1748E30", Offset = "0x1747830", VA = "0x181748E30", Slot = "13")]
    private void UnityEngine_002EEventSystems_002EIScrollHandler_002EOnScroll(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F86 token=0x6016F86 RVA=0x1748E30");
    }

    [Token(Token = "0x6016F87")]
    private void Propagate<T>(BaseEventData eventData, ExecuteEvents.EventFunction<T> handler)
        where T : IEventSystemHandler
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F87 token=0x6016F87 RVA=unavailable");
    }

    [Token(Token = "0x6016F88")]
    [Address(RVA = "0x1748F30", Offset = "0x1747930", VA = "0x181748F30")]
    public MouseEventPropagator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F88 token=0x6016F88 RVA=0x1748F30");
    }
}
