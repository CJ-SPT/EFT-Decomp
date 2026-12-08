// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AE9")]
public class SimpleBetterAudioQueue : BetterAudioQueue
{
    [Token(Token = "0x40041CD")]
    [FieldOffset(Offset = "0x18")]
    private Queue<SimpleAudioSample> _samples;

    [Token(Token = "0x40041CE")]
    [FieldOffset(Offset = "0x20")]
    private double _nextUpdate;

    [Token(Token = "0x40041CF")]
    [FieldOffset(Offset = "0x28")]
    private double _scheduledEndTime;

    [Token(Token = "0x40041D0")]
    [FieldOffset(Offset = "0x30")]
    private int _lastSource;

    [Token(Token = "0x6004CC7")]
    [Address(RVA = "0x1E31320", Offset = "0x1E2FD20", VA = "0x181E31320")]
    public SimpleBetterAudioQueue(BetterSource[] audioSources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC7 token=0x6004CC7 RVA=0x1E31320");
    }

    [Token(Token = "0x6004CC8")]
    [Address(RVA = "0x1E31440", Offset = "0x1E2FE40", VA = "0x181E31440")]
    public void Enqueue(AudioClip clip1, float startTime, float clipTime = 0f, float volume = 1f, float pitch = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC8 token=0x6004CC8 RVA=0x1E31440");
    }

    [Token(Token = "0x6004CC9")]
    [Address(RVA = "0x1E31560", Offset = "0x1E2FF60", VA = "0x181E31560", Slot = "4")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC9 token=0x6004CC9 RVA=0x1E31560");
    }
}
