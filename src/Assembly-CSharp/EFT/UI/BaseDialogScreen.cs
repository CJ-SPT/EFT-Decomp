// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B65")]
public abstract class BaseDialogScreen<TController, TScreen> : EftScreen<TController, TScreen>
    where TController : EftDialogScreenController<TController, TScreen>
    where TScreen : BaseDialogScreen<TController, TScreen>
{
    [Token(Token = "0x401329F")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<KeyCode, int> _hotkeyMapping;

    [Token(Token = "0x40132A0")]
    [FieldOffset(Offset = "0x0")]
    protected ClientDialogController dialogController;

    [Token(Token = "0x40132A1")]
    [FieldOffset(Offset = "0x0")]
    protected double lastDialogRedrawUnix;

    [Token(Token = "0x170039C9")]
    protected virtual bool CanHandleInput
    {
        [Token(Token = "0x6016979")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016979 token=0x6016979 RVA=unavailable"); }
    }

    [Token(Token = "0x170039CA")]
    protected virtual bool CanSkipAnimation
    {
        [Token(Token = "0x601697A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601697A token=0x601697A RVA=unavailable"); }
    }

    [Token(Token = "0x601697B")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601697B token=0x601697B RVA=unavailable");
    }

    [Token(Token = "0x601697C")]
    public override void Show(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601697C token=0x601697C RVA=unavailable");
    }

    [Token(Token = "0x601697D")]
    private void HandleKeyboardInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601697D token=0x601697D RVA=unavailable");
    }

    [Token(Token = "0x601697E")]
    private void OnDialogChangedHandler(BaseTraderDialog newDialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601697E token=0x601697E RVA=unavailable");
    }

    [Token(Token = "0x601697F")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601697F token=0x601697F RVA=unavailable");
    }

    [Token(Token = "0x6016980")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016980 token=0x6016980 RVA=unavailable");
    }

    [Token(Token = "0x6016981")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016981 token=0x6016981 RVA=unavailable");
    }

    [Token(Token = "0x6016982")]
    protected BaseDialogScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016982 token=0x6016982 RVA=unavailable");
    }

    [Token(Token = "0x6016983")]
    [CompilerGenerated]
    private void _003CShow_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016983 token=0x6016983 RVA=unavailable");
    }
}
