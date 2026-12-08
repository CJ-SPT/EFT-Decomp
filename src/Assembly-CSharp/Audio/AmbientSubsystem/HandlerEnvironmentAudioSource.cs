// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200125D")]
[RequireComponent(typeof(AudioSource))]
public class HandlerEnvironmentAudioSource : MonoBehaviour
{
    [Token(Token = "0x4006FDA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioMixerGroup _indoorMixerGroup;

    [Token(Token = "0x4006FDB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioMixerGroup _outdoorMixerGroup;

    [Token(Token = "0x4006FDC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _useIndoorOcclusion;

    [Token(Token = "0x4006FDD")]
    [FieldOffset(Offset = "0x38")]
    private AudioSource _audioSource;

    [Token(Token = "0x4006FDE")]
    [FieldOffset(Offset = "0x40")]
    private BetterSource _betterSourceWrapper;

    [Token(Token = "0x4006FDF")]
    [FieldOffset(Offset = "0x48")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x600784D")]
    [Address(RVA = "0x2244C50", Offset = "0x2243650", VA = "0x182244C50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600784D token=0x600784D RVA=0x2244C50");
    }

    [Token(Token = "0x600784E")]
    [Address(RVA = "0x2244E40", Offset = "0x2243840", VA = "0x182244E40")]
    private void SpatialAudioSystemInitHandler(SpatialAudioSystemInitializedEvent initializedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600784E token=0x600784E RVA=0x2244E40");
    }

    [Token(Token = "0x600784F")]
    [Address(RVA = "0x2244E50", Offset = "0x2243850", VA = "0x182244E50")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600784F token=0x600784F RVA=0x2244E50");
    }

    [Token(Token = "0x6007850")]
    [Address(RVA = "0x2245300", Offset = "0x2243D00", VA = "0x182245300")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007850 token=0x6007850 RVA=0x2245300");
    }

    [Token(Token = "0x6007851")]
    [Address(RVA = "0xB30100", Offset = "0xB2EB00", VA = "0x180B30100")]
    public HandlerEnvironmentAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007851 token=0x6007851 RVA=0xB30100");
    }
}
