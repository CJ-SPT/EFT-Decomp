// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003742")]
[UsedImplicitly]
public sealed class DragRotator : UIElement, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
    [Token(Token = "0x4011B7A")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [UsedImplicitly]
    private Transform _target;

    [Token(Token = "0x4011B7B")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [UsedImplicitly]
    private int _horizontalSpeed;

    [Token(Token = "0x4011B7C")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    [UsedImplicitly]
    private int _verticalSpeed;

    [Token(Token = "0x4011B7D")]
    [FieldOffset(Offset = "0x80")]
    private Graphic _graphic;

    [Token(Token = "0x4011B7E")]
    [FieldOffset(Offset = "0x88")]
    private Vector2 _startPos;

    [Token(Token = "0x4011B7F")]
    [FieldOffset(Offset = "0x90")]
    private Vector2 _lastRotation;

    [Token(Token = "0x4011B80")]
    [FieldOffset(Offset = "0x98")]
    private Vector2 _newRotation;

    [Token(Token = "0x17003765")]
    public Vector2 Rotation
    {
        [Token(Token = "0x60152E7")]
        [Address(RVA = "0x1488880", Offset = "0x1487280", VA = "0x181488880")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152E7 token=0x60152E7 RVA=0x1488880"); }
    }

    [Token(Token = "0x60152E8")]
    [Address(RVA = "0x1488890", Offset = "0x1487290", VA = "0x181488890")]
    [UsedImplicitly]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152E8 token=0x60152E8 RVA=0x1488890");
    }

    [Token(Token = "0x60152E9")]
    [Address(RVA = "0x1488A10", Offset = "0x1487410", VA = "0x181488A10", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIDragHandler_002EOnDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152E9 token=0x60152E9 RVA=0x1488A10");
    }

    [Token(Token = "0x60152EA")]
    [Address(RVA = "0x1488B60", Offset = "0x1487560", VA = "0x181488B60")]
    private void Rotate(Vector2 angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152EA token=0x60152EA RVA=0x1488B60");
    }

    [Token(Token = "0x60152EB")]
    [Address(RVA = "0x1488E70", Offset = "0x1487870", VA = "0x181488E70", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIBeginDragHandler_002EOnBeginDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152EB token=0x60152EB RVA=0x1488E70");
    }

    [Token(Token = "0x60152EC")]
    [Address(RVA = "0x1488EB0", Offset = "0x14878B0", VA = "0x181488EB0", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIEndDragHandler_002EOnEndDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152EC token=0x60152EC RVA=0x1488EB0");
    }

    [Token(Token = "0x60152ED")]
    [Address(RVA = "0x1488EF0", Offset = "0x14878F0", VA = "0x181488EF0")]
    public DragRotator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152ED token=0x60152ED RVA=0x1488EF0");
    }
}
