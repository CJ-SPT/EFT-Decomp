// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B4B")]
internal class AudioQueue
{
    [Token(Token = "0x2000B4C")]
    private class Sample
    {
        [Token(Token = "0x40043CA")]
        [FieldOffset(Offset = "0x10")]
        public AudioClip Clip;

        [Token(Token = "0x40043CB")]
        [FieldOffset(Offset = "0x18")]
        public double Start;

        [Token(Token = "0x40043CC")]
        [FieldOffset(Offset = "0x20")]
        public double End;

        [Token(Token = "0x600502D")]
        [Address(RVA = "0x1E83390", Offset = "0x1E81D90", VA = "0x181E83390")]
        public Sample(AudioClip clip, double start, double end)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600502D token=0x600502D RVA=0x1E83390");
        }
    }

    [Token(Token = "0x40043C6")]
    [FieldOffset(Offset = "0x10")]
    private AudioSource[] _sources;

    [Token(Token = "0x40043C7")]
    [FieldOffset(Offset = "0x18")]
    private int _lastSource;

    [Token(Token = "0x40043C8")]
    [FieldOffset(Offset = "0x20")]
    private LinkedList<Sample> _samples;

    [Token(Token = "0x40043C9")]
    [FieldOffset(Offset = "0x28")]
    private double _nextCheckTime;

    [Token(Token = "0x17000C5E")]
    public int Count
    {
        [Token(Token = "0x6005028")]
        [Address(RVA = "0x1E82C30", Offset = "0x1E81630", VA = "0x181E82C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005028 token=0x6005028 RVA=0x1E82C30"); }
    }

    [Token(Token = "0x6005029")]
    [Address(RVA = "0x1E82C80", Offset = "0x1E81680", VA = "0x181E82C80")]
    public AudioQueue(AudioSource source0, AudioSource source1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005029 token=0x6005029 RVA=0x1E82C80");
    }

    [Token(Token = "0x600502A")]
    [Address(RVA = "0x1E82E00", Offset = "0x1E81800", VA = "0x181E82E00")]
    public void AddClipFTime(AudioClip clip, float start, float end = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600502A token=0x600502A RVA=0x1E82E00");
    }

    [Token(Token = "0x600502B")]
    [Address(RVA = "0x1E82F10", Offset = "0x1E81910", VA = "0x181E82F10")]
    public void AddClip(AudioClip clip, double start, double end = 0.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600502B token=0x600502B RVA=0x1E82F10");
    }

    [Token(Token = "0x600502C")]
    [Address(RVA = "0x1E83160", Offset = "0x1E81B60", VA = "0x181E83160")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600502C token=0x600502C RVA=0x1E83160");
    }
}
