// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;

namespace Diz.Utils;

[Token(Token = "0x2000021")]
public class SimpleProgress<T> : IProgress<T>
{
    [Token(Token = "0x400006F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Action<T> _handler;

    [Token(Token = "0x4000070")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly CancellationToken _cancellationToken;

    [Token(Token = "0x600008F")]
    public SimpleProgress(Action<T> handler, [Optional] CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008F token=0x600008F RVA=unavailable");
    }

    [Token(Token = "0x6000090")]
    public void Report(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000090 token=0x6000090 RVA=unavailable");
    }
}
