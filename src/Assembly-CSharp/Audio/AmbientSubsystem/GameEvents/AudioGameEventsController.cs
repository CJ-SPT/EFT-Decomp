// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.GameEvents;

[Token(Token = "0x2001294")]
public class AudioGameEventsController : MonoBehaviour
{
    [Token(Token = "0x40070F4")]
    [FieldOffset(Offset = "0x20")]
    private IEventSoundContentChanger[] _soundContentChangers;

    [Token(Token = "0x40070F5")]
    [FieldOffset(Offset = "0x28")]
    private IGameEventAudioPlayer _currentEventPlayer;

    [Token(Token = "0x40070F6")]
    [FieldOffset(Offset = "0x30")]
    private IAudioEventsFactory _eventsFactory;

    [Token(Token = "0x6007979")]
    [Address(RVA = "0x22583B0", Offset = "0x2256DB0", VA = "0x1822583B0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007979 token=0x6007979 RVA=0x22583B0");
    }

    [Token(Token = "0x600797A")]
    [Address(RVA = "0x2258590", Offset = "0x2256F90", VA = "0x182258590")]
    private IGameEventAudioPlayer CreateEventPlayer(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600797A token=0x600797A RVA=0x2258590");
    }

    [Token(Token = "0x600797B")]
    [Address(RVA = "0x2258630", Offset = "0x2257030", VA = "0x182258630")]
    public void RunEvent(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600797B token=0x600797B RVA=0x2258630");
    }

    [Token(Token = "0x600797C")]
    [Address(RVA = "0x2258860", Offset = "0x2257260", VA = "0x182258860")]
    public void StopCurrentEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600797C token=0x600797C RVA=0x2258860");
    }

    [Token(Token = "0x600797D")]
    [Address(RVA = "0x22588B0", Offset = "0x22572B0", VA = "0x1822588B0")]
    private void UpdateSoundContent(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600797D token=0x600797D RVA=0x22588B0");
    }

    [Token(Token = "0x600797E")]
    [Address(RVA = "0x2258860", Offset = "0x2257260", VA = "0x182258860")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600797E token=0x600797E RVA=0x2258860");
    }

    [Token(Token = "0x600797F")]
    [Address(RVA = "0x22589D0", Offset = "0x22573D0", VA = "0x1822589D0")]
    public AudioGameEventsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600797F token=0x600797F RVA=0x22589D0");
    }
}
