// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Weather;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012B4")]
public class WindSoundStorage : ISeasonSoundStorage<EWindSpeed>
{
    [Token(Token = "0x4007167")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private SeasonWind _seasonPrecipitations;

    [Token(Token = "0x60079D5")]
    [Address(RVA = "0x225F690", Offset = "0x225E090", VA = "0x18225F690", Slot = "4")]
    public bool TryGetClip(ESeasonStatus seasonStatus, EWindSpeed windSpeed, EnvironmentType environment, out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079D5 token=0x60079D5 RVA=0x225F690");
    }

    [Token(Token = "0x60079D6")]
    [Address(RVA = "0x225F840", Offset = "0x225E240", VA = "0x18225F840")]
    public WindSoundStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079D6 token=0x60079D6 RVA=0x225F840");
    }
}
