// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Diz.Binding;

[Token(Token = "0x2000028")]
public sealed class ConvertedBindableList<TSource, TResult> : BindableList<TResult>, IDisposable
{
    [Token(Token = "0x2000029")]
    private sealed class IndexItem
    {
        [Token(Token = "0x400007B")]
        [FieldOffset(Offset = "0x0")]
        public TResult ResultItem;

        [Token(Token = "0x400007C")]
        [FieldOffset(Offset = "0x0")]
        public IBindableList<TSource> Source;

        [Token(Token = "0x60000FE")]
        public IndexItem()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FE token=0x60000FE RVA=unavailable");
        }
    }

    [Token(Token = "0x200002A")]
    public delegate bool Converter(TSource sourceItem, out TResult resultItem);

    [Token(Token = "0x200002B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400007D")]
        [FieldOffset(Offset = "0x0")]
        public ConvertedBindableList<TSource, TResult> _003C_003E4__this;

        [Token(Token = "0x400007E")]
        [FieldOffset(Offset = "0x0")]
        public IBindableList<TSource> source;

        [Token(Token = "0x6000103")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000103 token=0x6000103 RVA=unavailable");
        }

        [Token(Token = "0x6000104")]
        internal void _003CAddSource_003Eg__OnItemsRemovedHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000104 token=0x6000104 RVA=unavailable");
        }

        [Token(Token = "0x6000105")]
        internal void _003CAddSource_003Eg__OnItemsAddedHandler_007C1(IEnumerable<TSource> items)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000105 token=0x6000105 RVA=unavailable");
        }

        [Token(Token = "0x6000106")]
        internal void _003CAddSource_003Eg__OnItemAddedHandler_007C2(TSource item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000106 token=0x6000106 RVA=unavailable");
        }

        [Token(Token = "0x6000107")]
        internal void _003CAddSource_003Eg__OnItemUpdatedHandler_007C3(TSource item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000107 token=0x6000107 RVA=unavailable");
        }

        [Token(Token = "0x6000108")]
        internal void _003CAddSource_003Eg__Unsubscriber_007C4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000108 token=0x6000108 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000078")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<IBindableList<TSource>, Action> _sources;

    [Token(Token = "0x4000079")]
    [FieldOffset(Offset = "0x0")]
    private readonly Converter _converter;

    [Token(Token = "0x400007A")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<TSource, IndexItem> _index;

    [Token(Token = "0x60000F3")]
    public ConvertedBindableList(IBindableList<TSource> source, Converter converter, [CanBeNull] Comparison<TResult> comparer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F3 token=0x60000F3 RVA=unavailable");
    }

    [Token(Token = "0x60000F4")]
    public void AddSource(IBindableList<TSource> source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F4 token=0x60000F4 RVA=unavailable");
    }

    [Token(Token = "0x60000F5")]
    public void RemoveSource(BindableList<TSource> source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F5 token=0x60000F5 RVA=unavailable");
    }

    [Token(Token = "0x60000F6")]
    private void AddItem(IBindableList<TSource> source, TSource item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F6 token=0x60000F6 RVA=unavailable");
    }

    [Token(Token = "0x60000F7")]
    private void UpdateItem(IBindableList<TSource> source, TSource item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F7 token=0x60000F7 RVA=unavailable");
    }

    [Token(Token = "0x60000F8")]
    private void OnItemRemovedHandler(TSource item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F8 token=0x60000F8 RVA=unavailable");
    }

    [Token(Token = "0x60000F9")]
    private void AddItems(IBindableList<TSource> source, IEnumerable<TSource> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F9 token=0x60000F9 RVA=unavailable");
    }

    [Token(Token = "0x60000FA")]
    private void RemoveItems(IBindableList<TSource> source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FA token=0x60000FA RVA=unavailable");
    }

    [Token(Token = "0x60000FB")]
    private bool GetOrCreateResultItem(IBindableList<TSource> source, TSource item, out TResult resultItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FB token=0x60000FB RVA=unavailable");
    }

    [Token(Token = "0x60000FC")]
    public override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FC token=0x60000FC RVA=unavailable");
    }

    [Token(Token = "0x60000FD")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FD token=0x60000FD RVA=unavailable");
    }
}
