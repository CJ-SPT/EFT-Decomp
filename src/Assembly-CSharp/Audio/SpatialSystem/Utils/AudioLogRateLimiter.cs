// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011A0")]
public static class AudioLogRateLimiter
{
    [Token(Token = "0x20011A1")]
    private struct RateLimitRecord
    {
        [Token(Token = "0x4006C2B")]
        [FieldOffset(Offset = "0x0")]
        public float lastLogTime;

        [Token(Token = "0x4006C2C")]
        [FieldOffset(Offset = "0x4")]
        public int suppressedCount;
    }

    [Token(Token = "0x4006C29")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<string, RateLimitRecord> _records;

    [Token(Token = "0x4006C2A")]
    private const int MAX_RECORDS = 1000;

    [Token(Token = "0x60074FC")]
    [Address(RVA = "0x2212B60", Offset = "0x2211560", VA = "0x182212B60")]
    public static bool AllowLog(string key, float minIntervalSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074FC token=0x60074FC RVA=0x2212B60");
    }

    [Token(Token = "0x60074FD")]
    [Address(RVA = "0x2213270", Offset = "0x2211C70", VA = "0x182213270")]
    public static int GetSuppressedCount(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074FD token=0x60074FD RVA=0x2213270");
    }

    [Token(Token = "0x60074FE")]
    [Address(RVA = "0x2213350", Offset = "0x2211D50", VA = "0x182213350")]
    public static void ResetSuppressedCount(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074FE token=0x60074FE RVA=0x2213350");
    }

    [Token(Token = "0x60074FF")]
    [Address(RVA = "0x22134B0", Offset = "0x2211EB0", VA = "0x1822134B0")]
    public static string GetSuppressedSuffix(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074FF token=0x60074FF RVA=0x22134B0");
    }

    [Token(Token = "0x6007500")]
    [Address(RVA = "0x22137B0", Offset = "0x22121B0", VA = "0x1822137B0")]
    public static void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007500 token=0x6007500 RVA=0x22137B0");
    }

    [Token(Token = "0x6007501")]
    [Address(RVA = "0x2213880", Offset = "0x2212280", VA = "0x182213880")]
    static AudioLogRateLimiter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007501 token=0x6007501 RVA=0x2213880");
    }
}
