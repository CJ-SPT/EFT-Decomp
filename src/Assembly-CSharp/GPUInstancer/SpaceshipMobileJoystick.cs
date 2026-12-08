// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GPUInstancer;

[Token(Token = "0x2001306")]
public class SpaceshipMobileJoystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
{
    [Token(Token = "0x40073CB")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public Vector3 inputDirection;

    [Token(Token = "0x40073CC")]
    [FieldOffset(Offset = "0x30")]
    private Image joystickBase;

    [Token(Token = "0x40073CD")]
    [FieldOffset(Offset = "0x38")]
    private Image joystick;

    [Token(Token = "0x40073CE")]
    [FieldOffset(Offset = "0x40")]
    private Vector2 dragPosition;

    [Token(Token = "0x6007B7B")]
    [Address(RVA = "0x227F850", Offset = "0x227E250", VA = "0x18227F850")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B7B token=0x6007B7B RVA=0x227F850");
    }

    [Token(Token = "0x6007B7C")]
    [Address(RVA = "0x227F9D0", Offset = "0x227E3D0", VA = "0x18227F9D0", Slot = "7")]
    public virtual void OnDrag(PointerEventData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B7C token=0x6007B7C RVA=0x227F9D0");
    }

    [Token(Token = "0x6007B7D")]
    [Address(RVA = "0x227FD20", Offset = "0x227E720", VA = "0x18227FD20", Slot = "8")]
    public virtual void OnPointerDown(PointerEventData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B7D token=0x6007B7D RVA=0x227FD20");
    }

    [Token(Token = "0x6007B7E")]
    [Address(RVA = "0x227FD40", Offset = "0x227E740", VA = "0x18227FD40", Slot = "9")]
    public virtual void OnPointerUp(PointerEventData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B7E token=0x6007B7E RVA=0x227FD40");
    }

    [Token(Token = "0x6007B7F")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SpaceshipMobileJoystick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B7F token=0x6007B7F RVA=0x6C3700");
    }
}
