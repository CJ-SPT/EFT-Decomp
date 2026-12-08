// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x200002F")]
public sealed class FilteredList<TSource> : IBindableList<TSource>, IEnumerable<TSource>, IEnumerable
{
    [Token(Token = "0x4000089")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TSource> m_ItemAdded;

    [Token(Token = "0x400008A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TSource> m_ItemRemoved;

    [Token(Token = "0x400008B")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<TSource>> m_ItemsAdded;

    [Token(Token = "0x400008C")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<TSource>> m_ItemsRemoved;

    [Token(Token = "0x400008D")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_AllItemsRemoved;

    [Token(Token = "0x400008E")]
    [FieldOffset(Offset = "0x0")]
    private readonly Predicate<TSource> _predicate;

    [Token(Token = "0x400008F")]
    [FieldOffset(Offset = "0x0")]
    private readonly IBindableList<TSource> _source;

    [Token(Token = "0x14000021")]
    public event Action<TSource> ItemAdded
    {
        [Token(Token = "0x600011C")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011C token=0x600011C RVA=unavailable"); }
        [Token(Token = "0x600011D")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011D token=0x600011D RVA=unavailable"); }
    }

    [Token(Token = "0x14000022")]
    public event Action<TSource> ItemRemoved
    {
        [Token(Token = "0x600011E")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011E token=0x600011E RVA=unavailable"); }
        [Token(Token = "0x600011F")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011F token=0x600011F RVA=unavailable"); }
    }

    [Token(Token = "0x14000023")]
    public event Action<IEnumerable<TSource>> ItemsAdded
    {
        [Token(Token = "0x6000120")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000120 token=0x6000120 RVA=unavailable"); }
        [Token(Token = "0x6000121")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000121 token=0x6000121 RVA=unavailable"); }
    }

    [Token(Token = "0x14000024")]
    public event Action<IEnumerable<TSource>> ItemsRemoved
    {
        [Token(Token = "0x6000122")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000122 token=0x6000122 RVA=unavailable"); }
        [Token(Token = "0x6000123")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000123 token=0x6000123 RVA=unavailable"); }
    }

    [Token(Token = "0x14000025")]
    public event Action AllItemsRemoved
    {
        [Token(Token = "0x6000124")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000124 token=0x6000124 RVA=unavailable"); }
        [Token(Token = "0x6000125")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000125 token=0x6000125 RVA=unavailable"); }
    }

    [Token(Token = "0x6000126")]
    public FilteredList(IBindableList<TSource> source, Predicate<TSource> predicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000126 token=0x6000126 RVA=unavailable");
    }

    [Token(Token = "0x6000127")]
    public IEnumerator<TSource> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000127 token=0x6000127 RVA=unavailable");
    }

    [Token(Token = "0x6000128")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000128 token=0x6000128 RVA=unavailable");
    }

    [Token(Token = "0x6000129")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__17_0(TSource item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000129 token=0x6000129 RVA=unavailable");
    }

    [Token(Token = "0x600012A")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__17_1(IEnumerable<TSource> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012A token=0x600012A RVA=unavailable");
    }

    [Token(Token = "0x600012B")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__17_5(TSource item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012B token=0x600012B RVA=unavailable");
    }

    [Token(Token = "0x600012C")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__17_2(TSource item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012C token=0x600012C RVA=unavailable");
    }

    [Token(Token = "0x600012D")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__17_3(IEnumerable<TSource> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012D token=0x600012D RVA=unavailable");
    }

    [Token(Token = "0x600012E")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__17_6(TSource item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012E token=0x600012E RVA=unavailable");
    }

    [Token(Token = "0x600012F")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__17_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012F token=0x600012F RVA=unavailable");
    }

    [Token(Token = "0x6000130")]
    [CompilerGenerated]
    private bool _003CGetEnumerator_003Eb__18_0(TSource x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000130 token=0x6000130 RVA=unavailable");
    }
}
