// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C59")]
public class BindableViewList<TItem, TView> : ViewList<TItem, TView>
    where TView : IUIView
{
    [Token(Token = "0x2003C5A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x4013822")]
        [FieldOffset(Offset = "0x0")]
        public TView template;

        [Token(Token = "0x4013823")]
        [FieldOffset(Offset = "0x0")]
        public Transform container;

        [Token(Token = "0x6016F18")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F18 token=0x6016F18 RVA=unavailable");
        }

        [Token(Token = "0x6016F19")]
        internal TView _003C_002Ector_003Eb__0(TItem arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F19 token=0x6016F19 RVA=unavailable");
        }

        [Token(Token = "0x6016F1A")]
        internal Transform _003C_002Ector_003Eb__1(TItem arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F1A token=0x6016F1A RVA=unavailable");
        }
    }

    [Token(Token = "0x4013820")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TItem> m_OnRemove;

    [Token(Token = "0x4013821")]
    [FieldOffset(Offset = "0x0")]
    private readonly IBindableList<TItem> _items;

    [Token(Token = "0x14000495")]
    public event Action<TItem> OnRemove
    {
        [Token(Token = "0x6016F0F")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F0F token=0x6016F0F RVA=unavailable"); }
        [Token(Token = "0x6016F10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F10 token=0x6016F10 RVA=unavailable"); }
    }

    [Token(Token = "0x6016F11")]
    public BindableViewList(IBindableList<TItem> items, TView template, Transform container, Action<TItem, TView> showAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F11 token=0x6016F11 RVA=unavailable");
    }

    [Token(Token = "0x6016F12")]
    protected BindableViewList(
        IBindableList<TItem> items,
        Func<TItem, TView> templateFactory,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F12 token=0x6016F12 RVA=unavailable");
    }

    [Token(Token = "0x6016F13")]
    protected virtual void AddItem(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F13 token=0x6016F13 RVA=unavailable");
    }

    [Token(Token = "0x6016F14")]
    protected virtual void RemoveItem(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F14 token=0x6016F14 RVA=unavailable");
    }

    [Token(Token = "0x6016F15")]
    protected virtual void AddItems(IEnumerable<TItem> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F15 token=0x6016F15 RVA=unavailable");
    }

    [Token(Token = "0x6016F16")]
    protected virtual void RemoveAllItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F16 token=0x6016F16 RVA=unavailable");
    }

    [Token(Token = "0x6016F17")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F17 token=0x6016F17 RVA=unavailable");
    }
}
