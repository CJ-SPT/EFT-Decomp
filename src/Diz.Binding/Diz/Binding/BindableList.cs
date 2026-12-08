// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x200000E")]
public class BindableList<T> : IBindableListWithEvent<T>, IBindableList<T>, IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
{
    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m_ItemAdded;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m_ItemRemoved;

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<T>> m_ItemsAdded;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IEnumerable<T>> m_ItemsRemoved;

    [Token(Token = "0x4000017")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_AllItemsRemoved;

    [Token(Token = "0x4000018")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m_ItemUpdated;

    [Token(Token = "0x4000019")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool IsExceptionSafe__BackingField;

    [Token(Token = "0x400001A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly BindableEvent ItemsChanged__BackingField;

    [Token(Token = "0x400001B")]
    [FieldOffset(Offset = "0x0")]
    public readonly BindableState<int> CountChanged;

    [Token(Token = "0x400001C")]
    [FieldOffset(Offset = "0x0")]
    protected List<T> List;

    [Token(Token = "0x400001D")]
    [FieldOffset(Offset = "0x0")]
    private readonly Comparison<T> _comparer;

    [Token(Token = "0x400001E")]
    [FieldOffset(Offset = "0x0")]
    private readonly bool _sorted;

    [Token(Token = "0x17000006")]
    public bool IsExceptionSafe
    {
        [Token(Token = "0x6000053")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000053 token=0x6000053 RVA=unavailable"); }
        [Token(Token = "0x6000054")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000054 token=0x6000054 RVA=unavailable"); }
    }

    [Token(Token = "0x17000007")]
    public BindableEvent ItemsChanged
    {
        [Token(Token = "0x6000055")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000055 token=0x6000055 RVA=unavailable"); }
    }

    [Token(Token = "0x17000008")]
    public int Count
    {
        [Token(Token = "0x6000056")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000056 token=0x6000056 RVA=unavailable"); }
    }

    [Token(Token = "0x17000009")]
    public bool IsReadOnly
    {
        [Token(Token = "0x6000057")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000057 token=0x6000057 RVA=unavailable"); }
    }

    [Token(Token = "0x1700000A")]
    public T this[int index]
    {
        [Token(Token = "0x6000058")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=unavailable"); }
        [Token(Token = "0x6000059")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=unavailable"); }
    }

    [Token(Token = "0x1700000B")]
    public T this[T item]
    {
        [Token(Token = "0x600005A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=unavailable"); }
        [Token(Token = "0x600005B")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=unavailable"); }
    }

    [Token(Token = "0x1400000D")]
    public event Action<T> ItemAdded
    {
        [Token(Token = "0x6000047")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=unavailable"); }
        [Token(Token = "0x6000048")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=unavailable"); }
    }

    [Token(Token = "0x1400000E")]
    public event Action<T> ItemRemoved
    {
        [Token(Token = "0x6000049")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=unavailable"); }
        [Token(Token = "0x600004A")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=unavailable"); }
    }

    [Token(Token = "0x1400000F")]
    public event Action<IEnumerable<T>> ItemsAdded
    {
        [Token(Token = "0x600004B")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=unavailable"); }
        [Token(Token = "0x600004C")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=unavailable"); }
    }

    [Token(Token = "0x14000010")]
    public event Action<IEnumerable<T>> ItemsRemoved
    {
        [Token(Token = "0x600004D")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=unavailable"); }
        [Token(Token = "0x600004E")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=unavailable"); }
    }

    [Token(Token = "0x14000011")]
    public event Action AllItemsRemoved
    {
        [Token(Token = "0x600004F")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=unavailable"); }
        [Token(Token = "0x6000050")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=unavailable"); }
    }

    [Token(Token = "0x14000012")]
    public event Action<T> ItemUpdated
    {
        [Token(Token = "0x6000051")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=unavailable"); }
        [Token(Token = "0x6000052")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=unavailable"); }
    }

    [Token(Token = "0x600005C")]
    public BindableList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=unavailable");
    }

    [Token(Token = "0x600005D")]
    public BindableList(IEnumerable<T> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=unavailable");
    }

    [Token(Token = "0x600005E")]
    protected BindableList(Comparison<T> comparer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=unavailable");
    }

    [Token(Token = "0x600005F")]
    public void CopyTo(T[] array, int arrayIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=unavailable");
    }

    [Token(Token = "0x6000060")]
    protected void UpdateItem(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=unavailable");
    }

    [Token(Token = "0x6000061")]
    public virtual bool Remove(T existingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=unavailable");
    }

    [Token(Token = "0x6000062")]
    public int IndexOf(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=unavailable");
    }

    [Token(Token = "0x6000063")]
    public void Insert(int index, T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=unavailable");
    }

    [Token(Token = "0x6000064")]
    public void RemoveAt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000064 token=0x6000064 RVA=unavailable");
    }

    [Token(Token = "0x6000065")]
    public virtual void Add(T newItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=unavailable");
    }

    [Token(Token = "0x6000066")]
    public void AddRange(IEnumerable<T> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000066 token=0x6000066 RVA=unavailable");
    }

    [Token(Token = "0x6000067")]
    public virtual void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000067 token=0x6000067 RVA=unavailable");
    }

    [Token(Token = "0x6000068")]
    public bool Contains(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000068 token=0x6000068 RVA=unavailable");
    }

    [Token(Token = "0x6000069")]
    public IEnumerator<T> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000069 token=0x6000069 RVA=unavailable");
    }

    [Token(Token = "0x600006A")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006A token=0x600006A RVA=unavailable");
    }

    [Token(Token = "0x600006B")]
    private void ItemAddedInvoke(T obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006B token=0x600006B RVA=unavailable");
    }

    [Token(Token = "0x600006C")]
    private void ItemRemovedInvoke(T obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=unavailable");
    }

    [Token(Token = "0x600006D")]
    private void ItemsAddedInvoke(IEnumerable<T> obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006D token=0x600006D RVA=unavailable");
    }

    [Token(Token = "0x600006E")]
    private void ItemsRemovedInvoke(IEnumerable<T> obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006E token=0x600006E RVA=unavailable");
    }

    [Token(Token = "0x600006F")]
    private void AllItemsRemovedInvoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006F token=0x600006F RVA=unavailable");
    }

    [Token(Token = "0x6000070")]
    private void ItemUpdatedInvoke(T obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000070 token=0x6000070 RVA=unavailable");
    }

    [Token(Token = "0x6000071")]
    [CompilerGenerated]
    private bool _003CAddRange_003Eb__49_0(T x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000071 token=0x6000071 RVA=unavailable");
    }
}
