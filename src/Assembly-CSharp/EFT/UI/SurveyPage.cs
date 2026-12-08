// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003ABA")]
public abstract class SurveyPage<T> : UIElement, IPage
{
    [Token(Token = "0x4012F37")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_backwardButtonPressed;

    [Token(Token = "0x4012F38")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_forwardButtonPressed;

    [Token(Token = "0x4012F39")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _backwardButton;

    [Token(Token = "0x4012F3A")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _forwardButton;

    [Token(Token = "0x1400047E")]
    public event Action backwardButtonPressed
    {
        [Token(Token = "0x601668D")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601668D token=0x601668D RVA=unavailable"); }
        [Token(Token = "0x601668E")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601668E token=0x601668E RVA=unavailable"); }
    }

    [Token(Token = "0x1400047F")]
    public event Action forwardButtonPressed
    {
        [Token(Token = "0x601668F")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601668F token=0x601668F RVA=unavailable"); }
        [Token(Token = "0x6016690")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016690 token=0x6016690 RVA=unavailable"); }
    }

    [Token(Token = "0x6016691")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016691 token=0x6016691 RVA=unavailable");
    }

    [Token(Token = "0x6016692")]
    public abstract void Show(T data);

    [Token(Token = "0x6016693")]
    protected SurveyPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016693 token=0x6016693 RVA=unavailable");
    }

    [Token(Token = "0x6016694")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016694 token=0x6016694 RVA=unavailable");
    }

    [Token(Token = "0x6016695")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__8_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016695 token=0x6016695 RVA=unavailable");
    }
}
