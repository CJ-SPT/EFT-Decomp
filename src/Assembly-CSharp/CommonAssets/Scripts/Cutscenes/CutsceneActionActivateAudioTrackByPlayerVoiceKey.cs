// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Timeline;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x200159F")]
public class CutsceneActionActivateAudioTrackByPlayerVoiceKey : CutsceneBaseAction
{
    [Serializable]
    [Token(Token = "0x20015A0")]
    private struct PlayerVoiceKeyPair
    {
        [Token(Token = "0x40082DD")]
        [FieldOffset(Offset = "0x0")]
        public string voiceName;

        [Token(Token = "0x40082DE")]
        [FieldOffset(Offset = "0x8")]
        public string trackName;
    }

    [Token(Token = "0x40082DA")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TimelineAsset _timelineAsset;

    [Token(Token = "0x40082DB")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private List<PlayerVoiceKeyPair> _playerVoices;

    [Token(Token = "0x40082DC")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<string, TrackAsset> _audioTracksCache;

    [Token(Token = "0x6008BEE")]
    [Address(RVA = "0x24339C0", Offset = "0x24323C0", VA = "0x1824339C0", Slot = "4")]
    public override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BEE token=0x6008BEE RVA=0x24339C0");
    }

    [Token(Token = "0x6008BEF")]
    [Address(RVA = "0x2433C00", Offset = "0x2432600", VA = "0x182433C00", Slot = "5")]
    public override void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BEF token=0x6008BEF RVA=0x2433C00");
    }

    [Token(Token = "0x6008BF0")]
    [Address(RVA = "0x2433EC0", Offset = "0x24328C0", VA = "0x182433EC0")]
    private void HandleTracks(string targetVoiceName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF0 token=0x6008BF0 RVA=0x2433EC0");
    }

    [Token(Token = "0x6008BF1")]
    private void CollectAudioTracks<T>(Dictionary<string, TrackAsset> tracksCollection)
        where T : TrackAsset
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF1 token=0x6008BF1 RVA=unavailable");
    }

    [Token(Token = "0x6008BF2")]
    [Address(RVA = "0x2434290", Offset = "0x2432C90", VA = "0x182434290")]
    private AudioClip GetAudioClipFromTrack(TrackAsset track)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF2 token=0x6008BF2 RVA=0x2434290");
    }

    [Token(Token = "0x6008BF3")]
    [Address(RVA = "0x2434460", Offset = "0x2432E60", VA = "0x182434460")]
    public CutsceneActionActivateAudioTrackByPlayerVoiceKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF3 token=0x6008BF3 RVA=0x2434460");
    }
}
