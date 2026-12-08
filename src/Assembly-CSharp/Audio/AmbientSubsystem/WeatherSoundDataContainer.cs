// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using EFT.Weather;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Serializable]
[Token(Token = "0x2001255")]
public class WeatherSoundDataContainer<T> : IEnumerable
    where T : UnityEngine.Object
{
    [Token(Token = "0x4006FBB")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    [HideInInspector]
    private List<WeatherSoundData<T>> _commonWeatherSoundData;

    [Token(Token = "0x17001238")]
    public int Count
    {
        [Token(Token = "0x600782B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600782B token=0x600782B RVA=unavailable"); }
    }

    [Token(Token = "0x17001239")]
    public WeatherSoundData<T> this[int i]
    {
        [Token(Token = "0x600782C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600782C token=0x600782C RVA=unavailable"); }
    }

    [Token(Token = "0x600782D")]
    public bool TryGetCurrentWeatherData(EWindSpeed windSpeed, ERainIntensity rainIntensity, out WeatherSoundData<T> weatherData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600782D token=0x600782D RVA=unavailable");
    }

    [Token(Token = "0x600782E")]
    public void Add(WeatherSoundData<T> weatherData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600782E token=0x600782E RVA=unavailable");
    }

    [Token(Token = "0x600782F")]
    public void Remove(WeatherSoundData<T> weatherData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600782F token=0x600782F RVA=unavailable");
    }

    [Token(Token = "0x6007830")]
    public void RemoveAt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007830 token=0x6007830 RVA=unavailable");
    }

    [Token(Token = "0x6007831")]
    public bool CheckDuplicates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007831 token=0x6007831 RVA=unavailable");
    }

    [Token(Token = "0x6007832")]
    public IEnumerator GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007832 token=0x6007832 RVA=unavailable");
    }

    [Token(Token = "0x6007833")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007833 token=0x6007833 RVA=unavailable");
    }

    [Token(Token = "0x6007834")]
    public WeatherSoundDataContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007834 token=0x6007834 RVA=unavailable");
    }
}
