// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles.BTR;

[Token(Token = "0x20010FB")]
public class BtrDoorSoundHandler : MonoBehaviour
{
    [Token(Token = "0x4006841")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private HysteresisFilter _filter;

    [Token(Token = "0x4006842")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _hingeTransform;

    [Token(Token = "0x4006843")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _closeEndSoundFilterValue;

    [Token(Token = "0x4006844")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private SoundBank _openSound;

    [Token(Token = "0x4006845")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private SoundBank _closeStartSound;

    [Token(Token = "0x4006846")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private SoundBank _closeEndSound;

    [Token(Token = "0x4006847")]
    [FieldOffset(Offset = "0x50")]
    private bool _isTargetValueReached;

    [Token(Token = "0x4006848")]
    [FieldOffset(Offset = "0x58")]
    private AudioMixerGroup _mixerGroup;

    [Token(Token = "0x4006849")]
    [FieldOffset(Offset = "0x60")]
    private EnvironmentType _currentEnvironment;

    [Token(Token = "0x6006FC4")]
    [Address(RVA = "0x21B8320", Offset = "0x21B6D20", VA = "0x1821B8320")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FC4 token=0x6006FC4 RVA=0x21B8320");
    }

    [Token(Token = "0x6006FC5")]
    [Address(RVA = "0x21B85B0", Offset = "0x21B6FB0", VA = "0x1821B85B0")]
    private void OnValueChange(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FC5 token=0x6006FC5 RVA=0x21B85B0");
    }

    [Token(Token = "0x6006FC6")]
    [Address(RVA = "0x21B8600", Offset = "0x21B7000", VA = "0x1821B8600")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FC6 token=0x6006FC6 RVA=0x21B8600");
    }

    [Token(Token = "0x6006FC7")]
    [Address(RVA = "0x21B88A0", Offset = "0x21B72A0", VA = "0x1821B88A0")]
    public void OnFilterEnd(bool onEnabled, bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FC7 token=0x6006FC7 RVA=0x21B88A0");
    }

    [Token(Token = "0x6006FC8")]
    [Address(RVA = "0x21B88D0", Offset = "0x21B72D0", VA = "0x1821B88D0")]
    public void SetEnvironment(EnvironmentType environmentType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FC8 token=0x6006FC8 RVA=0x21B88D0");
    }

    [Token(Token = "0x6006FC9")]
    [Address(RVA = "0x21B8980", Offset = "0x21B7380", VA = "0x1821B8980")]
    private void PlaySound(SoundBank bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FC9 token=0x6006FC9 RVA=0x21B8980");
    }

    [Token(Token = "0x6006FCA")]
    [Address(RVA = "0x21B8C10", Offset = "0x21B7610", VA = "0x1821B8C10")]
    private AudioMixerGroup GetMixerByEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FCA token=0x6006FCA RVA=0x21B8C10");
    }

    [Token(Token = "0x6006FCB")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BtrDoorSoundHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FCB token=0x6006FCB RVA=0x6C3700");
    }
}
