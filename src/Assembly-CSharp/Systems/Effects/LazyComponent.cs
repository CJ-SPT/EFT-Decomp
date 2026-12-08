// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Systems.Effects;

[Token(Token = "0x2000FA2")]
public class LazyComponent<T>
    where T : Component
{
    [Token(Token = "0x40061AD")]
    [FieldOffset(Offset = "0x0")]
    private readonly MonoBehaviour _source;

    [Token(Token = "0x40061AE")]
    [FieldOffset(Offset = "0x0")]
    private T _component;

    [Token(Token = "0x40061AF")]
    [FieldOffset(Offset = "0x0")]
    private bool _initialized;

    [Token(Token = "0x17001047")]
    public T Component
    {
        [Token(Token = "0x60069C9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C9 token=0x60069C9 RVA=unavailable"); }
    }

    [Token(Token = "0x60069C4")]
    public bool Equals(LazyComponent<T> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C4 token=0x60069C4 RVA=unavailable");
    }

    [Token(Token = "0x60069C5")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C5 token=0x60069C5 RVA=unavailable");
    }

    [Token(Token = "0x60069C6")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C6 token=0x60069C6 RVA=unavailable");
    }

    [Token(Token = "0x60069C7")]
    public LazyComponent(MonoBehaviour source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C7 token=0x60069C7 RVA=unavailable");
    }

    [Token(Token = "0x60069C8")]
    private void EnsureInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069C8 token=0x60069C8 RVA=unavailable");
    }

    [Token(Token = "0x60069CA")]
    public static implicit operator T(LazyComponent<T> lazy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069CA token=0x60069CA RVA=unavailable");
    }

    [Token(Token = "0x60069CB")]
    public static implicit operator bool(LazyComponent<T> lazy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069CB token=0x60069CB RVA=unavailable");
    }

    [Token(Token = "0x60069CC")]
    public static bool operator ==(LazyComponent<T> lazy, bool hasComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069CC token=0x60069CC RVA=unavailable");
    }

    [Token(Token = "0x60069CD")]
    public static bool operator !=(LazyComponent<T> lazy, bool hasComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069CD token=0x60069CD RVA=unavailable");
    }
}
