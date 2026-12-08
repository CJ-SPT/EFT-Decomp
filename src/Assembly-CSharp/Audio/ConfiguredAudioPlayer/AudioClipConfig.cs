// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.ConfiguredAudioPlayer;

[Serializable]
[Token(Token = "0x20011FB")]
public class AudioClipConfig : IEquatable<AudioClipConfig>
{
    [Token(Token = "0x4006E76")]
    [FieldOffset(Offset = "0x10")]
    public AudioClip clip;

    [Token(Token = "0x4006E77")]
    [FieldOffset(Offset = "0x18")]
    [Range(0f, 1f)]
    public float volume;

    [Token(Token = "0x4006E78")]
    [FieldOffset(Offset = "0x1C")]
    public float pitch;

    [Token(Token = "0x4006E79")]
    [FieldOffset(Offset = "0x20")]
    public bool loop;

    [Token(Token = "0x4006E7A")]
    [FieldOffset(Offset = "0x24")]
    public float fadeInTime;

    [Token(Token = "0x4006E7B")]
    [FieldOffset(Offset = "0x28")]
    public float fadeOutTime;

    [Token(Token = "0x4006E7C")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 1f)]
    public float spatialBlend;

    [Token(Token = "0x600760A")]
    [Address(RVA = "0x2228160", Offset = "0x2226B60", VA = "0x182228160", Slot = "4")]
    public bool Equals(AudioClipConfig other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600760A token=0x600760A RVA=0x2228160");
    }

    [Token(Token = "0x600760B")]
    [Address(RVA = "0x22282F0", Offset = "0x2226CF0", VA = "0x1822282F0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600760B token=0x600760B RVA=0x22282F0");
    }

    [Token(Token = "0x600760C")]
    [Address(RVA = "0x2228380", Offset = "0x2226D80", VA = "0x182228380", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600760C token=0x600760C RVA=0x2228380");
    }

    [Token(Token = "0x600760D")]
    [Address(RVA = "0x2228530", Offset = "0x2226F30", VA = "0x182228530")]
    public static bool operator ==(AudioClipConfig a, AudioClipConfig b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600760D token=0x600760D RVA=0x2228530");
    }

    [Token(Token = "0x600760E")]
    [Address(RVA = "0x2228550", Offset = "0x2226F50", VA = "0x182228550")]
    public static bool operator !=(AudioClipConfig a, AudioClipConfig b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600760E token=0x600760E RVA=0x2228550");
    }

    [Token(Token = "0x600760F")]
    [Address(RVA = "0x1E2D660", Offset = "0x1E2C060", VA = "0x181E2D660")]
    public AudioClipConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600760F token=0x600760F RVA=0x1E2D660");
    }
}
