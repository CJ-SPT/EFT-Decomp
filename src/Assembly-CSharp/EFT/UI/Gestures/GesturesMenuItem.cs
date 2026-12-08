// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F9E")]
public sealed class GesturesMenuItem : GestureBaseItem
{
    [Token(Token = "0x4014A29")]
    [FieldOffset(Offset = "0x80")]
    public EInteraction Gesture;

    [Token(Token = "0x4014A2A")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _iconImage;

    [Token(Token = "0x4014A2B")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x4014A2C")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    [Space]
    private GameObject _bindObject;

    [Token(Token = "0x4014A2D")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _bindLabel;

    [Token(Token = "0x4014A2E")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _commandLabel;

    [Token(Token = "0x4014A2F")]
    [FieldOffset(Offset = "0xB0")]
    private Sprite _defaultBackground;

    [Token(Token = "0x4014A30")]
    [FieldOffset(Offset = "0xB8")]
    private Sprite _selectedBackground;

    [Token(Token = "0x4014A31")]
    [FieldOffset(Offset = "0xC0")]
    private ECommand _command;

    [Token(Token = "0x17003CBC")]
    public Sprite Icon
    {
        [Token(Token = "0x6018453")]
        [Address(RVA = "0x18E5600", Offset = "0x18E4000", VA = "0x1818E5600")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018453 token=0x6018453 RVA=0x18E5600"); }
    }

    [Token(Token = "0x17003CBD")]
    public override int ItemIndex
    {
        [Token(Token = "0x6018454")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018454 token=0x6018454 RVA=0xA53B50"); }
    }

    [Token(Token = "0x6018455")]
    [Address(RVA = "0x18E5630", Offset = "0x18E4030", VA = "0x1818E5630")]
    public void Show(Sprite defaultSubColor, Sprite selectedSubColor, GestureCommands binds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018455 token=0x6018455 RVA=0x18E5630");
    }

    [Token(Token = "0x6018456")]
    [Address(RVA = "0x18E5990", Offset = "0x18E4390", VA = "0x1818E5990", Slot = "23")]
    protected override void BindUpdatedHandler(GesturesMenu.UpdatedGestureBind bind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018456 token=0x6018456 RVA=0x18E5990");
    }

    [Token(Token = "0x6018457")]
    [Address(RVA = "0x18E5A80", Offset = "0x18E4480", VA = "0x1818E5A80", Slot = "24")]
    protected override void UnderPointerChanged(bool isUnderPointer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018457 token=0x6018457 RVA=0x18E5A80");
    }

    [Token(Token = "0x6018458")]
    [Address(RVA = "0x18DE650", Offset = "0x18DD050", VA = "0x1818DE650")]
    public GesturesMenuItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018458 token=0x6018458 RVA=0x18DE650");
    }

    [Token(Token = "0x6018459")]
    [Address(RVA = "0x18E5AB0", Offset = "0x18E44B0", VA = "0x1818E5AB0")]
    [CompilerGenerated]
    private bool _003CShow_003Eb__13_0(KeyValuePair<ECommand, int> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018459 token=0x6018459 RVA=0x18E5AB0");
    }
}
