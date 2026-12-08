// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011AD")]
public static class SpatialAudioCalculatorPoolFactory
{
    [Token(Token = "0x4006C49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<Type, object> _pools;

    [Token(Token = "0x6007531")]
    public static ObjectPool<TCalculator> GetOrCreatePool<TCalculator>(
        int size,
        Func<TCalculator> constructor,
        [Optional] Action<TCalculator> onReturnInPool,
        [Optional] Action<TCalculator> destructor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007531 token=0x6007531 RVA=unavailable");
    }

    [Token(Token = "0x6007532")]
    public static TCalculator Withdraw<TCalculator>(
        int size,
        Func<TCalculator> constructor,
        [Optional] Action<TCalculator> onReturnInPool,
        [Optional] Action<TCalculator> destructor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007532 token=0x6007532 RVA=unavailable");
    }

    [Token(Token = "0x6007533")]
    public static void Return<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007533 token=0x6007533 RVA=unavailable");
    }

    [Token(Token = "0x6007534")]
    public static void PreCreatePool<TCalculator>(
        int size,
        Func<TCalculator> constructor,
        [Optional] Action<TCalculator> onReturnInPool,
        [Optional] Action<TCalculator> destructor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007534 token=0x6007534 RVA=unavailable");
    }

    [Token(Token = "0x6007535")]
    public static void DisposePool<TCalculator>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007535 token=0x6007535 RVA=unavailable");
    }

    [Token(Token = "0x6007536")]
    [Address(RVA = "0x2215E50", Offset = "0x2214850", VA = "0x182215E50")]
    public static void ClearPools()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007536 token=0x6007536 RVA=0x2215E50");
    }

    [Token(Token = "0x6007537")]
    [Address(RVA = "0x2215ED0", Offset = "0x22148D0", VA = "0x182215ED0")]
    static SpatialAudioCalculatorPoolFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007537 token=0x6007537 RVA=0x2215ED0");
    }
}
