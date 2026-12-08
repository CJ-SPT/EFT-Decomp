// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Weather;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012B1")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/SeasonAmbientSoundDataSO", fileName = "SeasonAmbientSoundData")]
public class SeasonAmbientSoundDataSO : ScriptableObject
{
    [Token(Token = "0x4007162")]
    private const ESeasonStatus DEFAULT_SEASON = ESeasonStatus.Summer;

    [Token(Token = "0x4007163")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private WindSoundStorage _windSoundStorage;

    [Token(Token = "0x4007164")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DayTimeAmbientSeasonClips _dayTimeAmbientSeasonClips;

    [Token(Token = "0x4007165")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private PrecipitationSoundStorageSO _precipitationSoundStorageSo;

    [Token(Token = "0x60079CB")]
    [Address(RVA = "0x225E930", Offset = "0x225D330", VA = "0x18225E930")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079CB token=0x60079CB RVA=0x225E930");
    }

    [Token(Token = "0x60079CC")]
    [Address(RVA = "0x225E930", Offset = "0x225D330", VA = "0x18225E930")]
    private void CheckPrecipitationStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079CC token=0x60079CC RVA=0x225E930");
    }

    [Token(Token = "0x60079CD")]
    [Address(RVA = "0x225EA70", Offset = "0x225D470", VA = "0x18225EA70")]
    public bool TryGetDayTimeSoundContainer(ESeasonStatus seasonStatus, out DayTimeAmbientSoundContainer dayTimeAmbientSoundContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079CD token=0x60079CD RVA=0x225EA70");
    }

    [Token(Token = "0x60079CE")]
    [Address(RVA = "0x225EE90", Offset = "0x225D890", VA = "0x18225EE90")]
    public bool TryGetWindClip(ESeasonStatus seasonStatus, EWindSpeed windSpeed, EnvironmentType environment, out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079CE token=0x60079CE RVA=0x225EE90");
    }

    [Token(Token = "0x60079CF")]
    [Address(RVA = "0x225F230", Offset = "0x225DC30", VA = "0x18225F230")]
    public bool TryGetPrecipitationClip(
        ESeasonStatus seasonStatus,
        ERainIntensity intensity,
        EnvironmentType environment,
        out AudioClip clip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079CF token=0x60079CF RVA=0x225F230");
    }

    [Token(Token = "0x60079D0")]
    [Address(RVA = "0x225F2D0", Offset = "0x225DCD0", VA = "0x18225F2D0")]
    private AudioClip CreateEmptyClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079D0 token=0x60079D0 RVA=0x225F2D0");
    }

    [Token(Token = "0x60079D1")]
    [Address(RVA = "0x225F370", Offset = "0x225DD70", VA = "0x18225F370")]
    public SeasonAmbientSoundDataSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079D1 token=0x60079D1 RVA=0x225F370");
    }
}
