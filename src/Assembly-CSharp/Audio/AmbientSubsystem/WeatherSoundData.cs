// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Weather;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Serializable]
[Token(Token = "0x2001254")]
public class WeatherSoundData<T> : IEquatable<WeatherSoundData<T>>
    where T : UnityEngine.Object
{
    [Token(Token = "0x4006FB5")]
    [FieldOffset(Offset = "0x0")]
    public bool includeWindSpeed;

    [Token(Token = "0x4006FB6")]
    [FieldOffset(Offset = "0x0")]
    public EWindSpeed windSpeed;

    [Token(Token = "0x4006FB7")]
    [FieldOffset(Offset = "0x0")]
    public bool includeRainIntensity;

    [Token(Token = "0x4006FB8")]
    [FieldOffset(Offset = "0x0")]
    public ERainIntensity rainIntensity;

    [Token(Token = "0x4006FB9")]
    [FieldOffset(Offset = "0x0")]
    public Vector2 randomDelayRange;

    [Token(Token = "0x4006FBA")]
    [FieldOffset(Offset = "0x0")]
    public T soundContent;

    [Token(Token = "0x6007827")]
    public bool Equals(WeatherSoundData<T> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007827 token=0x6007827 RVA=unavailable");
    }

    [Token(Token = "0x6007828")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007828 token=0x6007828 RVA=unavailable");
    }

    [Token(Token = "0x6007829")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007829 token=0x6007829 RVA=unavailable");
    }

    [Token(Token = "0x600782A")]
    public WeatherSoundData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600782A token=0x600782A RVA=unavailable");
    }
}
