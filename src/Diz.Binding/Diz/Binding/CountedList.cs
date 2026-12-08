// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x200002D")]
public sealed class CountedList<TSource, TKey> : IBindableList<Counted<TSource>>, IEnumerable<Counted<TSource>>, IEnumerable
{
    [Token(Token = "0x200002E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x4000087")]
        [FieldOffset(Offset = "0x0")]
        public Func<TSource, TKey> keySelector;

        [Token(Token = "0x4000088")]
        [FieldOffset(Offset = "0x0")]
        public CountedList<TSource, TKey> _003C_003E4__this;

        [Token(Token = "0x6000117")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000117 token=0x6000117 RVA=unavailable");
        }

        [Token(Token = "0x6000118")]
        internal void _003C_002Ector_003Eg__AddElement_007C0(TSource element)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000118 token=0x6000118 RVA=unavailable");
        }

        [Token(Token = "0x6000119")]
        internal void _003C_002Ector_003Eg__RemoveElement_007C1(TSource element)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000119 token=0x6000119 RVA=unavailable");
        }

        [Token(Token = "0x600011A")]
        internal void _003C_002Ector_003Eb__2(IEnumerable<TSource> elements)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011A token=0x600011A RVA=unavailable");
        }

        [Token(Token = "0x600011B")]
        internal void _003C_002Ector_003Eb__3(IEnumerable<TSource> elements)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011B token=0x600011B RVA=unavailable");
        }
    }

    [Token(Token = "0x4000081")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<Counted<TSource>> m_ItemAdded;

    [Token(Token = "0x4000082")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<Counted<TSource>> m_ItemRemoved;

    [Token(Token = "0x4000083")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<Counted<TSource>>> m_ItemsAdded;

    [Token(Token = "0x4000084")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<Counted<TSource>>> m_ItemsRemoved;

    [Token(Token = "0x4000085")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_AllItemsRemoved;

    [Token(Token = "0x4000086")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<TKey, Counted<TSource>> _items;

    [Token(Token = "0x1400001C")]
    public event Action<Counted<TSource>> ItemAdded
    {
        [Token(Token = "0x600010A")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010A token=0x600010A RVA=unavailable"); }
        [Token(Token = "0x600010B")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010B token=0x600010B RVA=unavailable"); }
    }

    [Token(Token = "0x1400001D")]
    public event Action<Counted<TSource>> ItemRemoved
    {
        [Token(Token = "0x600010C")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010C token=0x600010C RVA=unavailable"); }
        [Token(Token = "0x600010D")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010D token=0x600010D RVA=unavailable"); }
    }

    [Token(Token = "0x1400001E")]
    public event Action<IEnumerable<Counted<TSource>>> ItemsAdded
    {
        [Token(Token = "0x600010E")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010E token=0x600010E RVA=unavailable"); }
        [Token(Token = "0x600010F")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010F token=0x600010F RVA=unavailable"); }
    }

    [Token(Token = "0x1400001F")]
    public event Action<IEnumerable<Counted<TSource>>> ItemsRemoved
    {
        [Token(Token = "0x6000110")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000110 token=0x6000110 RVA=unavailable"); }
        [Token(Token = "0x6000111")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000111 token=0x6000111 RVA=unavailable"); }
    }

    [Token(Token = "0x14000020")]
    public event Action AllItemsRemoved
    {
        [Token(Token = "0x6000112")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000112 token=0x6000112 RVA=unavailable"); }
        [Token(Token = "0x6000113")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000113 token=0x6000113 RVA=unavailable"); }
    }

    [Token(Token = "0x6000114")]
    public CountedList(IBindableList<TSource> source, Func<TSource, TKey> keySelector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000114 token=0x6000114 RVA=unavailable");
    }

    [Token(Token = "0x6000115")]
    public IEnumerator<Counted<TSource>> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000115 token=0x6000115 RVA=unavailable");
    }

    [Token(Token = "0x6000116")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000116 token=0x6000116 RVA=unavailable");
    }
}
