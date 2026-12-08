// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200390F")]
public class StretchArea
    : MonoBehaviour,
        IDragHandler,
        IEventSystemHandler,
        IPointerDownHandler,
        IPointerUpHandler,
        IPointerEnterHandler,
        IPointerExitHandler
{
    [Token(Token = "0x2003910")]
    [Flags]
    public enum EStretchAreaType
    {
        [Token(Token = "0x40125C0")]
        Top = 1,

        [Token(Token = "0x40125C1")]
        Bottom = 2,

        [Token(Token = "0x40125C2")]
        Left = 4,

        [Token(Token = "0x40125C3")]
        Right = 8,

        [Token(Token = "0x40125C4")]
        TopLeft = Top | Left,

        [Token(Token = "0x40125C5")]
        TopRight = Top | Right,

        [Token(Token = "0x40125C6")]
        BottomLeft = Bottom | Left,

        [Token(Token = "0x40125C7")]
        BottomRight = Bottom | Right,
    }

    [NonSerialized]
    [Token(Token = "0x40125B1")]
    [FieldOffset(Offset = "0x20")]
    public readonly BindableEvent<ECursorType?> OnCursorChange;

    [NonSerialized]
    [Token(Token = "0x40125B2")]
    [FieldOffset(Offset = "0x28")]
    public readonly BindableEvent<ECursorType?> OnForcedCursorChange;

    [Token(Token = "0x40125B3")]
    [FieldOffset(Offset = "0x30")]
    private EStretchAreaType _areaType;

    [Token(Token = "0x40125B4")]
    [FieldOffset(Offset = "0x38")]
    private LayoutElement _stretchableObject;

    [Token(Token = "0x40125B5")]
    [FieldOffset(Offset = "0x40")]
    private RectTransform _rootTransform;

    [Token(Token = "0x40125B6")]
    [FieldOffset(Offset = "0x48")]
    private RectTransform _stretchableTransform;

    [Token(Token = "0x40125B7")]
    [FieldOffset(Offset = "0x50")]
    private Vector2 _maxSize;

    [Token(Token = "0x40125B8")]
    [FieldOffset(Offset = "0x58")]
    private ECursorType _cursor;

    [Token(Token = "0x40125B9")]
    [FieldOffset(Offset = "0x5C")]
    private ECursorType _previousCursor;

    [Token(Token = "0x40125BA")]
    [FieldOffset(Offset = "0x60")]
    private bool _horizontal;

    [Token(Token = "0x40125BB")]
    [FieldOffset(Offset = "0x61")]
    private bool _vertical;

    [Token(Token = "0x40125BC")]
    [FieldOffset(Offset = "0x64")]
    private Vector2 _multiplier;

    [Token(Token = "0x40125BD")]
    [FieldOffset(Offset = "0x6C")]
    private Vector2 _pivot;

    [Token(Token = "0x40125BE")]
    [FieldOffset(Offset = "0x74")]
    private Vector2 _lastPosition;

    [Token(Token = "0x6015D4B")]
    [Address(RVA = "0x1566920", Offset = "0x1565320", VA = "0x181566920")]
    public void Init(EStretchAreaType areaType, RectTransform rootTransform, LayoutElement stretchableObject, Vector2 maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D4B token=0x6015D4B RVA=0x1566920");
    }

    [Token(Token = "0x6015D4C")]
    [Address(RVA = "0x1566C40", Offset = "0x1565640", VA = "0x181566C40", Slot = "4")]
    public void OnDrag([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D4C token=0x6015D4C RVA=0x1566C40");
    }

    [Token(Token = "0x6015D4D")]
    [Address(RVA = "0x1567430", Offset = "0x1565E30", VA = "0x181567430", Slot = "5")]
    public void OnPointerDown([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D4D token=0x6015D4D RVA=0x1567430");
    }

    [Token(Token = "0x6015D4E")]
    [Address(RVA = "0x15674E0", Offset = "0x1565EE0", VA = "0x1815674E0", Slot = "6")]
    public void OnPointerUp([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D4E token=0x6015D4E RVA=0x15674E0");
    }

    [Token(Token = "0x6015D4F")]
    [Address(RVA = "0x1567540", Offset = "0x1565F40", VA = "0x181567540", Slot = "7")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D4F token=0x6015D4F RVA=0x1567540");
    }

    [Token(Token = "0x6015D50")]
    [Address(RVA = "0x15675D0", Offset = "0x1565FD0", VA = "0x1815675D0", Slot = "8")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D50 token=0x6015D50 RVA=0x15675D0");
    }

    [Token(Token = "0x6015D51")]
    [Address(RVA = "0x1567630", Offset = "0x1566030", VA = "0x181567630")]
    public StretchArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D51 token=0x6015D51 RVA=0x1567630");
    }
}
