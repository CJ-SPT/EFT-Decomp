// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20009B4")]
public class DictionaryListHydra<TKey, TValue>
{
    [Token(Token = "0x20009B5")]
    public struct ValuesEnumerator
    {
        [Token(Token = "0x400385D")]
        [FieldOffset(Offset = "0x0")]
        private List<TValue> _list;

        [Token(Token = "0x60045C9")]
        public ValuesEnumerator(List<TValue> list)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C9 token=0x60045C9 RVA=unavailable");
        }

        [Token(Token = "0x60045CA")]
        public List<TValue>.Enumerator GetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045CA token=0x60045CA RVA=unavailable");
        }
    }

    [Token(Token = "0x400385B")]
    [FieldOffset(Offset = "0x0")]
    private Dictionary<TKey, TValue> _access;

    [Token(Token = "0x400385C")]
    [FieldOffset(Offset = "0x0")]
    private List<TValue> _iteration;

    [Token(Token = "0x17000B06")]
    public int Count
    {
        [Token(Token = "0x60045BD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045BD token=0x60045BD RVA=unavailable"); }
    }

    [Token(Token = "0x60045BC")]
    public DictionaryListHydra(int capacity = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045BC token=0x60045BC RVA=unavailable");
    }

    [Token(Token = "0x60045BE")]
    public TValue GetByKey(TKey key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045BE token=0x60045BE RVA=unavailable");
    }

    [Token(Token = "0x60045BF")]
    public bool ContainsKey(TKey key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045BF token=0x60045BF RVA=unavailable");
    }

    [Token(Token = "0x60045C0")]
    public bool TryGetByKey(TKey key, out TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C0 token=0x60045C0 RVA=unavailable");
    }

    [Token(Token = "0x60045C1")]
    public TValue GetByIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C1 token=0x60045C1 RVA=unavailable");
    }

    [Token(Token = "0x60045C2")]
    public void Add(TKey key, TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C2 token=0x60045C2 RVA=unavailable");
    }

    [Token(Token = "0x60045C3")]
    private void DirectAdd(TKey key, TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C3 token=0x60045C3 RVA=unavailable");
    }

    [Token(Token = "0x60045C4")]
    public TValue AddOrReplace(TKey key, TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C4 token=0x60045C4 RVA=unavailable");
    }

    [Token(Token = "0x60045C5")]
    public bool Remove(TKey key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C5 token=0x60045C5 RVA=unavailable");
    }

    [Token(Token = "0x60045C6")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C6 token=0x60045C6 RVA=unavailable");
    }

    [Token(Token = "0x60045C7")]
    public IEnumerable<TValue> Where(Func<TValue, bool> predicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C7 token=0x60045C7 RVA=unavailable");
    }

    [Token(Token = "0x60045C8")]
    public ValuesEnumerator GetValuesEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045C8 token=0x60045C8 RVA=unavailable");
    }
}
