// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using Il2CppDummyDll;

[Token(Token = "0x200000A")]
public static class DebugTimeMeasurer
{
    [Token(Token = "0x200000B")]
    public struct Token : IDisposable
    {
        [Token(Token = "0x4000019")]
        [FieldOffset(Offset = "0x0")]
        private string _counterName;

        [Token(Token = "0x6000033")]
        [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
        public Token(string counterName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0xAB4690");
        }

        [Token(Token = "0x6000034")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x0")]
    private static ValueChangeMeasurer _measurer;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x8")]
    private static Stopwatch _stopwatch;

    [Token(Token = "0x4000017")]
    [FieldOffset(Offset = "0x10")]
    private static ValueChangeMeasurer.Counter _currentCounter;

    [Token(Token = "0x4000018")]
    [FieldOffset(Offset = "0x18")]
    private static Action<string> _printDelegate;

    [Token(Token = "0x600002B")]
    [Address(RVA = "0x49EBDF0", Offset = "0x49EA7F0", VA = "0x1849EBDF0")]
    static DebugTimeMeasurer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x49EBDF0");
    }

    [Token(Token = "0x600002C")]
    [Address(RVA = "0x49EBEB0", Offset = "0x49EA8B0", VA = "0x1849EBEB0")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("ENABLE_DEBUG_TIME_MEASURER")]
    public static void Start(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x49EBEB0");
    }

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x49EC040", Offset = "0x49EAA40", VA = "0x1849EC040")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("ENABLE_DEBUG_TIME_MEASURER")]
    public static void Finish(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x49EC040");
    }

    [Token(Token = "0x600002E")]
    [Address(RVA = "0x27AFE60", Offset = "0x27AE860", VA = "0x1827AFE60")]
    public static Token StartWithToken(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x27AFE60");
    }

    [Token(Token = "0x600002F")]
    [Address(RVA = "0x49EC200", Offset = "0x49EAC00", VA = "0x1849EC200")]
    public static string GetReport(string title, bool fullName = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x49EC200");
    }

    [Token(Token = "0x6000030")]
    [Address(RVA = "0x49EC2C0", Offset = "0x49EACC0", VA = "0x1849EC2C0")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("ENABLE_DEBUG_TIME_MEASURER")]
    public static void PrintReport(string title, bool fullName = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x49EC2C0");
    }

    [Token(Token = "0x6000031")]
    [Address(RVA = "0x49EC450", Offset = "0x49EAE50", VA = "0x1849EC450")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("ENABLE_DEBUG_TIME_MEASURER")]
    public static void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x49EC450");
    }

    [Token(Token = "0x6000032")]
    [Address(RVA = "0x49EC4C0", Offset = "0x49EAEC0", VA = "0x1849EC4C0")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("ENABLE_DEBUG_TIME_MEASURER")]
    public static void SetPrintDelegate(Action<string> printDelegate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x49EC4C0");
    }
}
