// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20016B3")]
public static class DateTimeExtensions
{
    [Token(Token = "0x40087BC")]
    public const int SECONDS_IN_MINUTE = 60;

    [Token(Token = "0x40087BD")]
    public const int SECONDS_IN_HOUR = 3600;

    [Token(Token = "0x40087BE")]
    public const int SECONDS_IN_DAY = 86400;

    [Token(Token = "0x40087BF")]
    [FieldOffset(Offset = "0x0")]
    public static readonly DateTime UnixEpoch;

    [Token(Token = "0x40087C0")]
    private const double SERVER_TIME_SYNC_THRESHOLD_SECONDS = 0.5;

    [Token(Token = "0x40087C1")]
    private const double SERVER_TIME_SYNC_MAX_ROUND_TRIP_SECONDS = 1.0;

    [Token(Token = "0x40087C2")]
    [FieldOffset(Offset = "0x8")]
    private static DateTime _startTimeLocal;

    [Token(Token = "0x40087C3")]
    [FieldOffset(Offset = "0x10")]
    private static DateTime _startTimeUtc;

    [Token(Token = "0x40087C4")]
    [FieldOffset(Offset = "0x18")]
    private static Stopwatch _stopwatch;

    [Token(Token = "0x170015AF")]
    public static DateTime UtcNow
    {
        [Token(Token = "0x600933F")]
        [Address(RVA = "0x24D84D0", Offset = "0x24D6ED0", VA = "0x1824D84D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600933F token=0x600933F RVA=0x24D84D0"); }
    }

    [Token(Token = "0x170015B0")]
    public static DateTime Now
    {
        [Token(Token = "0x6009340")]
        [Address(RVA = "0x24D85E0", Offset = "0x24D6FE0", VA = "0x1824D85E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009340 token=0x6009340 RVA=0x24D85E0"); }
    }

    [Token(Token = "0x170015B1")]
    public static double UtcNowUnix
    {
        [Token(Token = "0x6009341")]
        [Address(RVA = "0x24D86F0", Offset = "0x24D70F0", VA = "0x1824D86F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009341 token=0x6009341 RVA=0x24D86F0"); }
    }

    [Token(Token = "0x170015B2")]
    public static int UtcNowUnixInt
    {
        [Token(Token = "0x6009342")]
        [Address(RVA = "0x24D8740", Offset = "0x24D7140", VA = "0x1824D8740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009342 token=0x6009342 RVA=0x24D8740"); }
    }

    [Token(Token = "0x170015B3")]
    public static double NowUnix
    {
        [Token(Token = "0x6009343")]
        [Address(RVA = "0x24D87A0", Offset = "0x24D71A0", VA = "0x1824D87A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009343 token=0x6009343 RVA=0x24D87A0"); }
    }

    [Token(Token = "0x170015B4")]
    public static DateTime MoscowNow
    {
        [Token(Token = "0x6009344")]
        [Address(RVA = "0x24D87F0", Offset = "0x24D71F0", VA = "0x1824D87F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009344 token=0x6009344 RVA=0x24D87F0"); }
    }

    [Token(Token = "0x6009345")]
    [Address(RVA = "0x24D88C0", Offset = "0x24D72C0", VA = "0x1824D88C0")]
    public static DateTime LocalDateTimeFromUnixTime(double milliseconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009345 token=0x6009345 RVA=0x24D88C0");
    }

    [Token(Token = "0x6009346")]
    [Address(RVA = "0x24D8990", Offset = "0x24D7390", VA = "0x1824D8990")]
    public static DateTime UniversalDateTimeFromUnixTime(double seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009346 token=0x6009346 RVA=0x24D8990");
    }

    [Token(Token = "0x6009347")]
    [Address(RVA = "0x24D8A70", Offset = "0x24D7470", VA = "0x1824D8A70")]
    public static double ToUnixTime(this DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009347 token=0x6009347 RVA=0x24D8A70");
    }

    [Token(Token = "0x6009348")]
    [Address(RVA = "0x24D8B40", Offset = "0x24D7540", VA = "0x1824D8B40")]
    public static void SetServerTime(double milliseconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009348 token=0x6009348 RVA=0x24D8B40");
    }

    [Token(Token = "0x6009349")]
    [Address(RVA = "0x24D8CD0", Offset = "0x24D76D0", VA = "0x1824D8CD0")]
    public static void SyncServerTime(double serverTime, double requestStartTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009349 token=0x6009349 RVA=0x24D8CD0");
    }

    [Token(Token = "0x600934A")]
    [Address(RVA = "0x24D8E90", Offset = "0x24D7890", VA = "0x1824D8E90")]
    public static DateTime FromHour(int hour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600934A token=0x600934A RVA=0x24D8E90");
    }

    [Token(Token = "0x600934B")]
    [Address(RVA = "0x24D9010", Offset = "0x24D7A10", VA = "0x1824D9010")]
    public static DateTime StartOfDay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600934B token=0x600934B RVA=0x24D9010");
    }

    [Token(Token = "0x600934C")]
    [Address(RVA = "0x24D9180", Offset = "0x24D7B80", VA = "0x1824D9180")]
    static DateTimeExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600934C token=0x600934C RVA=0x24D9180");
    }
}
