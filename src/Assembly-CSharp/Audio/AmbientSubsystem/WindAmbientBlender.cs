// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem.Data;
using EFT.GlobalEvents.AudioEvents;
using EFT.Weather;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200127A")]
public class WindAmbientBlender : MonoBehaviour, ISoundBlender, IDisposable, ISeasonDependent, IAudioEngineResetListener
{
    [Token(Token = "0x400709A")]
    private const float MIN_WIND_SQR_MAGNITUDE_DELTA = 0.05f;

    [Token(Token = "0x400709B")]
    private const float MIN_WIND_MAGNITUDE = 0.1f;

    [Token(Token = "0x400709C")]
    private const float MAX_WIND_MAGNITUDE = 1f;

    [Token(Token = "0x400709D")]
    private const float MIN_WIND_VOLUME = 0.2f;

    [Token(Token = "0x400709E")]
    private const float MAX_WIND_VOLUME = 1f;

    [Token(Token = "0x400709F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioSource _windSource;

    [Token(Token = "0x40070A0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSource _windMixSource;

    [Token(Token = "0x40070A1")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioMixerGroup _outputMixerGroup;

    [Token(Token = "0x40070A2")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _defaultBlendSpeed;

    [Token(Token = "0x40070A3")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _crossfadeDuration;

    [Token(Token = "0x40070A4")]
    [FieldOffset(Offset = "0x40")]
    private float _globalsVolumeMult;

    [Token(Token = "0x40070A5")]
    [FieldOffset(Offset = "0x48")]
    private SeasonAmbientSoundDataSO _ambientSoundData;

    [Token(Token = "0x40070A6")]
    [FieldOffset(Offset = "0x50")]
    private IAudioCrossfader _crossfader;

    [Token(Token = "0x40070A7")]
    [FieldOffset(Offset = "0x58")]
    private EnvironmentType _environment;

    [Token(Token = "0x40070A8")]
    [FieldOffset(Offset = "0x5C")]
    private EnvironmentType _prevEnvironment;

    [Token(Token = "0x40070A9")]
    [FieldOffset(Offset = "0x60")]
    private float _currentWindSqrMagnitude;

    [Token(Token = "0x40070AA")]
    [FieldOffset(Offset = "0x64")]
    private float _prevWindSqrMagnitude;

    [Token(Token = "0x40070AB")]
    [FieldOffset(Offset = "0x68")]
    private ClientAudioSettings.SeasonAmbientSettings _ambientSettings;

    [Token(Token = "0x40070AC")]
    [FieldOffset(Offset = "0x70")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x17001252")]
    private static Vector2 Wind
    {
        [Token(Token = "0x60078FC")]
        [Address(RVA = "0x2251A80", Offset = "0x2250480", VA = "0x182251A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078FC token=0x60078FC RVA=0x2251A80"); }
    }

    [Token(Token = "0x60078FD")]
    [Address(RVA = "0x2251B60", Offset = "0x2250560", VA = "0x182251B60", Slot = "4")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078FD token=0x60078FD RVA=0x2251B60");
    }

    [Token(Token = "0x60078FE")]
    [Address(RVA = "0x2251DC0", Offset = "0x22507C0", VA = "0x182251DC0", Slot = "5")]
    public void ManualUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078FE token=0x60078FE RVA=0x2251DC0");
    }

    [Token(Token = "0x60078FF")]
    [Address(RVA = "0x2251DD0", Offset = "0x22507D0", VA = "0x182251DD0")]
    private void UpdateWindSound(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078FF token=0x60078FF RVA=0x2251DD0");
    }

    [Token(Token = "0x6007900")]
    [Address(RVA = "0x2251F20", Offset = "0x2250920", VA = "0x182251F20")]
    private bool IsWindMagnitudeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007900 token=0x6007900 RVA=0x2251F20");
    }

    [Token(Token = "0x6007901")]
    [Address(RVA = "0x2251F40", Offset = "0x2250940", VA = "0x182251F40")]
    private void OnPlayerRoomChanged(MyPlayerRoomChangedEvent roomChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007901 token=0x6007901 RVA=0x2251F40");
    }

    [Token(Token = "0x6007902")]
    [Address(RVA = "0x2251F80", Offset = "0x2250980", VA = "0x182251F80")]
    private bool UpdateCrossfader(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007902 token=0x6007902 RVA=0x2251F80");
    }

    [Token(Token = "0x6007903")]
    [Address(RVA = "0x2252310", Offset = "0x2250D10", VA = "0x182252310")]
    private void SetClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007903 token=0x6007903 RVA=0x2252310");
    }

    [Token(Token = "0x6007904")]
    [Address(RVA = "0x2252450", Offset = "0x2250E50", VA = "0x182252450")]
    private void UpdateCurrentVolumeMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007904 token=0x6007904 RVA=0x2252450");
    }

    [Token(Token = "0x6007905")]
    [Address(RVA = "0x2252500", Offset = "0x2250F00", VA = "0x182252500")]
    private bool TryGetClip(out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007905 token=0x6007905 RVA=0x2252500");
    }

    [Token(Token = "0x6007906")]
    [Address(RVA = "0x22525E0", Offset = "0x2250FE0", VA = "0x1822525E0")]
    private float GetWindVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007906 token=0x6007906 RVA=0x22525E0");
    }

    [Token(Token = "0x6007907")]
    [Address(RVA = "0x2252620", Offset = "0x2251020", VA = "0x182252620")]
    private EWindSpeed GetWindSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007907 token=0x6007907 RVA=0x2252620");
    }

    [Token(Token = "0x6007908")]
    [Address(RVA = "0x2252670", Offset = "0x2251070", VA = "0x182252670")]
    private float GetWindClampedMagnitude()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007908 token=0x6007908 RVA=0x2252670");
    }

    [Token(Token = "0x6007909")]
    [Address(RVA = "0x2252720", Offset = "0x2251120", VA = "0x182252720")]
    private float GetWindSqrMagnitude()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007909 token=0x6007909 RVA=0x2252720");
    }

    [Token(Token = "0x600790A")]
    [Address(RVA = "0x2252750", Offset = "0x2251150", VA = "0x182252750")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600790A token=0x600790A RVA=0x2252750");
    }

    [Token(Token = "0x600790B")]
    [Address(RVA = "0x2252870", Offset = "0x2251270", VA = "0x182252870", Slot = "8")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600790B token=0x600790B RVA=0x2252870");
    }

    [Token(Token = "0x600790C")]
    [Address(RVA = "0x2252750", Offset = "0x2251150", VA = "0x182252750", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600790C token=0x600790C RVA=0x2252750");
    }

    [Token(Token = "0x600790D")]
    [Address(RVA = "0x22528D0", Offset = "0x22512D0", VA = "0x1822528D0", Slot = "7")]
    public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600790D token=0x600790D RVA=0x22528D0");
    }

    [Token(Token = "0x600790E")]
    [Address(RVA = "0x2252A50", Offset = "0x2251450", VA = "0x182252A50")]
    public WindAmbientBlender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600790E token=0x600790E RVA=0x2252A50");
    }
}
