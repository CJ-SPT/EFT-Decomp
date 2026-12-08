// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Buffers;
using Il2CppDummyDll;

namespace EFT.Network.Tools;

[Token(Token = "0x2002D30")]
public struct DisposableArrayPool<T> : IDisposable
{
    [Token(Token = "0x400F3F5")]
    [FieldOffset(Offset = "0x0")]
    public ArrayPool<T> pool;

    [Token(Token = "0x400F3F6")]
    [FieldOffset(Offset = "0x0")]
    public T[] polledArray;

    [Token(Token = "0x60117D2")]
    public DisposableArrayPool(ArrayPool<T> pool, T[] polledArray)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117D2 token=0x60117D2 RVA=unavailable");
    }

    [Token(Token = "0x60117D3")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117D3 token=0x60117D3 RVA=unavailable");
    }
}
