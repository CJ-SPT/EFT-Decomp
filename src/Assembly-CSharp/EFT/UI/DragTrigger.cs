// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003C5E")]
public class DragTrigger : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
    [Token(Token = "0x4013828")]
    private const int NO_POINTER = -2147483648;

    [Token(Token = "0x4013829")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<PointerEventData> m_onDrag;

    [Token(Token = "0x401382A")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<PointerEventData> m_onBeginDrag;

    [Token(Token = "0x401382B")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<PointerEventData> m_onEndDrag;

    [Token(Token = "0x401382C")]
    [FieldOffset(Offset = "0x38")]
    private int _dragPointerId;

    [Token(Token = "0x14000496")]
    public event Action<PointerEventData> onDrag
    {
        [Token(Token = "0x6016F22")]
        [Address(RVA = "0x1745060", Offset = "0x1743A60", VA = "0x181745060")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F22 token=0x6016F22 RVA=0x1745060"); }
        [Token(Token = "0x6016F23")]
        [Address(RVA = "0x1745170", Offset = "0x1743B70", VA = "0x181745170")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F23 token=0x6016F23 RVA=0x1745170"); }
    }

    [Token(Token = "0x14000497")]
    public event Action<PointerEventData> onBeginDrag
    {
        [Token(Token = "0x6016F24")]
        [Address(RVA = "0x1745280", Offset = "0x1743C80", VA = "0x181745280")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F24 token=0x6016F24 RVA=0x1745280"); }
        [Token(Token = "0x6016F25")]
        [Address(RVA = "0x1745390", Offset = "0x1743D90", VA = "0x181745390")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F25 token=0x6016F25 RVA=0x1745390"); }
    }

    [Token(Token = "0x14000498")]
    public event Action<PointerEventData> onEndDrag
    {
        [Token(Token = "0x6016F26")]
        [Address(RVA = "0x17454A0", Offset = "0x1743EA0", VA = "0x1817454A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F26 token=0x6016F26 RVA=0x17454A0"); }
        [Token(Token = "0x6016F27")]
        [Address(RVA = "0x17455B0", Offset = "0x1743FB0", VA = "0x1817455B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F27 token=0x6016F27 RVA=0x17455B0"); }
    }

    [Token(Token = "0x6016F28")]
    [Address(RVA = "0x17456C0", Offset = "0x17440C0", VA = "0x1817456C0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F28 token=0x6016F28 RVA=0x17456C0");
    }

    [Token(Token = "0x6016F29")]
    [Address(RVA = "0x17456D0", Offset = "0x17440D0", VA = "0x1817456D0", Slot = "7")]
    public virtual void OnDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F29 token=0x6016F29 RVA=0x17456D0");
    }

    [Token(Token = "0x6016F2A")]
    [Address(RVA = "0x1745710", Offset = "0x1744110", VA = "0x181745710", Slot = "8")]
    public virtual void OnBeginDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F2A token=0x6016F2A RVA=0x1745710");
    }

    [Token(Token = "0x6016F2B")]
    [Address(RVA = "0x1745760", Offset = "0x1744160", VA = "0x181745760", Slot = "9")]
    public virtual void OnEndDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F2B token=0x6016F2B RVA=0x1745760");
    }

    [Token(Token = "0x6016F2C")]
    [Address(RVA = "0x17457B0", Offset = "0x17441B0", VA = "0x1817457B0")]
    public DragTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F2C token=0x6016F2C RVA=0x17457B0");
    }
}
