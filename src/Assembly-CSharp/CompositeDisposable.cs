// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine.Events;

[Token(Token = "0x2000A0F")]
public class CompositeDisposable : IDisposable
{
    [Token(Token = "0x2000A10")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4003C5B")]
        [FieldOffset(Offset = "0x10")]
        public UnityEvent unityEvent;

        [Token(Token = "0x4003C5C")]
        [FieldOffset(Offset = "0x18")]
        public UnityAction handler;

        [Token(Token = "0x60047F3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047F3 token=0x60047F3 RVA=0x6C2000");
        }

        [Token(Token = "0x60047F4")]
        [Address(RVA = "0x1DCC180", Offset = "0x1DCAB80", VA = "0x181DCC180")]
        internal void _003CSubscribeEvent_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047F4 token=0x60047F4 RVA=0x1DCC180");
        }
    }

    [Token(Token = "0x2000A11")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0<T>
    {
        [Token(Token = "0x4003C5D")]
        [FieldOffset(Offset = "0x0")]
        public UnityEvent<T> unityEvent;

        [Token(Token = "0x4003C5E")]
        [FieldOffset(Offset = "0x0")]
        public UnityAction<T> handler;

        [Token(Token = "0x60047F5")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047F5 token=0x60047F5 RVA=unavailable");
        }

        [Token(Token = "0x60047F6")]
        internal void _003CSubscribeEvent_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047F6 token=0x60047F6 RVA=unavailable");
        }
    }

    [Token(Token = "0x4003C58")]
    [FieldOffset(Offset = "0x10")]
    private Action _oneCase;

    [Token(Token = "0x4003C59")]
    [FieldOffset(Offset = "0x18")]
    private List<Action> _destroys;

    [Token(Token = "0x4003C5A")]
    [FieldOffset(Offset = "0x20")]
    private CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x17000B31")]
    public CancellationToken CancellationToken
    {
        [Token(Token = "0x60047E1")]
        [Address(RVA = "0x1DCB760", Offset = "0x1DCA160", VA = "0x181DCB760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E1 token=0x60047E1 RVA=0x1DCB760"); }
    }

    [Token(Token = "0x60047E2")]
    [Address(RVA = "0xA46840", Offset = "0xA45240", VA = "0x180A46840")]
    public CompositeDisposable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E2 token=0x60047E2 RVA=0xA46840");
    }

    [Token(Token = "0x60047E3")]
    [Address(RVA = "0x1DCB890", Offset = "0x1DCA290", VA = "0x181DCB890")]
    public CompositeDisposable(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E3 token=0x60047E3 RVA=0x1DCB890");
    }

    [Token(Token = "0x60047E4")]
    [Address(RVA = "0x1DCB960", Offset = "0x1DCA360", VA = "0x181DCB960")]
    public void AddDisposable(Action destroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E4 token=0x60047E4 RVA=0x1DCB960");
    }

    [Token(Token = "0x60047E5")]
    public T AddDisposable<T>(T disposable)
        where T : class, IDisposable
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E5 token=0x60047E5 RVA=unavailable");
    }

    [Token(Token = "0x60047E6")]
    public void DisposeReference<T>(ref T disposable)
        where T : class, IDisposable
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E6 token=0x60047E6 RVA=unavailable");
    }

    [Token(Token = "0x60047E7")]
    [Address(RVA = "0x1DCBBA0", Offset = "0x1DCA5A0", VA = "0x181DCBBA0")]
    public void SubscribeEvent(UnityEvent unityEvent, UnityAction handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E7 token=0x60047E7 RVA=0x1DCBBA0");
    }

    [Token(Token = "0x60047E8")]
    public void SubscribeEvent<T>(UnityEvent<T> unityEvent, UnityAction<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E8 token=0x60047E8 RVA=unavailable");
    }

    [Token(Token = "0x60047E9")]
    [Address(RVA = "0x1DCBD20", Offset = "0x1DCA720", VA = "0x181DCBD20")]
    public void BindEvent(UnityEvent unityEvent, UnityAction handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E9 token=0x60047E9 RVA=0x1DCBD20");
    }

    [Token(Token = "0x60047EA")]
    public void BindEvent<T>(UnityEvent<T> unityEvent, UnityAction<T> handler, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047EA token=0x60047EA RVA=unavailable");
    }

    [Token(Token = "0x60047EB")]
    [Address(RVA = "0x1DCBD50", Offset = "0x1DCA750", VA = "0x181DCBD50")]
    public void SubscribeEvent(IBindableEvent bindableEvent, Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047EB token=0x60047EB RVA=0x1DCBD50");
    }

    [Token(Token = "0x60047EC")]
    public void SubscribeEvent<T>(IBindableEvent<T> bindableEvent, Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047EC token=0x60047EC RVA=unavailable");
    }

    [Token(Token = "0x60047ED")]
    [Address(RVA = "0x1DCBDD0", Offset = "0x1DCA7D0", VA = "0x181DCBDD0")]
    public void BindEvent(IBindableEvent bindableEvent, Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047ED token=0x60047ED RVA=0x1DCBDD0");
    }

    [Token(Token = "0x60047EE")]
    public void BindEvent<T>(IBindableEvent<T> bindableEvent, Action<T> handler, T defaultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047EE token=0x60047EE RVA=unavailable");
    }

    [Token(Token = "0x60047EF")]
    public void BindState<T>(IBindable<T> state, Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047EF token=0x60047EF RVA=unavailable");
    }

    [Token(Token = "0x60047F0")]
    public void SubscribeState<T>(IBindable<T> state, Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047F0 token=0x60047F0 RVA=unavailable");
    }

    [Token(Token = "0x60047F1")]
    [Address(RVA = "0x1DCBE50", Offset = "0x1DCA850", VA = "0x181DCBE50", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047F1 token=0x60047F1 RVA=0x1DCBE50");
    }

    [Token(Token = "0x60047F2")]
    [Address(RVA = "0x1DCC0A0", Offset = "0x1DCAAA0", VA = "0x181DCC0A0")]
    private void ClearCancellationToken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047F2 token=0x60047F2 RVA=0x1DCC0A0");
    }
}
