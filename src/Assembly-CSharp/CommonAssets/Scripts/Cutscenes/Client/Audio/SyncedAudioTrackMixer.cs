// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015FF")]
public class SyncedAudioTrackMixer : PlayableBehaviour
{
    [Token(Token = "0x400842D")]
    [FieldOffset(Offset = "0x10")]
    public AudioSource audioSource;

    [Token(Token = "0x400842E")]
    [FieldOffset(Offset = "0x18")]
    public string trackName;

    [Token(Token = "0x400842F")]
    [FieldOffset(Offset = "0x20")]
    private bool _isInitialized;

    [Token(Token = "0x6008DC2")]
    [Address(RVA = "0x2477430", Offset = "0x2475E30", VA = "0x182477430", Slot = "20")]
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DC2 token=0x6008DC2 RVA=0x2477430");
    }

    [Token(Token = "0x6008DC3")]
    [Address(RVA = "0x174B3B0", Offset = "0x1749DB0", VA = "0x18174B3B0", Slot = "16")]
    public override void OnPlayableDestroy(Playable playable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DC3 token=0x6008DC3 RVA=0x174B3B0");
    }

    [Token(Token = "0x6008DC4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SyncedAudioTrackMixer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DC4 token=0x6008DC4 RVA=0x6C2000");
    }
}
