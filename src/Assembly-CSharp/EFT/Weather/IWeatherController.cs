// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x2002749")]
public interface IWeatherController
{
    [Token(Token = "0x17002366")]
    Camera PlayerCamera
    {
        [Token(Token = "0x600F522")]
        get;
    }

    [Token(Token = "0x17002367")]
    ICloudController CloudController
    {
        [Token(Token = "0x600F523")]
        get;
    }

    [Token(Token = "0x17002368")]
    IWeatherDebug WeatherDebug
    {
        [Token(Token = "0x600F524")]
        get;
    }

    [Token(Token = "0x17002369")]
    IWindController WindController
    {
        [Token(Token = "0x600F525")]
        get;
    }

    [Token(Token = "0x1700236A")]
    IRainController RainController
    {
        [Token(Token = "0x600F526")]
        get;
    }

    [Token(Token = "0x1700236B")]
    IWeatherCurve WeatherCurve
    {
        [Token(Token = "0x600F527")]
        get;
    }

    [Token(Token = "0x1700236C")]
    RainSplashController RainSplashController
    {
        [Token(Token = "0x600F528")]
        get;
    }

    [Token(Token = "0x1700236D")]
    RippleController RippleController
    {
        [Token(Token = "0x600F529")]
        get;
    }

    [Token(Token = "0x1700236E")]
    Vector2 PuddleWaterLevel
    {
        [Token(Token = "0x600F52A")]
        get;
    }

    [Token(Token = "0x1700236F")]
    float UnderwaterLevel
    {
        [Token(Token = "0x600F52B")]
        get;
    }

    [Token(Token = "0x600F52C")]
    void SetWeatherForce<TWeather>(WeatherNode node)
        where TWeather : WeatherCurveBase, IWeatherFactory<TWeather>, new();

    [Token(Token = "0x600F52D")]
    void SetWeatherNodes(WeatherNode[] nodes);

    [Token(Token = "0x600F52E")]
    void UpdateComponents();

    [Token(Token = "0x600F52F")]
    void UpdateDateTime(DateTime dateTime);

    [Token(Token = "0x600F530")]
    void Debug_SetCloudWindMultiplier(int cloudsWindMultiplier);

    [Token(Token = "0x600F531")]
    void Debug_SetTestWeather(int rate);

    [Token(Token = "0x600F532")]
    void Debug_SetWeatherLog(bool subscribe);

    [Token(Token = "0x600F533")]
    void Debug_LoadDebugWeatherPreset(bool subscribe);
}
