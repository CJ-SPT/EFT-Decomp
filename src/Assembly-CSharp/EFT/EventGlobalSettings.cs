// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200175E")]
public sealed class EventGlobalSettings
{
    [Token(Token = "0x4008BA9")]
    [FieldOffset(Offset = "0x10")]
    public bool EventActive;

    [Token(Token = "0x4008BAA")]
    [FieldOffset(Offset = "0x14")]
    public int EventTime;

    [Token(Token = "0x4008BAB")]
    [FieldOffset(Offset = "0x18")]
    public int WeatherChangeTime;

    [Token(Token = "0x4008BAC")]
    [FieldOffset(Offset = "0x1C")]
    public float ExitTimeMultiplier;

    [Token(Token = "0x4008BAD")]
    [FieldOffset(Offset = "0x20")]
    public float StaminaMultiplier;

    [Token(Token = "0x4008BAE")]
    [FieldOffset(Offset = "0x28")]
    public WeatherEventSettings EventWeather;

    [Token(Token = "0x4008BAF")]
    [FieldOffset(Offset = "0x30")]
    public WeatherEventSettings SummonSuccessWeather;

    [Token(Token = "0x4008BB0")]
    [FieldOffset(Offset = "0x38")]
    public WeatherEventSettings SummonFailedWeather;

    [Token(Token = "0x4008BB1")]
    [FieldOffset(Offset = "0x40")]
    public string[] LocationsToIgnore;

    [Token(Token = "0x6009832")]
    [Address(RVA = "0x2524FB0", Offset = "0x25239B0", VA = "0x182524FB0")]
    public EventGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009832 token=0x6009832 RVA=0x2524FB0");
    }
}
