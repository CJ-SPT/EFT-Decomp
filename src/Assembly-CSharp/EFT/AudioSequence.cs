// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001EF9")]
public sealed class AudioSequence : ScriptableObject
{
    [Token(Token = "0x2001EFA")]
    public struct SequenceSettings
    {
        [Token(Token = "0x400B558")]
        [FieldOffset(Offset = "0x0")]
        public double StartTime;

        [Token(Token = "0x400B559")]
        [FieldOffset(Offset = "0x8")]
        public double LoopLength;

        [Token(Token = "0x400B55A")]
        [FieldOffset(Offset = "0x10")]
        public double SkipTime;

        [Token(Token = "0x400B55B")]
        [FieldOffset(Offset = "0x18")]
        public double JumpTime;

        [Token(Token = "0x400B55C")]
        [FieldOffset(Offset = "0x20")]
        public double InitialLength;

        [Token(Token = "0x400B55D")]
        [FieldOffset(Offset = "0x28")]
        public double LoopStartTime;

        [Token(Token = "0x400B55E")]
        [FieldOffset(Offset = "0x30")]
        public float Delay;

        [Token(Token = "0x600C7D5")]
        [Address(RVA = "0xA7D6A0", Offset = "0xA7C0A0", VA = "0x180A7D6A0")]
        public SequenceSettings(
            double startTime = 0.0,
            double loopStartTime = 0.0,
            double initialLength = 0.0,
            double loopLength = 0.0,
            double skipTime = -1.0,
            double jumpTime = -1.0
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7D5 token=0x600C7D5 RVA=0xA7D6A0");
        }
    }

    [Token(Token = "0x400B54E")]
    [FieldOffset(Offset = "0x18")]
    public AudioClip SequenceClip;

    [Token(Token = "0x400B54F")]
    [FieldOffset(Offset = "0x20")]
    public double OnTime;

    [Token(Token = "0x400B550")]
    [FieldOffset(Offset = "0x28")]
    public double WorkingTime;

    [Token(Token = "0x400B551")]
    [FieldOffset(Offset = "0x30")]
    public double OffTime;

    [Token(Token = "0x400B552")]
    [FieldOffset(Offset = "0x38")]
    public double DisabledTime;

    [Token(Token = "0x400B553")]
    [FieldOffset(Offset = "0x40")]
    public double OverlapTime;

    [Token(Token = "0x400B554")]
    [FieldOffset(Offset = "0x48")]
    [HideInInspector]
    public AudioClip OnSource;

    [Token(Token = "0x400B555")]
    [FieldOffset(Offset = "0x50")]
    [HideInInspector]
    public AudioClip WorkingSource;

    [Token(Token = "0x400B556")]
    [FieldOffset(Offset = "0x58")]
    [HideInInspector]
    public AudioClip OffSource;

    [Token(Token = "0x400B557")]
    [FieldOffset(Offset = "0x60")]
    [HideInInspector]
    public AudioClip DisabledSource;

    [Token(Token = "0x600C7D3")]
    [Address(RVA = "0xA7D590", Offset = "0xA7BF90", VA = "0x180A7D590")]
    public SequenceSettings GetSequenceSettings(EAudioSequenceType sequenceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7D3 token=0x600C7D3 RVA=0xA7D590");
    }

    [Token(Token = "0x600C7D4")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public AudioSequence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7D4 token=0x600C7D4 RVA=0x9624C0");
    }
}
