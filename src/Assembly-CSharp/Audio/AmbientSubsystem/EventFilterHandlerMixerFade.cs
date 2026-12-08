// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200125C")]
public class EventFilterHandlerMixerFade : MonoBehaviour
{
    [Token(Token = "0x4006FD3")]
    private const string MIXER_TWEEN_ID_PREFIX = "HandlerMixerFade_";

    [Token(Token = "0x4006FD4")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _mixerParameter;

    [Token(Token = "0x4006FD5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioMixer _masterMixer;

    [Token(Token = "0x4006FD6")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _endValue;

    [Token(Token = "0x4006FD7")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _fadeDuration;

    [Token(Token = "0x4006FD8")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BaseEventFilter _fadeFilter;

    [Token(Token = "0x4006FD9")]
    [FieldOffset(Offset = "0x40")]
    private string _cachedTweenID;

    [Token(Token = "0x6007848")]
    [Address(RVA = "0x2244570", Offset = "0x2242F70", VA = "0x182244570")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007848 token=0x6007848 RVA=0x2244570");
    }

    [Token(Token = "0x6007849")]
    [Address(RVA = "0x22447D0", Offset = "0x22431D0", VA = "0x1822447D0")]
    private void FadeFilterHandler(BaseEventFilter eventFilter, BaseEvent eventToReact)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007849 token=0x6007849 RVA=0x22447D0");
    }

    [Token(Token = "0x600784A")]
    [Address(RVA = "0x2244A60", Offset = "0x2243460", VA = "0x182244A60")]
    public EventFilterHandlerMixerFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600784A token=0x600784A RVA=0x2244A60");
    }

    [Token(Token = "0x600784B")]
    [Address(RVA = "0x2244B30", Offset = "0x2243530", VA = "0x182244B30")]
    [CompilerGenerated]
    private float _003CFadeFilterHandler_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600784B token=0x600784B RVA=0x2244B30");
    }

    [Token(Token = "0x600784C")]
    [Address(RVA = "0x2244B70", Offset = "0x2243570", VA = "0x182244B70")]
    [CompilerGenerated]
    private void _003CFadeFilterHandler_003Eb__8_1(float x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600784C token=0x600784C RVA=0x2244B70");
    }
}
