// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Communications;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C44")]
public sealed class UiRecorderController : UIInputNode
{
    [Token(Token = "0x40137C4")]
    [FieldOffset(Offset = "0x80")]
    private bool _isVisible;

    [Token(Token = "0x40137C5")]
    [FieldOffset(Offset = "0x81")]
    private bool _isActive;

    [Token(Token = "0x40137C6")]
    [FieldOffset(Offset = "0x88")]
    private Action _stopAction;

    [Token(Token = "0x40137C7")]
    [FieldOffset(Offset = "0x90")]
    private AudioSource _recorderAudioSource;

    [Token(Token = "0x40137C8")]
    [FieldOffset(Offset = "0x98")]
    private NotificationTapeProgress _activePlaybackNotification;

    [Token(Token = "0x6016E95")]
    [Address(RVA = "0x1741960", Offset = "0x1740360", VA = "0x181741960")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E95 token=0x6016E95 RVA=0x1741960");
    }

    [Token(Token = "0x6016E96")]
    [Address(RVA = "0x1741A70", Offset = "0x1740470", VA = "0x181741A70")]
    public void PlayTape(TapeItem tape, [CanBeNull] Action stopAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E96 token=0x6016E96 RVA=0x1741A70");
    }

    [Token(Token = "0x6016E97")]
    [Address(RVA = "0x1742190", Offset = "0x1740B90", VA = "0x181742190")]
    public void StopTape()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E97 token=0x6016E97 RVA=0x1742190");
    }

    [Token(Token = "0x6016E98")]
    [Address(RVA = "0x17424A0", Offset = "0x1740EA0", VA = "0x1817424A0")]
    private bool IsEnableOnScreen(EEftScreenType screenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E98 token=0x6016E98 RVA=0x17424A0");
    }

    [Token(Token = "0x6016E99")]
    [Address(RVA = "0x17424C0", Offset = "0x1740EC0", VA = "0x1817424C0")]
    private void ScreenChangeHandler(EEftScreenType screen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E99 token=0x6016E99 RVA=0x17424C0");
    }

    [Token(Token = "0x6016E9A")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E9A token=0x6016E9A RVA=0x6C36F0");
    }

    [Token(Token = "0x6016E9B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E9B token=0x6016E9B RVA=0x6C2000");
    }

    [Token(Token = "0x6016E9C")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E9C token=0x6016E9C RVA=0x6C36F0");
    }

    [Token(Token = "0x6016E9D")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public UiRecorderController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E9D token=0x6016E9D RVA=0xDC8C00");
    }

    [Token(Token = "0x6016E9E")]
    [Address(RVA = "0x1742510", Offset = "0x1740F10", VA = "0x181742510")]
    [CompilerGenerated]
    private void _003CInit_003Eb__5_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E9E token=0x6016E9E RVA=0x1742510");
    }
}
