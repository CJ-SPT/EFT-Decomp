// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010D8")]
public readonly struct ShotPlaybackContext
{
    [Token(Token = "0x40067B1")]
    [FieldOffset(Offset = "0x0")]
    public readonly SoundBank bank;

    [Token(Token = "0x40067B2")]
    [FieldOffset(Offset = "0x8")]
    public readonly float distanceToListener;

    [Token(Token = "0x40067B3")]
    [FieldOffset(Offset = "0xC")]
    public readonly float maxDistance;

    [Token(Token = "0x40067B4")]
    [FieldOffset(Offset = "0x10")]
    public readonly float baseVolume;

    [Token(Token = "0x40067B5")]
    [FieldOffset(Offset = "0x14")]
    public readonly EnvironmentType environment;

    [Token(Token = "0x40067B6")]
    [FieldOffset(Offset = "0x18")]
    public readonly bool isFirstPerson;

    [Token(Token = "0x40067B7")]
    [FieldOffset(Offset = "0x1C")]
    public readonly float delay;

    [Token(Token = "0x40067B8")]
    [FieldOffset(Offset = "0x20")]
    public readonly float pitchA;

    [Token(Token = "0x40067B9")]
    [FieldOffset(Offset = "0x24")]
    public readonly float pitchB;

    [Token(Token = "0x40067BA")]
    [FieldOffset(Offset = "0x28")]
    public readonly float beatDuration;

    [Token(Token = "0x40067BB")]
    [FieldOffset(Offset = "0x2C")]
    public readonly bool isSilenced;

    [Token(Token = "0x6006F1E")]
    [Address(RVA = "0x21B06A0", Offset = "0x21AF0A0", VA = "0x1821B06A0")]
    public ShotPlaybackContext(
        SoundBank bank,
        float distanceToListener,
        float maxDistance,
        float baseVolume,
        EnvironmentType environment,
        bool isFirstPerson,
        float delay,
        float beatDuration,
        float pitchA,
        float pitchB,
        bool isSilenced
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F1E token=0x6006F1E RVA=0x21B06A0");
    }
}
