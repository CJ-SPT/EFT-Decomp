// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015F2")]
public class CutsceneAudioConfigurator : IDisposable
{
    [Token(Token = "0x40083D1")]
    [FieldOffset(Offset = "0x10")]
    private readonly GameObject _audioRootGo;

    [Token(Token = "0x40083D2")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<AudioSource> _createdAudioSources;

    [Token(Token = "0x40083D3")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<AudioClip> _preloadedClips;

    [Token(Token = "0x6008D83")]
    [Address(RVA = "0x2470E10", Offset = "0x246F810", VA = "0x182470E10")]
    public CutsceneAudioConfigurator(Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D83 token=0x6008D83 RVA=0x2470E10");
    }

    [Token(Token = "0x6008D84")]
    [Address(RVA = "0x2471170", Offset = "0x246FB70", VA = "0x182471170")]
    public void Configure(TimelineAsset timelineAsset, CutsceneAudioDataSO audioData, PlayableDirector director)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D84 token=0x6008D84 RVA=0x2471170");
    }

    [Token(Token = "0x6008D85")]
    [Address(RVA = "0x2471B70", Offset = "0x2470570", VA = "0x182471B70")]
    private void PreloadAllAudioClips(TimelineAsset timelineAsset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D85 token=0x6008D85 RVA=0x2471B70");
    }

    [Token(Token = "0x6008D86")]
    [Address(RVA = "0x2472480", Offset = "0x2470E80", VA = "0x182472480")]
    private void ValidateAndAddClip(AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D86 token=0x6008D86 RVA=0x2472480");
    }

    [Token(Token = "0x6008D87")]
    [Address(RVA = "0x24725A0", Offset = "0x2470FA0", VA = "0x1824725A0")]
    private AudioSource CreateAudioSource(CutsceneAudioTrackConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D87 token=0x6008D87 RVA=0x24725A0");
    }

    [Token(Token = "0x6008D88")]
    [Address(RVA = "0x24727F0", Offset = "0x24711F0", VA = "0x1824727F0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D88 token=0x6008D88 RVA=0x24727F0");
    }

    [Token(Token = "0x6008D89")]
    [Address(RVA = "0x2472B50", Offset = "0x2471550", VA = "0x182472B50")]
    private void UnloadAllAudioClips()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D89 token=0x6008D89 RVA=0x2472B50");
    }

    [Token(Token = "0x6008D8A")]
    [Address(RVA = "0x2472DE0", Offset = "0x24717E0", VA = "0x182472DE0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D8A token=0x6008D8A RVA=0x2472DE0");
    }
}
