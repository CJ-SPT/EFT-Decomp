// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002685")]
[RequireComponent(typeof(QTEController))]
public sealed class HideoutAreaQTEOverlay : UIScreen, IAreaSpecialActionScreen
{
    [Token(Token = "0x400D7B5")]
    [FieldOffset(Offset = "0x0")]
    public static QTEController QteController;

    [Token(Token = "0x400D7B6")]
    [FieldOffset(Offset = "0x90")]
    private HideoutCameraController _hideoutCameraController;

    [Token(Token = "0x600F173")]
    [Address(RVA = "0xDC88C0", Offset = "0xDC72C0", VA = "0x180DC88C0", Slot = "25")]
    public void Show(HideoutPlayerOwner player, AreaData areaData, HideoutScreenRear hideoutRear)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F173 token=0x600F173 RVA=0xDC88C0");
    }

    [Token(Token = "0x600F174")]
    [Address(RVA = "0xDC8A70", Offset = "0xDC7470", VA = "0x180DC8A70", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F174 token=0x600F174 RVA=0xDC8A70");
    }

    [Token(Token = "0x600F175")]
    [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F175 token=0x600F175 RVA=0xB5B000");
    }

    [Token(Token = "0x600F176")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public HideoutAreaQTEOverlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F176 token=0x600F176 RVA=0xDC8C00");
    }
}
