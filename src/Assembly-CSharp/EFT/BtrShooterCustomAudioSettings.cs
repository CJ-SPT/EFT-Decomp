// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT;

[Token(Token = "0x200218F")]
public class BtrShooterCustomAudioSettings : IPlayerCustomAudioSettings
{
    [Token(Token = "0x400C165")]
    [FieldOffset(Offset = "0x10")]
    private readonly BetterAudio _betterAudio;

    [Token(Token = "0x400C166")]
    [FieldOffset(Offset = "0x18")]
    private readonly IPlayer _player;

    [Token(Token = "0x17001EE0")]
    public EOcclusionTest OcclusionTest
    {
        [Token(Token = "0x600D8C8")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C8 token=0x600D8C8 RVA=0xB5BA30"); }
    }

    [Token(Token = "0x600D8C7")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public BtrShooterCustomAudioSettings(BetterAudio betterAudio, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C7 token=0x600D8C7 RVA=0x6FF8D0");
    }

    [Token(Token = "0x600D8C9")]
    [Address(RVA = "0xBAF200", Offset = "0xBADC00", VA = "0x180BAF200", Slot = "5")]
    public AudioMixerGroup GetSpeechGroup(bool isMuffled = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C9 token=0x600D8C9 RVA=0xBAF200");
    }

    [Token(Token = "0x600D8CA")]
    [Address(RVA = "0xBAF340", Offset = "0xBADD40", VA = "0x180BAF340", Slot = "6")]
    public AudioMixerGroup GetGunshotGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8CA token=0x600D8CA RVA=0xBAF340");
    }

    [Token(Token = "0x600D8CB")]
    [Address(RVA = "0xBAF480", Offset = "0xBADE80", VA = "0x180BAF480", Slot = "7")]
    public Transform GetOcclusionTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8CB token=0x600D8CB RVA=0xBAF480");
    }
}
