// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B13")]
[CreateAssetMenu(fileName = "WeaponProfile", menuName = "Audio/Firefight/WeaponProfile", order = 1)]
public class WeaponProfile : ScriptableObject
{
    [Token(Token = "0x40042C1")]
    [FieldOffset(Offset = "0x18")]
    public FirearmAudioPreset AudioPreset;

    [Token(Token = "0x40042C2")]
    [FieldOffset(Offset = "0x20")]
    [Header("Burst size range (shots, inclusive)")]
    [Tooltip("Random number of shots per burst. Example (1, 7). Values are rounded to integers and clamped to at least 1.")]
    public Vector2 BurstSizeRange;

    [Token(Token = "0x40042C3")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Pitch/volume jitter for natural variation.")]
    public Vector2 VolumeJitter;

    [Token(Token = "0x40042C4")]
    [FieldOffset(Offset = "0x30")]
    public Vector2 PitchJitter;

    [Token(Token = "0x40042C5")]
    [FieldOffset(Offset = "0x38")]
    [Header("Timing variation")]
    [Tooltip("Random single-shot start jitter in seconds (adds irregularity).")]
    public Vector2 SingleShotStartJitterSec;

    [Token(Token = "0x40042C6")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Pause range between single shots (sec) for semi-auto/single-shot series.")]
    public Vector2 SingleShotGapRangeSec;

    [Token(Token = "0x40042C7")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Pause range between bursts (sec) — applied when shotsCount > 1.")]
    public Vector2 BurstSequenceGapRangeSec;

    [Token(Token = "0x40042C8")]
    [FieldOffset(Offset = "0x50")]
    [Header("Mode mix (Auto vs Semi)")]
    [Tooltip("Probability of choosing automatic mode (Loop+Tail) when both are available. 0 = always semi-auto, 1 = always automatic.")]
    [Range(0f, 1f)]
    public float AutoFireBias;

    [Token(Token = "0x6004E40")]
    [Address(RVA = "0x1E47B20", Offset = "0x1E46520", VA = "0x181E47B20")]
    public void LoadData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E40 token=0x6004E40 RVA=0x1E47B20");
    }

    [Token(Token = "0x6004E41")]
    [Address(RVA = "0x1E47C50", Offset = "0x1E46650", VA = "0x181E47C50")]
    public void UnloadData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E41 token=0x6004E41 RVA=0x1E47C50");
    }

    [Token(Token = "0x6004E42")]
    [Address(RVA = "0x1E47D80", Offset = "0x1E46780", VA = "0x181E47D80")]
    public int SampleBurstSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E42 token=0x6004E42 RVA=0x1E47D80");
    }

    [Token(Token = "0x6004E43")]
    [Address(RVA = "0x1E47E10", Offset = "0x1E46810", VA = "0x181E47E10")]
    public float SampleVolumeMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E43 token=0x6004E43 RVA=0x1E47E10");
    }

    [Token(Token = "0x6004E44")]
    [Address(RVA = "0x1E47E30", Offset = "0x1E46830", VA = "0x181E47E30")]
    public float SamplePitchMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E44 token=0x6004E44 RVA=0x1E47E30");
    }

    [Token(Token = "0x6004E45")]
    [Address(RVA = "0x1E47E50", Offset = "0x1E46850", VA = "0x181E47E50")]
    public float SampleSingleShotStartJitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E45 token=0x6004E45 RVA=0x1E47E50");
    }

    [Token(Token = "0x6004E46")]
    [Address(RVA = "0x1E47E70", Offset = "0x1E46870", VA = "0x181E47E70")]
    public float SampleSingleShotGapSec()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E46 token=0x6004E46 RVA=0x1E47E70");
    }

    [Token(Token = "0x6004E47")]
    [Address(RVA = "0x1E47EA0", Offset = "0x1E468A0", VA = "0x181E47EA0")]
    public float SampleBurstSequenceGapSec()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E47 token=0x6004E47 RVA=0x1E47EA0");
    }

    [Token(Token = "0x6004E48")]
    [Address(RVA = "0x1E47ED0", Offset = "0x1E468D0", VA = "0x181E47ED0")]
    private float ComputeRandomClampedValueInRange(Vector2 range)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E48 token=0x6004E48 RVA=0x1E47ED0");
    }

    [Token(Token = "0x6004E49")]
    [Address(RVA = "0x1E47F10", Offset = "0x1E46910", VA = "0x181E47F10")]
    public WeaponProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E49 token=0x6004E49 RVA=0x1E47F10");
    }
}
