// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using EFT;
using EFT.GlobalEvents.AudioEvents;
using EFT.Weather;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001252")]
public class WeatherRandomAmbientSoundPlayer : BaseRandomAmbientSoundPlayer, ISeasonDependent, IWindDependent, IPrecipitationDependent
{
    [Serializable]
    [Token(Token = "0x2001253")]
    public class SeasonWeatherSoundData : SerializableEnumDictionary<ESeasonStatus, WeatherSoundDataContainer<SoundBank>>
    {
        [Token(Token = "0x6007826")]
        [Address(RVA = "0x2243100", Offset = "0x2241B00", VA = "0x182243100")]
        public SeasonWeatherSoundData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007826 token=0x6007826 RVA=0x2243100");
        }
    }

    [Token(Token = "0x4006FAB")]
    [FieldOffset(Offset = "0x120")]
    [HideInInspector]
    [Space]
    public bool enabledSeasons;

    [Token(Token = "0x4006FAC")]
    [FieldOffset(Offset = "0x124")]
    [SerializeField]
    private Vector2 _fadeOutSecRangeOnPrecipitationStop;

    [Token(Token = "0x4006FAD")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    [HideInInspector]
    private SeasonWeatherSoundData _seasonWeatherSoundData;

    [Token(Token = "0x4006FAE")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    [HideInInspector]
    private WeatherSoundDataContainer<SoundBank> _commonWeatherSoundData;

    [Token(Token = "0x4006FAF")]
    [FieldOffset(Offset = "0x140")]
    private ERainIntensity _currRainIntensity;

    [Token(Token = "0x4006FB0")]
    [FieldOffset(Offset = "0x144")]
    private EWindSpeed _currWindSpeed;

    [Token(Token = "0x4006FB1")]
    [FieldOffset(Offset = "0x148")]
    private EAudioRoomTypeMask _currRoomType;

    [Token(Token = "0x4006FB2")]
    [FieldOffset(Offset = "0x14C")]
    private ESeasonStatus _currSeasonStatus;

    [Token(Token = "0x4006FB3")]
    [FieldOffset(Offset = "0x150")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x4006FB4")]
    [FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private SoundBank CurrentBank__BackingField;

    [Token(Token = "0x17001236")]
    protected override SoundBank CurrentBank
    {
        [Token(Token = "0x6007817")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007817 nativeRVA=0x809690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentBank__BackingField;
        }
        [Token(Token = "0x6007818")]
        [Address(RVA = "0x8096A0", Offset = "0x8080A0", VA = "0x1808096A0", Slot = "36")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007818 token=0x6007818 RVA=0x8096A0"); }
    }

    [Token(Token = "0x17001237")]
    private EnvironmentType EnvironmentType
    {
        [Token(Token = "0x6007819")]
        [Address(RVA = "0x2242620", Offset = "0x2241020", VA = "0x182242620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007819 token=0x6007819 RVA=0x2242620"); }
    }

    [Token(Token = "0x600781A")]
    [Address(RVA = "0x2242640", Offset = "0x2241040", VA = "0x182242640", Slot = "22")]
    protected override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600781A token=0x600781A RVA=0x2242640");
    }

    [Token(Token = "0x600781B")]
    [Address(RVA = "0x2242750", Offset = "0x2241150", VA = "0x182242750", Slot = "41")]
    public void ApplyPrecipitationsIntensity(ERainIntensity targetIntensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600781B token=0x600781B RVA=0x2242750");
    }

    [Token(Token = "0x600781C")]
    [Address(RVA = "0x2242890", Offset = "0x2241290", VA = "0x182242890", Slot = "40")]
    public void ApplyWindSpeed(EWindSpeed targetWindSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600781C token=0x600781C RVA=0x2242890");
    }

    [Token(Token = "0x600781D")]
    [Address(RVA = "0x2242900", Offset = "0x2241300", VA = "0x182242900", Slot = "39")]
    public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600781D token=0x600781D RVA=0x2242900");
    }

    [Token(Token = "0x600781E")]
    [Address(RVA = "0x2242970", Offset = "0x2241370", VA = "0x182242970")]
    private bool TrySetBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600781E token=0x600781E RVA=0x2242970");
    }

    [Token(Token = "0x600781F")]
    [Address(RVA = "0x22429D0", Offset = "0x22413D0", VA = "0x1822429D0", Slot = "37")]
    public override void ChangeSoundBank(SoundBank newSoundBank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600781F token=0x600781F RVA=0x22429D0");
    }

    [Token(Token = "0x6007820")]
    [Address(RVA = "0x2242A40", Offset = "0x2241440", VA = "0x182242A40", Slot = "21")]
    protected override AudioClip GetClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007820 token=0x6007820 RVA=0x2242A40");
    }

    [Token(Token = "0x6007821")]
    [Address(RVA = "0x2242BB0", Offset = "0x22415B0", VA = "0x182242BB0", Slot = "38")]
    protected override float GetRandomDelay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007821 token=0x6007821 RVA=0x2242BB0");
    }

    [Token(Token = "0x6007822")]
    [Address(RVA = "0x2242C20", Offset = "0x2241620", VA = "0x182242C20")]
    private bool TryGetCurrentWeatherData(out WeatherSoundData<SoundBank> weatherData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007822 token=0x6007822 RVA=0x2242C20");
    }

    [Token(Token = "0x6007823")]
    [Address(RVA = "0x2242D40", Offset = "0x2241740", VA = "0x182242D40")]
    private void MyPlayerRoomChangedEventHandler(MyPlayerRoomChangedEvent roomChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007823 token=0x6007823 RVA=0x2242D40");
    }

    [Token(Token = "0x6007824")]
    [Address(RVA = "0x2242D70", Offset = "0x2241770", VA = "0x182242D70", Slot = "33")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007824 token=0x6007824 RVA=0x2242D70");
    }

    [Token(Token = "0x6007825")]
    [Address(RVA = "0x2242EA0", Offset = "0x22418A0", VA = "0x182242EA0")]
    public WeatherRandomAmbientSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007825 token=0x6007825 RVA=0x2242EA0");
    }
}
