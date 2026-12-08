// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001EF1")]
[CreateAssetMenu(menuName = "Scriptable objects/AudioGroupPreset", fileName = "AudioGroupPreset")]
public class AudioGroupPreset : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2001EF2")]
    public class BetterSourceSettings
    {
        [Token(Token = "0x400B526")]
        [FieldOffset(Offset = "0x10")]
        public float volumeUpdateSpeed;

        [Token(Token = "0x400B527")]
        [FieldOffset(Offset = "0x14")]
        public float pitchEndFadeMinSec;

        [Token(Token = "0x400B528")]
        [FieldOffset(Offset = "0x18")]
        public float pitchEndFadePercent;

        [Token(Token = "0x400B529")]
        [FieldOffset(Offset = "0x20")]
        public double pitchEndPlaybackOffsetSec;

        [Token(Token = "0x400B52A")]
        [FieldOffset(Offset = "0x28")]
        public float pitchDetuneThreshold;

        [Token(Token = "0x600C7C5")]
        [Address(RVA = "0xA7C6D0", Offset = "0xA7B0D0", VA = "0x180A7C6D0")]
        public BetterSourceSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7C5 token=0x600C7C5 RVA=0xA7C6D0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001EF3")]
    public class AcousticSettings
    {
        [Token(Token = "0x400B52B")]
        [FieldOffset(Offset = "0x10")]
        public bool enabledReverb;

        [Token(Token = "0x400B52C")]
        [FieldOffset(Offset = "0x14")]
        [Range(-60f, 20f)]
        public float reverbSendDb;

        [Token(Token = "0x400B52D")]
        [FieldOffset(Offset = "0x18")]
        [Range(-60f, 20f)]
        public float earlyReflectionsSendDb;

        [Token(Token = "0x400B52E")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 1f)]
        public float reverbReach;

        [Token(Token = "0x600C7C6")]
        [Address(RVA = "0xA7C700", Offset = "0xA7B100", VA = "0x180A7C700")]
        public void Apply(AcousticSettings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7C6 token=0x600C7C6 RVA=0xA7C700");
        }

        [Token(Token = "0x600C7C7")]
        [Address(RVA = "0xA7C730", Offset = "0xA7B130", VA = "0x180A7C730")]
        public AcousticSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7C7 token=0x600C7C7 RVA=0xA7C730");
        }
    }

    [Serializable]
    [Token(Token = "0x2001EF4")]
    public class AudioGroupAcousticSettings : ISettingsFromJson
    {
        [Token(Token = "0x400B52F")]
        [FieldOffset(Offset = "0x10")]
        public AcousticSettings mono;

        [Token(Token = "0x400B530")]
        [FieldOffset(Offset = "0x18")]
        public AcousticSettings stereo;

        [Token(Token = "0x400B531")]
        [FieldOffset(Offset = "0x20")]
        public bool enabledPrewarm;

        [Token(Token = "0x600C7C8")]
        [Address(RVA = "0xA7C750", Offset = "0xA7B150", VA = "0x180A7C750", Slot = "4")]
        public void ApplyFromJson(string json)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7C8 token=0x600C7C8 RVA=0xA7C750");
        }

        [Token(Token = "0x600C7C9")]
        [Address(RVA = "0xA7C770", Offset = "0xA7B170", VA = "0x180A7C770")]
        public AudioGroupAcousticSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7C9 token=0x600C7C9 RVA=0xA7C770");
        }
    }

    [Serializable]
    [Token(Token = "0x2001EF5")]
    public class SpatializerSettings
    {
        [Token(Token = "0x400B532")]
        [FieldOffset(Offset = "0x10")]
        [Header("Common Settings")]
        public bool UseSimpleSpatializer;

        [Token(Token = "0x400B533")]
        [FieldOffset(Offset = "0x14")]
        [Range(0f, 10f)]
        public float SpatializerGainBoostDB;

        [Token(Token = "0x400B534")]
        [FieldOffset(Offset = "0x18")]
        public MetaXRAudioSourceExperimentalFeatures.DirectivityPatternType DirectivityPatternType;

        [Token(Token = "0x400B535")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 1f)]
        public float DirectivityIntensity;

        [Token(Token = "0x400B536")]
        [FieldOffset(Offset = "0x20")]
        [Range(0.1f, 10f)]
        public float OcclusionSourceRadius;

        [Token(Token = "0x400B537")]
        [FieldOffset(Offset = "0x24")]
        [Header("HRTF Settings")]
        public bool EnableDynamicHRTFBlend;

        [Token(Token = "0x400B538")]
        [FieldOffset(Offset = "0x28")]
        public float MinDistanceToHRTFBlend;

        [Token(Token = "0x400B539")]
        [FieldOffset(Offset = "0x2C")]
        public float MinHeightDiffToHRTFBlend;

        [Token(Token = "0x400B53A")]
        [FieldOffset(Offset = "0x30")]
        public float MinAngleToToHRTFBlend;

        [Token(Token = "0x400B53B")]
        [FieldOffset(Offset = "0x34")]
        [Range(0f, 1f)]
        public float HrtfBlendIntensity;

        [Token(Token = "0x400B53C")]
        [FieldOffset(Offset = "0x38")]
        [Range(0f, 20f)]
        public float HrtfBlendSmoothSpeed;

        [Token(Token = "0x400B53D")]
        [FieldOffset(Offset = "0x40")]
        public AnimationCurve HrtfBlendCurve;

        [Token(Token = "0x600C7CA")]
        [Address(RVA = "0xA7C8A0", Offset = "0xA7B2A0", VA = "0x180A7C8A0")]
        public SpatializerSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7CA token=0x600C7CA RVA=0xA7C8A0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001EF6")]
    public class AudioGroupPoolSettings
    {
        [Token(Token = "0x400B53E")]
        [FieldOffset(Offset = "0x10")]
        [Min(0f)]
        public int preCachedSourcesCount;

        [Token(Token = "0x400B53F")]
        [FieldOffset(Offset = "0x14")]
        [Min(0f)]
        public int sourcesCountLimit;

        [Token(Token = "0x400B540")]
        [FieldOffset(Offset = "0x18")]
        [Range(0f, 10f)]
        public float warmWindowSeconds;

        [Token(Token = "0x400B541")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 1f)]
        public float warmJitterSeconds;

        [Token(Token = "0x400B542")]
        [FieldOffset(Offset = "0x20")]
        public bool enableHotPool;

        [Token(Token = "0x400B543")]
        [FieldOffset(Offset = "0x24")]
        [Range(0f, 64f)]
        public int hotSourcesCount;

        [Token(Token = "0x600C7CB")]
        [Address(RVA = "0xA7C950", Offset = "0xA7B350", VA = "0x180A7C950")]
        public AudioGroupPoolSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7CB token=0x600C7CB RVA=0xA7C950");
        }
    }

    [Token(Token = "0x400B518")]
    [FieldOffset(Offset = "0x18")]
    public bool loadSettingsFromBackend;

    [Token(Token = "0x400B519")]
    [FieldOffset(Offset = "0x1C")]
    public BetterAudio.AudioSourceGroupType Type;

    [Token(Token = "0x400B51A")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 1f)]
    public float OverallVolume;

    [Token(Token = "0x400B51B")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 1f)]
    public float SpatialBlend;

    [Token(Token = "0x400B51C")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve SpreadCurve;

    [Token(Token = "0x400B51D")]
    [FieldOffset(Offset = "0x30")]
    public AnimationCurve SoundRolloff;

    [Token(Token = "0x400B51E")]
    [FieldOffset(Offset = "0x38")]
    [HideInInspector]
    public Vector3Int AudioSourcePriorityRange;

    [Token(Token = "0x400B51F")]
    [FieldOffset(Offset = "0x44")]
    public float DefaultMaxDistance;

    [Token(Token = "0x400B520")]
    [FieldOffset(Offset = "0x48")]
    [Space]
    public BetterSourceSettings betterSourceSettings;

    [Token(Token = "0x400B521")]
    [FieldOffset(Offset = "0x50")]
    [Space]
    public AudioGroupPoolSettings poolSettings;

    [Token(Token = "0x400B522")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    public bool Spatialize;

    [Token(Token = "0x400B523")]
    [FieldOffset(Offset = "0x60")]
    public SpatializerSettings spatializationSettings;

    [Token(Token = "0x400B524")]
    [FieldOffset(Offset = "0x68")]
    [Space]
    public AudioGroupAcousticSettings acousticSettings;

    [Token(Token = "0x400B525")]
    [FieldOffset(Offset = "0x70")]
    [Space]
    public AudioGroupOcclusionSettings occlusionSettings;

    [Token(Token = "0x17001D27")]
    public static AudioGroupPreset DefaultPreset
    {
        [Token(Token = "0x600C7C2")]
        [Address(RVA = "0xA7C0F0", Offset = "0xA7AAF0", VA = "0x180A7C0F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7C2 token=0x600C7C2 RVA=0xA7C0F0"); }
    }

    [Token(Token = "0x17001D28")]
    public int DefaultAudioSourcePriority
    {
        [Token(Token = "0x600C7C3")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7C3 token=0x600C7C3 RVA=0x759E00"); }
    }

    [Token(Token = "0x600C7C4")]
    [Address(RVA = "0xA7C130", Offset = "0xA7AB30", VA = "0x180A7C130")]
    public AudioGroupPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7C4 token=0x600C7C4 RVA=0xA7C130");
    }
}
