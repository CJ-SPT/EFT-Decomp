// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042D9")]
public abstract class SerializedDictionary<TValue> : MonoBehaviour
    where TValue : class
{
    [Token(Token = "0x4015915")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected List<SerializableKeyValuePair<TValue>> entries;

    [Token(Token = "0x4015916")]
    [FieldOffset(Offset = "0x0")]
    protected Dictionary<string, TValue> _dictionary;

    [Token(Token = "0x17003F47")]
    public int Count
    {
        [Token(Token = "0x601958A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601958A token=0x601958A RVA=unavailable"); }
    }

    [Token(Token = "0x17003F48")]
    public TValue this[string key]
    {
        [Token(Token = "0x601958B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601958B token=0x601958B RVA=unavailable"); }
        [Token(Token = "0x601958C")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601958C token=0x601958C RVA=unavailable"); }
    }

    [Token(Token = "0x601957F")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601957F token=0x601957F RVA=unavailable");
    }

    [Token(Token = "0x6019580")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019580 token=0x6019580 RVA=unavailable");
    }

    [Token(Token = "0x6019581")]
    protected virtual void InitializeDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019581 token=0x6019581 RVA=unavailable");
    }

    [Token(Token = "0x6019582")]
    public void Add(string key, TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019582 token=0x6019582 RVA=unavailable");
    }

    [Token(Token = "0x6019583")]
    public void Set(string key, TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019583 token=0x6019583 RVA=unavailable");
    }

    [Token(Token = "0x6019584")]
    public bool Remove(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019584 token=0x6019584 RVA=unavailable");
    }

    [Token(Token = "0x6019585")]
    public bool TryGetValue(string key, out TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019585 token=0x6019585 RVA=unavailable");
    }

    [Token(Token = "0x6019586")]
    public bool ContainsKey(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019586 token=0x6019586 RVA=unavailable");
    }

    [Token(Token = "0x6019587")]
    public List<string> GetAllKeys()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019587 token=0x6019587 RVA=unavailable");
    }

    [Token(Token = "0x6019588")]
    public List<TValue> GetAllValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019588 token=0x6019588 RVA=unavailable");
    }

    [Token(Token = "0x6019589")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019589 token=0x6019589 RVA=unavailable");
    }

    [Token(Token = "0x601958D")]
    protected SerializedDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601958D token=0x601958D RVA=unavailable");
    }
}
