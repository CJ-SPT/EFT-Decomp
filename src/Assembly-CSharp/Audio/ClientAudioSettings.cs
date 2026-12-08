// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.BackendSettings;
using CommonAssets.Scripts.Audio;
using EFT;
using EFT.Weather;
using Il2CppDummyDll;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Audio;

[Token(Token = "0x20010A9")]
public class ClientAudioSettings
{
    [Serializable]
    [Token(Token = "0x20010AA")]
    public sealed class ClientCustomHeadphonesTemplates
    {
        [Token(Token = "0x40066EE")]
        [FieldOffset(Offset = "0x10")]
        public CustomHeadphonesTemplateData DefaultHeadphonesTemplate;

        [Token(Token = "0x40066EF")]
        [FieldOffset(Offset = "0x18")]
        public CustomHeadphonesTemplateData HelmetLowMuteHeadphonesTemplate;

        [Token(Token = "0x40066F0")]
        [FieldOffset(Offset = "0x20")]
        public CustomHeadphonesTemplateData HelmetStrongMuteHeadphonesTemplate;

        [Token(Token = "0x40066F1")]
        [FieldOffset(Offset = "0x28")]
        public CustomHeadphonesTemplateData SpectatorHeadphonesTemplate;

        [Token(Token = "0x6006E78")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ClientCustomHeadphonesTemplates()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E78 token=0x6006E78 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20010AB")]
    public sealed class CustomHeadphonesTemplateData
    {
        [Token(Token = "0x40066F2")]
        [FieldOffset(Offset = "0x10")]
        public float RolloffMultiplier;

        [Token(Token = "0x40066F3")]
        [FieldOffset(Offset = "0x14")]
        public float GunsCompressorSendLevel;

        [Token(Token = "0x40066F4")]
        [FieldOffset(Offset = "0x18")]
        public float ClientPlayerCompressorSendLevel;

        [Token(Token = "0x40066F5")]
        [FieldOffset(Offset = "0x1C")]
        public float ObservedPlayerCompressorSendLevel;

        [Token(Token = "0x40066F6")]
        [FieldOffset(Offset = "0x20")]
        public float NpcCompressorSendLevel;

        [Token(Token = "0x40066F7")]
        [FieldOffset(Offset = "0x24")]
        public float EnvTechnicalCompressorSendLevel;

        [Token(Token = "0x40066F8")]
        [FieldOffset(Offset = "0x28")]
        public float EnvNatureCompressorSendLevel;

        [Token(Token = "0x40066F9")]
        [FieldOffset(Offset = "0x2C")]
        public float EnvCommonCompressorSendLevel;

        [Token(Token = "0x40066FA")]
        [FieldOffset(Offset = "0x30")]
        public float AmbientCompressorSendLevel;

        [Token(Token = "0x40066FB")]
        [FieldOffset(Offset = "0x34")]
        public float EffectsReturnsCompressorSendLevel;

        [Token(Token = "0x40066FC")]
        [FieldOffset(Offset = "0x38")]
        public float HeadphonesMixerVolume;

        [Token(Token = "0x40066FD")]
        [FieldOffset(Offset = "0x3C")]
        public float AmbientVolume;

        [Token(Token = "0x40066FE")]
        [FieldOffset(Offset = "0x40")]
        public float PrecipitationVolume;

        [Token(Token = "0x40066FF")]
        [FieldOffset(Offset = "0x44")]
        public float DryVolume;

        [Token(Token = "0x4006700")]
        [FieldOffset(Offset = "0x48")]
        public float EffectsReturnsGroupVolume;

        [Token(Token = "0x4006701")]
        [FieldOffset(Offset = "0x4C")]
        public float Distortion;

        [Token(Token = "0x4006702")]
        [FieldOffset(Offset = "0x50")]
        public float CompressorThreshold;

        [Token(Token = "0x4006703")]
        [FieldOffset(Offset = "0x54")]
        public float CompressorAttack;

        [Token(Token = "0x4006704")]
        [FieldOffset(Offset = "0x58")]
        public float CompressorRelease;

        [Token(Token = "0x4006705")]
        [FieldOffset(Offset = "0x5C")]
        public float CompressorGain;

        [Token(Token = "0x4006706")]
        [FieldOffset(Offset = "0x60")]
        public float GunsCompressorThreshold;

        [Token(Token = "0x4006707")]
        [FieldOffset(Offset = "0x64")]
        public float GunsCompressorAttack;

        [Token(Token = "0x4006708")]
        [FieldOffset(Offset = "0x68")]
        public float GunsCompressorRelease;

        [Token(Token = "0x4006709")]
        [FieldOffset(Offset = "0x6C")]
        public float GunsCompressorGain;

        [Token(Token = "0x400670A")]
        [FieldOffset(Offset = "0x70")]
        public int HighpassFreq;

        [Token(Token = "0x400670B")]
        [FieldOffset(Offset = "0x74")]
        public float HighpassResonance;

        [Token(Token = "0x400670C")]
        [FieldOffset(Offset = "0x78")]
        public int LowpassFreq;

        [Token(Token = "0x400670D")]
        [FieldOffset(Offset = "0x7C")]
        public float EQBand1Frequency;

        [Token(Token = "0x400670E")]
        [FieldOffset(Offset = "0x80")]
        public float EQBand1Gain;

        [Token(Token = "0x400670F")]
        [FieldOffset(Offset = "0x84")]
        public float EQBand1Q;

        [Token(Token = "0x4006710")]
        [FieldOffset(Offset = "0x88")]
        public float EQBand2Frequency;

        [Token(Token = "0x4006711")]
        [FieldOffset(Offset = "0x8C")]
        public float EQBand2Gain;

        [Token(Token = "0x4006712")]
        [FieldOffset(Offset = "0x90")]
        public float EQBand2Q;

        [Token(Token = "0x4006713")]
        [FieldOffset(Offset = "0x94")]
        public float EQBand3Frequency;

        [Token(Token = "0x4006714")]
        [FieldOffset(Offset = "0x98")]
        public float EQBand3Gain;

        [Token(Token = "0x4006715")]
        [FieldOffset(Offset = "0x9C")]
        public float EQBand3Q;

        [Token(Token = "0x6006E79")]
        [Address(RVA = "0x21A8CA0", Offset = "0x21A76A0", VA = "0x1821A8CA0")]
        public CustomHeadphonesTemplateData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E79 token=0x6006E79 RVA=0x21A8CA0");
        }
    }

