// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x200278F")]
public sealed class Metrics
{
    [Token(Token = "0x2002790")]
    public sealed class Timing
    {
        [Token(Token = "0x400DDD5")]
        [FieldOffset(Offset = "0x10")]
        public uint Key;

        [Token(Token = "0x400DDD6")]
        [FieldOffset(Offset = "0x18")]
        public ulong Value;

        [Token(Token = "0x600F79A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Timing()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F79A token=0x600F79A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400DDD0")]
    [FieldOffset(Offset = "0x10")]
    public float TimeSpan;

    [Token(Token = "0x400DDD1")]
    [FieldOffset(Offset = "0x18")]
    public Timing[] Timings;

    [Token(Token = "0x400DDD2")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<string, Timing[]> BinTimings;

    [Token(Token = "0x400DDD3")]
    [FieldOffset(Offset = "0x28")]
    public ulong[] Memory;

    [Token(Token = "0x400DDD4")]
    [FieldOffset(Offset = "0x30")]
    public int RaidNum;

    [Token(Token = "0x600F799")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Metrics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F799 token=0x600F799 RVA=0x6C2000");
    }
}
