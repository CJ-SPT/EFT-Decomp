// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem.Data;
using Audio.SpatialSystem;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001278")]
public class PrecipitationAmbientBlender : MonoBehaviour, ISoundBlender, IDisposable, ISeasonDependent, IAudioEngineResetListener
{
    [Token(Token = "0x400707D")]
    private const float MAX_BLEND_SPEED = 1f;

    [Token(Token = "0x400707E")]
    private const int INVALID_HASH = -1;

    [Token(Token = "0x400707F")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("For Calculation by Room PrecipitationVolumeRange")]
    [SerializeField]
    private float _dynamicCrossfadeDuration;

    [Token(Token = "0x4007080")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _dynamicBlendSpeed;

    [Token(Token = "0x4007081")]
    [FieldOffset(Offset = "0x28")]
    [Space(10f)]
    [SerializeField]
    private AudioSource _precipitationSource;

    [Token(Token = "0x4007082")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioSource _precipitationMixSource;

    [Token(Token = "0x4007083")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _defaultBlendSpeed;

    [Token(Token = "0x4007084")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _crossfadeDuration;

    [Token(Token = "0x4007085")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private EnvironmentType _environment;

    [Token(Token = "0x4007086")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AudioMixerGroup _outputMixerGroup;

    [Token(Token = "0x4007087")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _maxVolumeCheckDelta;

    [Token(Token = "0x4007088")]
    [FieldOffset(Offset = "0x58")]
    private SeasonAmbientSoundDataSO _ambientSoundData;

    [Token(Token = "0x4007089")]
    [FieldOffset(Offset = "0x60")]
    private IAudioCrossfader _crossfader;

    [Token(Token = "0x400708A")]
    [FieldOffset(Offset = "0x68")]
    private ERainIntensity _prevRainIntensity;

    [Token(Token = "0x400708B")]
    [FieldOffset(Offset = "0x6C")]
    private EAudioRoomTypeMask _currentRoomType;

    [Token(Token = "0x400708C")]
    [FieldOffset(Offset = "0x70")]
    private float _targetStaticVolume;

    [Token(Token = "0x400708D")]
    [FieldOffset(Offset = "0x74")]
    private float _targetDynamicVolume;

    [Token(Token = "0x400708E")]
    [FieldOffset(Offset = "0x78")]
    private float _prevTargetVolume;

    [Token(Token = "0x400708F")]
    [FieldOffset(Offset = "0x80")]
    private RoomPrecipitationCalculator _precipitationCalculator;

    [Token(Token = "0x4007090")]
    [FieldOffset(Offset = "0x88")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4007091")]
    [FieldOffset(Offset = "0x90")]
    private bool _initialized;

    [Token(Token = "0x4007092")]
    [FieldOffset(Offset = "0x98")]
    private RoomAmbientData _currentAmbientData;

    [Token(Token = "0x4007093")]
    [FieldOffset(Offset = "0xA0")]
    private ClientAudioSettings.SeasonAmbientSettings _ambientSettings;

    [Token(Token = "0x4007094")]
    [FieldOffset(Offset = "0xA8")]
    private float _globalsVolumeMult;

    [Token(Token = "0x4007095")]
    [FieldOffset(Offset = "0xAC")]
    private ESeasonStatus _currentSeason;

    [Token(Token = "0x4007096")]
    [FieldOffset(Offset = "0xB0")]
    private int _lastClipHash;

    [Token(Token = "0x1700124F")]
    private float CurrentTargetVolume
    {
        [Token(Token = "0x60078E7")]
        [Address(RVA = "0x224FD50", Offset = "0x224E750", VA = "0x18224FD50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078E7 token=0x60078E7 RVA=0x224FD50"); }
    }

    [Token(Token = "0x17001250")]
    private ERainIntensity CurrentPrecipitationIntensity
    {
        [Token(Token = "0x60078E8")]
        [Address(RVA = "0x224FD90", Offset = "0x224E790", VA = "0x18224FD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078E8 token=0x60078E8 RVA=0x224FD90"); }
    }

    [Token(Token = "0x60078E9")]
    [Address(RVA = "0x224FDE0", Offset = "0x224E7E0", VA = "0x18224FDE0", Slot = "4")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078E9 token=0x60078E9 RVA=0x224FDE0");
    }

    [Token(Token = "0x60078EA")]
    [Address(RVA = "0x2250190", Offset = "0x224EB90", VA = "0x182250190", Slot = "5")]
    public void ManualUpdate(float dt = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078EA token=0x60078EA RVA=0x2250190");
    }

    [Token(Token = "0x60078EB")]
    [Address(RVA = "0x2250320", Offset = "0x224ED20", VA = "0x182250320", Slot = "7")]
    public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078EB token=0x60078EB RVA=0x2250320");
    }

    [Token(Token = "0x60078EC")]
    [Address(RVA = "0x22504B0", Offset = "0x224EEB0", VA = "0x1822504B0")]
    private void UpdateDynamicVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078EC token=0x60078EC RVA=0x22504B0");
    }

    [Token(Token = "0x60078ED")]
    [Address(RVA = "0x22504E0", Offset = "0x224EEE0", VA = "0x1822504E0")]
    private void OnPlayerRoomChanged(MyPlayerRoomChangedEvent roomChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078ED token=0x60078ED RVA=0x22504E0");
    }

    [Token(Token = "0x60078EE")]
    [Address(RVA = "0x22508D0", Offset = "0x224F2D0", VA = "0x1822508D0")]
    private void StartCrossfader(float duration = 1f, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078EE token=0x60078EE RVA=0x22508D0");
    }

    [Token(Token = "0x60078EF")]
    [Address(RVA = "0x2250A80", Offset = "0x224F480", VA = "0x182250A80")]
    private EnvironmentType GetCurrentEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078EF token=0x60078EF RVA=0x2250A80");
    }

    [Token(Token = "0x60078F0")]
    [Address(RVA = "0x2250A90", Offset = "0x224F490", VA = "0x182250A90")]
    private void SetClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F0 token=0x60078F0 RVA=0x2250A90");
    }

    [Token(Token = "0x60078F1")]
    [Address(RVA = "0x2250DB0", Offset = "0x224F7B0", VA = "0x182250DB0")]
    private bool TryGetClip(out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F1 token=0x60078F1 RVA=0x2250DB0");
    }

    [Token(Token = "0x60078F2")]
    [Address(RVA = "0x2250F40", Offset = "0x224F940", VA = "0x182250F40")]
    private void UpdateGlobalsVolumeMult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F2 token=0x60078F2 RVA=0x2250F40");
    }

    [Token(Token = "0x60078F3")]
    [Address(RVA = "0x2250FD0", Offset = "0x224F9D0", VA = "0x182250FD0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F3 token=0x60078F3 RVA=0x2250FD0");
    }

    [Token(Token = "0x60078F4")]
    [Address(RVA = "0x22510B0", Offset = "0x224FAB0", VA = "0x1822510B0", Slot = "8")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F4 token=0x60078F4 RVA=0x22510B0");
    }

    [Token(Token = "0x60078F5")]
    [Address(RVA = "0x2250FD0", Offset = "0x224F9D0", VA = "0x182250FD0", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F5 token=0x60078F5 RVA=0x2250FD0");
    }

    [Token(Token = "0x60078F6")]
    [Address(RVA = "0x2251110", Offset = "0x224FB10", VA = "0x182251110")]
    public PrecipitationAmbientBlender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078F6 token=0x60078F6 RVA=0x2251110");
    }
}
