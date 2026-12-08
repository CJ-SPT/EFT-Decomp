// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20016B8")]
public static class TimeSpanExtensions
{
    [Token(Token = "0x40087CC")]
    private const string HOURS_LOCALIZATION_KEY = "HOURS";

    [Token(Token = "0x40087CD")]
    private const string MIN_LOCALIZATION_KEY = "MIN";

    [Token(Token = "0x40087CE")]
    private const string DAYS_LOCALIZATION_KEY = " d. ";

    [Token(Token = "0x40087CF")]
    private const string TIME_FORMAT_DELIMITER = ":";

    [Token(Token = "0x40087D0")]
    private const string DAYS_SHORT_LOCALIZATION_KEY = "d";

    [Token(Token = "0x40087D1")]
    private const string MINS_SHORT_LOCALIZATION_KEY = "m";

    [Token(Token = "0x40087D2")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<string> _timeFormatStrings;

    [Token(Token = "0x600937E")]
    [Address(RVA = "0x24DBE70", Offset = "0x24DA870", VA = "0x1824DBE70")]
    public static string TraderFormat(this TimeSpan timeLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600937E token=0x600937E RVA=0x24DBE70");
    }

    [Token(Token = "0x600937F")]
    [Address(RVA = "0x24DC350", Offset = "0x24DAD50", VA = "0x1824DC350")]
    public static string EftArenaTransferFormat(this TimeSpan timeLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600937F token=0x600937F RVA=0x24DC350");
    }

    [Token(Token = "0x6009380")]
    [Address(RVA = "0x24DC5C0", Offset = "0x24DAFC0", VA = "0x1824DC5C0")]
    public static void Deconstruct(this TimeSpan span, out int hours, out int minutes, out int seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009380 token=0x6009380 RVA=0x24DC5C0");
    }

    [Token(Token = "0x6009381")]
    [Address(RVA = "0x24DC770", Offset = "0x24DB170", VA = "0x1824DC770")]
    public static (int, int, int) Decompose(this TimeSpan span)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009381 token=0x6009381 RVA=0x24DC770");
    }

    [Token(Token = "0x6009382")]
    [Address(RVA = "0x24DC8E0", Offset = "0x24DB2E0", VA = "0x1824DC8E0")]
    public static TimeSpan Clamp(this TimeSpan span, TimeSpan from, TimeSpan to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009382 token=0x6009382 RVA=0x24DC8E0");
    }

    [Token(Token = "0x6009383")]
    [Address(RVA = "0x1DC5A90", Offset = "0x1DC4490", VA = "0x181DC5A90")]
    private static long Clamp(long value, long min, long max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009383 token=0x6009383 RVA=0x1DC5A90");
    }

    [Token(Token = "0x6009384")]
    [Address(RVA = "0x24DC990", Offset = "0x24DB390", VA = "0x1824DC990")]
    public static TimeSpan MultiplyByPercent(this TimeSpan multiplicand, int percent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009384 token=0x6009384 RVA=0x24DC990");
    }

    [Token(Token = "0x6009385")]
    [Address(RVA = "0x24DCAF0", Offset = "0x24DB4F0", VA = "0x1824DCAF0")]
    public static TimeSpan Multiply(this TimeSpan multiplicand, float multiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009385 token=0x6009385 RVA=0x24DCAF0");
    }

    [Token(Token = "0x6009386")]
    [Address(RVA = "0x24DCC40", Offset = "0x24DB640", VA = "0x1824DCC40")]
    public static int RoundedSeconds(this TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009386 token=0x6009386 RVA=0x24DCC40");
    }

    [Token(Token = "0x6009387")]
    [Address(RVA = "0x24DCCB0", Offset = "0x24DB6B0", VA = "0x1824DCCB0")]
    public static string TimeLeftShortFormat(this TimeSpan timeSpan, char separator = ' ')
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009387 token=0x6009387 RVA=0x24DCCB0");
    }

    [Token(Token = "0x6009388")]
    [Address(RVA = "0x24DD180", Offset = "0x24DBB80", VA = "0x1824DD180")]
    public static string RagfairDateFormatLong(this TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009388 token=0x6009388 RVA=0x24DD180");
    }

    [Token(Token = "0x6009389")]
    [Address(RVA = "0x24DD650", Offset = "0x24DC050", VA = "0x1824DD650")]
    public static string SeasonsDateFormatLong(this TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009389 token=0x6009389 RVA=0x24DD650");
    }

    [Token(Token = "0x600938A")]
    [Address(RVA = "0x24DDAB0", Offset = "0x24DC4B0", VA = "0x1824DDAB0")]
    public static string TimePassedFormat(this TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600938A token=0x600938A RVA=0x24DDAB0");
    }

    [Token(Token = "0x600938B")]
    [Address(RVA = "0x24DDE40", Offset = "0x24DC840", VA = "0x1824DDE40")]
    public static string RagfairDateFormatShort(this TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600938B token=0x600938B RVA=0x24DDE40");
    }

    [Token(Token = "0x600938C")]
    [Address(RVA = "0x24DE290", Offset = "0x24DCC90", VA = "0x1824DE290")]
    public static string DailyQuestFormat(this TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600938C token=0x600938C RVA=0x24DE290");
    }

    [Token(Token = "0x600938D")]
    [Address(RVA = "0x24DE5C0", Offset = "0x24DCFC0", VA = "0x1824DE5C0")]
    public static string DailyStatFormat(this TimeSpan timeSpan)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600938D token=0x600938D RVA=0x24DE5C0");
    }

    [Token(Token = "0x600938E")]
    [Address(RVA = "0x24DE810", Offset = "0x24DD210", VA = "0x1824DE810")]
    static TimeSpanExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600938E token=0x600938E RVA=0x24DE810");
    }
}
