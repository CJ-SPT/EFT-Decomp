// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Net;
using Il2CppDummyDll;

namespace Comfort.Communication;

[Token(Token = "0x2000076")]
public interface ICommunicator
{
    [Token(Token = "0x17000041")]
    IConnection Connection
    {
        [Token(Token = "0x6000252")]
        get;
        [Token(Token = "0x6000253")]
        set;
    }

    [Token(Token = "0x1400000C")]
    event Action<string> OnError;

    [Token(Token = "0x6000254")]
    long Add<T>(T obj)
        where T : class;

    [Token(Token = "0x6000255")]
    long AddUnreliable<T>(T obj)
        where T : class;

    [Token(Token = "0x6000256")]
    bool Remove<T>()
        where T : class;

    [Token(Token = "0x6000257")]
    bool Remove<T>(T obj)
        where T : class;

    [Token(Token = "0x6000258")]
    bool Remove<T>(long index)
        where T : class;

    [Token(Token = "0x6000259")]
    bool TryRemove<T>()
        where T : class;

    [Token(Token = "0x600025A")]
    bool TryRemove<T>(T obj)
        where T : class;

    [Token(Token = "0x600025B")]
    bool TryRemove<T>(long index)
        where T : class;

    [Token(Token = "0x600025C")]
    T Get<T>()
        where T : class;

    [Token(Token = "0x600025D")]
    T Get<T>(long index)
        where T : class;

    [Token(Token = "0x600025E")]
    T TryGet<T>()
        where T : class;

    [Token(Token = "0x600025F")]
    T TryGet<T>(long index)
        where T : class;
}
