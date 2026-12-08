// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001282")]
public class EventTimeDependentSoundChanger : MonoBehaviour, IEventSoundContentChanger
{
    [Token(Token = "0x40070B4")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DayTimeAmbientSoundContainer _soundContainer;

    [Token(Token = "0x40070B5")]
    [FieldOffset(Offset = "0x28")]
    private IDayTimeSoundContainerChangeable[] _changeableComponents;

    [Token(Token = "0x600791F")]
    [Address(RVA = "0x2253590", Offset = "0x2251F90", VA = "0x182253590")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600791F token=0x600791F RVA=0x2253590");
    }

    [Token(Token = "0x6007920")]
    [Address(RVA = "0x2253620", Offset = "0x2252020", VA = "0x182253620", Slot = "4")]
    public void ChangeSoundContent(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007920 token=0x6007920 RVA=0x2253620");
    }

    [Token(Token = "0x6007921")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EventTimeDependentSoundChanger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007921 token=0x6007921 RVA=0x6C3700");
    }
}
