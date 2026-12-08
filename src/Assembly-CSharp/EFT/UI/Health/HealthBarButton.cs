// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Health;

[Token(Token = "0x2003F87")]
public sealed class HealthBarButton
    : UIElement,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IDropHandler,
        IPointerClickHandler
{
    [Token(Token = "0x4014990")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _highlighted;

    [Token(Token = "0x4014991")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _normal;

    [Token(Token = "0x4014992")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x4014993")]
    [FieldOffset(Offset = "0x78")]
    private EBodyPart _bodyPart;

    [Token(Token = "0x4014994")]
    [FieldOffset(Offset = "0x80")]
    private IHealthController _healthController;

    [Token(Token = "0x4014995")]
    [FieldOffset(Offset = "0x88")]
    private ItemUiContext _uiContext;

    [Token(Token = "0x60183A2")]
    [Address(RVA = "0x18D7850", Offset = "0x18D6250", VA = "0x1818D7850")]
    public void Show(IHealthController healthController, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A2 token=0x60183A2 RVA=0x18D7850");
    }

    [Token(Token = "0x60183A3")]
    [Address(RVA = "0x18D7990", Offset = "0x18D6390", VA = "0x1818D7990", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A3 token=0x60183A3 RVA=0x18D7990");
    }

    [Token(Token = "0x60183A4")]
    [Address(RVA = "0x18D7BC0", Offset = "0x18D65C0", VA = "0x1818D7BC0", Slot = "21")]
    public void OnDrop([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A4 token=0x60183A4 RVA=0x18D7BC0");
    }

    [Token(Token = "0x60183A5")]
    [Address(RVA = "0x18D7D10", Offset = "0x18D6710", VA = "0x1818D7D10")]
    private void OnDraggingStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A5 token=0x60183A5 RVA=0x18D7D10");
    }

    [Token(Token = "0x60183A6")]
    [Address(RVA = "0x18D7D90", Offset = "0x18D6790", VA = "0x1818D7D90", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A6 token=0x60183A6 RVA=0x18D7D90");
    }

    [Token(Token = "0x60183A7")]
    [Address(RVA = "0x746D40", Offset = "0x745740", VA = "0x180746D40", Slot = "22")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A7 token=0x60183A7 RVA=0x746D40");
    }

    [Token(Token = "0x60183A8")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public HealthBarButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A8 token=0x60183A8 RVA=0xBD6320");
    }

    [Token(Token = "0x60183A9")]
    [Address(RVA = "0x18D7DA0", Offset = "0x18D67A0", VA = "0x1818D7DA0")]
    static HealthBarButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A9 token=0x60183A9 RVA=0x18D7DA0");
    }
}
