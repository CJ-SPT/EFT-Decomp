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

[Token(Token = "0x2003C6E")]
[UsedImplicitly]
public sealed class OutsideClickDetector : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4013873")]
    [FieldOffset(Offset = "0x20")]
    private bool _hover;

    [Token(Token = "0x4013874")]
    [FieldOffset(Offset = "0x28")]
    private readonly BindableEvent _onOutsideClick;

    [Token(Token = "0x17003A6A")]
    public IBindableEvent OnOutsideClick
    {
        [Token(Token = "0x6016FA6")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA6 token=0x6016FA6 RVA=0x7246A0"); }
    }

    [Token(Token = "0x6016FA7")]
    [Address(RVA = "0x174B260", Offset = "0x1749C60", VA = "0x18174B260")]
    [UsedImplicitly]
    private void OnApplicationFocus(bool hasFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA7 token=0x6016FA7 RVA=0x174B260");
    }

    [Token(Token = "0x6016FA8")]
    [Address(RVA = "0x174B290", Offset = "0x1749C90", VA = "0x18174B290")]
    [UsedImplicitly]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA8 token=0x6016FA8 RVA=0x174B290");
    }

    [Token(Token = "0x6016FA9")]
    [Address(RVA = "0x174B3B0", Offset = "0x1749DB0", VA = "0x18174B3B0")]
    [UsedImplicitly]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA9 token=0x6016FA9 RVA=0x174B3B0");
    }

    [Token(Token = "0x6016FAA")]
    [Address(RVA = "0xA1EC80", Offset = "0xA1D680", VA = "0x180A1EC80", Slot = "4")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FAA token=0x6016FAA RVA=0xA1EC80");
    }

    [Token(Token = "0x6016FAB")]
    [Address(RVA = "0x174B3B0", Offset = "0x1749DB0", VA = "0x18174B3B0", Slot = "5")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FAB token=0x6016FAB RVA=0x174B3B0");
    }

    [Token(Token = "0x6016FAC")]
    [Address(RVA = "0x174B3C0", Offset = "0x1749DC0", VA = "0x18174B3C0")]
    public OutsideClickDetector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FAC token=0x6016FAC RVA=0x174B3C0");
    }
}
