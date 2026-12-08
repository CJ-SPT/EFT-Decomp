// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Weather;

[Token(Token = "0x200274A")]
public interface IWeatherDebug
{
    [Token(Token = "0x17002370")]
    bool Enabled
    {
        [Token(Token = "0x600F534")]
        get;
        [Token(Token = "0x600F535")]
        set;
    }

    [Token(Token = "0x17002371")]
    float Fog
    {
        [Token(Token = "0x600F536")]
        get;
        [Token(Token = "0x600F537")]
        set;
    }

    [Token(Token = "0x17002372")]
    float CloudDensity
    {
        [Token(Token = "0x600F538")]
        get;
        [Token(Token = "0x600F539")]
        set;
    }

    [Token(Token = "0x17002373")]
    float Rain
    {
        [Token(Token = "0x600F53A")]
        get;
        [Token(Token = "0x600F53B")]
        set;
    }

    [Token(Token = "0x17002374")]
    float LightningThunderProbability
    {
        [Token(Token = "0x600F53C")]
        get;
        [Token(Token = "0x600F53D")]
        set;
    }

    [Token(Token = "0x17002375")]
    float WindMagnitude
    {
        [Token(Token = "0x600F53E")]
        get;
        [Token(Token = "0x600F53F")]
        set;
    }

    [Token(Token = "0x17002376")]
    EWindDirection WindDirection
    {
        [Token(Token = "0x600F540")]
        get;
        [Token(Token = "0x600F541")]
        set;
    }

    [Token(Token = "0x17002377")]
    TOD_CycleParameters Date
    {
        [Token(Token = "0x600F542")]
        get;
        [Token(Token = "0x600F543")]
        set;
    }

    [Token(Token = "0x600F544")]
    float GetHour();

    [Token(Token = "0x600F545")]
    void SetHour(float hour);

    [Token(Token = "0x600F546")]
    void CopyParams(IWeatherCurve controllerWeatherCurve);
}
