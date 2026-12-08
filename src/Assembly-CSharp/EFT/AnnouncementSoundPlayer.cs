// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT;

[Token(Token = "0x2001EE1")]
public class AnnouncementSoundPlayer : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001EE2")]
    private class AnnouncementTriggerConfig
    {
        [Token(Token = "0x400B4D5")]
        [FieldOffset(Offset = "0x10")]
        public string announcementId;

        [Token(Token = "0x400B4D6")]
        [FieldOffset(Offset = "0x18")]
        public bool playOnce;

        [Token(Token = "0x400B4D7")]
        [FieldOffset(Offset = "0x19")]
        public bool needSubtitles;

        [Token(Token = "0x400B4D8")]
        [FieldOffset(Offset = "0x20")]
        public string subtitlesId;

        [Token(Token = "0x600C788")]
        [Address(RVA = "0xA77020", Offset = "0xA75A20", VA = "0x180A77020")]
        public AnnouncementTriggerConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C788 token=0x600C788 RVA=0xA77020");
        }
    }

    [Token(Token = "0x2001EE3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x400B4D9")]
        [FieldOffset(Offset = "0x10")]
        public AnnouncementSoundPlayer _003C_003E4__this;

        [Token(Token = "0x400B4DA")]
        [FieldOffset(Offset = "0x18")]
        public AnnouncementTriggerConfig config;

        [Token(Token = "0x600C789")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C789 token=0x600C789 RVA=0x6C2000");
        }

        [Token(Token = "0x600C78A")]
        [Address(RVA = "0xA77110", Offset = "0xA75B10", VA = "0x180A77110")]
        internal void _003CTriggerAnnouncement_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C78A token=0x600C78A RVA=0xA77110");
        }
    }

    [Token(Token = "0x400B4C3")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _maxPhysicalDelaySec;

    [Token(Token = "0x400B4C4")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<AnnouncementTriggerConfig> _triggerConfigs;

    [Token(Token = "0x400B4C5")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioMultipleClipContainer _clipPool;

    [Token(Token = "0x400B4C6")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<AnnouncementSpeaker> _speakers;

    [Token(Token = "0x400B4C7")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector2 _randomDelayRange;

    [Token(Token = "0x400B4C8")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private BetterAudio.AudioSourceGroupType _groupType;

    [Token(Token = "0x400B4C9")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private bool _spatialize;

    [Token(Token = "0x400B4CA")]
    [FieldOffset(Offset = "0x4D")]
    [SerializeField]
    private bool _enabledHighPassFilter;

    [Token(Token = "0x400B4CB")]
    [FieldOffset(Offset = "0x4E")]
    [SerializeField]
    private bool _enabledReverb;

    [Token(Token = "0x400B4CC")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private EOcclusionTest _occlusionTest;

    [Token(Token = "0x400B4CD")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private int _rolloff;

    [Token(Token = "0x400B4CE")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AudioMixerGroup _audioMixerGroup;

    [Token(Token = "0x400B4CF")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private AnimationCurve _spreadCurve;

    [Token(Token = "0x400B4D0")]
    [FieldOffset(Offset = "0x68")]
    private Dictionary<string, AnnouncementTriggerConfig> _triggerConfigsDict;

    [Token(Token = "0x400B4D1")]
    [FieldOffset(Offset = "0x70")]
    private HashSet<string> _playedOnceIds;

    [Token(Token = "0x400B4D2")]
    [FieldOffset(Offset = "0x78")]
    private bool _isInitialized;

    [Token(Token = "0x400B4D3")]
    [FieldOffset(Offset = "0x80")]
    private Action _unsubscribeAction;

    [Token(Token = "0x400B4D4")]
    [FieldOffset(Offset = "0x88")]
    private IEnumerator _subtitlesDelayCoroutine;

    [Token(Token = "0x600C77E")]
    [Address(RVA = "0xA75560", Offset = "0xA73F60", VA = "0x180A75560")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C77E token=0x600C77E RVA=0xA75560");
    }

    [Token(Token = "0x600C77F")]
    [Address(RVA = "0xA75580", Offset = "0xA73F80", VA = "0x180A75580")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C77F token=0x600C77F RVA=0xA75580");
    }

    [Token(Token = "0x600C780")]
    [Address(RVA = "0xA75590", Offset = "0xA73F90", VA = "0x180A75590")]
    private void ValidateSpeakers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C780 token=0x600C780 RVA=0xA75590");
    }

    [Token(Token = "0x600C781")]
    [Address(RVA = "0xA75890", Offset = "0xA74290", VA = "0x180A75890")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C781 token=0x600C781 RVA=0xA75890");
    }

    [Token(Token = "0x600C782")]
    [Address(RVA = "0xA75AF0", Offset = "0xA744F0", VA = "0x180A75AF0")]
    private void BuildTriggerConfigsDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C782 token=0x600C782 RVA=0xA75AF0");
    }

    [Token(Token = "0x600C783")]
    [Address(RVA = "0xA75E20", Offset = "0xA74820", VA = "0x180A75E20")]
    private void OnAnnouncementTriggered(RaidAnnouncementTriggerEvent eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C783 token=0x600C783 RVA=0xA75E20");
    }

    [Token(Token = "0x600C784")]
    [Address(RVA = "0xA75F70", Offset = "0xA74970", VA = "0x180A75F70")]
    private void PlaySubtitles(AnnouncementTriggerConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C784 token=0x600C784 RVA=0xA75F70");
    }

    [Token(Token = "0x600C785")]
    [Address(RVA = "0xA763B0", Offset = "0xA74DB0", VA = "0x180A763B0")]
    private void TriggerAnnouncement(AnnouncementTriggerConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C785 token=0x600C785 RVA=0xA763B0");
    }

    [Token(Token = "0x600C786")]
    [Address(RVA = "0xA76DC0", Offset = "0xA757C0", VA = "0x180A76DC0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C786 token=0x600C786 RVA=0xA76DC0");
    }

    [Token(Token = "0x600C787")]
    [Address(RVA = "0xA76E60", Offset = "0xA75860", VA = "0x180A76E60")]
    public AnnouncementSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C787 token=0x600C787 RVA=0xA76E60");
    }
}
