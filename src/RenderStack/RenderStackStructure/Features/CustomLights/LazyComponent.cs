// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x200033B")]
public class LazyComponent<T>
    where T : Component
{
    [Token(Token = "0x40015B9")]
    [FieldOffset(Offset = "0x0")]
    private readonly MonoBehaviour _source;

    [Token(Token = "0x40015BA")]
    [FieldOffset(Offset = "0x0")]
    private T _component;

    [Token(Token = "0x40015BB")]
    [FieldOffset(Offset = "0x0")]
    private bool _initialized;

    [Token(Token = "0x17000813")]
    public T Component
    {
        [Token(Token = "0x60015B5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B5 token=0x60015B5 RVA=unavailable"); }
    }

    [Token(Token = "0x60015B0")]
    public bool Equals(LazyComponent<T> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B0 token=0x60015B0 RVA=unavailable");
    }

    [Token(Token = "0x60015B1")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B1 token=0x60015B1 RVA=unavailable");
    }

    [Token(Token = "0x60015B2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B2 token=0x60015B2 RVA=unavailable");
    }

    [Token(Token = "0x60015B3")]
    public LazyComponent(MonoBehaviour source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B3 token=0x60015B3 RVA=unavailable");
    }

    [Token(Token = "0x60015B4")]
    private void EnsureInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B4 token=0x60015B4 RVA=unavailable");
    }

    [Token(Token = "0x60015B6")]
    public static implicit operator T(LazyComponent<T> lazy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B6 token=0x60015B6 RVA=unavailable");
    }

    [Token(Token = "0x60015B7")]
    public static implicit operator bool(LazyComponent<T> lazy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B7 token=0x60015B7 RVA=unavailable");
    }

    [Token(Token = "0x60015B8")]
    public static bool operator ==(LazyComponent<T> lazy, bool hasComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B8 token=0x60015B8 RVA=unavailable");
    }

    [Token(Token = "0x60015B9")]
    public static bool operator !=(LazyComponent<T> lazy, bool hasComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B9 token=0x60015B9 RVA=unavailable");
    }
}
