// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;

[Token(Token = "0x2000CF1")]
public class ProgressAggregator<T> : IProgress<T>
{
    [Token(Token = "0x4004CA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly int _systemCount;

    [Token(Token = "0x4004CA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly T[] _progress;

    [Token(Token = "0x4004CA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly CancellationToken _cancellationToken;

    [Token(Token = "0x4004CA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly INumericOperations<T> _numericOperations;

    [Token(Token = "0x4004CA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Action<T> _handler;

    [Token(Token = "0x6005909")]
    public ProgressAggregator(
        int systemCount,
        INumericOperations<T> numericOps,
        Action<T> handler,
        [Optional] CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005909 token=0x6005909 RVA=unavailable");
    }

    [Token(Token = "0x600590A")]
    public void UpdateProgress(int systemIndex, T progressValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600590A token=0x600590A RVA=unavailable");
    }

    [Token(Token = "0x600590B")]
    public void Report(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600590B token=0x600590B RVA=unavailable");
    }
}
