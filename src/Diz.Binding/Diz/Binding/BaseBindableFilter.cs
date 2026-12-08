// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x200001D")]
public abstract class BaseBindableFilter<T> : BaseBindable<T>
{
    [Token(Token = "0x4000041")]
    [FieldOffset(Offset = "0x0")]
    protected Action[] Subscriptions;

    [Token(Token = "0x60000D0")]
    public void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D0 token=0x60000D0 RVA=unavailable");
    }

    [Token(Token = "0x60000D1")]
    protected void SetSubscriptions(params Action[] subscriptions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D1 token=0x60000D1 RVA=unavailable");
    }

    [Token(Token = "0x60000D2")]
    public override Action Bind(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D2 token=0x60000D2 RVA=unavailable");
    }

    [Token(Token = "0x60000D3")]
    public override Action BindWithoutValue(ICheckChanges handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D3 token=0x60000D3 RVA=unavailable");
    }

    [Token(Token = "0x60000D4")]
    protected override void Unbind(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D4 token=0x60000D4 RVA=unavailable");
    }

    [Token(Token = "0x60000D5")]
    protected abstract void Connect();

    [Token(Token = "0x60000D6")]
    protected BaseBindableFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D6 token=0x60000D6 RVA=unavailable");
    }
}
