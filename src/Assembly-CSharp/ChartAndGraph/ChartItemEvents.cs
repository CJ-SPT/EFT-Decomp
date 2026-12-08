// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace ChartAndGraph;

[Token(Token = "0x2001662")]
internal class ChartItemEvents
    : MonoBehaviour,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler,
        InternalItemEvents
{
    [Serializable]
    [Token(Token = "0x2001663")]
    public class Event : UnityEvent<GameObject>
    {
        [Token(Token = "0x6009053")]
        [Address(RVA = "0x24A04C0", Offset = "0x249EEC0", VA = "0x1824A04C0")]
        public Event()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009053 token=0x6009053 RVA=0x24A04C0");
        }
    }

    [Token(Token = "0x400863A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ChartItemTextBlend _textBlend;

    [Token(Token = "0x400863B")]
    [FieldOffset(Offset = "0x28")]
    private bool _mouseOver;

    [Token(Token = "0x400863C")]
    [FieldOffset(Offset = "0x29")]
    private bool _mouseDown;

    [Token(Token = "0x400863D")]
    [FieldOffset(Offset = "0x30")]
    private IInternalUse _parent;

    [Token(Token = "0x400863E")]
    [FieldOffset(Offset = "0x38")]
    private object _userData;

    [Token(Token = "0x17001527")]
    private IInternalUse ChartAndGraph_002EInternalItemEvents_002EParent
    {
        [Token(Token = "0x6009046")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "8")]
        get
        {
            // Reimplemented token=0x06009046 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._parent;
        }
        [Token(Token = "0x6009047")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "9")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009047 token=0x6009047 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17001528")]
    private object ChartAndGraph_002EInternalItemEvents_002EUserData
    {
        [Token(Token = "0x6009048")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "10")]
        get
        {
            // Reimplemented token=0x06009048 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._userData;
        }
        [Token(Token = "0x6009049")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160", Slot = "11")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009049 token=0x6009049 RVA=0x72C160"); }
    }

    [Token(Token = "0x600904A")]
    [Address(RVA = "0x24A0340", Offset = "0x249ED40", VA = "0x1824A0340")]
    public void OnMouseEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600904A token=0x600904A RVA=0x24A0340");
    }

    [Token(Token = "0x600904B")]
    [Address(RVA = "0x24A03B0", Offset = "0x249EDB0", VA = "0x1824A03B0")]
    private void OnMouseExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600904B token=0x600904B RVA=0x24A03B0");
    }

    [Token(Token = "0x600904C")]
    [Address(RVA = "0x24A0420", Offset = "0x249EE20", VA = "0x1824A0420")]
    public void OnMouseDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600904C token=0x600904C RVA=0x24A0420");
    }

    [Token(Token = "0x600904D")]
    [Address(RVA = "0x24A0490", Offset = "0x249EE90", VA = "0x1824A0490")]
    private void OnMouseUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600904D token=0x600904D RVA=0x24A0490");
    }

    [Token(Token = "0x600904E")]
    [Address(RVA = "0x24A04A0", Offset = "0x249EEA0", VA = "0x1824A04A0", Slot = "4")]
    public void OnPointerEnter([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600904E token=0x600904E RVA=0x24A04A0");
    }

    [Token(Token = "0x600904F")]
    [Address(RVA = "0x24A03B0", Offset = "0x249EDB0", VA = "0x1824A03B0", Slot = "5")]
    public void OnPointerExit([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600904F token=0x600904F RVA=0x24A03B0");
    }

    [Token(Token = "0x6009050")]
    [Address(RVA = "0x24A04B0", Offset = "0x249EEB0", VA = "0x1824A04B0", Slot = "6")]
    public void OnPointerDown([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009050 token=0x6009050 RVA=0x24A04B0");
    }

    [Token(Token = "0x6009051")]
    [Address(RVA = "0x24A0490", Offset = "0x249EE90", VA = "0x1824A0490", Slot = "7")]
    public void OnPointerUp([CanBeNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009051 token=0x6009051 RVA=0x24A0490");
    }

    [Token(Token = "0x6009052")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ChartItemEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009052 token=0x6009052 RVA=0x6C3700");
    }
}
