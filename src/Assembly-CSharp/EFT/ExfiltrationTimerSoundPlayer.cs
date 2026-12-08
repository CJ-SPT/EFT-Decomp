// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001F04")]
public class ExfiltrationTimerSoundPlayer : MonoBehaviour
{
    [Token(Token = "0x400B5D2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ExfiltrationPoint _exfiltrationPoint;

    [Token(Token = "0x400B5D3")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private EExfiltrationStatus _targetRequiredStatus;

    [Token(Token = "0x400B5D4")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioSingleClipContainer _openSound;

    [Token(Token = "0x400B5D5")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BetterAudio.AudioSourceGroupType _groupType;

    [Token(Token = "0x400B5D6")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool _spatialize;

    [Token(Token = "0x400B5D7")]
    [FieldOffset(Offset = "0x3D")]
    [SerializeField]
    private bool _enabledHighPassFilter;

    [Token(Token = "0x400B5D8")]
    [FieldOffset(Offset = "0x3E")]
    [SerializeField]
    private bool _enabledReverb;

    [Token(Token = "0x400B5D9")]
    [FieldOffset(Offset = "0x3F")]
    private bool _isPlaying;

    [Token(Token = "0x400B5DA")]
    [FieldOffset(Offset = "0x40")]
    private bool _hasTimerRequirement;

    [Token(Token = "0x400B5DB")]
    [FieldOffset(Offset = "0x48")]
    private IEnumerator _timerCoroutine;

    [Token(Token = "0x600C812")]
    [Address(RVA = "0xA80900", Offset = "0xA7F300", VA = "0x180A80900")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C812 token=0x600C812 RVA=0xA80900");
    }

    [Token(Token = "0x600C813")]
    [Address(RVA = "0xA80AD0", Offset = "0xA7F4D0", VA = "0x180A80AD0")]
    private void AfterGameStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C813 token=0x600C813 RVA=0xA80AD0");
    }

    [Token(Token = "0x600C814")]
    [Address(RVA = "0xA80BD0", Offset = "0xA7F5D0", VA = "0x180A80BD0")]
    private void ExfiltrationPointOnOnStatusChanged(ExfiltrationPoint point, EExfiltrationStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C814 token=0x600C814 RVA=0xA80BD0");
    }

    [Token(Token = "0x600C815")]
    [Address(RVA = "0xA80EE0", Offset = "0xA7F8E0", VA = "0x180A80EE0")]
    private bool HasTimerRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C815 token=0x600C815 RVA=0xA80EE0");
    }

    [Token(Token = "0x600C816")]
    [Address(RVA = "0xA81060", Offset = "0xA7FA60", VA = "0x180A81060")]
    public void PlaySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C816 token=0x600C816 RVA=0xA81060");
    }

    [Token(Token = "0x600C817")]
    [Address(RVA = "0xA81460", Offset = "0xA7FE60", VA = "0x180A81460")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C817 token=0x600C817 RVA=0xA81460");
    }

    [Token(Token = "0x600C818")]
    [Address(RVA = "0x717F20", Offset = "0x716920", VA = "0x180717F20")]
    public ExfiltrationTimerSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C818 token=0x600C818 RVA=0x717F20");
    }
}
