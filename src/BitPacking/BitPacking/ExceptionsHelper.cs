// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace BitPacking;

[Token(Token = "0x2000016")]
public static class ExceptionsHelper
{
    [Token(Token = "0x4000111")]
    public const uint PACKET_MAX_SIZE = 1600u;

    [Token(Token = "0x60000CA")]
    [Address(RVA = "0x260EB40", Offset = "0x260D540", VA = "0x18260EB40")]
    public static void CheckMaxSize(int size, uint maxSize = 1600u)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CA token=0x60000CA RVA=0x260EB40");
    }

    [Token(Token = "0x60000CB")]
    [Address(RVA = "0x260EC60", Offset = "0x260D660", VA = "0x18260EC60")]
    public static InvalidMaxSizeException InvalidMaxSize(int size, uint maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CB token=0x60000CB RVA=0x260EC60");
    }

    [Token(Token = "0x60000CC")]
    [Address(RVA = "0x260ED10", Offset = "0x260D710", VA = "0x18260ED10")]
    public static InvalidMaxSizeException InvalidMaxSize(int size, uint maxSize, IBitReader bitReader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CC token=0x60000CC RVA=0x260ED10");
    }
}
