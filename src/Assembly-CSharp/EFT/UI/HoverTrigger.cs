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

[Token(Token = "0x2003C61")]
public sealed class HoverTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x401383E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<PointerEventData> m_OnHoverStart;

    [Token(Token = "0x401383F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<PointerEventData> m_OnHoverEnd;

    [Token(Token = "0x14000499")]
    public event Action<PointerEventData> OnHoverStart
    {
        [Token(Token = "0x6016F41")]
        [Address(RVA = "0x1746D80", Offset = "0x1745780", VA = "0x181746D80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F41 token=0x6016F41 RVA=0x1746D80"); }
        [Token(Token = "0x6016F42")]
        [Address(RVA = "0x1746E90", Offset = "0x1745890", VA = "0x181746E90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F42 token=0x6016F42 RVA=0x1746E90"); }
    }

    [Token(Token = "0x1400049A")]
    public event Action<PointerEventData> OnHoverEnd
    {
        [Token(Token = "0x6016F43")]
        [Address(RVA = "0x1746FA0", Offset = "0x17459A0", VA = "0x181746FA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F43 token=0x6016F43 RVA=0x1746FA0"); }
        [Token(Token = "0x6016F44")]
        [Address(RVA = "0x17470B0", Offset = "0x1745AB0", VA = "0x1817470B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F44 token=0x6016F44 RVA=0x17470B0"); }
    }

    [Token(Token = "0x6016F45")]
    [Address(RVA = "0x17471C0", Offset = "0x1745BC0", VA = "0x1817471C0")]
    public void Init([CanBeNull] Action<PointerEventData> onHoverStart, [CanBeNull] Action<PointerEventData> onHoverEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F45 token=0x6016F45 RVA=0x17471C0");
    }

    [Token(Token = "0x6016F46")]
    [Address(RVA = "0x89ACC0", Offset = "0x8996C0", VA = "0x18089ACC0", Slot = "4")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F46 token=0x6016F46 RVA=0x89ACC0");
    }

    [Token(Token = "0x6016F47")]
    [Address(RVA = "0x7D6090", Offset = "0x7D4A90", VA = "0x1807D6090", Slot = "5")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F47 token=0x6016F47 RVA=0x7D6090");
    }

    [Token(Token = "0x6016F48")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HoverTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F48 token=0x6016F48 RVA=0x6C3700");
    }
}
