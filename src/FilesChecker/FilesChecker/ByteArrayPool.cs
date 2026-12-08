// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000004")]
internal class ByteArrayPool
{
    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _arraySize;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x18")]
    private readonly Stack<byte[]> _pool;

    [Token(Token = "0x6000003")]
    [Address(RVA = "0x2875360", Offset = "0x2873D60", VA = "0x182875360")]
    public ByteArrayPool(int arraySize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x2875360");
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x2875430", Offset = "0x2873E30", VA = "0x182875430")]
    public byte[] Rent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x2875430");
    }

    [Token(Token = "0x6000005")]
    [Address(RVA = "0x28754C0", Offset = "0x2873EC0", VA = "0x1828754C0")]
    public void Return(byte[] array)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x28754C0");
    }
}
