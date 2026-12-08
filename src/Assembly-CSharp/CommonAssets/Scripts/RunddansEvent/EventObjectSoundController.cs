// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.RunddansEvent;

[Token(Token = "0x2001556")]
public class EventObjectSoundController : MonoBehaviour
{
    [Token(Token = "0x40081C7")]
    private const float DELAY_OFFSET = 0.1f;

    [Token(Token = "0x40081C8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EventObject _eventObject;

    [Token(Token = "0x40081C9")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSingleClipContainer _readySound;

    [Token(Token = "0x40081CA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioSingleClipContainer _runningStartSound;

    [Token(Token = "0x40081CB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioSingleClipContainer _runningLoopSound;

    [Token(Token = "0x40081CC")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AudioSingleClipContainer _stopSound;

    [Token(Token = "0x40081CD")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private bool _spatialize;

    [Token(Token = "0x40081CE")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _loopFadeTime;

    [Token(Token = "0x40081CF")]
    [FieldOffset(Offset = "0x50")]
    private BetterSource _sourceOneShot;

    [Token(Token = "0x40081D0")]
    [FieldOffset(Offset = "0x58")]
    private BetterSource _sourceLoop;

    [Token(Token = "0x40081D1")]
    [FieldOffset(Offset = "0x60")]
    private EventObject.EState _prevState;

    [Token(Token = "0x40081D2")]
    [FieldOffset(Offset = "0x68")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x6008A26")]
    [Address(RVA = "0x24155C0", Offset = "0x2413FC0", VA = "0x1824155C0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A26 token=0x6008A26 RVA=0x24155C0");
    }

    [Token(Token = "0x6008A27")]
    [Address(RVA = "0x24157F0", Offset = "0x24141F0", VA = "0x1824157F0")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A27 token=0x6008A27 RVA=0x24157F0");
    }

    [Token(Token = "0x6008A28")]
    [Address(RVA = "0x2415820", Offset = "0x2414220", VA = "0x182415820")]
    private BetterSource CreateSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A28 token=0x6008A28 RVA=0x2415820");
    }

    [Token(Token = "0x6008A29")]
    [Address(RVA = "0x24158C0", Offset = "0x24142C0", VA = "0x1824158C0")]
    private void InitSource(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A29 token=0x6008A29 RVA=0x24158C0");
    }

    [Token(Token = "0x6008A2A")]
    [Address(RVA = "0x2415970", Offset = "0x2414370", VA = "0x182415970")]
    private void SpatialAudioSystemInitHandler(SpatialAudioSystemInitializedEvent initializedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A2A token=0x6008A2A RVA=0x2415970");
    }

    [Token(Token = "0x6008A2B")]
    [Address(RVA = "0x24159A0", Offset = "0x24143A0", VA = "0x1824159A0")]
    private void EventObjectStateChangeHandler(EventObject.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A2B token=0x6008A2B RVA=0x24159A0");
    }

    [Token(Token = "0x6008A2C")]
    [Address(RVA = "0x2415C80", Offset = "0x2414680", VA = "0x182415C80")]
    private void PlayReadySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A2C token=0x6008A2C RVA=0x2415C80");
    }

    [Token(Token = "0x6008A2D")]
    [Address(RVA = "0x2415CB0", Offset = "0x24146B0", VA = "0x182415CB0")]
    private void PlayRunningSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A2D token=0x6008A2D RVA=0x2415CB0");
    }

    [Token(Token = "0x6008A2E")]
    [Address(RVA = "0x2415E10", Offset = "0x2414810", VA = "0x182415E10")]
    private void PlayStopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A2E token=0x6008A2E RVA=0x2415E10");
    }

    [Token(Token = "0x6008A2F")]
    [Address(RVA = "0x2415F80", Offset = "0x2414980", VA = "0x182415F80")]
    private void PlaySound(BetterSource source, IAudioClipContainer container, bool oneShot = false, bool loop = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A2F token=0x6008A2F RVA=0x2415F80");
    }

    [Token(Token = "0x6008A30")]
    [Address(RVA = "0x24160D0", Offset = "0x2414AD0", VA = "0x1824160D0")]
    private float GetDelay(IAudioClipContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A30 token=0x6008A30 RVA=0x24160D0");
    }

    [Token(Token = "0x6008A31")]
    [Address(RVA = "0x2416140", Offset = "0x2414B40", VA = "0x182416140")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A31 token=0x6008A31 RVA=0x2416140");
    }

    [Token(Token = "0x6008A32")]
    [Address(RVA = "0x2416310", Offset = "0x2414D10", VA = "0x182416310")]
    private void ReleaseSource(ref BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A32 token=0x6008A32 RVA=0x2416310");
    }

    [Token(Token = "0x6008A33")]
    [Address(RVA = "0x2416490", Offset = "0x2414E90", VA = "0x182416490")]
    public EventObjectSoundController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A33 token=0x6008A33 RVA=0x2416490");
    }

    [Token(Token = "0x6008A34")]
    [Address(RVA = "0x24164E0", Offset = "0x2414EE0", VA = "0x1824164E0")]
    [CompilerGenerated]
    private void _003CPlayRunningSound_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A34 token=0x6008A34 RVA=0x24164E0");
    }

    [Token(Token = "0x6008A35")]
    [Address(RVA = "0x2416510", Offset = "0x2414F10", VA = "0x182416510")]
    [CompilerGenerated]
    private void _003CPlayStopSound_003Eb__20_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A35 token=0x6008A35 RVA=0x2416510");
    }

    [Token(Token = "0x6008A36")]
    [Address(RVA = "0x2416510", Offset = "0x2414F10", VA = "0x182416510")]
    [CompilerGenerated]
    private void _003CPlayStopSound_003Eb__20_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A36 token=0x6008A36 RVA=0x2416510");
    }
}
