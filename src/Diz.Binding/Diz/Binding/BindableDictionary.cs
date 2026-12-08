// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Diz.Binding;

[Token(Token = "0x2000005")]
public class BindableDictionary<TK, TV>
    : IDictionary<TK, TV>,
        ICollection<KeyValuePair<TK, TV>>,
        IEnumerable<KeyValuePair<TK, TV>>,
        IEnumerable
{
    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TV> m_ItemAdded;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TV> m_ItemRemoved;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<TV>> m_ItemsAdded;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<TV>> m_ItemsRemoved;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_AllItemsRemoved;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x0")]
    private readonly BindableEvent OnItemsChanged;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<TK, TV> _dictionary;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x0")]
    private BindableDictionaryToListAdapter<TK, TV> _listAdapter;

    [Token(Token = "0x17000001")]
    public ICollection<TK> Keys
    {
        [Token(Token = "0x600001B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=unavailable"); }
    }

    [Token(Token = "0x17000002")]
    public ICollection<TV> Values
    {
        [Token(Token = "0x600001C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=unavailable"); }
    }

    [Token(Token = "0x17000003")]
    public int Count
    {
        [Token(Token = "0x600001D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=unavailable"); }
    }

    [Token(Token = "0x17000004")]
    public bool IsReadOnly
    {
        [Token(Token = "0x600001E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=unavailable"); }
    }

    [Token(Token = "0x17000005")]
    public virtual TV this[TK key]
    {
        [Token(Token = "0x600001F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=unavailable"); }
        [Token(Token = "0x6000020")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=unavailable"); }
    }

    [Token(Token = "0x14000006")]
    public event Action<TV> ItemAdded
    {
        [Token(Token = "0x6000010")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=unavailable"); }
        [Token(Token = "0x6000011")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=unavailable"); }
    }

    [Token(Token = "0x14000007")]
    public event Action<TV> ItemRemoved
    {
        [Token(Token = "0x6000012")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=unavailable"); }
        [Token(Token = "0x6000013")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=unavailable"); }
    }

    [Token(Token = "0x14000008")]
    public event Action<IEnumerable<TV>> ItemsAdded
    {
        [Token(Token = "0x6000014")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=unavailable"); }
        [Token(Token = "0x6000015")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=unavailable"); }
    }

    [Token(Token = "0x14000009")]
    public event Action<IEnumerable<TV>> ItemsRemoved
    {
        [Token(Token = "0x6000016")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=unavailable"); }
        [Token(Token = "0x6000017")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=unavailable"); }
    }

    [Token(Token = "0x1400000A")]
    public event Action AllItemsRemoved
    {
        [Token(Token = "0x6000018")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=unavailable"); }
        [Token(Token = "0x6000019")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=unavailable"); }
    }

    [Token(Token = "0x600001A")]
    protected BindableDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=unavailable");
    }

    [Token(Token = "0x6000021")]
    public IBindableList<TV> AsBindableList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=unavailable");
    }

    [Token(Token = "0x6000022")]
    public virtual bool Remove(TK existingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=unavailable");
    }

    [Token(Token = "0x6000023")]
    public bool TryGetValue(TK key, out TV value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=unavailable");
    }

    [Token(Token = "0x6000024")]
    public bool ContainsKey(TK key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=unavailable");
    }

    [Token(Token = "0x6000025")]
    public virtual void Add(TK key, [CanBeNull] TV value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=unavailable");
    }

    [Token(Token = "0x6000026")]
    public virtual void AddRange(IDictionary<TK, TV> dict)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=unavailable");
    }

    [Token(Token = "0x6000027")]
    public void Add(KeyValuePair<TK, TV> item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=unavailable");
    }

    [Token(Token = "0x6000028")]
    public virtual void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=unavailable");
    }

    [Token(Token = "0x6000029")]
    public bool Contains(KeyValuePair<TK, TV> item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=unavailable");
    }

    [Token(Token = "0x600002A")]
    public void CopyTo(KeyValuePair<TK, TV>[] array, int arrayIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=unavailable");
    }

    [Token(Token = "0x600002B")]
    public bool Remove(KeyValuePair<TK, TV> item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=unavailable");
    }

    [Token(Token = "0x600002C")]
    public IEnumerator<KeyValuePair<TK, TV>> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=unavailable");
    }

    [Token(Token = "0x600002D")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=unavailable");
    }
}
