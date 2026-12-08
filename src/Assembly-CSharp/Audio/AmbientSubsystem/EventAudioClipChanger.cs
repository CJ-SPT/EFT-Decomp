// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200127B")]
public class EventAudioClipChanger : MonoBehaviour, IEventSoundContentChanger
{
    [Serializable]
    [Token(Token = "0x200127C")]
    public class EventAudioClips : SerializableEnumDictionary<EEventType, AudioClip>
    {
        [Token(Token = "0x6007912")]
        [Address(RVA = "0x2252E20", Offset = "0x2251820", VA = "0x182252E20")]
        public EventAudioClips()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007912 token=0x6007912 RVA=0x2252E20");
        }
    }

    [Token(Token = "0x40070AD")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EventAudioClips _eventAudioClips;

    [Token(Token = "0x40070AE")]
    [FieldOffset(Offset = "0x28")]
    private IAudioClipChangeable[] _changeableComponents;

    [Token(Token = "0x600790F")]
    [Address(RVA = "0x2252B50", Offset = "0x2251550", VA = "0x182252B50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600790F token=0x600790F RVA=0x2252B50");
    }

    [Token(Token = "0x6007910")]
    [Address(RVA = "0x2252BE0", Offset = "0x22515E0", VA = "0x182252BE0", Slot = "4")]
    public void ChangeSoundContent(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007910 token=0x6007910 RVA=0x2252BE0");
    }

    [Token(Token = "0x6007911")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EventAudioClipChanger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007911 token=0x6007911 RVA=0x6C3700");
    }
}
