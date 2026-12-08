// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C96")]
public abstract class UIInputNode : InputNode, IUIElement, IShowable, IUIView, IDisposable
{
    [Token(Token = "0x4013917")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    protected readonly UIParent UI;

    [Token(Token = "0x4013918")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private RectTransform _rectTransform;

    [Token(Token = "0x17003A8B")]
    protected virtual RectTransform RectTransform
    {
        [Token(Token = "0x6017092")]
        [Address(RVA = "0x1758970", Offset = "0x1757370", VA = "0x181758970", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017092 token=0x6017092 RVA=0x1758970"); }
    }

    [Token(Token = "0x17003A8C")]
    public GameObject GameObject
    {
        [Token(Token = "0x601709B")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601709B token=0x601709B RVA=0x1229920"); }
    }

    [Token(Token = "0x17003A8D")]
    public Transform Transform
    {
        [Token(Token = "0x601709C")]
        [Address(RVA = "0x80BD20", Offset = "0x80A720", VA = "0x18080BD20", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601709C token=0x601709C RVA=0x80BD20"); }
    }

    [Token(Token = "0x6017093")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017093 token=0x6017093 RVA=0x6C2000");
    }

    [Token(Token = "0x6017094")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017094 token=0x6017094 RVA=0x6C36F0");
    }

    [Token(Token = "0x6017095")]
    [Address(RVA = "0x14D5870", Offset = "0x14D4270", VA = "0x1814D5870", Slot = "20")]
    public virtual void Display()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017095 token=0x6017095 RVA=0x14D5870");
    }

    [Token(Token = "0x6017096")]
    [Address(RVA = "0x1758A30", Offset = "0x1757430", VA = "0x181758A30", Slot = "21")]
    public virtual void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017096 token=0x6017096 RVA=0x1758A30");
    }

    [Token(Token = "0x6017097")]
    [Address(RVA = "0xCEF960", Offset = "0xCEE360", VA = "0x180CEF960", Slot = "22")]
    public virtual void ShowGameObject(bool instant = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017097 token=0x6017097 RVA=0xCEF960");
    }

    [Token(Token = "0x6017098")]
    [Address(RVA = "0xBD95E0", Offset = "0xBD7FE0", VA = "0x180BD95E0", Slot = "23")]
    public virtual void HideGameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017098 token=0x6017098 RVA=0xBD95E0");
    }

    [Token(Token = "0x6017099")]
    [Address(RVA = "0x1758A70", Offset = "0x1757470", VA = "0x181758A70")]
    protected void CorrectPosition([Optional] MarginsRect margins)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017099 token=0x6017099 RVA=0x1758A70");
    }

    [Token(Token = "0x601709A")]
    [Address(RVA = "0x1544870", Offset = "0x1543270", VA = "0x181544870", Slot = "18")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601709A token=0x601709A RVA=0x1544870");
    }

    [Token(Token = "0x601709D")]
    [Address(RVA = "0x1758C20", Offset = "0x1757620", VA = "0x181758C20")]
    protected UIInputNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601709D token=0x601709D RVA=0x1758C20");
    }
}
