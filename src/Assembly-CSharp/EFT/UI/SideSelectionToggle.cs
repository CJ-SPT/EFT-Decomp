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

[Token(Token = "0x2003C7A")]
public class SideSelectionToggle : Toggle
{
    [Token(Token = "0x40138B2")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private EPlayerSide _side;

    [Token(Token = "0x40138B3")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private AnimatedToggle _sideSelectionToggle;

    [NonSerialized]
    [Token(Token = "0x40138B4")]
    [FieldOffset(Offset = "0x138")]
    public readonly BindableEvent<bool> OnHover;

    [Token(Token = "0x40138B5")]
    [FieldOffset(Offset = "0x140")]
    private Action<EPlayerSide> _onSelectedAction;

    [Token(Token = "0x6016FF2")]
    [Address(RVA = "0x17504C0", Offset = "0x174EEC0", VA = "0x1817504C0")]
    public void Init(Action<EPlayerSide> onSelectedAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FF2 token=0x6016FF2 RVA=0x17504C0");
    }

    [Token(Token = "0x6016FF3")]
    [Address(RVA = "0x17505D0", Offset = "0x174EFD0", VA = "0x1817505D0")]
    private void OnToggleSelected(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FF3 token=0x6016FF3 RVA=0x17505D0");
    }

    [Token(Token = "0x6016FF4")]
    [Address(RVA = "0x1750660", Offset = "0x174F060", VA = "0x181750660", Slot = "34")]
    public override void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FF4 token=0x6016FF4 RVA=0x1750660");
    }

    [Token(Token = "0x6016FF5")]
    [Address(RVA = "0x1750700", Offset = "0x174F100", VA = "0x181750700", Slot = "35")]
    public override void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FF5 token=0x6016FF5 RVA=0x1750700");
    }

    [Token(Token = "0x6016FF6")]
    [Address(RVA = "0x17507A0", Offset = "0x174F1A0", VA = "0x1817507A0")]
    public SideSelectionToggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FF6 token=0x6016FF6 RVA=0x17507A0");
    }
}
