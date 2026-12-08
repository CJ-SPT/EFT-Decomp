// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x2002736")]
public interface IWeatherCurve
{
    [Token(Token = "0x1700234F")]
    Vector2 Wind
    {
        [Token(Token = "0x600F4D3")]
        get;
    }

    [Token(Token = "0x17002350")]
    Vector2 TopWind
    {
        [Token(Token = "0x600F4D4")]
        get;
    }

    [Token(Token = "0x17002351")]
    float Rain
    {
        [Token(Token = "0x600F4D5")]
        get;
    }

    [Token(Token = "0x17002352")]
    float Cloudiness
    {
        [Token(Token = "0x600F4D6")]
        get;
    }

    [Token(Token = "0x17002353")]
    float Fog
    {
        [Token(Token = "0x600F4D7")]
        get;
    }

    [Token(Token = "0x17002354")]
    float Temperature
    {
        [Token(Token = "0x600F4D8")]
        get;
    }

    [Token(Token = "0x17002355")]
    float LightningThunderProbability
    {
        [Token(Token = "0x600F4D9")]
        get;
    }

    [Token(Token = "0x17002356")]
    float CurrentNormalizedTimeValue
    {
        [Token(Token = "0x600F4DA")]
        get;
    }
}
