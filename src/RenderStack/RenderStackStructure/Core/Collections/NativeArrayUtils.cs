// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Collections;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003ED")]
internal static class NativeArrayUtils
{
    [Token(Token = "0x6001A7C")]
    [Address(RVA = "0x4A8E950", Offset = "0x4A8D350", VA = "0x184A8E950")]
    public static int NextCapacity(int current, int required, int minCapacity = 16)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A7C token=0x6001A7C RVA=0x4A8E950");
    }

    [Token(Token = "0x6001A7D")]
    public static void EnsureCapacity<T>(
        ref NativeArray<T> array,
        int required,
        Allocator allocator,
        [Optional] [MetadataOffset(Offset = "0x1C378F")] NativeArrayOptions options
    )
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A7D token=0x6001A7D RVA=unavailable");
    }

    [Token(Token = "0x6001A7E")]
    public static void Resize<T>(
        ref NativeArray<T> array,
        int capacity,
        int copyCount,
        Allocator allocator,
        [Optional] [MetadataOffset(Offset = "0x1C3790")] NativeArrayOptions options
    )
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A7E token=0x6001A7E RVA=unavailable");
    }

    [Token(Token = "0x6001A7F")]
    public static void Dispose<T>(ref NativeArray<T> array)
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A7F token=0x6001A7F RVA=unavailable");
    }
}
