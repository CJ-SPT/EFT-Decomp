// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Weather;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20018C5")]
public struct TimeAndWeatherSettings
{
    [Token(Token = "0x4009324")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("isRandomTime")]
    public bool IsRandomTime;

    [Token(Token = "0x4009325")]
    [FieldOffset(Offset = "0x1")]
    [JsonProperty("isRandomWeather")]
    public bool IsRandomWeather;

    [Token(Token = "0x4009326")]
    [FieldOffset(Offset = "0x4")]
    [JsonProperty("cloudinessType")]
    public ECloudinessType CloudinessType;

    [Token(Token = "0x4009327")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("rainType")]
    public ERainType RainType;

    [Token(Token = "0x4009328")]
    [FieldOffset(Offset = "0xC")]
    [JsonProperty("windType")]
    public EWindSpeed WindType;

    [Token(Token = "0x4009329")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("fogType")]
    public EFogType FogType;

    [Token(Token = "0x400932A")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("timeFlowType")]
    public ETimeFlowType TimeFlowType;

    [Token(Token = "0x400932B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("hourOfDay")]
    public int HourOfDay;

    [Token(Token = "0x6009DC6")]
    [Address(RVA = "0x257EF20", Offset = "0x257D920", VA = "0x18257EF20")]
    public TimeAndWeatherSettings(
        bool randomTime,
        bool randomWeather,
        int cloudinessType,
        int rainType,
        int windSpeed,
        int fogType,
        int timeFlowType,
        int hourOfDay = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DC6 token=0x6009DC6 RVA=0x257EF20");
    }
}
