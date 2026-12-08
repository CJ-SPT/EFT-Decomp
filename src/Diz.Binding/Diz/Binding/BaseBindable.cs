// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Diz.Binding;

[Token(Token = "0x2000019")]
public abstract class BaseBindable<T> : IBindable<T>
{
    [Token(Token = "0x200001A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x400003D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseBindable<T> _003C_003E4__this;

        [Token(Token = "0x400003E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<T> handler;

        [Token(Token = "0x60000C9")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C9 token=0x60000C9 RVA=unavailable");
        }

        [Token(Token = "0x60000CA")]
        internal void _003CSubscribe_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CA token=0x60000CA RVA=unavailable");
        }
    }

    [Token(Token = "0x200001B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x400003F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseBindable<T> _003C_003E4__this;

        [Token(Token = "0x4000040")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ICheckChanges handler;

        [Token(Token = "0x60000CB")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CB token=0x60000CB RVA=unavailable");
        }

        [Token(Token = "0x60000CC")]
        internal void _003CBindWithoutValue_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CC token=0x60000CC RVA=unavailable");
        }
    }

    [Token(Token = "0x4000037")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected T CurrentState;

    [Token(Token = "0x4000038")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly IEqualityComparer<T> _equalityComparer;

    [Token(Token = "0x4000039")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private List<Action<T>> _changedEvents;

    [Token(Token = "0x400003A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private List<ICheckChanges> _checkChanges;

    [Token(Token = "0x400003B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isUpdatingValue;

    [Token(Token = "0x400003C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Queue<Action<T>> _delayedUnSubs;

    [Token(Token = "0x17000013")]
    [CanBeNull]
    public IReadOnlyList<Action<T>> Handlers
    {
        [Token(Token = "0x60000BA")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BA token=0x60000BA RVA=unavailable"); }
    }

    [Token(Token = "0x17000014")]
    public bool HasHandlers
    {
        [Token(Token = "0x60000BB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BB token=0x60000BB RVA=unavailable"); }
    }

    [Token(Token = "0x17000015")]
    public bool HasCheckChanges
    {
        [Token(Token = "0x60000BC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BC token=0x60000BC RVA=unavailable"); }
    }

    [Token(Token = "0x17000016")]
    private List<Action<T>> ChangedEvents
    {
        [Token(Token = "0x60000BD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BD token=0x60000BD RVA=unavailable"); }
    }

    [Token(Token = "0x17000017")]
    private List<ICheckChanges> CheckChanges
    {
        [Token(Token = "0x60000BE")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BE token=0x60000BE RVA=unavailable"); }
    }

    [Token(Token = "0x17000018")]
    public virtual T Value
    {
        [Token(Token = "0x60000BF")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BF token=0x60000BF RVA=unavailable"); }
        [Token(Token = "0x60000C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C0 token=0x60000C0 RVA=unavailable"); }
    }

    [Token(Token = "0x60000B9")]
    protected BaseBindable([Optional] IEqualityComparer<T> equalityComparer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B9 token=0x60000B9 RVA=unavailable");
    }

    [Token(Token = "0x60000C1")]
    public virtual Action Bind(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C1 token=0x60000C1 RVA=unavailable");
    }

    [Token(Token = "0x60000C2")]
    public Action Subscribe(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C2 token=0x60000C2 RVA=unavailable");
    }

    [Token(Token = "0x60000C3")]
    protected virtual void Unbind(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C3 token=0x60000C3 RVA=unavailable");
    }

    [Token(Token = "0x60000C4")]
    public virtual Action BindWithoutValue(ICheckChanges handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C4 token=0x60000C4 RVA=unavailable");
    }

    [Token(Token = "0x60000C5")]
    protected void UpdateState(T newState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C5 token=0x60000C5 RVA=unavailable");
    }

    [Token(Token = "0x60000C6")]
    private bool IsValueEqualsToCurrentState(T newState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C6 token=0x60000C6 RVA=unavailable");
    }

    [Token(Token = "0x60000C7")]
    private void ThrowIfUpdatingValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C7 token=0x60000C7 RVA=unavailable");
    }

    [Token(Token = "0x60000C8")]
    public static implicit operator T(BaseBindable<T> setting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C8 token=0x60000C8 RVA=unavailable");
    }
}
