// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT;

[Token(Token = "0x200218D")]
public class ClientPlayerCustomAudioSettings : IPlayerCustomAudioSettings
{
    [Token(Token = "0x400C15F")]
    [FieldOffset(Offset = "0x10")]
    private readonly BetterAudio _betterAudio;

    [Token(Token = "0x400C160")]
    [FieldOffset(Offset = "0x18")]
    private readonly IPlayer _player;

    [Token(Token = "0x17001EDE")]
    public EOcclusionTest OcclusionTest
    {
        [Token(Token = "0x600D8BE")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8BE token=0x600D8BE RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600D8BD")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public ClientPlayerCustomAudioSettings(BetterAudio betterAudio, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8BD token=0x600D8BD RVA=0x6FF8D0");
    }

    [Token(Token = "0x600D8BF")]
    [Address(RVA = "0xBAEE70", Offset = "0xBAD870", VA = "0x180BAEE70", Slot = "5")]
    public AudioMixerGroup GetSpeechGroup(bool isMuffled = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8BF token=0x600D8BF RVA=0xBAEE70");
    }

    [Token(Token = "0x600D8C0")]
    [Address(RVA = "0xBAEEA0", Offset = "0xBAD8A0", VA = "0x180BAEEA0", Slot = "6")]
    public AudioMixerGroup GetGunshotGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C0 token=0x600D8C0 RVA=0xBAEEA0");
    }

    [Token(Token = "0x600D8C1")]
    [Address(RVA = "0xBAEEC0", Offset = "0xBAD8C0", VA = "0x180BAEEC0", Slot = "7")]
    public Transform GetOcclusionTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C1 token=0x600D8C1 RVA=0xBAEEC0");
    }
}
