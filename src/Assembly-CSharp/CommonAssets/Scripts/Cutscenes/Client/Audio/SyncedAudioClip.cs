// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Serializable]
[Token(Token = "0x20015FC")]
public class SyncedAudioClip : PlayableAsset, ITimelineClipAsset
{
    [Token(Token = "0x40083F2")]
    [FieldOffset(Offset = "0x18")]
    [Header("Audio Settings")]
    public AudioClip audioClip;

    [Token(Token = "0x40083F3")]
    [FieldOffset(Offset = "0x20")]
    public AudioMixerGroup mixerGroup;

    [Token(Token = "0x40083F4")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 1f)]
    public float volume;

    [Token(Token = "0x40083F5")]
    [FieldOffset(Offset = "0x2C")]
    public bool loop;

    [Token(Token = "0x170014A4")]
    public ClipCaps clipCaps
    {
        [Token(Token = "0x6008DA3")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA3 token=0x6008DA3 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x170014A5")]
    public override double duration
    {
        [Token(Token = "0x6008DA5")]
        [Address(RVA = "0x2474B50", Offset = "0x2473550", VA = "0x182474B50", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA5 token=0x6008DA5 RVA=0x2474B50"); }
    }

    [Token(Token = "0x6008DA4")]
    [Address(RVA = "0x2474880", Offset = "0x2473280", VA = "0x182474880", Slot = "6")]
    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA4 token=0x6008DA4 RVA=0x2474880");
    }

    [Token(Token = "0x6008DA6")]
    [Address(RVA = "0x2474C50", Offset = "0x2473650", VA = "0x182474C50")]
    public SyncedAudioClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA6 token=0x6008DA6 RVA=0x2474C50");
    }
}
