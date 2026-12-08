// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012AC")]
public class PrecipitationSoundStorage : ISeasonSoundStorage<ERainIntensity>
{
    [Token(Token = "0x4007153")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private SeasonPrecipitations _seasonPrecipitations;

    [Token(Token = "0x60079C2")]
    [Address(RVA = "0x225E1A0", Offset = "0x225CBA0", VA = "0x18225E1A0", Slot = "4")]
    public bool TryGetClip(ESeasonStatus seasonStatus, ERainIntensity intensity, EnvironmentType environment, out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079C2 token=0x60079C2 RVA=0x225E1A0");
    }

    [Token(Token = "0x60079C3")]
    [Address(RVA = "0x225E3E0", Offset = "0x225CDE0", VA = "0x18225E3E0")]
    public PrecipitationSoundStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079C3 token=0x60079C3 RVA=0x225E3E0");
    }
}
