// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CA5")]
public sealed class UiElementPool<TElement> : IDisposable
    where TElement : UIElement
{
    [Token(Token = "0x4013943")]
    [FieldOffset(Offset = "0x0")]
    private readonly Stack<TElement> _pool;

    [Token(Token = "0x4013944")]
    [FieldOffset(Offset = "0x0")]
    private readonly HashSet<TElement> _poolInUse;

    [Token(Token = "0x4013945")]
    [FieldOffset(Offset = "0x0")]
    private readonly TElement _prefab;

    [Token(Token = "0x4013946")]
    [FieldOffset(Offset = "0x0")]
    private readonly Transform _parent;

    [Token(Token = "0x60170DD")]
    public UiElementPool(TElement prefab, Transform parent, int initialCapacity = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170DD token=0x60170DD RVA=unavailable");
    }

    [Token(Token = "0x60170DE")]
    public TElement Get()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170DE token=0x60170DE RVA=unavailable");
    }

    [Token(Token = "0x60170DF")]
    public void Release(TElement element)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170DF token=0x60170DF RVA=unavailable");
    }

    [Token(Token = "0x60170E0")]
    public void Clear(bool destroyInstances)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E0 token=0x60170E0 RVA=unavailable");
    }

    [Token(Token = "0x60170E1")]
    private void Prewarm(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E1 token=0x60170E1 RVA=unavailable");
    }

    [Token(Token = "0x60170E2")]
    private TElement CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E2 token=0x60170E2 RVA=unavailable");
    }

    [Token(Token = "0x60170E3")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E3 token=0x60170E3 RVA=unavailable");
    }
}
