// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B0D")]
public struct ShooterPlaybackContext
{
    [Token(Token = "0x40042AE")]
    [FieldOffset(Offset = "0x0")]
    public Vector3 position;

    [Token(Token = "0x40042AF")]
    [FieldOffset(Offset = "0x10")]
    public WeaponProfile profile;

    [Token(Token = "0x40042B0")]
    [FieldOffset(Offset = "0x18")]
    public ISequenceEndSync sequenceEndSync;

    [Token(Token = "0x40042B1")]
    [FieldOffset(Offset = "0x20")]
    public float distanceToListener;

    [Token(Token = "0x40042B2")]
    [FieldOffset(Offset = "0x28")]
    public double startOffsetSec;

    [Token(Token = "0x40042B3")]
    [FieldOffset(Offset = "0x30")]
    public AudioSourcePriorityCalculator priorityCalculator;

    [Token(Token = "0x40042B4")]
    [FieldOffset(Offset = "0x38")]
    public MonoBehaviour runner;

    [Token(Token = "0x17000C22")]
    public FirearmAudioPreset AudioPreset
    {
        [Token(Token = "0x6004E21")]
        [Address(RVA = "0x1E460E0", Offset = "0x1E44AE0", VA = "0x181E460E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E21 token=0x6004E21 RVA=0x1E460E0"); }
    }
}
