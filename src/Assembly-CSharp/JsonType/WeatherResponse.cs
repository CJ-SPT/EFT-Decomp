// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Weather;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001438")]
public class WeatherResponse
{
    [Token(Token = "0x4007AE5")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("season")]
    public ESeason Season;

    [Token(Token = "0x4007AE6")]
    [FieldOffset(Offset = "0x18")]
    public SeasonsSettings SeasonsSettings;

    [Token(Token = "0x4007AE7")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("weather")]
    public WeatherNode[] Weathers;

    [Token(Token = "0x6008302")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WeatherResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008302 token=0x6008302 RVA=0x6C2000");
    }
}
