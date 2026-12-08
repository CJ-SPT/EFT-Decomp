// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio;

[Token(Token = "0x200109B")]
[RequireComponent(typeof(GenericEventTranslator))]
public sealed class AnimationEventLocalSoundPlayer : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200109C")]
    private struct PlayConfig
    {
        [Token(Token = "0x40066AD")]
        [FieldOffset(Offset = "0x0")]
        public string ID;

        [Token(Token = "0x40066AE")]
        [FieldOffset(Offset = "0x8")]
        public AudioClip Clip;

        [Token(Token = "0x40066AF")]
        [FieldOffset(Offset = "0x10")]
        public bool Sustained;

        [Token(Token = "0x40066B0")]
        [FieldOffset(Offset = "0x14")]
        [Range(0f, 1f)]
        public float Volume;

        [Token(Token = "0x40066B1")]
        [FieldOffset(Offset = "0x18")]
        [Range(0.1f, 3f)]
        public float Pitch;

        [Token(Token = "0x40066B2")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 1f)]
        public float SpatialBlend;

        [Token(Token = "0x40066B3")]
        [FieldOffset(Offset = "0x20")]
        [Range(-1f, 1f)]
        public float PanStereo;

        [Token(Token = "0x40066B4")]
        [FieldOffset(Offset = "0x24")]
        [Range(0f, 360f)]
        public float Spread;

        [Token(Token = "0x40066B5")]
        [FieldOffset(Offset = "0x28")]
        public float MinDistance;

        [Token(Token = "0x40066B6")]
        [FieldOffset(Offset = "0x2C")]
        public float MaxDistance;

        [Token(Token = "0x40066B7")]
        [FieldOffset(Offset = "0x30")]
        public AudioRolloffMode RolloffMode;

        [Token(Token = "0x40066B8")]
        [FieldOffset(Offset = "0x38")]
        public AudioMixerGroup MixerGroup;
    }

    [Token(Token = "0x200109D")]
    private struct SustainedSession
    {
        [Token(Token = "0x40066B9")]
        [FieldOffset(Offset = "0x0")]
        public PlayConfig config;

        [Token(Token = "0x40066BA")]
        [FieldOffset(Offset = "0x40")]
        public double dspStart;

        [Token(Token = "0x40066BB")]
        [FieldOffset(Offset = "0x48")]
        public float frozenTime;

        [Token(Token = "0x170010CC")]
        public bool IsValid
        {
            [Token(Token = "0x6006E4A")]
            [Address(RVA = "0x21A58F0", Offset = "0x21A42F0", VA = "0x1821A58F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E4A token=0x6006E4A RVA=0x21A58F0"); }
        }

        [Token(Token = "0x170010CD")]
        public bool IsPlaying
        {
            [Token(Token = "0x6006E4B")]
            [Address(RVA = "0x21A59C0", Offset = "0x21A43C0", VA = "0x1821A59C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E4B token=0x6006E4B RVA=0x21A59C0"); }
        }

        [Token(Token = "0x170010CE")]
        public bool IsPending
        {
            [Token(Token = "0x6006E4C")]
            [Address(RVA = "0x21A59F0", Offset = "0x21A43F0", VA = "0x1821A59F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E4C token=0x6006E4C RVA=0x21A59F0"); }
        }
    }

    [Token(Token = "0x40066A2")]
    private const float DEFAULT_MIN_DISTANCE = 1f;

    [Token(Token = "0x40066A3")]
    private const float DEFAULT_MAX_DISTANCE = 10f;

    [Token(Token = "0x40066A4")]
    private const float MIN_PITCH = 0.01f;

    [Token(Token = "0x40066A5")]
    private const float PLAYING_FROZEN_TIME = -1f;

    [Token(Token = "0x40066A6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private PlayConfig[] _soundsPool;

    [Token(Token = "0x40066A7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _soundTransform;

    [Token(Token = "0x40066A8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioSource _oneShotSource;

    [Token(Token = "0x40066A9")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioSource _sustainedSource;

    [Token(Token = "0x40066AA")]
    [FieldOffset(Offset = "0x40")]
    private GenericEventTranslator _eventTranslator;

    [Token(Token = "0x40066AB")]
    [FieldOffset(Offset = "0x48")]
    private readonly Dictionary<string, PlayConfig> _soundsPoolByID;

    [Token(Token = "0x40066AC")]
    [FieldOffset(Offset = "0x50")]
    private SustainedSession _session;

    [Token(Token = "0x6006E3C")]
    [Address(RVA = "0x21A3DF0", Offset = "0x21A27F0", VA = "0x1821A3DF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E3C token=0x6006E3C RVA=0x21A3DF0");
    }

    [Token(Token = "0x6006E3D")]
    [Address(RVA = "0x21A40D0", Offset = "0x21A2AD0", VA = "0x1821A40D0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E3D token=0x6006E3D RVA=0x21A40D0");
    }

    [Token(Token = "0x6006E3E")]
    [Address(RVA = "0x21A4340", Offset = "0x21A2D40", VA = "0x1821A4340")]
    public void SetMuted(bool muted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E3E token=0x6006E3E RVA=0x21A4340");
    }

    [Token(Token = "0x6006E3F")]
    [Address(RVA = "0x21A44F0", Offset = "0x21A2EF0", VA = "0x1821A44F0")]
    private void EnsureAudioSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E3F token=0x6006E3F RVA=0x21A44F0");
    }

    [Token(Token = "0x6006E40")]
    [Address(RVA = "0x21A4800", Offset = "0x21A3200", VA = "0x1821A4800")]
    private static AudioSource CreateSource(Transform parent, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E40 token=0x6006E40 RVA=0x21A4800");
    }

    [Token(Token = "0x6006E41")]
    [Address(RVA = "0x21A4910", Offset = "0x21A3310", VA = "0x1821A4910")]
    private void SoundPlayHandler(string soundName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E41 token=0x6006E41 RVA=0x21A4910");
    }

    [Token(Token = "0x6006E42")]
    [Address(RVA = "0x21A4AE0", Offset = "0x21A34E0", VA = "0x1821A4AE0")]
    private void PlayOneShot(PlayConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E42 token=0x6006E42 RVA=0x21A4AE0");
    }

    [Token(Token = "0x6006E43")]
    [Address(RVA = "0x21A4B50", Offset = "0x21A3550", VA = "0x1821A4B50")]
    private void PlaySustained(PlayConfig config, float time = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E43 token=0x6006E43 RVA=0x21A4B50");
    }

    [Token(Token = "0x6006E44")]
    [Address(RVA = "0x21A4F10", Offset = "0x21A3910", VA = "0x1821A4F10")]
    private static void ApplyConfig(AudioSource source, PlayConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E44 token=0x6006E44 RVA=0x21A4F10");
    }

    [Token(Token = "0x6006E45")]
    [Address(RVA = "0x21A5010", Offset = "0x21A3A10", VA = "0x1821A5010")]
    private void CapturePendingSustained()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E45 token=0x6006E45 RVA=0x21A5010");
    }

    [Token(Token = "0x6006E46")]
    [Address(RVA = "0x21A5140", Offset = "0x21A3B40", VA = "0x1821A5140")]
    private void ResumePendingSustained()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E46 token=0x6006E46 RVA=0x21A5140");
    }

    [Token(Token = "0x6006E47")]
    [Address(RVA = "0x21A51D0", Offset = "0x21A3BD0", VA = "0x1821A51D0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E47 token=0x6006E47 RVA=0x21A51D0");
    }

    [Token(Token = "0x6006E48")]
    [Address(RVA = "0x21A5560", Offset = "0x21A3F60", VA = "0x1821A5560")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E48 token=0x6006E48 RVA=0x21A5560");
    }

    [Token(Token = "0x6006E49")]
    [Address(RVA = "0x21A5780", Offset = "0x21A4180", VA = "0x1821A5780")]
    public AnimationEventLocalSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E49 token=0x6006E49 RVA=0x21A5780");
    }
}
