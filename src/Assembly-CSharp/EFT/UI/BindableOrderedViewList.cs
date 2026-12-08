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

[Token(Token = "0x2003C55")]
public sealed class BindableOrderedViewList<TItem, TView> : BindableViewList<TItem, TView>
    where TView : IUIView
{
    [Serializable]
    [Token(Token = "0x2003C56")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013818")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013819")]
        [FieldOffset(Offset = "0x0")]
        public static Func<TItem, TItem> _003C_003E9__7_0;

        [Token(Token = "0x6016F03")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F03 token=0x6016F03 RVA=unavailable");
        }

        [Token(Token = "0x6016F04")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F04 token=0x6016F04 RVA=unavailable");
        }

        [Token(Token = "0x6016F05")]
        internal TItem _003COrderViewList_003Eb__7_0(TItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F05 token=0x6016F05 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003C57")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x401381A")]
        [FieldOffset(Offset = "0x0")]
        public TView template;

        [Token(Token = "0x401381B")]
        [FieldOffset(Offset = "0x0")]
        public Transform container;

        [Token(Token = "0x6016F06")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F06 token=0x6016F06 RVA=unavailable");
        }

        [Token(Token = "0x6016F07")]
        internal TView _003C_002Ector_003Eb__0(TItem arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F07 token=0x6016F07 RVA=unavailable");
        }

        [Token(Token = "0x6016F08")]
        internal Transform _003C_002Ector_003Eb__1(TItem arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F08 token=0x6016F08 RVA=unavailable");
        }
    }

    [Token(Token = "0x4013817")]
    [FieldOffset(Offset = "0x0")]
    private readonly IComparer<TItem> _comparer;

    [Token(Token = "0x6016EFC")]
    public BindableOrderedViewList(
        IBindableList<TItem> items,
        IComparer<TItem> comparer,
        TView template,
        Transform container,
        Action<TItem, TView> showAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EFC token=0x6016EFC RVA=unavailable");
    }

    [Token(Token = "0x6016EFD")]
    public BindableOrderedViewList(
        IBindableList<TItem> items,
        IComparer<TItem> comparer,
        Func<TItem, TView> templateFactory,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EFD token=0x6016EFD RVA=unavailable");
    }

    [Token(Token = "0x6016EFE")]
    protected override void AddItem(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EFE token=0x6016EFE RVA=unavailable");
    }

    [Token(Token = "0x6016EFF")]
    protected override void RemoveItem(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EFF token=0x6016EFF RVA=unavailable");
    }

    [Token(Token = "0x6016F00")]
    protected override void AddItems(IEnumerable<TItem> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F00 token=0x6016F00 RVA=unavailable");
    }

    [Token(Token = "0x6016F01")]
    protected override void RemoveAllItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F01 token=0x6016F01 RVA=unavailable");
    }

    [Token(Token = "0x6016F02")]
    private void OrderViewList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F02 token=0x6016F02 RVA=unavailable");
    }
}
