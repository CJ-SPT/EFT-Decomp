// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000AED")]
public class SuperBetterAudioQueue : BetterAudioQueue
{
    [Token(Token = "0x40041E1")]
    [FieldOffset(Offset = "0x18")]
    private Queue<SuperAudioSample> _samples;

    [Token(Token = "0x40041E2")]
    [FieldOffset(Offset = "0x20")]
    private double _nextUpdate;

    [Token(Token = "0x40041E3")]
    [FieldOffset(Offset = "0x28")]
    private double _scheduledEndTime;

    [Token(Token = "0x40041E4")]
    [FieldOffset(Offset = "0x30")]
    private int _lastSource;

    [Token(Token = "0x6004CD7")]
    [Address(RVA = "0x1E32980", Offset = "0x1E31380", VA = "0x181E32980")]
    public SuperBetterAudioQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD7 token=0x6004CD7 RVA=0x1E32980");
    }

    [Token(Token = "0x6004CD8")]
    [Address(RVA = "0x1E32AC0", Offset = "0x1E314C0", VA = "0x181E32AC0")]
    public void Initialize(BetterSource source1, BetterSource source2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD8 token=0x6004CD8 RVA=0x1E32AC0");
    }

    [Token(Token = "0x6004CD9")]
    [Address(RVA = "0x1E32B80", Offset = "0x1E31580", VA = "0x181E32B80")]
    public void Balance(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CD9 token=0x6004CD9 RVA=0x1E32B80");
    }

    [Token(Token = "0x6004CDA")]
    [Address(RVA = "0x1E32C00", Offset = "0x1E31600", VA = "0x181E32C00")]
    public void IncludeInOcclusionProcess(bool included)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CDA token=0x6004CDA RVA=0x1E32C00");
    }

    [Token(Token = "0x6004CDB")]
    [Address(RVA = "0x1E32C60", Offset = "0x1E31660", VA = "0x181E32C60")]
    public void SetPriority(int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CDB token=0x6004CDB RVA=0x1E32C60");
    }

    [Token(Token = "0x6004CDC")]
    [Address(RVA = "0x1E32DB0", Offset = "0x1E317B0", VA = "0x181E32DB0")]
    public void SetMixerGroup(AudioMixerGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CDC token=0x6004CDC RVA=0x1E32DB0");
    }

    [Token(Token = "0x6004CDD")]
    [Address(RVA = "0x1E32F00", Offset = "0x1E31900", VA = "0x181E32F00")]
    public void SetRolloff(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CDD token=0x6004CDD RVA=0x1E32F00");
    }

    [Token(Token = "0x6004CDE")]
    [Address(RVA = "0x1E33050", Offset = "0x1E31A50", VA = "0x181E33050")]
    public void EnableStereo(bool stereo = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CDE token=0x6004CDE RVA=0x1E33050");
    }

    [Token(Token = "0x6004CDF")]
    [Address(RVA = "0x1E330D0", Offset = "0x1E31AD0", VA = "0x181E330D0")]
    public void Enqueue(
        AudioClip clip1,
        AudioClip clip2,
        float balance,
        double startTime,
        float clipTime = 0f,
        float volume = 1f,
        float pitch = 1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CDF token=0x6004CDF RVA=0x1E330D0");
    }

    [Token(Token = "0x6004CE0")]
    [Address(RVA = "0x1E33250", Offset = "0x1E31C50", VA = "0x181E33250")]
    public void SetPitch(float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CE0 token=0x6004CE0 RVA=0x1E33250");
    }

    [Token(Token = "0x6004CE1")]
    [Address(RVA = "0x1E33550", Offset = "0x1E31F50", VA = "0x181E33550")]
    public void SetSpatialBlend(float spatialBlend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CE1 token=0x6004CE1 RVA=0x1E33550");
    }

    [Token(Token = "0x6004CE2")]
    [Address(RVA = "0x1E335D0", Offset = "0x1E31FD0", VA = "0x181E335D0", Slot = "4")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CE2 token=0x6004CE2 RVA=0x1E335D0");
    }
}
