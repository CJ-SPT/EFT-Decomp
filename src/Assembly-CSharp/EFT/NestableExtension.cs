// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C9F")]
public static class NestableExtension
{
    [Token(Token = "0x600BD7E")]
    public static T? GetNested<T>(this T t)
        where T : struct, INestable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD7E token=0x600BD7E RVA=unavailable");
    }

    [Token(Token = "0x600BD7F")]
    public static void AttachTo<T>(this T nested, ref T? t)
        where T : struct, INestable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD7F token=0x600BD7F RVA=unavailable");
    }

    [Token(Token = "0x600BD80")]
    private static T Add<T>(this T t, ref T nested)
        where T : INestable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD80 token=0x600BD80 RVA=unavailable");
    }

    [Token(Token = "0x600BD81")]
    private static void Add<T>(this INestable<T> t, ref T nested)
        where T : INestable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD81 token=0x600BD81 RVA=unavailable");
    }

    [Token(Token = "0x600BD82")]
    public static void AttachToOrUpdate<T>(this ref T child, ref T? root)
        where T : struct, IUpdatableNestable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD82 token=0x600BD82 RVA=unavailable");
    }

    [Token(Token = "0x600BD83")]
    private static T AttachOrUpdate<T>(this ref T root, ref T child)
        where T : struct, IUpdatableNestable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD83 token=0x600BD83 RVA=unavailable");
    }
}
