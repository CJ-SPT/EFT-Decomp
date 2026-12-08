// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Weather;

[Token(Token = "0x200273B")]
public static class WeatherEventProvider
{
    [Token(Token = "0x17002364")]
    public static GameDateTime GameDateTime
    {
        [Token(Token = "0x600F4FE")]
        [Address(RVA = "0xE137C0", Offset = "0xE121C0", VA = "0x180E137C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4FE token=0x600F4FE RVA=0xE137C0"); }
    }

    [Token(Token = "0x600F4FF")]
    [Address(RVA = "0xE13860", Offset = "0xE12260", VA = "0x180E13860")]
    public static void SetWeatherTime(WeatherNode node, int hour, int minute, bool updateWeatherTime = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4FF token=0x600F4FF RVA=0xE13860");
    }

    [Token(Token = "0x600F500")]
    [Address(RVA = "0xE13B00", Offset = "0xE12500", VA = "0x180E13B00")]
    public static void SetTime(int hour, int minute, out DateTime targetTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F500 token=0x600F500 RVA=0xE13B00");
    }

    [Token(Token = "0x600F501")]
    [Address(RVA = "0xE13DF0", Offset = "0xE127F0", VA = "0x180E13DF0")]
    public static void SetWeather(WeatherNode node, DateTime dateTime, bool updateWeatherTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F501 token=0x600F501 RVA=0xE13DF0");
    }

    [Token(Token = "0x600F502")]
    [Address(RVA = "0xE13FC0", Offset = "0xE129C0", VA = "0x180E13FC0")]
    public static void LockWeatherTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F502 token=0x600F502 RVA=0xE13FC0");
    }

    [Token(Token = "0x600F503")]
    [Address(RVA = "0xE14080", Offset = "0xE12A80", VA = "0x180E14080")]
    public static void UnlockWeatherTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F503 token=0x600F503 RVA=0xE14080");
    }
}
