// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles.BTR;

[Token(Token = "0x2001100")]
public class VehicleRotationSoundPlayer : MonoBehaviour, IVolumeControl, IRotationTracker, IDisposable
{
    [Token(Token = "0x400687C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _rotationPlaySoundCooldown;

    [Token(Token = "0x400687D")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _rotationChangeThreshold;

    [Token(Token = "0x400687E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _maxDistance;

    [Token(Token = "0x400687F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioClip _startClip;

    [Token(Token = "0x4006880")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioClip _loopClip;

    [Token(Token = "0x4006881")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AudioClip _endClip;

    [Token(Token = "0x4006882")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _volumeMult;

    [Token(Token = "0x4006883")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AudioMixerGroup _output;

    [Token(Token = "0x4006884")]
    [FieldOffset(Offset = "0x58")]
    private float _prevRotationAngle;

    [Token(Token = "0x4006885")]
    [FieldOffset(Offset = "0x5C")]
    private float _currentRotationAngle;

    [Token(Token = "0x4006886")]
    [FieldOffset(Offset = "0x60")]
    private float _nextPlayingTime;

    [Token(Token = "0x4006887")]
    [FieldOffset(Offset = "0x64")]
    private float _baseVolume;

    [Token(Token = "0x4006888")]
    [FieldOffset(Offset = "0x68")]
    private bool _isPlaying;

    [Token(Token = "0x4006889")]
    [FieldOffset(Offset = "0x70")]
    private BetterSource _source;

    [Token(Token = "0x400688A")]
    [FieldOffset(Offset = "0x78")]
    private bool _initialized;

    [Token(Token = "0x17001100")]
    private float BaseVolumeWithMult
    {
        [Token(Token = "0x6006FF9")]
        [Address(RVA = "0x21BCA20", Offset = "0x21BB420", VA = "0x1821BCA20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF9 token=0x6006FF9 RVA=0x21BCA20"); }
    }

    [Token(Token = "0x6006FFA")]
    [Address(RVA = "0x21BCA30", Offset = "0x21BB430", VA = "0x1821BCA30")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FFA token=0x6006FFA RVA=0x21BCA30");
    }

    [Token(Token = "0x6006FFB")]
    [Address(RVA = "0x21BCA40", Offset = "0x21BB440", VA = "0x1821BCA40")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FFB token=0x6006FFB RVA=0x21BCA40");
    }

    [Token(Token = "0x6006FFC")]
    [Address(RVA = "0x21BCAA0", Offset = "0x21BB4A0", VA = "0x1821BCAA0", Slot = "5")]
    public void UpdateRotation(float rotationAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FFC token=0x6006FFC RVA=0x21BCAA0");
    }

    [Token(Token = "0x6006FFD")]
    [Address(RVA = "0x21BCAB0", Offset = "0x21BB4B0", VA = "0x1821BCAB0", Slot = "4")]
    public void SetBaseVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FFD token=0x6006FFD RVA=0x21BCAB0");
    }

    [Token(Token = "0x6006FFE")]
    [Address(RVA = "0x21BCB10", Offset = "0x21BB510", VA = "0x1821BCB10")]
    private void SetupSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FFE token=0x6006FFE RVA=0x21BCB10");
    }

    [Token(Token = "0x6006FFF")]
    [Address(RVA = "0x21BCC90", Offset = "0x21BB690", VA = "0x1821BCC90")]
    private void PlaySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FFF token=0x6006FFF RVA=0x21BCC90");
    }

    [Token(Token = "0x6007000")]
    [Address(RVA = "0x21BCE00", Offset = "0x21BB800", VA = "0x1821BCE00")]
    private void StopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007000 token=0x6007000 RVA=0x21BCE00");
    }

    [Token(Token = "0x6007001")]
    [Address(RVA = "0x21BCE70", Offset = "0x21BB870", VA = "0x1821BCE70")]
    public void CheckRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007001 token=0x6007001 RVA=0x21BCE70");
    }

    [Token(Token = "0x6007002")]
    [Address(RVA = "0x21BD100", Offset = "0x21BBB00", VA = "0x1821BD100")]
    private bool CanPlayRotationSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007002 token=0x6007002 RVA=0x21BD100");
    }

    [Token(Token = "0x6007003")]
    [Address(RVA = "0x21BD160", Offset = "0x21BBB60", VA = "0x1821BD160")]
    private void UpdateNextPlayingTime(float clipLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007003 token=0x6007003 RVA=0x21BD160");
    }

    [Token(Token = "0x6007004")]
    [Address(RVA = "0x21BD1D0", Offset = "0x21BBBD0", VA = "0x1821BD1D0")]
    private bool RotationHasChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007004 token=0x6007004 RVA=0x21BD1D0");
    }

    [Token(Token = "0x6007005")]
    [Address(RVA = "0x21BD1F0", Offset = "0x21BBBF0", VA = "0x1821BD1F0", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007005 token=0x6007005 RVA=0x21BD1F0");
    }

    [Token(Token = "0x6007006")]
    [Address(RVA = "0x21BD280", Offset = "0x21BBC80", VA = "0x1821BD280")]
    public VehicleRotationSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007006 token=0x6007006 RVA=0x21BD280");
    }
}
