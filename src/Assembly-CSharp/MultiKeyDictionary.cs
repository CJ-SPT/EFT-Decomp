// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Threading;
using Il2CppDummyDll;

[Token(Token = "0x200066F")]
public class MultiKeyDictionary<K, L, V>
{
    [Token(Token = "0x400271C")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<K, V> _baseDictionary;

    [Token(Token = "0x400271D")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<K, L> _primaryToSubkeyMapping;

    [Token(Token = "0x400271E")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<L, K> _subDictionary;

    [Token(Token = "0x400271F")]
    [FieldOffset(Offset = "0x0")]
    private readonly ReaderWriterLockSlim readerWriterLock;

    [Token(Token = "0x17000835")]
    public V this[L subKey]
    {
        [Token(Token = "0x60030C1")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C1 token=0x60030C1 RVA=unavailable"); }
    }

    [Token(Token = "0x17000836")]
    public V this[K primaryKey]
    {
        [Token(Token = "0x60030C2")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C2 token=0x60030C2 RVA=unavailable"); }
    }

    [Token(Token = "0x17000837")]
    public List<V> Values
    {
        [Token(Token = "0x60030C3")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C3 token=0x60030C3 RVA=unavailable"); }
    }

    [Token(Token = "0x17000838")]
    public int Count
    {
        [Token(Token = "0x60030C4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C4 token=0x60030C4 RVA=unavailable"); }
    }

    [Token(Token = "0x60030C5")]
    public void Associate(L subKey, K primaryKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C5 token=0x60030C5 RVA=unavailable");
    }

    [Token(Token = "0x60030C6")]
    public bool TryGetValue(L subKey, out V val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C6 token=0x60030C6 RVA=unavailable");
    }

    [Token(Token = "0x60030C7")]
    public bool TryGetValue(K primaryKey, out V val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C7 token=0x60030C7 RVA=unavailable");
    }

    [Token(Token = "0x60030C8")]
    public bool ContainsKey(L subKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C8 token=0x60030C8 RVA=unavailable");
    }

    [Token(Token = "0x60030C9")]
    public bool ContainsKey(K primaryKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030C9 token=0x60030C9 RVA=unavailable");
    }

    [Token(Token = "0x60030CA")]
    public void Remove(K primaryKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030CA token=0x60030CA RVA=unavailable");
    }

    [Token(Token = "0x60030CB")]
    public void Remove(L subKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030CB token=0x60030CB RVA=unavailable");
    }

    [Token(Token = "0x60030CC")]
    public void Add(K primaryKey, V val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030CC token=0x60030CC RVA=unavailable");
    }

    [Token(Token = "0x60030CD")]
    public void Add(K primaryKey, L subKey, V val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030CD token=0x60030CD RVA=unavailable");
    }

    [Token(Token = "0x60030CE")]
    public V[] CloneValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030CE token=0x60030CE RVA=unavailable");
    }

    [Token(Token = "0x60030CF")]
    public K[] ClonePrimaryKeys()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030CF token=0x60030CF RVA=unavailable");
    }

    [Token(Token = "0x60030D0")]
    public L[] CloneSubKeys()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030D0 token=0x60030D0 RVA=unavailable");
    }

    [Token(Token = "0x60030D1")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030D1 token=0x60030D1 RVA=unavailable");
    }

    [Token(Token = "0x60030D2")]
    public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030D2 token=0x60030D2 RVA=unavailable");
    }

    [Token(Token = "0x60030D3")]
    public MultiKeyDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030D3 token=0x60030D3 RVA=unavailable");
    }
}
