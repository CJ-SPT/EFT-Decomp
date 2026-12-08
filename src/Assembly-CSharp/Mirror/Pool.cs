// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Mirror;

[Token(Token = "0x20013C5")]
public class Pool<T>
{
    [Token(Token = "0x40078C7")]
    [FieldOffset(Offset = "0x0")]
    private readonly Stack<T> objects;

    [Token(Token = "0x40078C8")]
    [FieldOffset(Offset = "0x0")]
    private readonly Func<T> objectGenerator;

    [Token(Token = "0x170012D4")]
    public int Count
    {
        [Token(Token = "0x6008040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008040 token=0x6008040 RVA=unavailable"); }
    }

    [Token(Token = "0x600803D")]
    public Pool(Func<T> objectGenerator, int initialCapacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600803D token=0x600803D RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600803E")]
    public T Get()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600803E token=0x600803E RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600803F")]
    public void Return(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600803F token=0x600803F RVA=unavailable");
    }
}