    [Token(Token = "0x20010AC")]
    public sealed class PointOfViewSoundVolumeData
    {
        [Token(Token = "0x4006716")]
        [FieldOffset(Offset = "0x10")]
        public float FpVolume;

        [Token(Token = "0x4006717")]
        [FieldOffset(Offset = "0x14")]
        public float TpVolume;

        [Token(Token = "0x6006E7A")]
        [Address(RVA = "0x21A8D50", Offset = "0x21A7750", VA = "0x1821A8D50")]
        public float GetVolume(EPointOfView pointOfView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E7A token=0x6006E7A RVA=0x21A8D50");
        }

        [Token(Token = "0x6006E7B")]
        [Address(RVA = "0x1E40730", Offset = "0x1E3F130", VA = "0x181E40730")]
        public PointOfViewSoundVolumeData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E7B token=0x6006E7B RVA=0x1E40730");
        }
    }

    [Token(Token = "0x20010AD")]
    public sealed class PointOfViewSoundValue
    {
        [Token(Token = "0x4006718")]
        [FieldOffset(Offset = "0x10")]
        public float FpValue;

        [Token(Token = "0x4006719")]
        [FieldOffset(Offset = "0x14")]
        public float TpValue;

        [Token(Token = "0x6006E7C")]
        [Address(RVA = "0x21A8D50", Offset = "0x21A7750", VA = "0x1821A8D50")]
        public float GetValue(EPointOfView pointOfView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E7C token=0x6006E7C RVA=0x21A8D50");
        }

