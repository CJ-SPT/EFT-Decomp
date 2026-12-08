// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x200000D")]
public static class BindableExtensions
{
    [Token(Token = "0x6000044")]
    public static IBindableList<TSource> BindWhere<TSource>(this IBindableList<TSource> source, Predicate<TSource> predicate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=unavailable");
    }

    [Token(Token = "0x6000045")]
    public static IBindableList<Counted<TSource>> Counted<TSource, TKey>(
        this IBindableList<TSource> source,
        Func<TSource, TKey> keySelector
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=unavailable");
    }

    [Token(Token = "0x6000046")]
    public static IBindableList<TSource> Merge<TSource>(this IEnumerable<IBindableList<TSource>> lists)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=unavailable");
    }
}
