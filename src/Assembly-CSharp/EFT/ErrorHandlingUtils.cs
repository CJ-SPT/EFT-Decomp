// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20017FB")]
public static class ErrorHandlingUtils
{
    [Token(Token = "0x400906A")]
    private const string HTTP_ERROR_PREFIX = "http";

    [Token(Token = "0x400906B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<int> _importantHTTPErrors;

    [Token(Token = "0x60099CE")]
    [Address(RVA = "0x25375C0", Offset = "0x2535FC0", VA = "0x1825375C0")]
    static ErrorHandlingUtils()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099CE token=0x60099CE RVA=0x25375C0");
    }

    [Token(Token = "0x60099CF")]
    [Address(RVA = "0x25378F0", Offset = "0x25362F0", VA = "0x1825378F0")]
    public static void RemoveCodeFromImportantErrorsList(EBackendErrorCode code)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099CF token=0x60099CF RVA=0x25378F0");
    }

    [Token(Token = "0x60099D0")]
    [Address(RVA = "0x2537980", Offset = "0x2536380", VA = "0x182537980")]
    public static void AddCodeToImportantErrorsList(EBackendErrorCode code)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D0 token=0x60099D0 RVA=0x2537980");
    }

    [Token(Token = "0x60099D1")]
    [Address(RVA = "0x2537A20", Offset = "0x2536420", VA = "0x182537A20")]
    public static bool IsHTTPError(int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D1 token=0x60099D1 RVA=0x2537A20");
    }

    [Token(Token = "0x60099D2")]
    [Address(RVA = "0x2537AB0", Offset = "0x25364B0", VA = "0x182537AB0")]
    public static bool IsConnectionUnavailable(int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D2 token=0x60099D2 RVA=0x2537AB0");
    }

    [Token(Token = "0x60099D3")]
    [Address(RVA = "0x2537AD0", Offset = "0x25364D0", VA = "0x182537AD0")]
    public static bool IsConnectionUnavailable(Exception exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D3 token=0x60099D3 RVA=0x2537AD0");
    }

    [Token(Token = "0x60099D4")]
    [Address(RVA = "0x2537C70", Offset = "0x2536670", VA = "0x182537C70")]
    public static bool IsResultUnknown(int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D4 token=0x60099D4 RVA=0x2537C70");
    }

    [Token(Token = "0x60099D5")]
    [Address(RVA = "0x2537CF0", Offset = "0x25366F0", VA = "0x182537CF0")]
    public static bool IsCaptchaError(int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D5 token=0x60099D5 RVA=0x2537CF0");
    }

    [Token(Token = "0x60099D6")]
    [Address(RVA = "0x2537D10", Offset = "0x2536710", VA = "0x182537D10")]
    public static bool IsUnknownError(int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D6 token=0x60099D6 RVA=0x2537D10");
    }

    [Token(Token = "0x60099D7")]
    [Address(RVA = "0x968790", Offset = "0x967190", VA = "0x180968790")]
    public static int GetIntCode(this EBackendErrorCode code)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D7 token=0x60099D7 RVA=0x968790");
    }

    [Token(Token = "0x60099D8")]
    [Address(RVA = "0x2537E30", Offset = "0x2536830", VA = "0x182537E30")]
    public static bool EqualsToInt(this EBackendErrorCode code, int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D8 token=0x60099D8 RVA=0x2537E30");
    }

    [Token(Token = "0x60099D9")]
    [Address(RVA = "0x2537E90", Offset = "0x2536890", VA = "0x182537E90")]
    public static int GetIntCode(string errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099D9 token=0x60099D9 RVA=0x2537E90");
    }

    [Token(Token = "0x60099DA")]
    [Address(RVA = "0x2538050", Offset = "0x2536A50", VA = "0x182538050")]
    public static bool TryParse(string errorCode, out EBackendErrorCode error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099DA token=0x60099DA RVA=0x2538050");
    }
}
