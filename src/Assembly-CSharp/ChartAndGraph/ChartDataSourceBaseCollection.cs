// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChartAndGraph.DataSource;
using Il2CppDummyDll;

namespace ChartAndGraph;

[Token(Token = "0x2001670")]
public abstract class ChartDataSourceBaseCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable
    where T : class, IDataItem
{
    [Token(Token = "0x4008679")]
    [FieldOffset(Offset = "0x0")]
    private Dictionary<string, T> mNameToItem;

    [Token(Token = "0x400867A")]
    [FieldOffset(Offset = "0x0")]
    private List<T> mItems;

    [Token(Token = "0x400867B")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<string, IDataItem> m_NameChanged;

    [Token(Token = "0x400867C")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private EventHandler m_OrderChanged;

    [Token(Token = "0x400867D")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m_ItemRemoved;

    [Token(Token = "0x1700153D")]
    protected abstract string ItemTypeName
    {
        [Token(Token = "0x60090CB")]
        get;
    }

    [Token(Token = "0x1700153E")]
    public T this[int index]
    {
        [Token(Token = "0x60090D5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D5 token=0x60090D5 RVA=unavailable"); }
    }

    [Token(Token = "0x1700153F")]
    public T this[string name]
    {
        [Token(Token = "0x60090D6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D6 token=0x60090D6 RVA=unavailable"); }
    }

    [Token(Token = "0x17001540")]
    public int Count
    {
        [Token(Token = "0x60090DB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090DB token=0x60090DB RVA=unavailable"); }
    }

    [Token(Token = "0x17001541")]
    public bool IsReadOnly
    {
        [Token(Token = "0x60090DC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090DC token=0x60090DC RVA=unavailable"); }
    }

    [Token(Token = "0x14000174")]
    public event Action<string, IDataItem> NameChanged
    {
        [Token(Token = "0x60090CF")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090CF token=0x60090CF RVA=unavailable"); }
        [Token(Token = "0x60090D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D0 token=0x60090D0 RVA=unavailable"); }
    }

    [Token(Token = "0x14000175")]
    public event EventHandler OrderChanged
    {
        [Token(Token = "0x60090D1")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D1 token=0x60090D1 RVA=unavailable"); }
        [Token(Token = "0x60090D2")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D2 token=0x60090D2 RVA=unavailable"); }
    }

    [Token(Token = "0x14000176")]
    public event Action<T> ItemRemoved
    {
        [Token(Token = "0x60090D3")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D3 token=0x60090D3 RVA=unavailable"); }
        [Token(Token = "0x60090D4")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D4 token=0x60090D4 RVA=unavailable"); }
    }

    [Token(Token = "0x60090CC")]
    public void Add(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090CC token=0x60090CC RVA=unavailable");
    }

    [Token(Token = "0x60090CD")]
    public bool TryGetIndexByName(string name, out int result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090CD token=0x60090CD RVA=unavailable");
    }

    [Token(Token = "0x60090CE")]
    public void Insert(int index, T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090CE token=0x60090CE RVA=unavailable");
    }

    [Token(Token = "0x60090D7")]
    private void NameChangedHandler(string prevName, IDataItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D7 token=0x60090D7 RVA=unavailable");
    }

    [Token(Token = "0x60090D8")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D8 token=0x60090D8 RVA=unavailable");
    }

    [Token(Token = "0x60090D9")]
    public bool Contains(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090D9 token=0x60090D9 RVA=unavailable");
    }

    [Token(Token = "0x60090DA")]
    public void CopyTo(T[] array, int arrayIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090DA token=0x60090DA RVA=unavailable");
    }

    [Token(Token = "0x60090DD")]
    public bool Remove(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090DD token=0x60090DD RVA=unavailable");
    }

    [Token(Token = "0x60090DE")]
    public IEnumerator<T> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090DE token=0x60090DE RVA=unavailable");
    }

    [Token(Token = "0x60090DF")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090DF token=0x60090DF RVA=unavailable");
    }

    [Token(Token = "0x60090E0")]
    protected ChartDataSourceBaseCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090E0 token=0x60090E0 RVA=unavailable");
    }
}
