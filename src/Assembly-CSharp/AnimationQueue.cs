// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B48")]
internal class AnimationQueue
{
    [Token(Token = "0x2000B49")]
    private class Sample
    {
        [Token(Token = "0x40043BA")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x40043BB")]
        [FieldOffset(Offset = "0x18")]
        public float Time;

        [Token(Token = "0x6005007")]
        [Address(RVA = "0x1E81730", Offset = "0x1E80130", VA = "0x181E81730")]
        public Sample(string name, float time)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005007 token=0x6005007 RVA=0x1E81730");
        }
    }

    [Token(Token = "0x40043B4")]
    [FieldOffset(Offset = "0x10")]
    private Animation _animation;

    [Token(Token = "0x40043B5")]
    [FieldOffset(Offset = "0x18")]
    private LinkedList<Sample> _samples;

    [Token(Token = "0x40043B6")]
    [FieldOffset(Offset = "0x20")]
    private Sample _currentSample;

    [Token(Token = "0x40043B7")]
    [FieldOffset(Offset = "0x28")]
    private AnimationState _currentState;

    [Token(Token = "0x40043B8")]
    [FieldOffset(Offset = "0x30")]
    private float _endTime;

    [Token(Token = "0x40043B9")]
    [FieldOffset(Offset = "0x34")]
    public float FadeLength;

    [Token(Token = "0x17000C5C")]
    public bool WillChange
    {
        [Token(Token = "0x6005000")]
        [Address(RVA = "0x1E80BA0", Offset = "0x1E7F5A0", VA = "0x181E80BA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005000 token=0x6005000 RVA=0x1E80BA0"); }
    }

    [Token(Token = "0x17000C5D")]
    public float Delta
    {
        [Token(Token = "0x6005001")]
        [Address(RVA = "0x1E80C20", Offset = "0x1E7F620", VA = "0x181E80C20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005001 token=0x6005001 RVA=0x1E80C20"); }
    }

    [Token(Token = "0x6005002")]
    [Address(RVA = "0x1E80CA0", Offset = "0x1E7F6A0", VA = "0x181E80CA0")]
    public AnimationQueue(Animation animation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005002 token=0x6005002 RVA=0x1E80CA0");
    }

    [Token(Token = "0x6005003")]
    [Address(RVA = "0x1E80DC0", Offset = "0x1E7F7C0", VA = "0x181E80DC0")]
    public void Add(string name, float time = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005003 token=0x6005003 RVA=0x1E80DC0");
    }

    [Token(Token = "0x6005004")]
    [Address(RVA = "0x1E80F30", Offset = "0x1E7F930", VA = "0x181E80F30")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005004 token=0x6005004 RVA=0x1E80F30");
    }

    [Token(Token = "0x6005005")]
    [Address(RVA = "0x1E80FE0", Offset = "0x1E7F9E0", VA = "0x181E80FE0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005005 token=0x6005005 RVA=0x1E80FE0");
    }

    [Token(Token = "0x6005006")]
    [Address(RVA = "0x1E813A0", Offset = "0x1E7FDA0", VA = "0x181E813A0")]
    private void UpdateOld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005006 token=0x6005006 RVA=0x1E813A0");
    }
}
