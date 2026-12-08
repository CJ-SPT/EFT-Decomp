// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C8C")]
public class UIElement : SerializedMonoBehaviour, IUIElement, IShowable, IUIView, IDisposable
{
    [Token(Token = "0x40138F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    protected readonly UIParent UI;

    [NonSerialized]
    [Token(Token = "0x40138F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private RectTransform _rectTransform;

    [Token(Token = "0x17003A83")]
    [CanBeNull]
    public GameObject GameObject
    {
        [Token(Token = "0x6017068")]
        [Address(RVA = "0x1754F40", Offset = "0x1753940", VA = "0x181754F40", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017068 token=0x6017068 RVA=0x1754F40"); }
    }

    [Token(Token = "0x17003A84")]
    protected RectTransform RectTransform
    {
        [Token(Token = "0x6017069")]
        [Address(RVA = "0x17550C0", Offset = "0x1753AC0", VA = "0x1817550C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017069 token=0x6017069 RVA=0x17550C0"); }
    }

    [Token(Token = "0x17003A85")]
    protected CancellationToken CancellationToken
    {
        [Token(Token = "0x601706A")]
        [Address(RVA = "0x1755180", Offset = "0x1753B80", VA = "0x181755180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601706A token=0x601706A RVA=0x1755180"); }
    }

    [Token(Token = "0x17003A86")]
    public virtual Transform Transform
    {
        [Token(Token = "0x601706B")]
        [Address(RVA = "0x80BD20", Offset = "0x80A720", VA = "0x18080BD20", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601706B token=0x601706B RVA=0x80BD20"); }
    }

    [Token(Token = "0x601706C")]
    [Address(RVA = "0x17551A0", Offset = "0x1753BA0", VA = "0x1817551A0", Slot = "16")]
    protected virtual void CorrectPosition([System.Runtime.InteropServices.Optional] MarginsRect margins)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601706C token=0x601706C RVA=0x17551A0");
    }

    [Token(Token = "0x601706D")]
    [Address(RVA = "0x1755340", Offset = "0x1753D40", VA = "0x181755340")]
    public void AddDisposable(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601706D token=0x601706D RVA=0x1755340");
    }

    [Token(Token = "0x601706E")]
    [Address(RVA = "0xD7C1A0", Offset = "0xD7ABA0", VA = "0x180D7C1A0", Slot = "14")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601706E token=0x601706E RVA=0xD7C1A0");
    }

    [Token(Token = "0x601706F")]
    [Address(RVA = "0xCEF960", Offset = "0xCEE360", VA = "0x180CEF960", Slot = "17")]
    public virtual void Display()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601706F token=0x601706F RVA=0xCEF960");
    }

    [Token(Token = "0x6017070")]
    [Address(RVA = "0x12B0990", Offset = "0x12AF390", VA = "0x1812B0990", Slot = "18")]
    public virtual void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017070 token=0x6017070 RVA=0x12B0990");
    }

    [Token(Token = "0x6017071")]
    [Address(RVA = "0xCEF960", Offset = "0xCEE360", VA = "0x180CEF960")]
    public void ShowGameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017071 token=0x6017071 RVA=0xCEF960");
    }

    [Token(Token = "0x6017072")]
    [Address(RVA = "0xBD95E0", Offset = "0xBD7FE0", VA = "0x180BD95E0")]
    public void HideGameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017072 token=0x6017072 RVA=0xBD95E0");
    }

    [Token(Token = "0x6017073")]
    [Address(RVA = "0x1755360", Offset = "0x1753D60", VA = "0x181755360")]
    public UIElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017073 token=0x6017073 RVA=0x1755360");
    }
}
