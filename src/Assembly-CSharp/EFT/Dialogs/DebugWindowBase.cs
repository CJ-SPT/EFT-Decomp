// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Dialogs;

[Token(Token = "0x200344C")]
public abstract class DebugWindowBase : UIElement
{
    [Token(Token = "0x4010B98")]
    private const int RESIZE_HANDLE_SIZE = 25;

    [Token(Token = "0x4010B99")]
    [FieldOffset(Offset = "0x70")]
    private Rect _windowRect;

    [Token(Token = "0x4010B9A")]
    [FieldOffset(Offset = "0x80")]
    protected Rect _collapsedRect;

    [Token(Token = "0x4010B9B")]
    [FieldOffset(Offset = "0x90")]
    private bool _isResizing;

    [Token(Token = "0x4010B9C")]
    [FieldOffset(Offset = "0x91")]
    private bool _isCollapsed;

    [Token(Token = "0x4010B9D")]
    [FieldOffset(Offset = "0x92")]
    private bool _isDragging;

    [Token(Token = "0x4010B9E")]
    [FieldOffset(Offset = "0x94")]
    private Vector2 _resizeStartPosition;

    [Token(Token = "0x4010B9F")]
    [FieldOffset(Offset = "0x9C")]
    private bool _initialized;

    [Token(Token = "0x4010BA0")]
    [FieldOffset(Offset = "0xA0")]
    protected Vector2 ScrollPosition;

    [Token(Token = "0x170033F3")]
    protected abstract string Title
    {
        [Token(Token = "0x6013D49")]
        get;
    }

    [Token(Token = "0x170033F4")]
    protected virtual Rect DefaultWindowRect
    {
        [Token(Token = "0x6013D4A")]
        [Address(RVA = "0x12A9540", Offset = "0x12A7F40", VA = "0x1812A9540", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D4A token=0x6013D4A RVA=0x12A9540"); }
    }

    [Token(Token = "0x170033F5")]
    protected virtual Vector2 MinWindowSize
    {
        [Token(Token = "0x6013D4B")]
        [Address(RVA = "0x12A9560", Offset = "0x12A7F60", VA = "0x1812A9560", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D4B token=0x6013D4B RVA=0x12A9560"); }
    }

    [Token(Token = "0x170033F6")]
    protected virtual Vector2 CollapsedSize
    {
        [Token(Token = "0x6013D4C")]
        [Address(RVA = "0x12A9580", Offset = "0x12A7F80", VA = "0x1812A9580", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D4C token=0x6013D4C RVA=0x12A9580"); }
    }

    [Token(Token = "0x170033F7")]
    protected virtual bool UseScrollView
    {
        [Token(Token = "0x6013D4D")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "23")]
        get
        {
            // Reimplemented token=0x06013D4D nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6013D4E")]
    [Address(RVA = "0x12A95A0", Offset = "0x12A7FA0", VA = "0x1812A95A0")]
    private void InitIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D4E token=0x6013D4E RVA=0x12A95A0");
    }

    [Token(Token = "0x6013D4F")]
    [Address(RVA = "0x12A96A0", Offset = "0x12A80A0", VA = "0x1812A96A0")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D4F token=0x6013D4F RVA=0x12A96A0");
    }

    [Token(Token = "0x6013D50")]
    [Address(RVA = "0x12A9C50", Offset = "0x12A8650", VA = "0x1812A9C50")]
    private void DrawCollapsedWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D50 token=0x6013D50 RVA=0x12A9C50");
    }

    [Token(Token = "0x6013D51")]
    [Address(RVA = "0x12A9E60", Offset = "0x12A8860", VA = "0x1812A9E60")]
    private void HandleResize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D51 token=0x6013D51 RVA=0x12A9E60");
    }

    [Token(Token = "0x6013D52")]
    [Address(RVA = "0x12AA2F0", Offset = "0x12A8CF0", VA = "0x1812AA2F0")]
    private void HandleDrag(Rect headerRect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D52 token=0x6013D52 RVA=0x12AA2F0");
    }

    [Token(Token = "0x6013D53")]
    [Address(RVA = "0x12AA690", Offset = "0x12A9090", VA = "0x1812AA690")]
    private void HandleCollapsedDrag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D53 token=0x6013D53 RVA=0x12AA690");
    }

    [Token(Token = "0x6013D54")]
    [Address(RVA = "0x12AAAA0", Offset = "0x12A94A0", VA = "0x1812AAAA0")]
    private void ClampWindowToScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D54 token=0x6013D54 RVA=0x12AAAA0");
    }

    [Token(Token = "0x6013D55")]
    [Address(RVA = "0x12AABD0", Offset = "0x12A95D0", VA = "0x1812AABD0")]
    private void ClampCollapsedToScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D55 token=0x6013D55 RVA=0x12AABD0");
    }

    [Token(Token = "0x6013D56")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    protected virtual void DrawHeaderLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D56 token=0x6013D56 RVA=0x6C2000");
    }

    [Token(Token = "0x6013D57")]
    protected abstract void DrawBody();

    [Token(Token = "0x6013D58")]
    [Address(RVA = "0x12AAD10", Offset = "0x12A9710", VA = "0x1812AAD10")]
    protected DebugWindowBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D58 token=0x6013D58 RVA=0x12AAD10");
    }
}
