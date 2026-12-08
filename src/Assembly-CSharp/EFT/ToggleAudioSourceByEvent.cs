// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001F1A")]
public class ToggleAudioSourceByEvent : MonoBehaviour
{
    [Token(Token = "0x400B637")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x400B638")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private BaseEventFilter _enableAudioByFilter;

    [Token(Token = "0x400B639")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private BaseEventFilter _disableAudioByFilter;

    [Token(Token = "0x600C88B")]
    [Address(RVA = "0xA88740", Offset = "0xA87140", VA = "0x180A88740")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C88B token=0x600C88B RVA=0xA88740");
    }

    [Token(Token = "0x600C88C")]
    [Address(RVA = "0xA88820", Offset = "0xA87220", VA = "0x180A88820")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C88C token=0x600C88C RVA=0xA88820");
    }

    [Token(Token = "0x600C88D")]
    [Address(RVA = "0xA88900", Offset = "0xA87300", VA = "0x180A88900")]
    private void OnNeedToEnable(BaseEventFilter eventFilter, BaseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C88D token=0x600C88D RVA=0xA88900");
    }

    [Token(Token = "0x600C88E")]
    [Address(RVA = "0xA88930", Offset = "0xA87330", VA = "0x180A88930")]
    private void OnNeedToDisable(BaseEventFilter eventFilter, BaseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C88E token=0x600C88E RVA=0xA88930");
    }

    [Token(Token = "0x600C88F")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ToggleAudioSourceByEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C88F token=0x600C88F RVA=0x6C3700");
    }
}