        [Token(Token = "0x6006E7D")]
        [Address(RVA = "0x21A8D60", Offset = "0x21A7760", VA = "0x1821A8D60")]
        public PointOfViewSoundValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E7D token=0x6006E7D RVA=0x21A8D60");
        }
    }

    [Token(Token = "0x20010AE")]
    public sealed class GlobalAudioGroupPreset
    {
        [Token(Token = "0x400671A")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x400671B")]
        [FieldOffset(Offset = "0x18")]
        public int GroupType;

        [Token(Token = "0x400671C")]
        [FieldOffset(Offset = "0x1C")]
        public float OverallVolume;

        [Token(Token = "0x400671D")]
        [FieldOffset(Offset = "0x20")]
        public bool DisabledBinauralByDistance;

        [Token(Token = "0x400671E")]
        [FieldOffset(Offset = "0x24")]
        public float DistanceToAllowBinaural;

        [Token(Token = "0x400671F")]
        [FieldOffset(Offset = "0x28")]
        public float HeightToAllowBinaural;

        [Token(Token = "0x4006720")]
        [FieldOffset(Offset = "0x2C")]
        public float AngleToAllowBinaural;

        [Token(Token = "0x6006E7E")]
        [Address(RVA = "0x21A8D70", Offset = "0x21A7770", VA = "0x1821A8D70")]
        public GlobalAudioGroupPreset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E7E token=0x6006E7E RVA=0x21A8D70");
        }
    }

    [Token(Token = "0x20010AF")]
    public sealed class EnvironmentAudioSettings
    {
        [Token(Token = "0x4006721")]
        [FieldOffset(Offset = "0x10")]
        public List<SurfaceMultiplier> SurfaceMultipliers;

        [Token(Token = "0x4006722")]
        [FieldOffset(Offset = "0x18")]
        public SeasonAmbientSettings SummerSettings;

        [Token(Token = "0x4006723")]
        [FieldOffset(Offset = "0x20")]
        public SeasonAmbientSettings AutumnSettings;

        [Token(Token = "0x4006724")]
        [FieldOffset(Offset = "0x28")]
        public SeasonAmbientSettings WinterSettings;

        [Token(Token = "0x4006725")]
        [FieldOffset(Offset = "0x30")]
        public SeasonAmbientSettings SpringSettings;

        [Token(Token = "0x4006726")]
        [FieldOffset(Offset = "0x38")]
        public SeasonAmbientSettings AutumnLateSettings;

        [Token(Token = "0x4006727")]
        [FieldOffset(Offset = "0x40")]
        public SeasonAmbientSettings SpringEarlySettings;

        [Token(Token = "0x4006728")]
        [FieldOffset(Offset = "0x48")]
        public SeasonAmbientSettings StormSettings;

        [Token(Token = "0x4006729")]
        [FieldOffset(Offset = "0x50")]
        private Dictionary<ESeasonStatus, SeasonAmbientSettings> _seasonAmbientSettingsMap;

        [Token(Token = "0x400672A")]
        [FieldOffset(Offset = "0x58")]
        private Dictionary<BaseBallistic.ESurfaceSound, float> _stepLayerVolumeMultBySurface;

        [Token(Token = "0x6006E7F")]
        [Address(RVA = "0x21A8D90", Offset = "0x21A7790", VA = "0x1821A8D90")]
        public float GetMultBySurface(BaseBallistic.ESurfaceSound surfaceType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E7F token=0x6006E7F RVA=0x21A8D90");
        }

        [Token(Token = "0x6006E80")]
        [Address(RVA = "0x21A8E20", Offset = "0x21A7820", VA = "0x1821A8E20")]
        private void FillVolumeMultBySurface()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E80 token=0x6006E80 RVA=0x21A8E20");
        }

        [Token(Token = "0x6006E81")]
        [Address(RVA = "0x21A8FD0", Offset = "0x21A79D0", VA = "0x1821A8FD0")]
        public SeasonAmbientSettings GetSeasonSettings(ESeasonStatus season)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E81 token=0x6006E81 RVA=0x21A8FD0");
        }

        [Token(Token = "0x6006E82")]
        [Address(RVA = "0x21A9330", Offset = "0x21A7D30", VA = "0x1821A9330")]
        private void FillSeasonSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E82 token=0x6006E82 RVA=0x21A9330");
        }

        [Token(Token = "0x6006E83")]
        [Address(RVA = "0x21A94F0", Offset = "0x21A7EF0", VA = "0x1821A94F0")]
        public EnvironmentAudioSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E83 token=0x6006E83 RVA=0x21A94F0");
        }
    }

    [Token(Token = "0x20010B0")]
    public sealed class SurfaceMultiplier
    {
        [Token(Token = "0x400672B")]
        [FieldOffset(Offset = "0x10")]
        public BaseBallistic.ESurfaceSound SurfaceType;

        [Token(Token = "0x400672C")]
        [FieldOffset(Offset = "0x14")]
        public float VolumeMult;

        [Token(Token = "0x6006E84")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SurfaceMultiplier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E84 token=0x6006E84 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20010B1")]
    public sealed class WindMultiplier
    {
        [Token(Token = "0x400672D")]
        [FieldOffset(Offset = "0x10")]
        public EWindSpeed WindSpeed;

        [Token(Token = "0x400672E")]
        [FieldOffset(Offset = "0x14")]
        public float VolumeMult;

        [Token(Token = "0x6006E85")]
        [Address(RVA = "0xEDE9F0", Offset = "0xEDD3F0", VA = "0x180EDE9F0")]
        public WindMultiplier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E85 token=0x6006E85 RVA=0xEDE9F0");
        }
    }

    [Token(Token = "0x20010B2")]
    public sealed class RainSettings
    {
        [Token(Token = "0x400672F")]
        [FieldOffset(Offset = "0x10")]
        public ERainIntensity RainIntensity;

        [Token(Token = "0x4006730")]
        [FieldOffset(Offset = "0x14")]
        public float IndoorVolumeMult;

        [Token(Token = "0x4006731")]
        [FieldOffset(Offset = "0x18")]
        public float OutdoorVolumeMult;

        [Token(Token = "0x6006E86")]
        [Address(RVA = "0x1C03850", Offset = "0x1C02250", VA = "0x181C03850")]
        public RainSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E86 token=0x6006E86 RVA=0x1C03850");
        }
    }

    [Token(Token = "0x20010B3")]
    public sealed class SeasonAmbientSettings
    {
        [Token(Token = "0x4006732")]
        [FieldOffset(Offset = "0x10")]
        public float StepsVolumeMultiplier;

        [Token(Token = "0x4006733")]
        [FieldOffset(Offset = "0x18")]
        public List<WindMultiplier> WindMultipliers;

        [Token(Token = "0x4006734")]
        [FieldOffset(Offset = "0x20")]
        public List<RainSettings> RainSettings;

        [Token(Token = "0x4006735")]
        [FieldOffset(Offset = "0x28")]
        private Dictionary<EWindSpeed, float> _windMultipliersMap;

        [Token(Token = "0x4006736")]
        [FieldOffset(Offset = "0x30")]
        private Dictionary<ERainIntensity, RainSettings> _rainSettingsMap;

        [Token(Token = "0x6006E87")]
        [Address(RVA = "0x21A9A00", Offset = "0x21A8400", VA = "0x1821A9A00")]
        public float GetWindMult(EWindSpeed windSpeed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E87 token=0x6006E87 RVA=0x21A9A00");
        }

        [Token(Token = "0x6006E88")]
        [Address(RVA = "0x21A9C30", Offset = "0x21A8630", VA = "0x1821A9C30")]
        public float GetRainMult(EnvironmentType environment, ERainIntensity rainIntensity)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E88 token=0x6006E88 RVA=0x21A9C30");
        }

        [Token(Token = "0x6006E89")]
        [Address(RVA = "0x21A9EC0", Offset = "0x21A88C0", VA = "0x1821A9EC0")]
        public SeasonAmbientSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E89 token=0x6006E89 RVA=0x21A9EC0");
        }
    }

    [Token(Token = "0x20010B4")]
    public sealed class PlayerAudioSettings
    {
        [Token(Token = "0x4006737")]
        [FieldOffset(Offset = "0x10")]
        public float BaseMaxMovementRolloff;

        [Token(Token = "0x4006738")]
        [FieldOffset(Offset = "0x18")]
        public List<MovementRolloffMultiplier> MovementRolloffMultipliers;

        [Token(Token = "0x4006739")]
        [FieldOffset(Offset = "0x20")]
        public PointOfViewSoundValue MinStepSoundVolumeMultPoV;

        [Token(Token = "0x400673A")]
        [FieldOffset(Offset = "0x28")]
        public PointOfViewSoundValue MinStepSoundVolumeSpeedMultPoV;

        [Token(Token = "0x400673B")]
        [FieldOffset(Offset = "0x30")]
        public PointOfViewSoundValue MinStepSoundRolloffSpeedMultPoV;

        [Token(Token = "0x400673C")]
        [FieldOffset(Offset = "0x38")]
        public float OutdoorRolloffMult;

        [Token(Token = "0x400673D")]
        [FieldOffset(Offset = "0x3C")]
        public float IndoorRolloffMult;

        [Token(Token = "0x400673E")]
        [FieldOffset(Offset = "0x40")]
        public PointOfViewSoundVolumeData SearchSoundVolume;

        [Token(Token = "0x400673F")]
        [FieldOffset(Offset = "0x48")]
        public ItemInHandsSettings ItemInHandsSettings;

        [Token(Token = "0x4006740")]
        [FieldOffset(Offset = "0x50")]
        private Dictionary<EAudioMovementState, float> _rolloffMultByMovement;

        [Token(Token = "0x6006E8A")]
        [Address(RVA = "0x21AA150", Offset = "0x21A8B50", VA = "0x1821AA150")]
        public float GetMultByMovement(EAudioMovementState movementState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E8A token=0x6006E8A RVA=0x21AA150");
        }

        [Token(Token = "0x6006E8B")]
        [Address(RVA = "0x21AA1E0", Offset = "0x21A8BE0", VA = "0x1821AA1E0")]
        public float GetRolloffMultByEnvironment(EnvironmentType environment)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E8B token=0x6006E8B RVA=0x21AA1E0");
        }

        [Token(Token = "0x6006E8C")]
        [Address(RVA = "0x21AA1F0", Offset = "0x21A8BF0", VA = "0x1821AA1F0")]
        private void FillRolloffMultByMovement()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E8C token=0x6006E8C RVA=0x21AA1F0");
        }

        [Token(Token = "0x6006E8D")]
        [Address(RVA = "0x21AA3A0", Offset = "0x21A8DA0", VA = "0x1821AA3A0")]
        public PlayerAudioSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E8D token=0x6006E8D RVA=0x21AA3A0");
        }
    }

    [Serializable]
    [Token(Token = "0x20010B5")]
    public class ItemInHandsSettings
    {
        [Token(Token = "0x4006741")]
        [FieldOffset(Offset = "0x10")]
        public PointOfViewSoundValue ItemOperationsVolumeMult;

        [Token(Token = "0x4006742")]
        [FieldOffset(Offset = "0x18")]
        public PointOfViewSoundValue WeaponOperationsVolumeMult;

        [Token(Token = "0x4006743")]
        [FieldOffset(Offset = "0x20")]
        public PointOfViewSoundValue ItemOperationsSpatialBlend;

        [Token(Token = "0x4006744")]
        [FieldOffset(Offset = "0x28")]
        public PointOfViewSoundValue WeaponOperationsSpatialBlend;

        [Token(Token = "0x6006E8E")]
        [Address(RVA = "0x21AA780", Offset = "0x21A9180", VA = "0x1821AA780")]
        public ItemInHandsSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E8E token=0x6006E8E RVA=0x21AA780");
        }
    }

    [Token(Token = "0x20010B6")]
    public sealed class MovementRolloffMultiplier
    {
        [Token(Token = "0x4006745")]
        [FieldOffset(Offset = "0x10")]
        public EAudioMovementState MovementState;

        [Token(Token = "0x4006746")]
        [FieldOffset(Offset = "0x14")]
        public float RolloffMultiplier;

        [Token(Token = "0x6006E8F")]
        [Address(RVA = "0xEDE9F0", Offset = "0xEDD3F0", VA = "0x180EDE9F0")]
        public MovementRolloffMultiplier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E8F token=0x6006E8F RVA=0xEDE9F0");
        }
    }

    [Token(Token = "0x20010B7")]
    public sealed class MetaXRAudioPluginSettings
    {
        [Token(Token = "0x4006747")]
        [FieldOffset(Offset = "0x10")]
        public bool EnabledPluginErrorChecker;

        [Token(Token = "0x4006748")]
        [FieldOffset(Offset = "0x14")]
        public float OutputVolumeCheckCooldown;

        [Token(Token = "0x4006749")]
        [FieldOffset(Offset = "0x18")]
        public bool HardResetEnabled;

        [Token(Token = "0x400674A")]
        [FieldOffset(Offset = "0x1C")]
        public float ResetWaitTime;

        [Token(Token = "0x400674B")]
        [FieldOffset(Offset = "0x20")]
        public AudioGroupAcousticBackendSettings[] audioGroupAcousticSettings;

        [Token(Token = "0x400674C")]
        [FieldOffset(Offset = "0x28")]
        private Dictionary<BetterAudio.AudioSourceGroupType, AudioGroupAcousticBackendSettings> _audioGroupAcousticSettingsMap;

        [Token(Token = "0x6006E90")]
        [Address(RVA = "0x21AA980", Offset = "0x21A9380", VA = "0x1821AA980")]
        public bool TryGetSettingsForGroup(BetterAudio.AudioSourceGroupType groupType, out string jsonSettings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E90 token=0x6006E90 RVA=0x21AA980");
        }

        [Token(Token = "0x6006E91")]
        [Address(RVA = "0x21AAC50", Offset = "0x21A9650", VA = "0x1821AAC50")]
        public MetaXRAudioPluginSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E91 token=0x6006E91 RVA=0x21AAC50");
        }
    }

    [Serializable]
    [Token(Token = "0x20010B8")]
    public class AudioGroupAcousticBackendSettings
    {
        [Token(Token = "0x400674D")]
        [FieldOffset(Offset = "0x10")]
        public BetterAudio.AudioSourceGroupType groupType;

        [Token(Token = "0x400674E")]
        [FieldOffset(Offset = "0x18")]
        public JToken acousticSettings;

        [Token(Token = "0x6006E92")]
        [Address(RVA = "0x21AADD0", Offset = "0x21A97D0", VA = "0x1821AADD0")]
        public AudioGroupAcousticBackendSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E92 token=0x6006E92 RVA=0x21AADD0");
        }
    }

    [Token(Token = "0x20010B9")]
    public sealed class GameEventsAudioSettings
    {
        [Token(Token = "0x400674F")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("eventDisabled")]
        public string[] eventDisabled;

        [Token(Token = "0x6006E93")]
        [Address(RVA = "0x21AADE0", Offset = "0x21A97E0", VA = "0x1821AADE0")]
        public bool IsDisabled(string locationId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E93 token=0x6006E93 RVA=0x21AADE0");
        }

        [Token(Token = "0x6006E94")]
        [Address(RVA = "0x21AAEC0", Offset = "0x21A98C0", VA = "0x1821AAEC0")]
        public GameEventsAudioSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E94 token=0x6006E94 RVA=0x21AAEC0");
        }
    }

    [Token(Token = "0x20010BA")]
    public sealed class ActiveHeadphonesSettings
    {
        [Token(Token = "0x4006750")]
        [FieldOffset(Offset = "0x10")]
        public float FadeDuration;

        [Token(Token = "0x4006751")]
        [FieldOffset(Offset = "0x14")]
        public EAudioFadeType FadeIn;

        [Token(Token = "0x4006752")]
        [FieldOffset(Offset = "0x18")]
        public EAudioFadeType FadeOut;

        [Token(Token = "0x6006E95")]
        [Address(RVA = "0x21AAF80", Offset = "0x21A9980", VA = "0x1821AAF80")]
        public ActiveHeadphonesSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E95 token=0x6006E95 RVA=0x21AAF80");
        }
    }

    [Token(Token = "0x20010BB")]
    public sealed class MixerExposedParameters
    {
        [Token(Token = "0x20010BC")]
        public class MixerExposedParameter
        {
            [Token(Token = "0x4006755")]
            [FieldOffset(Offset = "0x10")]
            public string ExposedParameter;

            [Token(Token = "0x4006756")]
            [FieldOffset(Offset = "0x18")]
            public float Value;

            [Token(Token = "0x6006E98")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public MixerExposedParameter()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E98 token=0x6006E98 RVA=0x6C2000");
            }
        }

        [Serializable]
        [Token(Token = "0x20010BD")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4006757")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4006758")]
            [FieldOffset(Offset = "0x8")]
            public static Func<MixerExposedParameter, string> _003C_003E9__3_0;

            [Token(Token = "0x4006759")]
            [FieldOffset(Offset = "0x10")]
            public static Func<MixerExposedParameter, float> _003C_003E9__3_1;

            [Token(Token = "0x6006E99")]
            [Address(RVA = "0x21AB490", Offset = "0x21A9E90", VA = "0x1821AB490")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E99 token=0x6006E99 RVA=0x21AB490");
            }

            [Token(Token = "0x6006E9A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E9A token=0x6006E9A RVA=0x6C2000");
            }

            [Token(Token = "0x6006E9B")]
            [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
            internal string _003CGetValue_003Eb__3_0(MixerExposedParameter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E9B token=0x6006E9B RVA=0x9381A0");
            }

            [Token(Token = "0x6006E9C")]
            [Address(RVA = "0x14559D0", Offset = "0x14543D0", VA = "0x1814559D0")]
            internal float _003CGetValue_003Eb__3_1(MixerExposedParameter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E9C token=0x6006E9C RVA=0x14559D0");
            }
        }

        [Token(Token = "0x4006753")]
        [FieldOffset(Offset = "0x10")]
        public List<MixerExposedParameter> ExposedParameters;

        [Token(Token = "0x4006754")]
        [FieldOffset(Offset = "0x18")]
        private Dictionary<string, float> _cachedMultipliers;

        [Token(Token = "0x6006E96")]
        [Address(RVA = "0x21AAFA0", Offset = "0x21A99A0", VA = "0x1821AAFA0")]
        public float GetValue(string exposedParameter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E96 token=0x6006E96 RVA=0x21AAFA0");
        }

        [Token(Token = "0x6006E97")]
        [Address(RVA = "0x21AB3D0", Offset = "0x21A9DD0", VA = "0x1821AB3D0")]
        public MixerExposedParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E97 token=0x6006E97 RVA=0x21AB3D0");
        }
    }

    [Token(Token = "0x40066E3")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("MasterMixerSettings")]
    public MixerExposedParameters ExposedParameters;

    [Token(Token = "0x40066E4")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("AudioGroupPresets")]
    public GlobalAudioGroupPreset[] Presets;

    [Token(Token = "0x40066E5")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("EnvironmentSettings")]
    public EnvironmentAudioSettings EnvironmentSettings;

    [Token(Token = "0x40066E6")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("PlayerSettings")]
    public PlayerAudioSettings PlayerSettings;

    [Token(Token = "0x40066E7")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("MetaXRAudioPluginSettings")]
    public MetaXRAudioPluginSettings MetaXRPluginSettings;

    [Token(Token = "0x40066E8")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("HeadphonesSettings")]
    public ActiveHeadphonesSettings HeadphonesSettings;

    [Token(Token = "0x40066E9")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("OcclusionSettings")]
    public ClientAudioOcclusionSettings OcclusionSettings;

    [Token(Token = "0x40066EA")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("WeaponSettings")]
    public ClientAudioWeaponSettings WeaponSettings;

    [Token(Token = "0x40066EB")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("CustomHeadphonesTemplates")]
    public ClientCustomHeadphonesTemplates CustomHeadphonesTemplates;

    [Token(Token = "0x40066EC")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("GameEventsSettings")]
    public GameEventsAudioSettings GameEventsSettings;

    [Token(Token = "0x40066ED")]
    [FieldOffset(Offset = "0x60")]
    private Dictionary<int, GlobalAudioGroupPreset> _presetsByType;

    [Token(Token = "0x6006E76")]
    [Address(RVA = "0x21A8330", Offset = "0x21A6D30", VA = "0x1821A8330")]
    public bool TryGetPreset(int type, out GlobalAudioGroupPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E76 token=0x6006E76 RVA=0x21A8330");
    }

    [Token(Token = "0x6006E77")]
    [Address(RVA = "0x21A84D0", Offset = "0x21A6ED0", VA = "0x1821A84D0")]
    public ClientAudioSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E77 token=0x6006E77 RVA=0x21A84D0");
    }
}
