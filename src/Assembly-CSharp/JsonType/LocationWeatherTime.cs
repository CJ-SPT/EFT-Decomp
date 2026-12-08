// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using EFT.Weather;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001445")]
[Obfuscation(Exclude = true)]
public class LocationWeatherTime
{
    [Token(Token = "0x4007B32")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("season")]
    public ESeason Season;

    [Token(Token = "0x4007B33")]
    [FieldOffset(Offset = "0x18")]
    public SeasonsSettings SeasonsSettings;

    [Token(Token = "0x4007B34")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("weather")]
    public WeatherNode Weather;

    [Token(Token = "0x4007B35")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("acceleration")]
    public float Acceleration;

    [Token(Token = "0x4007B36")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("date")]
    public string Date;

    [Token(Token = "0x4007B37")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("time")]
    public string Time;

    [Token(Token = "0x600832B")]
    [Address(RVA = "0x235CBE0", Offset = "0x235B5E0", VA = "0x18235CBE0")]
    public static LocationWeatherTime CreateDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600832B token=0x600832B RVA=0x235CBE0");
    }

    [Token(Token = "0x600832C")]
    [Address(RVA = "0x235CD80", Offset = "0x235B780", VA = "0x18235CD80")]
    public LocationWeatherTime(WeatherNode node, float acceleration, string date, string time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600832C token=0x600832C RVA=0x235CD80");
    }
}
