// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Comfort.Common;

[Token(Token = "0x2000013")]
public static class CallbackExtensions
{
    [Token(Token = "0x2000014")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0<TBase, TDerived>
        where TDerived : TBase
    {
        [Token(Token = "0x4000012")]
        [FieldOffset(Offset = "0x0")]
        public Callback<TBase> callback;

        [Token(Token = "0x600006C")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=unavailable");
        }

        [Token(Token = "0x600006D")]
        internal void _003CCast_003Eb__0(Result<TDerived> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006D token=0x600006D RVA=unavailable");
        }
    }

    [Token(Token = "0x6000065")]
    public static Callback<TDerived> Cast<TBase, TDerived>(this Callback<TBase> callback)
        where TDerived : TBase
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=unavailable");
    }

    [Token(Token = "0x6000066")]
    [Address(RVA = "0x2772A30", Offset = "0x2771430", VA = "0x182772A30")]
    public static void Invoke(this Callback callback, Exception sourceError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000066 token=0x6000066 RVA=0x2772A30");
    }

    [Token(Token = "0x6000067")]
    public static void Invoke<T>(this Callback callback, Result<T> sourceResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000067 token=0x6000067 RVA=unavailable");
    }

    [Token(Token = "0x6000068")]
    public static void Invoke<T0, T1, T2>(this Callback callback, Result<T0, T1, T2> sourceResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000068 token=0x6000068 RVA=unavailable");
    }

    [Token(Token = "0x6000069")]
    [Address(RVA = "0x2772A70", Offset = "0x2771470", VA = "0x182772A70")]
    public static void Fail(this Callback callback, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000069 token=0x6000069 RVA=0x2772A70");
    }

    [Token(Token = "0x600006A")]
    [Address(RVA = "0x2772B30", Offset = "0x2771530", VA = "0x182772B30")]
    public static void Fail(this Callback callback, string error, int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006A token=0x600006A RVA=0x2772B30");
    }

    [Token(Token = "0x600006B")]
    [Address(RVA = "0x2772C00", Offset = "0x2771600", VA = "0x182772C00")]
    public static void Succeed(this Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006B token=0x600006B RVA=0x2772C00");
    }
}
