// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200127F")]
public class EventSoundBankChanger : MonoBehaviour, IEventSoundContentChanger
{
    [Serializable]
    [Token(Token = "0x2001280")]
    public class EventSoundBanks : SerializableEnumDictionary<EEventType, SoundBank>
    {
        [Token(Token = "0x600791C")]
        [Address(RVA = "0x2253550", Offset = "0x2251F50", VA = "0x182253550")]
        public EventSoundBanks()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600791C token=0x600791C RVA=0x2253550");
        }
    }

    [Token(Token = "0x40070B2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EventSoundBanks _eventSoundBanks;

    [Token(Token = "0x40070B3")]
    [FieldOffset(Offset = "0x28")]
    private ISoundBankChangeable[] _changeableComponents;

    [Token(Token = "0x6007919")]
    [Address(RVA = "0x22532B0", Offset = "0x2251CB0", VA = "0x1822532B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007919 token=0x6007919 RVA=0x22532B0");
    }

    [Token(Token = "0x600791A")]
    [Address(RVA = "0x2253340", Offset = "0x2251D40", VA = "0x182253340", Slot = "4")]
    public void ChangeSoundContent(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600791A token=0x600791A RVA=0x2253340");
    }

    [Token(Token = "0x600791B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EventSoundBankChanger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600791B token=0x600791B RVA=0x6C3700");
    }
}
