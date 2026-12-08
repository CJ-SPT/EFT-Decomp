// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.BackendSettings;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT;

[Token(Token = "0x200218E")]
public class ObservedPlayerCustomAudioSettings : IPlayerCustomAudioSettings
{
    [Token(Token = "0x400C161")]
    [FieldOffset(Offset = "0x10")]
    private readonly IPlayer _player;

    [Token(Token = "0x400C162")]
    [FieldOffset(Offset = "0x18")]
    private readonly BetterAudio _betterAudio;

    [Token(Token = "0x400C163")]
    [FieldOffset(Offset = "0x20")]
    private readonly SpatialAudioSystem _spatialSystem;

    [Token(Token = "0x400C164")]
    [FieldOffset(Offset = "0x28")]
    private readonly ClientAudioWeaponSettings.WeaponPlaybackSettings _weaponSettings;

    [Token(Token = "0x17001EDF")]
    public EOcclusionTest OcclusionTest
    {
        [Token(Token = "0x600D8C3")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C3 token=0x600D8C3 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x600D8C2")]
    [Address(RVA = "0xBAEF10", Offset = "0xBAD910", VA = "0x180BAEF10")]
    public ObservedPlayerCustomAudioSettings(
        BetterAudio betterAudio,
        SpatialAudioSystem spatialSystem,
        IPlayer player,
        ClientAudioWeaponSettings.WeaponPlaybackSettings weaponSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C2 token=0x600D8C2 RVA=0xBAEF10");
    }

    [Token(Token = "0x600D8C4")]
    [Address(RVA = "0xBAF060", Offset = "0xBADA60", VA = "0x180BAF060", Slot = "5")]
    public AudioMixerGroup GetSpeechGroup(bool isMuffled = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C4 token=0x600D8C4 RVA=0xBAF060");
    }

    [Token(Token = "0x600D8C5")]
    [Address(RVA = "0xBAF090", Offset = "0xBADA90", VA = "0x180BAF090", Slot = "6")]
    public AudioMixerGroup GetGunshotGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C5 token=0x600D8C5 RVA=0xBAF090");
    }

    [Token(Token = "0x600D8C6")]
    [Address(RVA = "0xBAF1B0", Offset = "0xBADBB0", VA = "0x180BAF1B0", Slot = "7")]
    public Transform GetOcclusionTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8C6 token=0x600D8C6 RVA=0xBAF1B0");
    }
}
