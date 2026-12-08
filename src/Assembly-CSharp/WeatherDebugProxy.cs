// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Weather;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000D8B")]
public struct WeatherDebugProxy : IRelay<WeatherDebug>
{
    [Token(Token = "0x4005222")]
    [FieldOffset(Offset = "0x0")]
    [Range(0f, 24f)]
    public float Hour;

    [Token(Token = "0x4005223")]
    [FieldOffset(Offset = "0x4")]
    [Range(0f, 0.255f)]
    public float Fog;

    [Token(Token = "0x4005224")]
    [FieldOffset(Offset = "0x8")]
    [Range(0f, 1f)]
    public float Rain;

    [Token(Token = "0x6005CF7")]
    [Address(RVA = "0x1FA4BD0", Offset = "0x1FA35D0", VA = "0x181FA4BD0", Slot = "4")]
    public void Init(WeatherDebug original)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CF7 token=0x6005CF7 RVA=0x1FA4BD0");
    }

    [Token(Token = "0x6005CF8")]
    [Address(RVA = "0x1FA4C10", Offset = "0x1FA3610", VA = "0x181FA4C10", Slot = "5")]
    public void Relay(WeatherDebug original)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CF8 token=0x6005CF8 RVA=0x1FA4C10");
    }
}
