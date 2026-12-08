// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CA7")]
public class ViewList<TItem, TView> : TemplateList<TItem, TView>
    where TView : IUIView
{
    [Token(Token = "0x2003CA8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0
    {
        [Token(Token = "0x4013948")]
        [FieldOffset(Offset = "0x0")]
        public Func<TItem, TView> templateFactory;

        [Token(Token = "0x4013949")]
        [FieldOffset(Offset = "0x0")]
        public ViewList<TItem, TView> _003C_003E4__this;

        [Token(Token = "0x60170EE")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170EE token=0x60170EE RVA=unavailable");
        }

        [Token(Token = "0x60170EF")]
        internal TView _003C_002Ector_003Eg__ViewFactory_007C0(TItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170EF token=0x60170EF RVA=unavailable");
        }
    }

    [Token(Token = "0x2003CA9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x401394A")]
        [FieldOffset(Offset = "0x0")]
        public TView template;

        [Token(Token = "0x401394B")]
        [FieldOffset(Offset = "0x0")]
        public Transform container;

        [Token(Token = "0x60170F0")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170F0 token=0x60170F0 RVA=unavailable");
        }

        [Token(Token = "0x60170F1")]
        internal TView _003C_002Ector_003Eb__0(TItem arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170F1 token=0x60170F1 RVA=unavailable");
        }

        [Token(Token = "0x60170F2")]
        internal Transform _003C_002Ector_003Eb__1(TItem arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170F2 token=0x60170F2 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003CAA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x401394C")]
        [FieldOffset(Offset = "0x0")]
        public Transform container;

        [Token(Token = "0x60170F3")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170F3 token=0x60170F3 RVA=unavailable");
        }

        [Token(Token = "0x60170F4")]
        internal Transform _003C_002Ector_003Eb__0(TItem arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170F4 token=0x60170F4 RVA=unavailable");
        }
    }

    [Token(Token = "0x60170EA")]
    public ViewList(
        IEnumerable<TItem> items,
        Func<TItem, TView> templateFactory,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170EA token=0x60170EA RVA=unavailable");
    }

    [Token(Token = "0x60170EB")]
    public ViewList(IEnumerable<TItem> items, TView template, Transform container, Action<TItem, TView> showAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170EB token=0x60170EB RVA=unavailable");
    }

    [Token(Token = "0x60170EC")]
    public ViewList(IEnumerable<TItem> items, Func<TItem, TView> viewFactory, Transform container, Action<TItem, TView> showAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170EC token=0x60170EC RVA=unavailable");
    }

    [Token(Token = "0x60170ED")]
    private void InitList(
        IEnumerable<TItem> items,
        Func<TItem, TView> itemViewFactory,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction,
        bool destroyOnKill
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170ED token=0x60170ED RVA=unavailable");
    }
}
