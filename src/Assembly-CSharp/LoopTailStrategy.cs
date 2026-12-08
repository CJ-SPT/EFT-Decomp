// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AuxiliaryAudioUtils;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B0F")]
public sealed class LoopTailStrategy : IFirePlaybackStrategy
{
    [Token(Token = "0x6004E27")]
    [Address(RVA = "0x1E46430", Offset = "0x1E44E30", VA = "0x181E46430")]
    public bool CanPlay(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E27 token=0x6004E27 RVA=0x1E46430");
    }

    [Token(Token = "0x6004E28")]
    [Address(RVA = "0x1E46470", Offset = "0x1E44E70", VA = "0x181E46470")]
    public void PlaySequence(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E28 token=0x6004E28 RVA=0x1E46470");
    }

    [Token(Token = "0x6004E29")]
    [Address(RVA = "0x1E46B80", Offset = "0x1E45580", VA = "0x181E46B80")]
    private float PickClips(SoundBank bank, float distance, out AudioClip clip1, out AudioClip clip2, out float balance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E29 token=0x6004E29 RVA=0x1E46B80");
    }

    [Token(Token = "0x6004E2A")]
    [Address(RVA = "0x1E46C80", Offset = "0x1E45680", VA = "0x181E46C80")]
    private void SetParameters(
        BetterSource source,
        SoundBank bank,
        Vector3 pos,
        bool loop,
        float distance,
        AudioSourcePriorityCalculator priorityCalculator
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E2A token=0x6004E2A RVA=0x1E46C80");
    }

    [Token(Token = "0x6004E2B")]
    [Address(RVA = "0x1E46DA0", Offset = "0x1E457A0", VA = "0x181E46DA0")]
    private void PlayScheduled(BetterSource source, AudioClip clip1, AudioClip clip2, float balance, double scheduleTime, float clipLen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E2B token=0x6004E2B RVA=0x1E46DA0");
    }

    [Token(Token = "0x6004E2C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoopTailStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E2C token=0x6004E2C RVA=0x6C2000");
    }

    [Token(Token = "0x6004E2D")]
    [Address(RVA = "0x1E46430", Offset = "0x1E44E30", VA = "0x181E46430", Slot = "4")]
    private bool IFirePlaybackStrategy_002ECanPlay(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E2D token=0x6004E2D RVA=0x1E46430");
    }

    [Token(Token = "0x6004E2E")]
    [Address(RVA = "0x1E46E60", Offset = "0x1E45860", VA = "0x181E46E60", Slot = "5")]
    private void IFirePlaybackStrategy_002EPlaySequence(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E2E token=0x6004E2E RVA=0x1E46E60");
    }
}
