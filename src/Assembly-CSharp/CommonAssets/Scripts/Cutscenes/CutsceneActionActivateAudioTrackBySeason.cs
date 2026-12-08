// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Timeline;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015A1")]
public class CutsceneActionActivateAudioTrackBySeason : CutsceneBaseAction
{
    [Serializable]
    [Token(Token = "0x20015A2")]
    private struct SeasonTrackPair
    {
        [Token(Token = "0x40082E2")]
        [FieldOffset(Offset = "0x0")]
        public ESeasonStatus seasonStatus;

        [Token(Token = "0x40082E3")]
        [FieldOffset(Offset = "0x8")]
        public string trackName;
    }

    [Token(Token = "0x40082DF")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TimelineAsset _timelineAsset;

    [Token(Token = "0x40082E0")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private List<SeasonTrackPair> _seasonTracks;

    [Token(Token = "0x40082E1")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<string, TrackAsset> _audioTracksCache;

    [Token(Token = "0x6008BF4")]
    [Address(RVA = "0x24345D0", Offset = "0x2432FD0", VA = "0x1824345D0", Slot = "4")]
    public override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF4 token=0x6008BF4 RVA=0x24345D0");
    }

    [Token(Token = "0x6008BF5")]
    [Address(RVA = "0x24347E0", Offset = "0x24331E0", VA = "0x1824347E0", Slot = "5")]
    public override void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF5 token=0x6008BF5 RVA=0x24347E0");
    }

    [Token(Token = "0x6008BF6")]
    [Address(RVA = "0x2434AA0", Offset = "0x24334A0", VA = "0x182434AA0")]
    private void HandleSeasonController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF6 token=0x6008BF6 RVA=0x2434AA0");
    }

    [Token(Token = "0x6008BF7")]
    [Address(RVA = "0x2434B20", Offset = "0x2433520", VA = "0x182434B20")]
    private void HandleTracks(ESeasonStatus targetSeason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF7 token=0x6008BF7 RVA=0x2434B20");
    }

    [Token(Token = "0x6008BF8")]
    [Address(RVA = "0x24350F0", Offset = "0x2433AF0", VA = "0x1824350F0")]
    private void CollectAudioTracks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF8 token=0x6008BF8 RVA=0x24350F0");
    }

    [Token(Token = "0x6008BF9")]
    [Address(RVA = "0x24353A0", Offset = "0x2433DA0", VA = "0x1824353A0")]
    private AudioClip GetAudioClipFromTrack(TrackAsset track)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BF9 token=0x6008BF9 RVA=0x24353A0");
    }

    [Token(Token = "0x6008BFA")]
    [Address(RVA = "0x2435570", Offset = "0x2433F70", VA = "0x182435570")]
    public CutsceneActionActivateAudioTrackBySeason()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BFA token=0x6008BFA RVA=0x2435570");
    }
}
