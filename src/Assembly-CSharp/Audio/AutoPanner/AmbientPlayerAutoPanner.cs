// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AutoPanner;

[Token(Token = "0x200121B")]
[RequireComponent(typeof(BaseAmbientSoundPlayer), typeof(AudioSource))]
public class AmbientPlayerAutoPanner : MonoBehaviour
{
    [Token(Token = "0x4006EF6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BaseAmbientSoundPlayer _soundPlayer;

    [Token(Token = "0x4006EF7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSource _source;

    [Token(Token = "0x4006EF8")]
    [FieldOffset(Offset = "0x30")]
    [Space]
    [Header("Settings")]
    [SerializeField]
    private Vector2 _lChannelPanRange;

    [Token(Token = "0x4006EF9")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Vector2 _rChannelPanRange;

    [Token(Token = "0x4006EFA")]
    [FieldOffset(Offset = "0x40")]
    private ISoundPanner _panner;

    [Token(Token = "0x6007699")]
    [Address(RVA = "0x2230B40", Offset = "0x222F540", VA = "0x182230B40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007699 token=0x6007699 RVA=0x2230B40");
    }

    [Token(Token = "0x600769A")]
    [Address(RVA = "0x2230CB0", Offset = "0x222F6B0", VA = "0x182230CB0")]
    private void PlayStateHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600769A token=0x600769A RVA=0x2230CB0");
    }

    [Token(Token = "0x600769B")]
    [Address(RVA = "0x2230D90", Offset = "0x222F790", VA = "0x182230D90")]
    private float GetRandomPanValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600769B token=0x600769B RVA=0x2230D90");
    }

    [Token(Token = "0x600769C")]
    [Address(RVA = "0x2230E20", Offset = "0x222F820", VA = "0x182230E20")]
    private void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600769C token=0x600769C RVA=0x2230E20");
    }

    [Token(Token = "0x600769D")]
    [Address(RVA = "0x2231090", Offset = "0x222FA90", VA = "0x182231090")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600769D token=0x600769D RVA=0x2231090");
    }

    [Token(Token = "0x600769E")]
    [Address(RVA = "0x22311D0", Offset = "0x222FBD0", VA = "0x1822311D0")]
    public AmbientPlayerAutoPanner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600769E token=0x600769E RVA=0x22311D0");
    }
}
