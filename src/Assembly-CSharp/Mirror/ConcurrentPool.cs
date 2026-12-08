// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Concurrent;
using Il2CppDummyDll;

namespace Mirror;

[Token(Token = "0x20013C0")]
public class ConcurrentPool<T>
{
    [Token(Token = "0x40078C0")]
    [FieldOffset(Offset = "0x0")]
    private readonly ConcurrentBag<T> objects;

    [Token(Token = "0x40078C1")]
    [FieldOffset(Offset = "0x0")]
    private readonly Func<T> objectGenerator;

    [Token(Token = "0x170012D3")]
    public int Count
    {
        [Token(Token = "0x600802D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600802D token=0x600802D RVA=unavailable"); }
    }

    [Token(Token = "0x600802A")]
    public ConcurrentPool(Func<T> objectGenerator, int initialCapacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600802A token=0x600802A RVA=unavailable");
    }

    [Token(Token = "0x600802B")]
    public T Get()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600802B token=0x600802B RVA=unavailable");
    }

    [Token(Token = "0x600802C")]
    public void Return(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600802C token=0x600802C RVA=unavailable");
    }
}
